#if UNITY_EDITOR
using Gob3AQ.VARMAP.Types;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Gob3AQ.EditorTools.EnumSafety
{
    [CustomPropertyDrawer(typeof(SafeEnum<>), true)]
    public class SafeEnumPropertyDrawer : PropertyDrawer
    {
        private const float BadgeWidth = 56f;
        private const float Spacing = 4f;
        private const float WarningHeight = 22f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float baseHeight = EditorGUIUtility.singleLineHeight;
            if (HasSyncIssue(property, out _, out _))
            {
                return baseHeight + Spacing + WarningHeight;
            }

            return baseHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty valueProp = property.FindPropertyRelative("value");
            SerializedProperty nameProp = property.FindPropertyRelative("name");

            if (valueProp == null || nameProp == null)
            {
                EditorGUI.LabelField(position, label.text, "Invalid SafeEnum layout");
                return;
            }

            Type enumType = ResolveEnumType(fieldInfo);
            bool hasIssue = HasSyncIssue(property, out string badgeText, out string detailMessage);

            EditorGUI.BeginProperty(position, label, property);

            Rect lineRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            Rect dropdownRect = new Rect(lineRect.x, lineRect.y, Mathf.Max(40f, lineRect.width - BadgeWidth - Spacing), lineRect.height);
            Rect badgeRect = new Rect(dropdownRect.xMax + Spacing, lineRect.y, BadgeWidth, lineRect.height);

            EditorGUI.BeginChangeCheck();
            EditorGUI.PropertyField(dropdownRect, valueProp, label);
            if (EditorGUI.EndChangeCheck())
            {
                if (enumType != null)
                {
                    string resolved = Enum.GetName(enumType, valueProp.intValue) ?? string.Empty;
                    nameProp.stringValue = resolved;
                    hasIssue = HasSyncIssue(property, out badgeText, out detailMessage);
                }
            }

            DrawStatusBadge(badgeRect, property, valueProp, nameProp, hasIssue, badgeText, detailMessage);

            if (hasIssue)
            {
                Rect warningRect = new Rect(position.x, lineRect.yMax + Spacing, position.width, WarningHeight);
                EditorGUI.HelpBox(warningRect, detailMessage, MessageType.Warning);
            }

            EditorGUI.EndProperty();
        }

        private static void DrawStatusBadge(
            Rect rect,
            SerializedProperty rootProp,
            SerializedProperty valueProp,
            SerializedProperty nameProp,
            bool hasIssue,
            string badgeText,
            string detailMessage)
        {
            if (valueProp.hasMultipleDifferentValues || nameProp.hasMultipleDifferentValues)
            {
                EditorGUI.LabelField(rect, new GUIContent("MIXED", "Multiple selected objects have different values."), EditorStyles.miniLabel);
                return;
            }

            Color prevColor = GUI.color;
            GUI.color = hasIssue ? new Color(1f, 0.45f, 0.35f) : new Color(0.55f, 0.9f, 0.55f);

            string tooltip = hasIssue
                ? detailMessage
                : $"Synced string: '{nameProp.stringValue}' (int: {valueProp.intValue})";

            GUIStyle style = new GUIStyle(EditorStyles.miniButton)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = hasIssue ? FontStyle.Bold : FontStyle.Normal
            };

            if (GUI.Button(rect, new GUIContent(badgeText, tooltip), style))
            {
                // Clicking the badge displays the stored literal string in Console or lets user inspect quickly
                Debug.Log($"[SafeEnum] {rootProp.serializedObject.targetObject.name}.{rootProp.propertyPath} -> int={valueProp.intValue}, string='{nameProp.stringValue}'", rootProp.serializedObject.targetObject);
            }

            GUI.color = prevColor;
        }

        private bool HasSyncIssue(SerializedProperty property, out string badgeText, out string detailMessage)
        {
            badgeText = "OK";
            detailMessage = string.Empty;

            SerializedProperty valueProp = property.FindPropertyRelative("value");
            SerializedProperty nameProp = property.FindPropertyRelative("name");

            if (valueProp == null || nameProp == null)
            {
                badgeText = "ERR";
                detailMessage = "SafeEnum serialized properties missing.";
                return true;
            }

            if (valueProp.hasMultipleDifferentValues || nameProp.hasMultipleDifferentValues)
            {
                badgeText = "MIXED";
                return false;
            }

            Type enumType = ResolveEnumType(fieldInfo);
            if (enumType == null)
            {
                badgeText = "TYPE?";
                detailMessage = "Could not resolve SafeEnum<T> enum type.";
                return true;
            }

            int intVal = valueProp.intValue;
            string currentEnumName = Enum.GetName(enumType, intVal);
            string storedName = nameProp.stringValue ?? string.Empty;

            if (string.IsNullOrEmpty(currentEnumName))
            {
                badgeText = "UNDEF";
                detailMessage = $"Numeric value {intVal} is undefined in {enumType.Name}. Stored string: '{storedName}'.";
                return true;
            }

            if (string.IsNullOrEmpty(storedName))
            {
                badgeText = "EMPTY";
                detailMessage = $"Stored string is empty. Numeric points to '{currentEnumName}' ({intVal}).";
                return true;
            }

            if (!string.Equals(currentEnumName, storedName, StringComparison.Ordinal))
            {
                badgeText = "DIFF!";
                detailMessage = $"Mismatch! Numeric ({intVal}) -> '{currentEnumName}', Stored string -> '{storedName}'.";
                return true;
            }

            return false;
        }

        private static Type ResolveEnumType(FieldInfo fieldInfo)
        {
            if (fieldInfo == null) return null;

            Type t = fieldInfo.FieldType;
            if (t.IsArray)
            {
                t = t.GetElementType();
            }
            else if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
            {
                t = t.GetGenericArguments()[0];
            }

            if (t != null && t.IsGenericType && t.GetGenericTypeDefinition() == typeof(SafeEnum<>))
            {
                return t.GetGenericArguments()[0];
            }

            return null;
        }
    }
}
#endif
