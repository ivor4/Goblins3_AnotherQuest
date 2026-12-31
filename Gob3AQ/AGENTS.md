---
description: Reglas de arquitectura, seguridad de enums y flujo con Unity Pipeline para el proyecto Gob3AQ.
---

# Gob3AQ — Reglas del Workspace Unity

## 1. Archivos autogenerados (`*_auto.cs` / bloques `ATG`)
- Nunca edites manualmente bloques delimitados por `/* > ATG N START < */` .. `/* > ATG N END < */` (por ejemplo en `Assets/Scripts/VARMAP/VARMAP_types_auto.cs`).
- La fuente de verdad son los CSV en `../VARMAP_Generator/` gestionados con **Fifth Room Tooling**. Cualquier cambio manual será sobrescrito en la siguiente exportación.
- Antes de referenciar nuevos valores de enum en C#, lee el archivo `*_auto.cs` ya regenerado para confirmar la nomenclatura exacta (por ejemplo, `ANIMATION_TRIGGER_TWENTY_ONE`, con guion bajo).

## 2. Seguridad de `SafeEnum<T>` al reordenar o insertar valores de enum
- `SafeEnum<T>` (`Assets/Scripts/VARMAP/SafeEnum.cs`) serializa tanto el entero `value` (usado en runtime por `.Value`) como el nombre literal `name`.
- Siempre que un cambio de enum desplace valores numéricos existentes (p. ej. `AnimationTrigger`, `GameItem`, etc.), **es obligatorio** resincronizar escenas y prefabs con `Gob3AQ.EditorTools.EnumSafety.EnumSafetyTool`:
  1. Comprobar que no hay escenas abiertas con cambios sin guardar (`Scene.isDirty`) para evitar diálogos modales en el Editor.
  2. Ejecutar `EnumSafetyTool.Run(EnumSafetyOperation.Check)` para verificar que solo aparecen las discrepancias esperadas.
  3. Ejecutar `EnumSafetyTool.Run(EnumSafetyOperation.StringToNumeric)` y repetir `Check` hasta obtener `0` errores y `0` warnings.
- Nunca edites a mano enteros de `SafeEnum` en YAML de `.unity` o `.prefab` existiendo `EnumSafetyTool`.

## 3. Edición de assets Unity vía Unity Pipeline (`script run`)
- Con Unity Editor abierto y `com.unity.pipeline` conectado (`unity status`), modifica assets complejos (`.controller`, `.anim`, Addressables, herramientas de Editor) mediante `unity command script run` usando las APIs oficiales de Unity Editor, en lugar de editar YAML en disco.
- Pasa el punto de entrada con `--entry <Tipo.Metodo>` (nunca `--method`).
- Coloca scripts efímeros de construcción **fuera de `Assets/`** (p. ej. en el directorio temporal/scratch) para evitar imports y domain reloads innecesarios, valida primero con `--dry-run true` y elimínalos al terminar.
- Al finalizar, verifica `unity command console status` (y revisa `console get --level error` si hubiera entradas).

## 4. PowerShell 5.1 y `--args` en `unity command script run`
- En Windows PowerShell 5.1, las comillas dobles dentro de cadenas con comillas simples se eliminan al pasarlas a ejecutables nativos.
- Pasa siempre el JSON de `--args` con comillas escapadas (y en array anidado cuando el parámetro C# es un array como `string[]`):
  - Incorrecto: `--args '["Check"]'`
  - Correcto: `--args '[\"Check\"]'`
  - Parámetro `string[]`: `--args '[[\"ruta1\",\"ruta2\"]]'`
