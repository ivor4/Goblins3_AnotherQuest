using Gob3AQ.Libs.Arith;
using Gob3AQ.VARMAP.Types;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using Gob3AQ.FixedConfig;
using System.Collections;
using UnityEngine.AddressableAssets;
using System;
using Gob3AQ.Brain.ItemsInteraction;







#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.AddressableAssets;
#endif

namespace Gob3AQ.ResourceAtlas
{
#if UNITY_EDITOR
    public enum PrefabForEditorEnum
    {
        PREFAB_EDITOR_WAYPOINT,

        PREFAB_EDITOR_TOTAL
    }
#endif

    


    public static class ResourceAtlasClass
    {
        public static readonly WaitForNextFrameUnit WaitForNextFrame = new WaitForNextFrameUnit();

        private static ReadOnlyHashSet<PrefabEnum> _fixedPrefabsToLoad;
        private static HashSet<PrefabEnum> _prefabsToLoad;
        private static HashSet<PrefabEnum> _prefabsToRelease;
        private static Dictionary<PrefabEnum, AsyncOperationHandle<GameObject>> _cachedPrefabsFinder;

        public static ref readonly RoomInfo GetRoomInfo(Room room)
        {
            if ((uint)room < (uint)Room.ROOMS_TOTAL)
            {
                return ref _RoomInfo[(int)room];
            }
            else
            {
                Debug.LogError($"Trying to get RoomInfo for invalid room {room}");
                return ref RoomInfo.EMPTY;
            }
        }

        public static GameObject GetPrefab(PrefabEnum prefab)
        {
            if (_cachedPrefabsFinder.TryGetValue(prefab, out AsyncOperationHandle<GameObject> handle))
            {
                return handle.Result;
            }
            else
            {
                Debug.LogError($"Prefab type {prefab} not found in cached prefabs.");
                return null;
            }
        }

        

        public static void Initialize()
        {
            HashSet<PrefabEnum> editableHash = new(GameFixedConfig.MAX_CACHED_PREFABS)
            {
                PrefabEnum.PREFAB_MEMENTO_ITEM
            };

            _fixedPrefabsToLoad = new(editableHash);

            _cachedPrefabsFinder = new(GameFixedConfig.MAX_CACHED_PREFABS);
            _prefabsToLoad = new(GameFixedConfig.MAX_CACHED_PREFABS);
            _prefabsToRelease = new(GameFixedConfig.MAX_CACHED_PREFABS);
        }

        public static IEnumerator PreloadPrefabsCoroutine(Room room)
        {
            PreloadPrefabsPrepareList(room);

            foreach (PrefabEnum prefab in _prefabsToLoad)
            {
                AsyncOperationHandle<GameObject> handle = LoadPrefabCycle(prefab);
                yield return handle;

                _cachedPrefabsFinder[prefab] = handle;
            }

            _prefabsToLoad.Clear();
        }

        public static IEnumerator LoadSpecificPrefab(PrefabEnum prefab)
        {
            if (!_cachedPrefabsFinder.ContainsKey(prefab))
            {
                AsyncOperationHandle<GameObject> handle = LoadPrefabCycle(prefab);
                yield return handle;
                _cachedPrefabsFinder[prefab] = handle;
            }
        }

        public static void UnloadSpecificPrefab(PrefabEnum prefab)
        {
            if (_cachedPrefabsFinder.TryGetValue(prefab, out AsyncOperationHandle<GameObject> handle))
            {
                handle.Release();
                _cachedPrefabsFinder.Remove(prefab);
            }
        }

        public static void UnloadUnusedPrefabs(bool fullClear)
        {
            _prefabsToRelease.UnionWith(_cachedPrefabsFinder.Keys);


            if (!fullClear)
            {
                _prefabsToRelease.ExceptWith(_prefabsToLoad);
            }

            foreach (PrefabEnum handle in _prefabsToRelease)
            {
                _cachedPrefabsFinder[handle].Release();
                _cachedPrefabsFinder.Remove(handle);
            }

            _prefabsToRelease.Clear();
        }

        private static void PreloadPrefabsPrepareList(Room room)
        {
            _ = room;

            _prefabsToLoad.UnionWith(_fixedPrefabsToLoad);

            if (room != Room.ROOM_NONE)
            {
                ref readonly RoomInfo roomInfo = ref _RoomInfo[(int)room];
                ref readonly DetailInfo detailInfo = ref DetailInfo.EMPTY;

                foreach (DetailType detail in roomInfo.details)
                {
                    if (detail != DetailType.PREFAB_NONE)
                    {
                        detailInfo = ref ItemsInteractionsClass.GetDetailInfo(detail);
                        _prefabsToLoad.Add(detailInfo.prefabPath);
                    }
                }

                foreach (GameItem item in roomInfo.items)
                {
                    ref readonly ItemInfo itemInfo = ref ItemsInteractionsClass.GetItemInfo(item);

                    if ((itemInfo.detailType != DetailType.PREFAB_NONE) && !itemInfo.isPrefabDetail)
                    {
                        detailInfo = ref ItemsInteractionsClass.GetDetailInfo(itemInfo.detailType);
                        _prefabsToLoad.Add(detailInfo.prefabPath);
                    }
                }
            }

            _prefabsToLoad.Remove(PrefabEnum.PREFAB_NONE);

            UnloadUnusedPrefabs(false);

            /* Load the ones which are not already loaded */
            _prefabsToLoad.ExceptWith(_cachedPrefabsFinder.Keys);
        }

        private static AsyncOperationHandle<GameObject> LoadPrefabCycle(PrefabEnum prefab)
        {
            AsyncOperationHandle<GameObject> handle;
            handle = Addressables.LoadAssetAsync<GameObject>(_PrefabAddressableName[(int)prefab]);

            return handle;
        }

#if UNITY_EDITOR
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
#endif


        private static readonly string[] _PrefabAddressableName = new string[(int)PrefabEnum.PREFAB_TOTAL]
        {
            "PREFAB_MEMENTO",
            "PREFAB_MAINCHARACTER",
            "PREFAB_DETAIL_EXTRAPERLO",
            "PREFAB_MAINCHARACTER_SEATED",
            "PREFAB_MAINCHARACTER_DREAM",
            "PREFAB_MAINCHARACTER_BED",
            "PREFAB_PINPOINT_MAP",
            "PREFAB_RUST_UNIT"
        };

        

        private static readonly RoomInfo[] _RoomInfo = new RoomInfo[(int)Room.ROOMS_TOTAL]
        {
            /* > ATG 1 START < */
            new( /* HIVE1_ROOM_1 */
            new GameSprite[1]{GameSprite.BACKGROUND_HIVE1_ROOM1},
            new GameSound[1]{GameSound.MUSIC_INN},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_HIVE1_ROOM1, GameSprite.SPRITE_ITEM_DECO_BED_LAYER}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(8){GameItem.ITEM_HIVE1_CHEST, GameItem.ITEM_HIVE1_WARDROBE, GameItem.ITEM_HIVE1_WARDROBE_OPENED, GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_HIVE1_PERFUME, GameItem.ITEM_SOAP_PICKABLE, GameItem.ITEM_HIVE1_BED, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_INN}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(2){UnchainConditions.UNCHAIN_RECAP_EXTRAPERLO_GARDEN_IN_ROOM, UnchainConditions.UNCHAIN_RECAP_DREAM_1}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* HIVE1_CORRIDOR_1 */
            new GameSprite[2]{GameSprite.BACKGROUND_HIVE1_CORRIDOR1, GameSprite.BACKGROUND_HIVE1_CORRIDOR1_N},
            new GameSound[1]{GameSound.MUSIC_INN},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_HIVE1_CORRIDOR1, GameSprite.BACKGROUND_HIVE1_CORRIDOR1_N}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(6){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_HIVE1_NPC_REME, GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_DOOR_SERVICE_HIVE, GameItem.ITEM_DOOR_SERVICE_HIVE_OPENED, GameItem.ITEM_WINDOW_GIANT_ROACH}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(5){GameSound.MUSIC_INN, GameSound.SOUND_MOP_1, GameSound.SOUND_MOP_2, GameSound.SOUND_MOP_STICK_ON_FLOOR, GameSound.MUSIC_ROACH_SWARM}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHIAN_UNCLICKABLE_GIANT_ROACH}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* HIVE1_HALL_1 */
            new GameSprite[2]{GameSprite.BACKGROUND_HIVE1_HALL1, GameSprite.BACKGROUND_HIVE1_HALL1_N},
            new GameSound[1]{GameSound.MUSIC_INN},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_HIVE1_HALL1, GameSprite.BACKGROUND_HIVE1_HALL1_N}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(8){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_GENERIC_DOOR2, GameItem.ITEM_HIVE1_AD_BOARD, GameItem.ITEM_HIVE1_EXIT_DOOR, GameItem.ITEM_HIVE1_POOR_MAN_WC, GameItem.ITEM_HIVE1_SHOELACE, GameItem.ITEM_HIVE1_MAN_WC_CURED, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_INN}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_POOR_MAN_WC_BCKG_DIALOGUE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* HIVE1_WC_1 */
            new GameSprite[2]{GameSprite.BACKGROUND_HIVE1_WC, GameSprite.BACKGROUND_HIVE1_WC_N},
            new GameSound[1]{GameSound.MUSIC_INN},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_HIVE1_WC, GameSprite.BACKGROUND_HIVE1_WC_N}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(6){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_HIVE1_BASIN, GameItem.ITEM_HIVE1_POOR_MAN_WC, GameItem.ITEM_HIVE1_ROACH_HEAD, GameItem.ITEM_HIVE1_PIPE, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_INN}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_POOR_MAN_WC_BCKG_DIALOGUE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_REBUILD_COCHROACH_SCARED}) 
            ),

            new( /* CITY1_STREET_1 */
            new GameSprite[2]{GameSprite.BACKGROUND_CITY1_STREET1, GameSprite.BACKGROUND_CITY1_STREET1_N},
            new GameSound[2]{GameSound.MUSIC_CITY_1, GameSound.SOUND_AMBIENCE_CITY_NIGHT},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(4){GameSprite.BACKGROUND_CITY1_STREET1, GameSprite.BACKGROUND_CITY1_STREET1_N, GameSprite.SPRITE_CITY1_STREET1_MOV_FACHADE, GameSprite.SPRITE_CITY1_STREET1_MOV_BLIND}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(4){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_STREET1_STH_DOOR, GameItem.ITEM_STREET1_CENTER_DOOR, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(2){GameSound.MUSIC_CITY_1, GameSound.SOUND_AMBIENCE_CITY_NIGHT}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(2){UnchainConditions.UNCHAIN_STREET1_FACHADE_ONLY_DAY, UnchainConditions.UNCHAIN_STREET1_FACHADE_ONLY_NIGHT}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* CITY1_STREET_2 */
            new GameSprite[2]{GameSprite.BACKGROUND_CITY1_STREET2, GameSprite.BACKGROUND_CITY1_STREET2_N},
            new GameSound[2]{GameSound.MUSIC_CITY_1, GameSound.SOUND_AMBIENCE_CITY_NIGHT},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(4){GameSprite.BACKGROUND_CITY1_STREET2, GameSprite.BACKGROUND_CITY1_STREET2_N, GameSprite.SPRITE_CITY1_STREET2_MOV_PEOPLE, GameSprite.SPRITE_CITY1_STREET2_MOV_BLIND}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(4){GameItem.ITEM_STREET2_PERIPH_DOOR, GameItem.ITEM_PHARMACY_DOOR, GameItem.ITEM_ELMANYO_DOOR, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(2){GameSound.MUSIC_CITY_1, GameSound.SOUND_AMBIENCE_CITY_NIGHT}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(2){UnchainConditions.UNCHAIN_STREET1_FACHADE_ONLY_DAY, UnchainConditions.UNCHAIN_STREET1_FACHADE_ONLY_NIGHT}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* PHARMACY_1 */
            new GameSprite[1]{GameSprite.BACKGROUND_PHARMACY1},
            new GameSound[1]{GameSound.MUSIC_PHARMACY},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_PHARMACY1}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(6){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_PHARMACY_NPC_OWNER, GameItem.ITEM_PHARMACY_REME_ILL_AND_PHARM, GameItem.ITEM_PHARMACY_INKWELL, GameItem.ITEM_PHARMACY_INK, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_PHARMACY}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_PLAY_SOUND_PHARMACY_VISIT_ENTER}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* MANYO_1 */
            new GameSprite[2]{GameSprite.BACKGROUND_CITY1_MANYO, GameSprite.BACKGROUND_CITY1_MANYO_NIGHT},
            new GameSound[1]{GameSound.MUSIC_MANYO},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_CITY1_MANYO, GameSprite.BACKGROUND_CITY1_MANYO_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(7){GameItem.ITEM_CITY1_UMBRELLA, GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_ELMANYO_OWNER, GameItem.ITEM_STUFFED_DEER, GameItem.ITEM_ELMANYO_OWNER_NIGHT, GameItem.ITEM_ELMANYO_CROWD, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(2){GameSound.MUSIC_MANYO, GameSound.SOUND_AMBIENCE_MANYO_NIGHT}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_MANYO_BCKG_DIALOGUE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* HIVE1_BACKALLEY */
            new GameSprite[2]{GameSprite.BACKGROUND_BACKALLEY, GameSprite.BACKGROUND_BACKALLEY_NIGHT},
            new GameSound[2]{GameSound.SOUND_AMBIENCE_CITY_DAY, GameSound.SOUND_AMBIENCE_CITY_NIGHT},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_BACKALLEY, GameSprite.BACKGROUND_BACKALLEY_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(6){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_HIVE1_VALVE_BOX, GameItem.ITEM_HIVE1_BACKALLEY_PIPE, GameItem.ITEM_HIVE1_VALVE, GameItem.ITEM_HIVE1_WATER_FLOWING, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(3){GameSound.SOUND_AMBIENCE_CITY_DAY, GameSound.SOUND_AMBIENCE_CITY_NIGHT, GameSound.SOUND_AMBIENCE_WATER_FLOW}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_SOUND_WATER_FLOWING}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* CITY1_SOUTH_STREET_1 */
            new GameSprite[2]{GameSprite.BACKGROUND_CITY1_SOUTH_STREET_1, GameSprite.BACKGROUND_CITY1_SOUTH_STREET_1_NIGHT},
            new GameSound[1]{GameSound.MUSIC_SOUTH_NEIGH},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_CITY1_SOUTH_STREET_1, GameSprite.BACKGROUND_CITY1_SOUTH_STREET_1_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(3){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_GENERIC_DOOR2, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_SOUTH_NEIGH}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* CITY1_SOUTH_STREET_2 */
            new GameSprite[2]{GameSprite.BACKGROUND_CITY1_SOUTH_STREET_2, GameSprite.BACKGROUND_CITY1_SOUTH_STREET_2_NIGHT},
            new GameSound[2]{GameSound.MUSIC_SOUTH_NEIGH, GameSound.SOUND_AMBIENCE_CITY_NIGHT},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_CITY1_SOUTH_STREET_2, GameSprite.BACKGROUND_CITY1_SOUTH_STREET_2_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(6){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_FIK, GameItem.ITEM_DOOR_EXTRAPERLO, GameItem.ITEM_FOREGROUND_EXTRP_WALL, GameItem.ITEM_DOOR_EXTRAPERLO_REAL, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(3){GameSound.MUSIC_SOUTH_NEIGH, GameSound.SOUND_AMBIENCE_CITY_NIGHT, GameSound.SOUND_AMBIENCE_OUTSIDE_PUB}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* CITY1_EXTRAPERLO1 */
            new GameSprite[1]{GameSprite.BACKGROUND_CITY1_EXTRAPERLO},
            new GameSound[1]{GameSound.MUSIC_EXTRAPERLO},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_CITY1_EXTRAPERLO, GameSprite.SPRITE_EXTRAPERLO_COUPLE_TALKING}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(8){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_WAITER, GameItem.ITEM_GENERIC_DOOR2, GameItem.ITEM_NPC_UNKNOWN_WOMEN, GameItem.ITEM_OBJECT_OLIVE_BOWL, GameItem.ITEM_OBJECT_BEER_FULL, GameItem.ITEM_PICKABLE_OLIVE, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(2){GameSound.MUSIC_EXTRAPERLO, GameSound.SOUND_AMBIENCE_INSIDE_PUB}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* CITY1_EXTRAPERLO2 */
            new GameSprite[1]{GameSprite.BACKGROUND_CITY1_EXTRAPERLO2},
            new GameSound[1]{GameSound.MUSIC_EXTRAPERLO},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(4){GameSprite.BACKGROUND_CITY1_EXTRAPERLO2, GameSprite.SPRITE_FIRE_DANCING, GameSprite.SPRITE_EXTRAPERLO_TABLE1_STEADY, GameSprite.SPRITE_EXTRAPERLO_TABLE2_STEADY}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(5){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_ARTURO_EXTRAPERLO, GameItem.ITEM_NPC_CLOWN, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(2){GameSound.SOUND_AMBIENCE_INSIDE_PUB, GameSound.MUSIC_EXTRAPERLO}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* CITY1_EXTRAPERLO3 */
            new GameSprite[1]{GameSprite.BACKGROUND_EXTRAPERLO_GARDEN},
            new GameSound[1]{GameSound.SOUND_AMBIENCE_CITY_NIGHT},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_EXTRAPERLO_GARDEN}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(4){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_INNOCENT_PLANT, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.SOUND_AMBIENCE_CITY_NIGHT}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAINER_DIALOG_MAINCHAR_NEED_ORINE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* CITY1_EXTRAPERLO3_2 */
            new GameSprite[1]{GameSprite.BACKGROUND_EXTRAPERLO_GARDEN},
            new GameSound[1]{GameSound.SOUND_AMBIENCE_CITY_NIGHT},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_EXTRAPERLO_GARDEN, GameSprite.SPRITE_MAINCHAR_SEATED_STEADY}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(5){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD_SEAT, GameItem.ITEM_PAMFRY, GameItem.ITEM_FIK_EXTRAPERLO_GARDEN, GameItem.ITEM_NPC_GERMAN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_MAINCHAR_SEATED}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.SOUND_AMBIENCE_CITY_NIGHT}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAINER_DIALOG_SILVANA_MAINCHAR_GARDEN_LONG}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* CHAPTER_SHOW */
            new GameSprite[1]{GameSprite.SPRITE_BLANK},
            new GameSound[1]{GameSound.SOUND_NONE},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(1){GameItem.ITEM_GENERIC_DOOR1}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.SOUND_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_PLAY_SOUND_CHAPTER_IN}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* DREAM_1_CORRIDOR */
            new GameSprite[1]{GameSprite.BACKGROUND_DREAM_1_CORRIDOR},
            new GameSound[1]{GameSound.MUSIC_DREAM_1},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_DREAM_1_CORRIDOR}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(6){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_DREAM_RADIO, GameItem.ITEM_DREAM_CLOCK, GameItem.ITEM_GENERIC_DOOR2, GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_MAINCHAR_DREAM}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_DREAM_1}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(2){UnchainConditions.UNCHAIN_ENTRY_DIALOG_DREAM_1, UnchainConditions.UNCHAIN_CLEAR_EPHIMERAL_ON}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_CLEAR_EPHIMERAL_ON}) 
            ),

            new( /* DREAM_1_FRAMEWORK */
            new GameSprite[1]{GameSprite.BACKGROUND_DREAM_1_FRAMEWORK},
            new GameSound[1]{GameSound.MUSIC_DREAM_1},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_DREAM_1_FRAMEWORK}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(3){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_CLASSROOM_PORTRAIT, GameItem.ITEM_MAINCHAR_DREAM}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_DREAM_1}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_ENTRY_DIALOG_DREAM_1_FRAMEWORK}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* DREAM_1_KITCHEN */
            new GameSprite[1]{GameSprite.BACKGROUND_DREAM_1_KITCHEN},
            new GameSound[1]{GameSound.MUSIC_DREAM_1},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_DREAM_1_KITCHEN}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(2){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_MAINCHAR_DREAM}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_DREAM_1}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* DREAM_1_BEDROOM */
            new GameSprite[1]{GameSprite.BACKGROUND_DREAM_1_BEDROOM},
            new GameSound[1]{GameSound.MUSIC_DREAM_1},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_DREAM_1_BEDROOM}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(4){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_SULTAN, GameItem.ITEM_NPC_PILAR_DREAM_1, GameItem.ITEM_MAINCHAR_DREAM}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_DREAM_1}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* DREAM_1_BEDROOM_NIGHT */
            new GameSprite[1]{GameSprite.BACKGROUND_DREAM_1_BEDROOM_NIGHT},
            new GameSound[1]{GameSound.MUSIC_DREAM_1},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_DREAM_1_BEDROOM_NIGHT, GameSprite.SPRITE_MAINCHAR_STEADY_BED}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(3){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_PILAR_DREAM_1, GameItem.ITEM_MAINCHAR_DREAM}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_MAINCHAR_BED}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_DREAM_1}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_ENTRY_DIALOG_DREAM_1_BED_PILAR}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* DREAM_1_CORRIDOR_NIGHT */
            new GameSprite[1]{GameSprite.BACKGROUND_DREAM_1_CORRIDOR_NIGHT},
            new GameSound[1]{GameSound.MUSIC_SHADOW},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_DREAM_1_CORRIDOR_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(4){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_SULTAN, GameItem.ITEM_DOOR_DREAM_1_EXIT, GameItem.ITEM_MAINCHAR_DREAM}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_SHADOW}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_SOUND_FEMALE_CRY}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* DREAM_1_KITCHEN_NIGHT */
            new GameSprite[1]{GameSprite.BACKGROUND_DREAM_1_KITCHEN_NIGHT},
            new GameSound[1]{GameSound.MUSIC_SHADOW},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_DREAM_1_KITCHEN_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(4){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_ALTER_EGO_1, GameItem.ITEM_MAINCHAR_DREAM, GameItem.ITEM_PICKABLE_FIG}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_SHADOW}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_SOUND_FEMALE_CRY}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* MAP_1 */
            new GameSprite[2]{GameSprite.BACKGROUND_MAP_1, GameSprite.BACKGROUND_MAP_1_NIGHT},
            new GameSound[2]{GameSound.MUSIC_CITY_1, GameSound.SOUND_AMBIENCE_CITY_NIGHT},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_MAP_1, GameSprite.BACKGROUND_MAP_1_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(6){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_PINPOINT_MAP, GameItem.ITEM_MAP_POINT_PERIPH_NEIGH, GameItem.ITEM_MAP_POINT_CITY_CENTER, GameItem.ITEM_MAP_POINT_SOUTH_NEIGH, GameItem.ITEM_MAP_POINT_SLUM_FACTORY}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(2){GameSound.MUSIC_CITY_1, GameSound.SOUND_AMBIENCE_CITY_NIGHT}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* STATION_1 */
            new GameSprite[2]{GameSprite.BACKGROUND_STATION_1, GameSprite.BACKGROUND_STATION_1_NIGHT},
            new GameSound[1]{GameSound.MUSIC_STATION_1},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_STATION_1, GameSprite.BACKGROUND_STATION_1_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(2){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_PLAYER_MAIN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_STATION_1}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* UNDER_BED */
            new GameSprite[1]{GameSprite.BACKGROUND_UNDER_BED},
            new GameSound[1]{GameSound.MUSIC_INN},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_UNDER_BED, GameSprite.SPRITE_RUST_POWDER_UNIT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(7){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_PICKABLE_KEY_HIVE_ROOM, GameItem.ITEM_PICKABLE_COIN25, GameItem.ITEM_RUSTY_SPRING, GameItem.ITEM_PICKABLE_RUST_POWDER, GameItem.ITEM_KEY_SCRATCHER, GameItem.ITEM_RUST_UNITS_GENERATOR}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_RUST_UNIT}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_INN}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(2){UnchainConditions.UNCHAIN_UNSPAWN_KEY_SCRATCHER, UnchainConditions.UNCHAIN_FALLBACK_SET_SPRITE_RUST_POWDER}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* SERVICE_ROOM */
            new GameSprite[1]{GameSprite.BACKGROUND_SERVICE_ROOM_DAY},
            new GameSound[1]{GameSound.MUSIC_ROOM_PUZZLE},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_SERVICE_ROOM_DAY, GameSprite.FOREGROUND_SERVICE_ROOM_DAY}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(11){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_GUMBALL_MACHINE, GameItem.ITEM_PICKABLE_MIX_JAR, GameItem.ITEM_PICKABLE_TAR_CAN, GameItem.ITEM_SQUAT_WC, GameItem.ITEM_CLATTERING_COIN, GameItem.ITEM_COIN_IN_CRACK, GameItem.ITEM_GENERIC_DOOR2, GameItem.ITEM_PICKABLE_IMPERFECT_MIX_JAR, GameItem.ITEM_PICKABLE_PERFECT_MIX_JAR}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_ROOM_PUZZLE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(4){UnchainConditions.UNCHAINER_UNCLICKABLE_CLATTERING_COIN, UnchainConditions.UNCHAIN_DESTROY_CLATTERING_COIN, UnchainConditions.UNCHAIN_DESTROY_TAR_CAN, UnchainConditions.UNCHAIN_SERVICE_ROOM_JAR_INIT_STATE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* HIVE1_LAB */
            new GameSprite[1]{GameSprite.BACKGROUND_HIVE1_LAB},
            new GameSound[1]{GameSound.MUSIC_ROOM_PUZZLE},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_HIVE1_LAB, GameSprite.SPRITE_RUST_POWDER_UNIT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(7){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_LAB_MAGAZINE, GameItem.ITEM_PICKABLE_LAB_FLOORWASHER, GameItem.ITEM_PICKABLE_LAB_DETERGENT, GameItem.ITEM_PICKABLE_LAB_INSECTICIDE, GameItem.ITEM_PICKABLE_LAB_VARNISH, GameItem.ITEM_LAB_JUG}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(2){GameSound.MUSIC_ROOM_PUZZLE, GameSound.SOUND_LIQUID_POUR_JUG}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_RECOVER_JUG_LIQUID_VALUE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* SLUM_FACTORY */
            new GameSprite[2]{GameSprite.BACKGROUND_SLUM_FACTORY_DAY, GameSprite.BACKGROUND_SLUM_FACTORY_NIGHT},
            new GameSound[1]{GameSound.MUSIC_SLUM_AND_FACTORY},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(2){GameSprite.BACKGROUND_SLUM_FACTORY_DAY, GameSprite.BACKGROUND_SLUM_FACTORY_NIGHT}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(3){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_DOOR_FISHERMEN}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_SLUM_AND_FACTORY}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* SLUM_NEIGH */
            new GameSprite[1]{GameSprite.BACKGROUND_SLUM_NEIGH_DAY},
            new GameSound[1]{GameSound.MUSIC_SLUM_AND_FACTORY},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_SLUM_NEIGH_DAY}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(6){GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_NPC_MATRIARCH, GameItem.ITEM_NPC_SLUM_KIDS, GameItem.ITEM_PICKABLE_ROOSTER_PANCHO, GameItem.ITEM_HUSTLER}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_SLUM_AND_FACTORY}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_SPAWN_ROOSTER_PANCHO_WITH_KIDS}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* FISHERMEN_BHOOD */
            new GameSprite[1]{GameSprite.BACKGROUND_FISHERMEN_BHOOD_DAY},
            new GameSound[1]{GameSound.MUSIC_SLUM_AND_FACTORY},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_FISHERMEN_BHOOD_DAY}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(3){GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_PICKABLE_ROOSTER_PANCHO}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(2){GameSound.MUSIC_SLUM_AND_FACTORY, GameSound.MUSIC_ROOM_PUZZLE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_SPAWN_ROOSTER_PANCHO}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_RESET_PANCHO_GAME}) 
            ),

            new( /* SLUM_FACTORY_BEHIND */
            new GameSprite[1]{GameSprite.BACKGROUND_SLUM_FACTORY_BEHIND_DAY},
            new GameSound[1]{GameSound.MUSIC_SLUM_AND_FACTORY},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_SLUM_FACTORY_BEHIND_DAY}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(8){GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_BAD_DOG, GameItem.ITEM_DOG_BOWL, GameItem.ITEM_CAR_FACTORY, GameItem.ITEM_CAR_FACTORY_BONNET, GameItem.ITEM_CAR_FACTORY_BOOT_LID, GameItem.ITEM_PICKABLE_ROOSTER_PANCHO}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_SLUM_AND_FACTORY}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(6){UnchainConditions.UNCHAIN_BAD_DOG_START_ARISE, UnchainConditions.UNCHAIN_CAR_FACTORY_BOOTLID_OPENED, UnchainConditions.UNCHAIN_DOG_FIGHT_ROOSTER, UnchainConditions.UNCHAIN_CAR_FACTORY_BONNET_OPENED, UnchainConditions.UNCHAIN_DOG_FIGHT_AFTERMATH_DOG, UnchainConditions.UNCHAIN_DOG_FIGHT_AFTERMATH_PANCHO}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* TRUNK_CAR_FACTORY */
            new GameSprite[1]{GameSprite.BACKGROUND_INSIDE_TRUNK_CAR_FACTORY},
            new GameSound[1]{GameSound.MUSIC_SLUM_AND_FACTORY},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_INSIDE_TRUNK_CAR_FACTORY}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(2){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_CAR_BOOT_LID_WIRES}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_SLUM_AND_FACTORY}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* MOTOR_CAR_FACTORY */
            new GameSprite[1]{GameSprite.BACKGROUND_INSIDE_MOTOR_CAR_FACTORY},
            new GameSound[1]{GameSound.MUSIC_SLUM_AND_FACTORY},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.BACKGROUND_INSIDE_MOTOR_CAR_FACTORY}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(3){GameItem.ITEM_GENERIC_DOOR1, GameItem.ITEM_PICKABLE_CAR_BATTERY, GameItem.ITEM_BATTERY_CLAMP}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.MUSIC_SLUM_AND_FACTORY}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(2){UnchainConditions.UNCHAIN_DESPAWN_BATTERY_CLAMPS, UnchainConditions.UNCHAIN_DESPAWN_BATTERY_CAR}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            new( /* ROOM_LAST */
            new GameSprite[1]{GameSprite.SPRITE_NONE},
            new GameSound[1]{GameSound.SOUND_NONE},
            new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(1){GameSprite.SPRITE_LAST}), 
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(1){GameItem.ITEM_LAST}), 
            new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(1){DetailType.PREFAB_NONE}), 
            new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(1){GameSound.SOUND_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}), 
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(1){UnchainConditions.UNCHAIN_NONE}) 
            ),

            /* > ATG 1 END < */
        };
    }
}
