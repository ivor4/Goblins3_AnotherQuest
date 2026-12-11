using Gob3AQ.FixedConfig;
using Gob3AQ.VARMAP.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gob3AQ.Brain.LevelOptions
{
    public static class LevelOptionsClass
    {
        public static ReadOnlySpan<string> ROOM_TO_SCENE_NAME => _ROOM_TO_SCENE_NAME;
        public static IReadOnlyDictionary<Room, bool> IS_ROOM_FADE_OUT_LONG => _IS_ROOM_FADE_OUT_LONG;
        public static IReadOnlyDictionary<Room, IReadOnlyList<PrefabEnum>> CHARACTERS_TO_LOAD_PER_SCENE => _CHARACTERS_TO_LOAD_PER_SCENE;
        public static IReadOnlyDictionary<int, Tuple<string, NameType>> CHAPTER_TO_TITLE => _CHAPTER_TO_TITLE;
        public static IReadOnlyDictionary<int, Tuple<Room, string>> CHAPTER_TO_ROOM_AND_INIT_WP => _CHAPTER_TO_ROOM_AND_INIT_WP;

        public static ReadOnlySpan<InitialWalkInfo> GetInitialWalkInfo(Room room)
        {
            InitialWalkInfo[] retVal = _RoomInitialWaypointWalk.GetValueOrDefault(room, _DefaultInitialWalkInfo);

            return retVal;
        }

        public static bool GetRoomUsesDialogZoom(Room room)
        {
            return !_ROOM_AVOIDS_DIALOG_ZOOM.Contains(room);
        }

        public static float GetRoomZoomYExtraFactor(Room room)
        {
            return _ROOM_ZOOM_Y_EXTRA_FACTOR.GetValueOrDefault(room, GameFixedConfig.GAME_RECOMMENDED_ZOOM_EXTRA_Y_SIZE);
        }

        public static ReadOnlySpan<GameEventCombi> GetRoomMusicCondition(Room room, out GameSound music)
        {
            music = GameSound.SOUND_NONE;

            if(_ROOM_MUSIC_CONDITIONS.TryGetValue(room, out var conditions))
            {
                music = conditions.Item2;
                return conditions.Item1;
            }
            else
            {
                return Array.Empty<GameEventCombi>();
            }
        }


        private static readonly string[] _ROOM_TO_SCENE_NAME = new string[(int)Room.ROOMS_TOTAL]
        {
            "SCENE_HIVE1_ROOM_1",
            "SCENE_HIVE1_CORRIDOR_1",
            "SCENE_HIVE1_HALL_1",
            "SCENE_HIVE1_WC_1",
            "SCENE_CITY1_STREET_1",
            "SCENE_CITY1_STREET_2",
            "SCENE_PHARMACY1",
            "SCENE_MANYO1",
            "SCENE_HIVE1_BACKALLEY",
            "SCENE_CITY1_SOUTH_STREET_1",
            "SCENE_CITY1_SOUTH_STREET_2",
            "SCENE_EXTRAPERLO",
            "SCENE_EXTRAPERLO2",
            "SCENE_EXTRAPERLO3",
            "SCENE_EXTRAPERLO3_2",
            "SCENE_CHAPTER_SHOW",
            "SCENE_DREAM_1_CORRIDOR",
            "SCENE_DREAM_1_FRAMEWORK",
            "SCENE_DREAM_1_KITCHEN",
            "SCENE_DREAM_1_BEDROOM",
            "SCENE_DREAM_1_BEDROOM_NIGHT",
            "SCENE_DREAM_1_CORRIDOR_NIGHT",
            "SCENE_DREAM_1_KITCHEN_NIGHT",
            "SCENE_MAP_1",
            "SCENE_STATION_1",
            "SCENE_UNDER_BED",
            "SCENE_SERVICE_ROOM",
            "SCENE_HIVE1_LAB",
            "SCENE_SLUM_FACTORY",
            "SCENE_SLUM_NEIGH",
            "SCENE_FISHERMEN_BHOOD",
            "SCENE_SLUM_FACTORY_BEHIND",
            "SCENE_TRUNK_CAR_FACTORY",
            "SCENE_MOTOR_CAR_FACTORY",
            ""
        };

        private static readonly Dictionary<Room, bool> _IS_ROOM_FADE_OUT_LONG = new Dictionary<Room, bool>()
        {
            {Room.CITY1_EXTRAPERLO3_2, true},
            {Room.CHAPTER_SHOW, true},
            {Room.DREAM_1_BEDROOM_NIGHT, true},
        };

        private static readonly Dictionary<Room, IReadOnlyList<PrefabEnum>> _CHARACTERS_TO_LOAD_PER_SCENE = new Dictionary<Room, IReadOnlyList<PrefabEnum>>()
        {
            {Room.CITY1_EXTRAPERLO3_2, new List<PrefabEnum>(){ PrefabEnum.PREFAB_MAINCHARACTER_SEATED }},
            {Room.CHAPTER_SHOW, Array.Empty<PrefabEnum>() },
            {Room.DREAM_1_CORRIDOR, new List<PrefabEnum>(){ PrefabEnum.PREFAB_MAINCHARACTER_DREAM }},
            {Room.DREAM_1_FRAMEWORK, new List<PrefabEnum>(){ PrefabEnum.PREFAB_MAINCHARACTER_DREAM }},
            {Room.DREAM_1_KITCHEN, new List<PrefabEnum>(){ PrefabEnum.PREFAB_MAINCHARACTER_DREAM }},
            {Room.DREAM_1_BEDROOM, new List<PrefabEnum>(){ PrefabEnum.PREFAB_MAINCHARACTER_DREAM }},
            {Room.DREAM_1_BEDROOM_NIGHT, new List<PrefabEnum>(){ PrefabEnum.PREFAB_MAINCHARACTER_BED }},
            {Room.DREAM_1_CORRIDOR_NIGHT, new List<PrefabEnum>(){ PrefabEnum.PREFAB_MAINCHARACTER_DREAM }},
            {Room.DREAM_1_KITCHEN_NIGHT, new List<PrefabEnum>(){ PrefabEnum.PREFAB_MAINCHARACTER_DREAM }},
            {Room.MAP_1, new List<PrefabEnum>(){ PrefabEnum.PREFAB_PINPOINT_MAP }},
            {Room.UNDER_BED, Array.Empty<PrefabEnum>() },
            {Room.HIVE1_LAB, Array.Empty<PrefabEnum>() },
            {Room.TRUNK_CAR_FACTORY, Array.Empty<PrefabEnum>() },
            {Room.MOTOR_CAR_FACTORY, Array.Empty<PrefabEnum>() },
        };

        private static readonly HashSet<Room> _ROOM_AVOIDS_DIALOG_ZOOM = new HashSet<Room>()
        {
            Room.UNDER_BED,
            Room.HIVE1_LAB,
            Room.MAP_1,
            Room.TRUNK_CAR_FACTORY,
            Room.MOTOR_CAR_FACTORY
        };

        private static readonly IReadOnlyDictionary<Room, float> _ROOM_ZOOM_Y_EXTRA_FACTOR = new Dictionary<Room, float>()
        {
            {Room.PHARMACY_1, GameFixedConfig.GAME_RECOMMENDED_THIGHT_EXTRA_Y_SIZE*1.1f },
            {Room.SERVICE_ROOM, GameFixedConfig.GAME_RECOMMENDED_THIGHT_EXTRA_Y_SIZE },
            {Room.CITY1_STREET_1, GameFixedConfig.GAME_RECOMMENDED_ZOOM_EXTRA_Y_SIZE * 1.5f },
            {Room.CITY1_STREET_2, GameFixedConfig.GAME_RECOMMENDED_ZOOM_EXTRA_Y_SIZE * 1.5f },
            {Room.MANYO_1, GameFixedConfig.GAME_RECOMMENDED_THIGHT_EXTRA_Y_SIZE },
            {Room.FISHERMEN_BHOOD, GameFixedConfig.GAME_RECOMMENDED_THIGHT_EXTRA_Y_SIZE },
            {Room.SLUM_FACTORY_BEHIND, GameFixedConfig.GAME_RECOMMENDED_ZOOM_EXTRA_Y_SIZE * 1.5f },
        };

        private static readonly IReadOnlyDictionary<Room, Tuple<GameEventCombi[],GameSound>> _ROOM_MUSIC_CONDITIONS = new Dictionary<Room, Tuple<GameEventCombi[], GameSound>>()
        {
            {
                Room.HIVE1_CORRIDOR_1,
                new Tuple<GameEventCombi[], GameSound>(
                    new GameEventCombi[]{
                        new GameEventCombi(GameEvent.EVENT_ROACHES_MOB_STARTED, false),
                        new GameEventCombi(GameEvent.EVENT_REME_MOVED, true)},
                    GameSound.MUSIC_ROACH_SWARM)
            },
            {
                Room.FISHERMEN_BHOOD,
                new Tuple<GameEventCombi[], GameSound>(
                    new GameEventCombi[]{
                        new GameEventCombi(GameEvent.EVENT_KIDS_SAID_PANCHO_MISSING, false),
                        new GameEventCombi(GameEvent.EVENT_PANCHO_CAUGHT, true)},
                    GameSound.MUSIC_ROOM_PUZZLE)
            }
        };

        private static readonly InitialWalkInfo[] _DefaultInitialWalkInfo = new InitialWalkInfo[1]
        {
            new(string.Empty,string.Empty)
        };

        private static readonly IReadOnlyDictionary<Room, InitialWalkInfo[]> _RoomInitialWaypointWalk = new Dictionary<Room, InitialWalkInfo[]>
        {
            {Room.HIVE1_CORRIDOR_1, new InitialWalkInfo[]{new("serviceExit", "serviceExitWalk")} },
            {Room.SERVICE_ROOM, new InitialWalkInfo[]{new("serviceEntry", "serviceEntryWalk")} },
            {Room.CITY1_STREET_1, new InitialWalkInfo[]{new("alleyExit", "alleyExitWalk"), new("mapEntry", "mapEntryWalk")} },
            {Room.CITY1_STREET_2, new InitialWalkInfo[]{new("mapEntry", "mapEntryWalk")} },
            {Room.HIVE1_BACKALLEY, new InitialWalkInfo[]{new("alleyEntry", "alleyEntryWalk")} },
            {Room.SLUM_FACTORY, new InitialWalkInfo[]{new("mapEntry", "mapEntryWalk"), new("neighExit", "mapEntryWalk"), new("fishermenExit", "mapEntryWalk") , new("factoryExit", "mapEntryWalk") } },
            {Room.SLUM_NEIGH, new InitialWalkInfo[]{new("mapEntry", "mapEntryWalk")} },
            {Room.FISHERMEN_BHOOD, new InitialWalkInfo[]{new("mapEntry", "mapEntryWalk")} },
            {Room.SLUM_FACTORY_BEHIND, new InitialWalkInfo[]{new("mapEntry", "mapEntryWalk")} }
        };

        private static readonly IReadOnlyDictionary<int, Tuple<string, NameType>> _CHAPTER_TO_TITLE = new Dictionary<int, Tuple<string, NameType>>()
        {
            {1, new Tuple<string, NameType>("I", NameType.NAME_DENIAL) }
        };

        private static readonly IReadOnlyDictionary<int, Tuple<Room, string>> _CHAPTER_TO_ROOM_AND_INIT_WP = new Dictionary<int, Tuple<Room, string>>()
        {
            {1, new Tuple<Room, string>(Room.DREAM_1_CORRIDOR, "initial") }
        };
    }
}



