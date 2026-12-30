---
name: gob3aq-generic-animator
description: >-
  Procedimiento completo y seguro para añadir, eliminar o reordenar triggers en AnimationTrigger
  y actualizar GenericAnimator.controller, ResourceAnimationsAtlas, clips placeholder genéricos,
  Addressables (Pickables_UI) y referencias SafeEnum en escenas de Gob3AQ. Úsala siempre que se
  modifiquen slots de animaciones genéricas (Action, Cycle, Steady, Talk, Walk) o el Animator base.
---

# Mantenimiento de `AnimationTrigger` y `GenericAnimator.controller`

Usa esta skill siempre que se añadan, eliminen o desplacen valores en `AnimationTrigger` o se modifique `Assets/Animations/Generic/GenericAnimator.controller`.

## Prerrequisitos
1. Confirmar que `../VARMAP_Generator/ANIMATION_TRIGGERS.csv` y `Assets/Scripts/VARMAP/VARMAP_types_auto.cs` ya están regenerados desde **Fifth Room Tooling** y leer los nombres exactos de enum en `VARMAP_types_auto.cs`.
2. Confirmar Editor listo (`unity status --format json`), consola limpia (`unity command console status`) y que no hay escenas abiertas con cambios sin guardar (`Scene.isDirty`).

## Checklist de componentes acoplados

### 1. Atlas C# (`Assets/Scripts/Static/ResourceAnimationsAtlas.cs`)
- Añadir/actualizar las entradas en `STATE_HASH_TO_TRIGGER` mapeando `Animator.StringToHash("<StateTag>")` → `AnimationTrigger.<ENUM_EXACTO>`.
  - Si falta un tag, `GameElementClass.OnAnimationStart()` asignará `ANIMATION_TRIGGER_ZERO` y romperá `pendingStateCrossings`, callbacks y `SpritePolygonSwitcherClass`.
- Si se añadieron o movieron límites de categorías (`Steady`, `Cycle`, `Talk`, `Walk`), revisar los rangos simbólicos de `IsTriggerSteady`, `IsTriggerWalking` e `IsTriggerCycled`.
- Recompilar vía `unity command script recompile` y esperar `status == "completed"` con `compilationFailed == false`.

### 2. Clips placeholder y Addressables (`Pickables_UI`)
Los más de 45 `AnimatorOverrideController` mapean por GUID del clip placeholder, por lo que cada estado nuevo necesita un `.anim` único:
- Clonar un clip existente de la misma categoría (p. ej. `Assets/Animations/Generic/Action/ANIMATION_GENERIC_ACTION16.anim`) mediante `AssetDatabase.CopyAsset(...)` para conservar `frameRate = 60`, `stopTime = 1`, `loopTime = false` y generar un GUID nuevo limpio.
- Registrar cada nuevo clip en el grupo de Addressables `Pickables_UI` (`AddressableAssetSettingsDefaultObject.Settings.FindGroup("Pickables_UI")`) con `entry.address = "<CLIP_NAME>"`.

### 3. Actualización de `GenericAnimator.controller` (vía `unity command script run`)
Escribir un builder temporal fuera de `Assets/`, compilarlo con `--dry-run` y ejecutarlo usando `UnityEditor.Animations.AnimatorController`:
- **Desplazamiento de índices**: recorrer recursivamente **todas** las capas y sub-máquinas de estados (`rootSM` + `childStateMachines`) y ajustar los umbrales desplazados tanto en **`AnimationIndex`** como en **`SteadyIndex`** (las transiciones `LAST_STEADY1..8` comparan `SteadyIndex == (int)ANIMATION_TRIGGER_STEADY_*`).
- **Invariantes de estados simples (`ActionN`)**:
  - `state.name = "ActionN"`, `state.tag = "ActionN"`, `state.motion = ANIMATION_GENERIC_ACTIONN`, `writeDefaultValues = true`, `speed = 1f`.
  - Transición de entrada desde `CentralHub`: `AnimationIndex == N` AND `TransitionTriggerOutside`, `hasExitTime = false`, `exitTime = 0.75f`, `duration = 0f`, `hasFixedDuration = true`, `interruptionSource = TransitionInterruptionSource.None`.
  - Transición de salida hacia `CentralHub`: sin condiciones, `hasExitTime = true`, `exitTime = 1f`, `duration = 0f`, `hasFixedDuration = true`, `interruptionSource = TransitionInterruptionSource.Destination` *(nota: el valor de enum en Unity es `Destination`, no `NextState`)*.
- **Orden crítico en `CentralHub.transitions`**:
  - `CentralHub.AddTransition(...)` añade al final. Reordenar siempre `centralHub.transitions` para que las 8 transiciones fallback **`LAST_STEADY1..8`** (que no requieren `TransitionTriggerOutside`) queden estrictamente al final de la lista.
- Guardar con `EditorUtility.SetDirty(...)` + `AssetDatabase.SaveAssets()`.

### 4. Sincronización de `SafeEnum<AnimationTrigger>` en escenas
- Comprobar `SceneManager.GetSceneAt(i).isDirty == false` antes de invocar `EnumSafetyTool`.
- Ejecutar en orden (recordar escapar comillas en PowerShell 5.1: `--args '[\"Check\"]'`):
  1. `EnumSafetyTool.Run(EnumSafetyOperation.Check)` — confirmar que solo hay discrepancias esperadas en `AnimationTrigger`.
  2. `EnumSafetyTool.Run(EnumSafetyOperation.StringToNumeric)` — actualiza los valores numéricos y guarda las escenas afectadas.
  3. `EnumSafetyTool.Run(EnumSafetyOperation.Check)` — confirmar `errorCount == 0` y `warningCount == 0`.

### 5. Verificación y limpieza
- Verificar por código sobre `AnimatorController`: todos los estados `Action1..N` tienen tag, motion y salida a `CentralHub`, ningún umbral de `AnimationIndex` o `SteadyIndex` quedó fuera de rango esperado, y `LAST_STEADY1..8` son las últimas 8 transiciones de `CentralHub`.
- Comprobar `unity command console status` (`compilationFailed: false`, sin nuevos errores tras `StringToNumeric`).
- Eliminar el script builder temporal fuera de `Assets/`.
