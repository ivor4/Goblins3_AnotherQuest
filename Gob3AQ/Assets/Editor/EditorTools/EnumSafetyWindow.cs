#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gob3AQ.EditorTools.EnumSafety
{
    public class EnumSafetyWindow : EditorWindow
    {
        private EnumSafetyReport _lastReport;
        private Vector2 _scrollPos;
        private bool _showErrors = true;
        private bool _showWarnings = true;
        private string _searchFilter = string.Empty;

        [MenuItem("Tools/Enum Safety/Open Enum Safety Window", false, 0)]
        public static void OpenWindow()
        {
            var window = GetWindow<EnumSafetyWindow>("Enum Safety");
            window.minSize = new Vector2(720f, 420f);
            window.Show();
        }

        [MenuItem("Tools/Enum Safety/Check All Enum References", false, 20)]
        public static void MenuCheckAll()
        {
            var window = GetWindow<EnumSafetyWindow>("Enum Safety");
            window._lastReport = EnumSafetyTool.Run(EnumSafetyOperation.Check);
            window.Repaint();
        }

        [MenuItem("Tools/Enum Safety/Sync Numeric -> String (Numeric is Truth)", false, 40)]
        public static void MenuNumericToString()
        {
            if (!EditorUtility.DisplayDialog(
                "Sync Numeric -> String",
                "This will scan ALL Prefabs, Scenes (Rooms), Timelines, and Animations.\n\n" +
                "NUMERIC values will be treated as the source of truth and will OVERWRITE the stored string names.\n\n" +
                "Continue?",
                "Yes, Sync Numeric -> String",
                "Cancel"))
            {
                return;
            }

            var window = GetWindow<EnumSafetyWindow>("Enum Safety");
            window._lastReport = EnumSafetyTool.Run(EnumSafetyOperation.NumericToString);
            window.Repaint();
        }

        [MenuItem("Tools/Enum Safety/Sync String -> Numeric (String is Truth)", false, 41)]
        public static void MenuStringToNumeric()
        {
            if (!EditorUtility.DisplayDialog(
                "Sync String -> Numeric",
                "This will scan ALL Prefabs, Scenes (Rooms), Timelines, and Animations.\n\n" +
                "STORED STRING names will be treated as the source of truth and will OVERWRITE the numeric enum values.\n" +
                "(If a string no longer exists in the enum, it will be reported as an error and NOT overwritten.)\n\n" +
                "Continue?",
                "Yes, Sync String -> Numeric",
                "Cancel"))
            {
                return;
            }

            var window = GetWindow<EnumSafetyWindow>("Enum Safety");
            window._lastReport = EnumSafetyTool.Run(EnumSafetyOperation.StringToNumeric);
            window.Repaint();
        }

        [MenuItem("Tools/Enum Safety/[Phase 1] Migrate Legacy Fields -> SafeEnum", false, 60)]
        public static void MenuMigrateLegacy()
        {
            if (!EditorUtility.DisplayDialog(
                "[Phase 1] Migrate Legacy Fields -> SafeEnum",
                "This will copy every legacy enum field value (plus its literal string name) into its companion '*Safe' field across ALL Prefabs, Scenes (Rooms), Timelines, and AnimationEvents.\n\n" +
                "Legacy fields remain untouched during Phase 1.\n\n" +
                "Continue?",
                "Yes, Run Migration",
                "Cancel"))
            {
                return;
            }

            var window = GetWindow<EnumSafetyWindow>("Enum Safety");
            window._lastReport = EnumSafetyTool.Run(EnumSafetyOperation.MigrateLegacyToSafe);
            window.Repaint();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Enum Safety Tool (Prefabs, Rooms/Scenes, Timelines, Animations)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Checks and synchronizes SafeEnum<T> fields (numeric value <-> literal string) across all Prefabs, Scenes/Rooms, Timeline Markers, and PlayAnimationSound AnimationEvents.\n" +
                "Workflow when reordering/deleting enum members:\n" +
                "1) Before editing the enum: run Check (or Numeric -> String) so all strings are up to date.\n" +
                "2) Edit/reorder/delete values in C#.\n" +
                "3) Run String -> Numeric to remap all numeric values from the saved strings, then run Check.",
                MessageType.Info);

            EditorGUILayout.Space(4f);
            DrawActionButtons();
            EditorGUILayout.Space(8f);
            DrawReport();
        }

        private void DrawActionButtons()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Check All", GUILayout.Height(30f)))
                {
                    _lastReport = EnumSafetyTool.Run(EnumSafetyOperation.Check);
                }

                if (GUILayout.Button("Numeric -> String\n(Numeric is Truth)", GUILayout.Height(30f)))
                {
                    MenuNumericToString();
                }

                if (GUILayout.Button("String -> Numeric\n(String is Truth)", GUILayout.Height(30f)))
                {
                    MenuStringToNumeric();
                }
            }

            EditorGUILayout.Space(4f);
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.8f, 0.92f, 1f);
            if (GUILayout.Button("[Phase 1] Migrate Legacy Fields -> SafeEnum (Safe Coexistence Copy)", GUILayout.Height(24f)))
            {
                MenuMigrateLegacy();
            }
            GUI.backgroundColor = prevBg;
        }

        private void DrawReport()
        {
            if (_lastReport == null)
            {
                EditorGUILayout.LabelField("No run yet. Click an action above to scan the project.", EditorStyles.centeredGreyMiniLabel);
                return;
            }

            if (_lastReport.Cancelled)
            {
                EditorGUILayout.HelpBox("Operation was cancelled.", MessageType.Warning);
                return;
            }

            MessageType summaryType = _lastReport.ErrorCount > 0
                ? MessageType.Error
                : (_lastReport.WarningCount > 0 ? MessageType.Warning : MessageType.Info);

            string summary =
                $"Last operation: {_lastReport.Operation}\n" +
                $"Scanned: {_lastReport.PrefabsScanned} Prefabs | {_lastReport.ScenesScanned} Scenes | {_lastReport.TimelinesScanned} Timelines | {_lastReport.AnimationsScanned} Animations\n" +
                $"Fields checked: {_lastReport.FieldsChecked} | Fields modified: {_lastReport.FieldsModified} | Assets saved: {_lastReport.AssetsSaved}\n" +
                $"Issues: {_lastReport.ErrorCount} Error(s), {_lastReport.WarningCount} Warning(s)";

            EditorGUILayout.HelpBox(summary, summaryType);

            if (_lastReport.Issues.Count == 0)
            {
                EditorGUILayout.LabelField("All checked enum references are valid and synchronized.", EditorStyles.boldLabel);
                return;
            }

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                _showErrors = GUILayout.Toggle(_showErrors, $"Errors ({_lastReport.ErrorCount})", EditorStyles.toolbarButton, GUILayout.Width(100f));
                _showWarnings = GUILayout.Toggle(_showWarnings, $"Warnings ({_lastReport.WarningCount})", EditorStyles.toolbarButton, GUILayout.Width(115f));
                GUILayout.FlexibleSpace();
                GUILayout.Label("Filter:", GUILayout.Width(40f));
                _searchFilter = GUILayout.TextField(_searchFilter, EditorStyles.toolbarSearchField, GUILayout.Width(220f));
            }

            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
            for (int i = 0; i < _lastReport.Issues.Count; i++)
            {
                EnumSafetyIssue issue = _lastReport.Issues[i];
                if (issue.Severity == EnumSafetySeverity.Error && !_showErrors) continue;
                if (issue.Severity == EnumSafetySeverity.Warning && !_showWarnings) continue;

                if (!string.IsNullOrEmpty(_searchFilter))
                {
                    bool match =
                        (issue.AssetPath != null && issue.AssetPath.IndexOf(_searchFilter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (issue.HierarchyPath != null && issue.HierarchyPath.IndexOf(_searchFilter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (issue.ComponentName != null && issue.ComponentName.IndexOf(_searchFilter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (issue.PropertyPath != null && issue.PropertyPath.IndexOf(_searchFilter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (issue.Message != null && issue.Message.IndexOf(_searchFilter, StringComparison.OrdinalIgnoreCase) >= 0);
                    if (!match) continue;
                }

                DrawIssueRow(issue);
            }
            EditorGUILayout.EndScrollView();
        }

        private static void DrawIssueRow(EnumSafetyIssue issue)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    Color prev = GUI.color;
                    GUI.color = issue.Severity == EnumSafetySeverity.Error
                        ? new Color(1f, 0.45f, 0.4f)
                        : new Color(1f, 0.85f, 0.4f);
                    GUILayout.Label($"[{issue.Severity}][{issue.AssetKind}]", EditorStyles.boldLabel, GUILayout.Width(160f));
                    GUI.color = prev;

                    GUILayout.Label(issue.AssetPath, EditorStyles.boldLabel);
                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Select", GUILayout.Width(64f)))
                    {
                        SelectIssueTarget(issue);
                    }
                }

                if (!string.IsNullOrEmpty(issue.HierarchyPath) || !string.IsNullOrEmpty(issue.ComponentName))
                {
                    EditorGUILayout.LabelField($"Object: {issue.HierarchyPath}   |   {issue.ComponentName}.{issue.PropertyPath}", EditorStyles.miniLabel);
                }

                EditorGUILayout.LabelField(issue.Message, EditorStyles.wordWrappedLabel);
            }
        }

        private static void SelectIssueTarget(EnumSafetyIssue issue)
        {
            if (string.IsNullOrEmpty(issue.AssetPath)) return;

            if (issue.AssetKind == EnumSafetyAssetKind.Scene)
            {
                Scene active = SceneManager.GetActiveScene();
                if (!string.Equals(active.path, issue.AssetPath, StringComparison.OrdinalIgnoreCase))
                {
                    if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                    active = EditorSceneManager.OpenScene(issue.AssetPath, OpenSceneMode.Single);
                }

                if (!string.IsNullOrEmpty(issue.HierarchyPath))
                {
                    GameObject found = FindGameObjectByPath(active, issue.HierarchyPath);
                    if (found != null)
                    {
                        Selection.activeGameObject = found;
                        EditorGUIUtility.PingObject(found);
                        return;
                    }
                }

                UnityEngine.Object sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(issue.AssetPath);
                if (sceneAsset != null)
                {
                    Selection.activeObject = sceneAsset;
                    EditorGUIUtility.PingObject(sceneAsset);
                }
            }
            else
            {
                UnityEngine.Object asset = AssetDatabase.LoadMainAssetAtPath(issue.AssetPath);
                if (asset != null)
                {
                    Selection.activeObject = asset;
                    EditorGUIUtility.PingObject(asset);
                }
            }
        }

        private static GameObject FindGameObjectByPath(Scene scene, string hierarchyPath)
        {
            if (string.IsNullOrEmpty(hierarchyPath)) return null;
            string[] segments = hierarchyPath.Split('/');
            if (segments.Length == 0) return null;

            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (!string.Equals(roots[i].name, segments[0], StringComparison.Ordinal)) continue;

                Transform current = roots[i].transform;
                bool matched = true;
                for (int s = 1; s < segments.Length; s++)
                {
                    Transform child = current.Find(segments[s]);
                    if (child == null)
                    {
                        matched = false;
                        break;
                    }
                    current = child;
                }

                if (matched)
                {
                    return current.gameObject;
                }
            }

            return null;
        }
    }
}
#endif
