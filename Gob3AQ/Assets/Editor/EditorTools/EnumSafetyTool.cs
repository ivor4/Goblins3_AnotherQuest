#if UNITY_EDITOR
using Gob3AQ.VARMAP.Types;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

namespace Gob3AQ.EditorTools.EnumSafety
{
    public enum EnumSafetyOperation
    {
        Check,
        NumericToString,
        StringToNumeric,
        MigrateLegacyToSafe
    }

    public enum EnumSafetySeverity
    {
        Info,
        Warning,
        Error
    }

    public enum EnumSafetyAssetKind
    {
        Prefab,
        Scene,
        Timeline,
        AnimationClip
    }

    [Serializable]
    public class EnumSafetyIssue
    {
        public EnumSafetySeverity Severity;
        public EnumSafetyAssetKind AssetKind;
        public string AssetPath;
        public string HierarchyPath;
        public string ComponentName;
        public string PropertyPath;
        public string Message;
    }

    public class EnumSafetyReport
    {
        public EnumSafetyOperation Operation;
        public int PrefabsScanned;
        public int ScenesScanned;
        public int TimelinesScanned;
        public int AnimationsScanned;
        public int FieldsChecked;
        public int FieldsModified;
        public int AssetsSaved;
        public bool Cancelled;
        public List<EnumSafetyIssue> Issues = new List<EnumSafetyIssue>();

        public int ErrorCount
        {
            get
            {
                int c = 0;
                for (int i = 0; i < Issues.Count; i++)
                {
                    if (Issues[i].Severity == EnumSafetySeverity.Error) c++;
                }
                return c;
            }
        }

        public int WarningCount
        {
            get
            {
                int c = 0;
                for (int i = 0; i < Issues.Count; i++)
                {
                    if (Issues[i].Severity == EnumSafetySeverity.Warning) c++;
                }
                return c;
            }
        }
    }

    public static class EnumSafetyTool
    {
        private const string PlayAnimationSoundMethodName = nameof(SoundEventClass.PlayAnimationSound);
        private const string SafeSuffix = "Safe";
        private const int MaxRecursionDepth = 8;

        private static readonly Dictionary<Type, Dictionary<string, int>> EnumNameToIntCache = new();
        private static readonly Dictionary<Type, List<FieldInfo>> SerializedFieldsCache = new();

        public static EnumSafetyReport Run(EnumSafetyOperation operation)
        {
            var report = new EnumSafetyReport { Operation = operation };

            if (Application.isPlaying)
            {
                report.Cancelled = true;
                report.Issues.Add(new EnumSafetyIssue
                {
                    Severity = EnumSafetySeverity.Error,
                    AssetKind = EnumSafetyAssetKind.Scene,
                    AssetPath = string.Empty,
                    Message = "Cannot run Enum Safety operations while in Play Mode. Exit Play Mode first."
                });
                return report;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                report.Cancelled = true;
                return report;
            }

            bool isWriteOperation = operation != EnumSafetyOperation.Check;

            SceneSetup[] previousSceneSetup = EditorSceneManager.GetSceneManagerSetup();

            try
            {
                // 1. Prefabs FIRST (so prefab instances in scenes inherit updated prefab defaults cleanly)
                ProcessPrefabs(operation, isWriteOperation, report);

                if (isWriteOperation)
                {
                    AssetDatabase.SaveAssets();
                }

                // 2. Scenes / Rooms (instantiated prefabs, nested subobjects, and scene-local components)
                ProcessScenes(operation, isWriteOperation, report);

                // 3. Timelines (.playable markers: SoundMarker, SoundStopMarker, etc.)
                ProcessTimelines(operation, isWriteOperation, report);

                // 4. AnimationClips (.anim AnimationEvents calling PlayAnimationSound)
                ProcessAnimations(operation, isWriteOperation, report);

                if (isWriteOperation)
                {
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                RestoreSceneSetup(previousSceneSetup);
            }

            LogSummaryToConsole(report);
            return report;
        }

        private static void RestoreSceneSetup(SceneSetup[] previousSceneSetup)
        {
            if (previousSceneSetup != null && previousSceneSetup.Length > 0 && !string.IsNullOrEmpty(previousSceneSetup[0].path))
            {
                EditorSceneManager.RestoreSceneManagerSetup(previousSceneSetup);
            }
        }

        #region Prefabs

        private static void ProcessPrefabs(EnumSafetyOperation operation, bool isWrite, EnumSafetyReport report)
        {
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
            List<string> paths = new List<string>(guids.Length);

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.IsNullOrEmpty(path) && path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                {
                    paths.Add(path);
                }
            }

            // Process regular prefabs before prefab variants so variant inheritance stays consistent
            paths.Sort((a, b) =>
            {
                var typeA = PrefabUtility.GetPrefabAssetType(AssetDatabase.LoadAssetAtPath<GameObject>(a));
                var typeB = PrefabUtility.GetPrefabAssetType(AssetDatabase.LoadAssetAtPath<GameObject>(b));
                int rankA = typeA == PrefabAssetType.Variant ? 1 : 0;
                int rankB = typeB == PrefabAssetType.Variant ? 1 : 0;
                int cmp = rankA.CompareTo(rankB);
                return cmp != 0 ? cmp : string.CompareOrdinal(a, b);
            });

            for (int i = 0; i < paths.Count; i++)
            {
                string path = paths[i];
                EditorUtility.DisplayProgressBar(
                    $"Enum Safety ({operation})",
                    $"Prefabs ({i + 1}/{paths.Count}): {path}",
                    (float)i / Math.Max(1, paths.Count));

                report.PrefabsScanned++;

                if (!isWrite)
                {
                    GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefabAsset == null) continue;
                    InspectGameObjectHierarchy(prefabAsset, EnumSafetyAssetKind.Prefab, path, operation, false, report);
                }
                else
                {
                    GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);
                    if (prefabRoot == null) continue;

                    try
                    {
                        bool modified = InspectGameObjectHierarchy(prefabRoot, EnumSafetyAssetKind.Prefab, path, operation, true, report);
                        if (modified)
                        {
                            PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                            report.AssetsSaved++;
                        }
                    }
                    finally
                    {
                        PrefabUtility.UnloadPrefabContents(prefabRoot);
                    }
                }
            }
        }

        #endregion

        #region Scenes

        private static void ProcessScenes(EnumSafetyOperation operation, bool isWrite, EnumSafetyReport report)
        {
            string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" });
            List<string> scenePaths = new List<string>(guids.Length);

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.IsNullOrEmpty(path) && path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                {
                    scenePaths.Add(path);
                }
            }

            scenePaths.Sort(StringComparer.Ordinal);

            for (int i = 0; i < scenePaths.Count; i++)
            {
                string scenePath = scenePaths[i];
                EditorUtility.DisplayProgressBar(
                    $"Enum Safety ({operation})",
                    $"Scenes ({i + 1}/{scenePaths.Count}): {scenePath}",
                    (float)i / Math.Max(1, scenePaths.Count));

                Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                report.ScenesScanned++;

                bool sceneModified = false;
                GameObject[] roots = scene.GetRootGameObjects();

                for (int r = 0; r < roots.Length; r++)
                {
                    if (InspectGameObjectHierarchy(roots[r], EnumSafetyAssetKind.Scene, scenePath, operation, isWrite, report))
                    {
                        sceneModified = true;
                    }
                }

                if (isWrite && sceneModified)
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    report.AssetsSaved++;
                }
            }
        }

        #endregion

        #region Timelines

        private static void ProcessTimelines(EnumSafetyOperation operation, bool isWrite, EnumSafetyReport report)
        {
            string[] guids = AssetDatabase.FindAssets("t:TimelineAsset", new[] { "Assets" });
            List<string> paths = new List<string>(guids.Length);

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.IsNullOrEmpty(path))
                {
                    paths.Add(path);
                }
            }

            paths.Sort(StringComparer.Ordinal);

            for (int i = 0; i < paths.Count; i++)
            {
                string path = paths[i];
                EditorUtility.DisplayProgressBar(
                    $"Enum Safety ({operation})",
                    $"Timelines ({i + 1}/{paths.Count}): {path}",
                    (float)i / Math.Max(1, paths.Count));

                report.TimelinesScanned++;

                UnityEngine.Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(path);
                bool timelineModified = false;
                int missingScriptCount = 0;

                for (int s = 0; s < subAssets.Length; s++)
                {
                    UnityEngine.Object sub = subAssets[s];
                    if (sub == null)
                    {
                        missingScriptCount++;
                        continue;
                    }

                    // Process custom Markers (SoundMarker, SoundStopMarker, etc.) and any other custom ScriptableObjects
                    if (sub is Marker || (sub is ScriptableObject && sub.GetType().Assembly.GetName().Name == "GameCode"))
                    {
                        bool modified = ProcessUnityObject(
                            sub,
                            EnumSafetyAssetKind.Timeline,
                            path,
                            sub.name,
                            sub.GetType().Name,
                            operation,
                            isWrite,
                            report);

                        if (modified)
                        {
                            EditorUtility.SetDirty(sub);
                            timelineModified = true;
                        }
                    }
                }

                if (missingScriptCount > 0)
                {
                    report.Issues.Add(new EnumSafetyIssue
                    {
                        Severity = EnumSafetySeverity.Warning,
                        AssetKind = EnumSafetyAssetKind.Timeline,
                        AssetPath = path,
                        HierarchyPath = string.Empty,
                        ComponentName = "MissingScript",
                        PropertyPath = string.Empty,
                        Message = $"Found {missingScriptCount} broken/missing-script sub-asset(s) (m_Script: fileID 0) inside this Timeline."
                    });
                }

                if (isWrite && timelineModified)
                {
                    UnityEngine.Object mainAsset = AssetDatabase.LoadMainAssetAtPath(path);
                    if (mainAsset != null)
                    {
                        EditorUtility.SetDirty(mainAsset);
                    }
                    report.AssetsSaved++;
                }
            }
        }

        #endregion

        #region AnimationClips

        private static void ProcessAnimations(EnumSafetyOperation operation, bool isWrite, EnumSafetyReport report)
        {
            string[] guids = AssetDatabase.FindAssets("t:AnimationClip", new[] { "Assets/Animations" });
            List<string> paths = new List<string>(guids.Length);

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.IsNullOrEmpty(path) && path.EndsWith(".anim", StringComparison.OrdinalIgnoreCase))
                {
                    paths.Add(path);
                }
            }

            paths.Sort(StringComparer.Ordinal);

            Type soundEnumType = typeof(GameSound);

            for (int i = 0; i < paths.Count; i++)
            {
                string path = paths[i];
                EditorUtility.DisplayProgressBar(
                    $"Enum Safety ({operation})",
                    $"Animations ({i + 1}/{paths.Count}): {path}",
                    (float)i / Math.Max(1, paths.Count));

                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if (clip == null) continue;

                report.AnimationsScanned++;

                AnimationEvent[] events = AnimationUtility.GetAnimationEvents(clip);
                if (events == null || events.Length == 0) continue;

                bool clipModified = false;

                for (int e = 0; e < events.Length; e++)
                {
                    AnimationEvent evt = events[e];
                    if (!string.Equals(evt.functionName, PlayAnimationSoundMethodName, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    report.FieldsChecked++;
                    string propDesc = $"AnimationEvent[{e}] (t={evt.time:0.000}s) {PlayAnimationSoundMethodName}";
                    int intVal = evt.intParameter;
                    string storedName = evt.stringParameter ?? string.Empty;
                    string currentEnumName = Enum.GetName(soundEnumType, intVal);

                    switch (operation)
                    {
                        case EnumSafetyOperation.Check:
                            ValidatePair(
                                soundEnumType,
                                intVal,
                                currentEnumName,
                                storedName,
                                EnumSafetyAssetKind.AnimationClip,
                                path,
                                clip.name,
                                "AnimationEvent",
                                propDesc,
                                report);
                            break;

                        case EnumSafetyOperation.NumericToString:
                        case EnumSafetyOperation.MigrateLegacyToSafe:
                            if (string.IsNullOrEmpty(currentEnumName))
                            {
                                report.Issues.Add(new EnumSafetyIssue
                                {
                                    Severity = EnumSafetySeverity.Error,
                                    AssetKind = EnumSafetyAssetKind.AnimationClip,
                                    AssetPath = path,
                                    HierarchyPath = clip.name,
                                    ComponentName = "AnimationEvent",
                                    PropertyPath = propDesc,
                                    Message = $"Cannot sync Numeric -> String: intParameter {intVal} is undefined in {soundEnumType.Name}."
                                });
                            }
                            else if (!string.Equals(storedName, currentEnumName, StringComparison.Ordinal))
                            {
                                evt.stringParameter = currentEnumName;
                                events[e] = evt;
                                clipModified = true;
                                report.FieldsModified++;
                            }
                            break;

                        case EnumSafetyOperation.StringToNumeric:
                            if (string.IsNullOrEmpty(storedName))
                            {
                                report.Issues.Add(new EnumSafetyIssue
                                {
                                    Severity = EnumSafetySeverity.Error,
                                    AssetKind = EnumSafetyAssetKind.AnimationClip,
                                    AssetPath = path,
                                    HierarchyPath = clip.name,
                                    ComponentName = "AnimationEvent",
                                    PropertyPath = propDesc,
                                    Message = $"Cannot sync String -> Numeric: stringParameter is empty (intParameter is {intVal} -> '{currentEnumName ?? "UNDEFINED"}')."
                                });
                            }
                            else if (!TryParseExactEnum(soundEnumType, storedName, out int parsedInt))
                            {
                                report.Issues.Add(new EnumSafetyIssue
                                {
                                    Severity = EnumSafetySeverity.Error,
                                    AssetKind = EnumSafetyAssetKind.AnimationClip,
                                    AssetPath = path,
                                    HierarchyPath = clip.name,
                                    ComponentName = "AnimationEvent",
                                    PropertyPath = propDesc,
                                    Message = $"Cannot sync String -> Numeric: '{storedName}' does not exist in {soundEnumType.Name}. Left intParameter={intVal} untouched."
                                });
                            }
                            else if (intVal != parsedInt)
                            {
                                evt.intParameter = parsedInt;
                                events[e] = evt;
                                clipModified = true;
                                report.FieldsModified++;
                            }
                            break;
                    }
                }

                if (isWrite && clipModified)
                {
                    AnimationUtility.SetAnimationEvents(clip, events);
                    EditorUtility.SetDirty(clip);
                    report.AssetsSaved++;
                }
            }
        }

        #endregion

        #region Hierarchy & Reflection Traversal

        private static bool InspectGameObjectHierarchy(
            GameObject root,
            EnumSafetyAssetKind assetKind,
            string assetPath,
            EnumSafetyOperation operation,
            bool isWrite,
            EnumSafetyReport report)
        {
            bool anyModified = false;
            MonoBehaviour[] components = root.GetComponentsInChildren<MonoBehaviour>(true);

            for (int i = 0; i < components.Length; i++)
            {
                MonoBehaviour comp = components[i];
                if (comp == null)
                {
                    continue;
                }

                string hierarchyPath = GetHierarchyPath(comp.transform);
                bool modified = ProcessUnityObject(
                    comp,
                    assetKind,
                    assetPath,
                    hierarchyPath,
                    comp.GetType().Name,
                    operation,
                    isWrite,
                    report);

                if (modified)
                {
                    if (assetKind == EnumSafetyAssetKind.Scene && PrefabUtility.IsPartOfPrefabInstance(comp))
                    {
                        PrefabUtility.RecordPrefabInstancePropertyModifications(comp);
                    }
                    EditorUtility.SetDirty(comp);
                    anyModified = true;
                }
            }

            return anyModified;
        }

        private static bool ProcessUnityObject(
            UnityEngine.Object target,
            EnumSafetyAssetKind assetKind,
            string assetPath,
            string hierarchyPath,
            string componentName,
            EnumSafetyOperation operation,
            bool isWrite,
            EnumSafetyReport report)
        {
            Type targetType = target.GetType();
            if (!TypeContainsSafeEnum(targetType, 0))
            {
                return false;
            }

            SerializedObject so = new SerializedObject(target);
            so.Update();

            bool modified = ProcessTypeFields(
                targetType,
                so,
                null,
                assetKind,
                assetPath,
                hierarchyPath,
                componentName,
                operation,
                isWrite,
                report,
                0);

            if (isWrite && modified)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            return modified;
        }

        private static bool ProcessTypeFields(
            Type type,
            SerializedObject rootSo,
            SerializedProperty parentProp,
            EnumSafetyAssetKind assetKind,
            string assetPath,
            string hierarchyPath,
            string componentName,
            EnumSafetyOperation operation,
            bool isWrite,
            EnumSafetyReport report,
            int depth)
        {
            if (depth > MaxRecursionDepth) return false;

            bool modified = false;
            List<FieldInfo> fields = GetUnitySerializedFields(type);

            for (int i = 0; i < fields.Count; i++)
            {
                FieldInfo field = fields[i];
                Type fieldType = field.FieldType;

                // Case 1: Direct SafeEnum<T>
                if (TryGetSafeEnumType(fieldType, out Type enumType))
                {
                    SerializedProperty safeProp = FindChildProperty(rootSo, parentProp, field.Name);
                    if (safeProp == null) continue;

                    SerializedProperty legacyProp = FindMatchingLegacyProperty(type, field, enumType, false, rootSo, parentProp);

                    if (ProcessSafeEnumProperty(
                        safeProp,
                        legacyProp,
                        enumType,
                        assetKind,
                        assetPath,
                        hierarchyPath,
                        componentName,
                        operation,
                        isWrite,
                        report))
                    {
                        modified = true;
                    }
                    continue;
                }

                // Case 2: Array or List<T>
                if (TryGetCollectionElementType(fieldType, out Type elemType))
                {
                    SerializedProperty arrayProp = FindChildProperty(rootSo, parentProp, field.Name);
                    if (arrayProp == null || !arrayProp.isArray) continue;

                    if (TryGetSafeEnumType(elemType, out Type elemEnumType))
                    {
                        SerializedProperty legacyArrayProp = FindMatchingLegacyProperty(type, field, elemEnumType, true, rootSo, parentProp);

                        if (operation == EnumSafetyOperation.MigrateLegacyToSafe && legacyArrayProp != null && legacyArrayProp.isArray)
                        {
                            if (MigrateLegacyArrayToSafeArray(
                                legacyArrayProp,
                                arrayProp,
                                elemEnumType,
                                assetKind,
                                assetPath,
                                hierarchyPath,
                                componentName,
                                report))
                            {
                                modified = true;
                            }
                            continue;
                        }

                        if (operation == EnumSafetyOperation.Check && legacyArrayProp != null && legacyArrayProp.isArray)
                        {
                            if (legacyArrayProp.arraySize != arrayProp.arraySize)
                            {
                                report.Issues.Add(new EnumSafetyIssue
                                {
                                    Severity = EnumSafetySeverity.Warning,
                                    AssetKind = assetKind,
                                    AssetPath = assetPath,
                                    HierarchyPath = hierarchyPath,
                                    ComponentName = componentName,
                                    PropertyPath = arrayProp.propertyPath,
                                    Message = $"Phase 1 legacy array '{legacyArrayProp.name}' size ({legacyArrayProp.arraySize}) != SafeEnum array '{arrayProp.name}' size ({arrayProp.arraySize}). Run Phase 1 Migration."
                                });
                            }
                        }

                        for (int idx = 0; idx < arrayProp.arraySize; idx++)
                        {
                            SerializedProperty elemProp = arrayProp.GetArrayElementAtIndex(idx);
                            SerializedProperty legacyElemProp =
                                (legacyArrayProp != null && legacyArrayProp.isArray && idx < legacyArrayProp.arraySize)
                                    ? legacyArrayProp.GetArrayElementAtIndex(idx)
                                    : null;

                            if (ProcessSafeEnumProperty(
                                elemProp,
                                legacyElemProp,
                                elemEnumType,
                                assetKind,
                                assetPath,
                                hierarchyPath,
                                componentName,
                                operation,
                                isWrite,
                                report))
                            {
                                modified = true;
                            }
                        }
                    }
                    else if (IsCustomSerializableContainer(elemType) && TypeContainsSafeEnum(elemType, depth + 1))
                    {
                        for (int idx = 0; idx < arrayProp.arraySize; idx++)
                        {
                            SerializedProperty elemProp = arrayProp.GetArrayElementAtIndex(idx);
                            if (ProcessTypeFields(
                                elemType,
                                rootSo,
                                elemProp,
                                assetKind,
                                assetPath,
                                hierarchyPath,
                                componentName,
                                operation,
                                isWrite,
                                report,
                                depth + 1))
                            {
                                modified = true;
                            }
                        }
                    }
                    continue;
                }

                // Case 3: Nested custom [Serializable] struct or class
                if (IsCustomSerializableContainer(fieldType) && TypeContainsSafeEnum(fieldType, depth + 1))
                {
                    SerializedProperty childProp = FindChildProperty(rootSo, parentProp, field.Name);
                    if (childProp == null) continue;

                    if (ProcessTypeFields(
                        fieldType,
                        rootSo,
                        childProp,
                        assetKind,
                        assetPath,
                        hierarchyPath,
                        componentName,
                        operation,
                        isWrite,
                        report,
                        depth + 1))
                    {
                        modified = true;
                    }
                }
            }

            return modified;
        }

        private static bool MigrateLegacyArrayToSafeArray(
            SerializedProperty legacyArrayProp,
            SerializedProperty safeArrayProp,
            Type enumType,
            EnumSafetyAssetKind assetKind,
            string assetPath,
            string hierarchyPath,
            string componentName,
            EnumSafetyReport report)
        {
            bool modified = false;
            int targetSize = legacyArrayProp.arraySize;

            if (safeArrayProp.arraySize != targetSize)
            {
                safeArrayProp.arraySize = targetSize;
                modified = true;
            }

            for (int i = 0; i < targetSize; i++)
            {
                SerializedProperty legacyElem = legacyArrayProp.GetArrayElementAtIndex(i);
                SerializedProperty safeElem = safeArrayProp.GetArrayElementAtIndex(i);

                if (MigrateSingleLegacyToSafe(
                    legacyElem,
                    safeElem,
                    enumType,
                    assetKind,
                    assetPath,
                    hierarchyPath,
                    componentName,
                    report))
                {
                    modified = true;
                }
            }

            return modified;
        }

        private static bool ProcessSafeEnumProperty(
            SerializedProperty safeProp,
            SerializedProperty legacyProp,
            Type enumType,
            EnumSafetyAssetKind assetKind,
            string assetPath,
            string hierarchyPath,
            string componentName,
            EnumSafetyOperation operation,
            bool isWrite,
            EnumSafetyReport report)
        {
            if (operation == EnumSafetyOperation.MigrateLegacyToSafe)
            {
                if (legacyProp == null)
                {
                    return false;
                }

                return MigrateSingleLegacyToSafe(
                    legacyProp,
                    safeProp,
                    enumType,
                    assetKind,
                    assetPath,
                    hierarchyPath,
                    componentName,
                    report);
            }

            SerializedProperty valueProp = safeProp.FindPropertyRelative("value");
            SerializedProperty nameProp = safeProp.FindPropertyRelative("name");
            if (valueProp == null || nameProp == null)
            {
                return false;
            }

            report.FieldsChecked++;

            int intVal = valueProp.intValue;
            string storedName = nameProp.stringValue ?? string.Empty;
            string currentEnumName = Enum.GetName(enumType, intVal);

            switch (operation)
            {
                case EnumSafetyOperation.Check:
                    ValidatePair(
                        enumType,
                        intVal,
                        currentEnumName,
                        storedName,
                        assetKind,
                        assetPath,
                        hierarchyPath,
                        componentName,
                        safeProp.propertyPath,
                        report);

                    // Phase 1 coexistence check: verify legacy field still agrees with SafeEnum.value
                    if (legacyProp != null && legacyProp.intValue != intVal)
                    {
                        string legacyName = Enum.GetName(enumType, legacyProp.intValue) ?? "UNDEFINED";
                        report.Issues.Add(new EnumSafetyIssue
                        {
                            Severity = EnumSafetySeverity.Warning,
                            AssetKind = assetKind,
                            AssetPath = assetPath,
                            HierarchyPath = hierarchyPath,
                            ComponentName = componentName,
                            PropertyPath = safeProp.propertyPath,
                            Message = $"Phase 1 divergence: legacy '{legacyProp.name}'={legacyProp.intValue} ('{legacyName}') != '{safeProp.name}'.value={intVal} ('{currentEnumName ?? "UNDEFINED"}'). Run Phase 1 Migration."
                        });
                    }
                    return false;

                case EnumSafetyOperation.NumericToString:
                    if (string.IsNullOrEmpty(currentEnumName))
                    {
                        report.Issues.Add(new EnumSafetyIssue
                        {
                            Severity = EnumSafetySeverity.Error,
                            AssetKind = assetKind,
                            AssetPath = assetPath,
                            HierarchyPath = hierarchyPath,
                            ComponentName = componentName,
                            PropertyPath = safeProp.propertyPath,
                            Message = $"Cannot sync Numeric -> String: numeric value {intVal} is undefined in {enumType.Name}."
                        });
                        return false;
                    }

                    if (!string.Equals(storedName, currentEnumName, StringComparison.Ordinal))
                    {
                        if (isWrite)
                        {
                            nameProp.stringValue = currentEnumName;
                            report.FieldsModified++;
                            return true;
                        }
                    }
                    return false;

                case EnumSafetyOperation.StringToNumeric:
                    if (string.IsNullOrEmpty(storedName))
                    {
                        report.Issues.Add(new EnumSafetyIssue
                        {
                            Severity = EnumSafetySeverity.Error,
                            AssetKind = assetKind,
                            AssetPath = assetPath,
                            HierarchyPath = hierarchyPath,
                            ComponentName = componentName,
                            PropertyPath = safeProp.propertyPath,
                            Message = $"Cannot sync String -> Numeric: stored string is empty (numeric={intVal} -> '{currentEnumName ?? "UNDEFINED"}')."
                        });
                        return false;
                    }

                    if (!TryParseExactEnum(enumType, storedName, out int parsedInt))
                    {
                        report.Issues.Add(new EnumSafetyIssue
                        {
                            Severity = EnumSafetySeverity.Error,
                            AssetKind = assetKind,
                            AssetPath = assetPath,
                            HierarchyPath = hierarchyPath,
                            ComponentName = componentName,
                            PropertyPath = safeProp.propertyPath,
                            Message = $"Cannot sync String -> Numeric: '{storedName}' does not exist in {enumType.Name}. Numeric value {intVal} was NOT overwritten."
                        });
                        return false;
                    }

                    if (intVal != parsedInt)
                    {
                        if (isWrite)
                        {
                            valueProp.intValue = parsedInt;
                            report.FieldsModified++;
                            return true;
                        }
                    }
                    return false;
            }

            return false;
        }

        private static bool MigrateSingleLegacyToSafe(
            SerializedProperty legacyProp,
            SerializedProperty safeProp,
            Type enumType,
            EnumSafetyAssetKind assetKind,
            string assetPath,
            string hierarchyPath,
            string componentName,
            EnumSafetyReport report)
        {
            SerializedProperty valueProp = safeProp.FindPropertyRelative("value");
            SerializedProperty nameProp = safeProp.FindPropertyRelative("name");
            if (valueProp == null || nameProp == null) return false;

            report.FieldsChecked++;

            int legacyInt = legacyProp.intValue;
            string resolvedName = Enum.GetName(enumType, legacyInt);

            if (string.IsNullOrEmpty(resolvedName))
            {
                report.Issues.Add(new EnumSafetyIssue
                {
                    Severity = EnumSafetySeverity.Error,
                    AssetKind = assetKind,
                    AssetPath = assetPath,
                    HierarchyPath = hierarchyPath,
                    ComponentName = componentName,
                    PropertyPath = safeProp.propertyPath,
                    Message = $"Legacy field '{legacyProp.propertyPath}' has undefined numeric value {legacyInt} for {enumType.Name}."
                });
                resolvedName = string.Empty;
            }

            bool changed = false;
            if (valueProp.intValue != legacyInt)
            {
                valueProp.intValue = legacyInt;
                changed = true;
            }

            if (!string.Equals(nameProp.stringValue, resolvedName, StringComparison.Ordinal))
            {
                nameProp.stringValue = resolvedName;
                changed = true;
            }

            if (changed)
            {
                report.FieldsModified++;
            }

            return changed;
        }

        private static void ValidatePair(
            Type enumType,
            int intVal,
            string currentEnumName,
            string storedName,
            EnumSafetyAssetKind assetKind,
            string assetPath,
            string hierarchyPath,
            string componentName,
            string propertyPath,
            EnumSafetyReport report)
        {
            if (string.IsNullOrEmpty(currentEnumName))
            {
                report.Issues.Add(new EnumSafetyIssue
                {
                    Severity = EnumSafetySeverity.Error,
                    AssetKind = assetKind,
                    AssetPath = assetPath,
                    HierarchyPath = hierarchyPath,
                    ComponentName = componentName,
                    PropertyPath = propertyPath,
                    Message = $"Undefined numeric value {intVal} in {enumType.Name}. Stored string: '{storedName}'."
                });
                return;
            }

            if (string.IsNullOrEmpty(storedName))
            {
                report.Issues.Add(new EnumSafetyIssue
                {
                    Severity = EnumSafetySeverity.Error,
                    AssetKind = assetKind,
                    AssetPath = assetPath,
                    HierarchyPath = hierarchyPath,
                    ComponentName = componentName,
                    PropertyPath = propertyPath,
                    Message = $"Stored string is EMPTY. Numeric value {intVal} points to '{currentEnumName}' ({enumType.Name})."
                });
                return;
            }

            if (!TryParseExactEnum(enumType, storedName, out int stringTargetInt))
            {
                report.Issues.Add(new EnumSafetyIssue
                {
                    Severity = EnumSafetySeverity.Error,
                    AssetKind = assetKind,
                    AssetPath = assetPath,
                    HierarchyPath = hierarchyPath,
                    ComponentName = componentName,
                    PropertyPath = propertyPath,
                    Message = $"Stored string '{storedName}' no longer exists in {enumType.Name}! Numeric value {intVal} currently points to '{currentEnumName}'."
                });
                return;
            }

            if (!string.Equals(currentEnumName, storedName, StringComparison.Ordinal))
            {
                report.Issues.Add(new EnumSafetyIssue
                {
                    Severity = EnumSafetySeverity.Error,
                    AssetKind = assetKind,
                    AssetPath = assetPath,
                    HierarchyPath = hierarchyPath,
                    ComponentName = componentName,
                    PropertyPath = propertyPath,
                    Message = $"MISMATCH ({enumType.Name}): Numeric ({intVal}) -> '{currentEnumName}' != Stored string '{storedName}' (now int {stringTargetInt})."
                });
            }
        }

        #endregion

        #region Reflection & Enum Helpers

        private static SerializedProperty FindMatchingLegacyProperty(
            Type declaringOwnerType,
            FieldInfo safeField,
            Type enumType,
            bool isCollection,
            SerializedObject rootSo,
            SerializedProperty parentProp)
        {
            if (!safeField.Name.EndsWith(SafeSuffix, StringComparison.Ordinal) || safeField.Name.Length <= SafeSuffix.Length)
            {
                return null;
            }

            string legacyName = safeField.Name.Substring(0, safeField.Name.Length - SafeSuffix.Length);
            List<FieldInfo> fields = GetUnitySerializedFields(declaringOwnerType);

            for (int i = 0; i < fields.Count; i++)
            {
                FieldInfo f = fields[i];
                if (!string.Equals(f.Name, legacyName, StringComparison.Ordinal)) continue;

                if (!isCollection)
                {
                    if (f.FieldType == enumType)
                    {
                        return FindChildProperty(rootSo, parentProp, legacyName);
                    }
                }
                else
                {
                    if (TryGetCollectionElementType(f.FieldType, out Type legacyElemType) && legacyElemType == enumType)
                    {
                        return FindChildProperty(rootSo, parentProp, legacyName);
                    }
                }
            }

            return null;
        }

        private static SerializedProperty FindChildProperty(SerializedObject rootSo, SerializedProperty parentProp, string fieldName)
        {
            return parentProp != null
                ? parentProp.FindPropertyRelative(fieldName)
                : rootSo.FindProperty(fieldName);
        }

        private static List<FieldInfo> GetUnitySerializedFields(Type type)
        {
            if (SerializedFieldsCache.TryGetValue(type, out List<FieldInfo> cached))
            {
                return cached;
            }

            var result = new List<FieldInfo>();
            var seenNames = new HashSet<string>(StringComparer.Ordinal);
            var hierarchy = new Stack<Type>();

            Type cur = type;
            while (cur != null && cur != typeof(object) && cur != typeof(MonoBehaviour) && cur != typeof(ScriptableObject) && cur != typeof(UnityEngine.Object))
            {
                hierarchy.Push(cur);
                cur = cur.BaseType;
            }

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            while (hierarchy.Count > 0)
            {
                Type t = hierarchy.Pop();
                FieldInfo[] declared = t.GetFields(flags);
                for (int i = 0; i < declared.Length; i++)
                {
                    FieldInfo f = declared[i];
                    if (f.IsStatic || f.IsInitOnly || f.IsLiteral) continue;
                    if (f.GetCustomAttribute<NonSerializedAttribute>() != null) continue;
                    if (!f.IsPublic && f.GetCustomAttribute<SerializeField>() == null) continue;

                    if (seenNames.Add(f.Name))
                    {
                        result.Add(f);
                    }
                }
            }

            SerializedFieldsCache[type] = result;
            return result;
        }

        private static bool TypeContainsSafeEnum(Type type, int depth)
        {
            if (type == null || depth > MaxRecursionDepth) return false;
            if (TryGetSafeEnumType(type, out _)) return true;

            List<FieldInfo> fields = GetUnitySerializedFields(type);
            for (int i = 0; i < fields.Count; i++)
            {
                Type ft = fields[i].FieldType;
                if (TryGetSafeEnumType(ft, out _)) return true;

                if (TryGetCollectionElementType(ft, out Type elemType))
                {
                    if (TryGetSafeEnumType(elemType, out _)) return true;
                    if (IsCustomSerializableContainer(elemType) && TypeContainsSafeEnum(elemType, depth + 1)) return true;
                }
                else if (IsCustomSerializableContainer(ft) && TypeContainsSafeEnum(ft, depth + 1))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryGetSafeEnumType(Type type, out Type enumType)
        {
            if (type != null && type.IsGenericType && type.GetGenericTypeDefinition() == typeof(SafeEnum<>))
            {
                enumType = type.GetGenericArguments()[0];
                return true;
            }

            enumType = null;
            return false;
        }

        private static bool TryGetCollectionElementType(Type type, out Type elementType)
        {
            if (type.IsArray)
            {
                elementType = type.GetElementType();
                return elementType != null;
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                elementType = type.GetGenericArguments()[0];
                return elementType != null;
            }

            elementType = null;
            return false;
        }

        private static bool IsCustomSerializableContainer(Type type)
        {
            if (type == null) return false;
            if (type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal)) return false;
            if (typeof(UnityEngine.Object).IsAssignableFrom(type)) return false;
            if (type.Namespace != null && (type.Namespace.StartsWith("UnityEngine", StringComparison.Ordinal) || type.Namespace.StartsWith("System", StringComparison.Ordinal)))
            {
                return false;
            }

            return type.IsDefined(typeof(SerializableAttribute), false);
        }

        private static bool TryParseExactEnum(Type enumType, string name, out int intValue)
        {
            intValue = 0;
            if (string.IsNullOrEmpty(name)) return false;

            if (!EnumNameToIntCache.TryGetValue(enumType, out Dictionary<string, int> map))
            {
                map = new Dictionary<string, int>(StringComparer.Ordinal);
                string[] names = Enum.GetNames(enumType);
                for (int i = 0; i < names.Length; i++)
                {
                    object val = Enum.Parse(enumType, names[i], false);
                    map[names[i]] = Convert.ToInt32(val);
                }
                EnumNameToIntCache[enumType] = map;
            }

            return map.TryGetValue(name, out intValue);
        }

        private static string GetHierarchyPath(Transform t)
        {
            if (t == null) return string.Empty;
            string path = t.name;
            Transform current = t.parent;
            while (current != null)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }
            return path;
        }

        private static void LogSummaryToConsole(EnumSafetyReport report)
        {
            string summary =
                $"[EnumSafety] Operation={report.Operation} | " +
                $"Scanned: {report.PrefabsScanned} prefabs, {report.ScenesScanned} scenes, {report.TimelinesScanned} timelines, {report.AnimationsScanned} anims | " +
                $"Fields Checked={report.FieldsChecked}, Modified={report.FieldsModified}, Assets Saved={report.AssetsSaved} | " +
                $"Errors={report.ErrorCount}, Warnings={report.WarningCount}";

            if (report.ErrorCount > 0)
            {
                Debug.LogError(summary);
            }
            else if (report.WarningCount > 0)
            {
                Debug.LogWarning(summary);
            }
            else
            {
                Debug.Log(summary);
            }

            for (int i = 0; i < report.Issues.Count; i++)
            {
                EnumSafetyIssue issue = report.Issues[i];
                string line = $"[EnumSafety][{issue.AssetKind}] {issue.AssetPath} | {issue.HierarchyPath} ({issue.ComponentName}.{issue.PropertyPath}) -> {issue.Message}";
                switch (issue.Severity)
                {
                    case EnumSafetySeverity.Error:
                        Debug.LogError(line);
                        break;
                    case EnumSafetySeverity.Warning:
                        Debug.LogWarning(line);
                        break;
                    default:
                        Debug.Log(line);
                        break;
                }
            }
        }

        #endregion
    }
}
#endif
