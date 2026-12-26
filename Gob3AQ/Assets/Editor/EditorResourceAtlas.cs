using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;


namespace Gob3AQEditor.Resource
{
    public enum PrefabForEditorEnum
    {
        PREFAB_EDITOR_WAYPOINT,

        PREFAB_EDITOR_TOTAL
    }

    public static class EditorResourceAtlas
    {
        public static GameObject GetPrefabForEditor(PrefabForEditorEnum prefabId)
        {
            string address = _PrefabForEditorList[(int)prefabId];

            var settings = AddressableAssetSettingsDefaultObject.GetSettings(false);
            var guid = AssetDatabase.AssetPathToGUID(address);
            UnityEditor.AddressableAssets.Settings.AddressableAssetEntry entry = settings.FindAssetEntry(guid);
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(entry.AssetPath);

            return prefabAsset;
        }


        private static readonly string[] _PrefabForEditorList = new string[(int)PrefabForEditorEnum.PREFAB_EDITOR_TOTAL]
        {
            "Assets/Prefabs/WaypointClass.prefab"
        };

    }
}
