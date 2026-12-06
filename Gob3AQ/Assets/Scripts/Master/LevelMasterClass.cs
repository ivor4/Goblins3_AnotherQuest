using Gob3AQ.Brain.ItemsInteraction;
using Gob3AQ.Brain.LevelOptions;
using Gob3AQ.FixedConfig;
using Gob3AQ.GameElement;
using Gob3AQ.GameElement.Clickable;
using Gob3AQ.GameElement.PlayableChar;
using Gob3AQ.Libs.Arith;
using Gob3AQ.ResourceAtlas;
using Gob3AQ.ResourceDialogs;
using Gob3AQ.ResourceDialogsAtlas;
using Gob3AQ.VARMAP.LevelMaster;
using Gob3AQ.VARMAP.Types;
using Gob3AQ.Waypoint.Network;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Gob3AQ.LevelMaster
{
    public class LevelMasterClass : MonoBehaviour
    {
        

        private Rect _playMouseArea;
        private int _LayerOnlyPlayers;
        private int _LayerPlayersAndItemsNPC;

        private static LevelMasterClass _singleton;

        private IReadOnlyList<WaypointInfo> _WP_Info_List;
        private PlayableCharScript[] _Player_List;
        private Dictionary<GameItem, DoorInfo> _Door_Dict;
        private Dictionary<GameItem, GameElementClass> _ItemDictionary;
        private LevelElemInfo _HoveredElem;
        private HashSet<LevelElemInfo> _HoveredPending;
        private PendingCharacterInteraction[] _PendingCharInteractions;
        private HashSet<IGameObjectHoverable> _RaycastedItems;
        private HashSet<IGameObjectHoverable> _PrevRaycastedItems;
        private RaycastHit2D[] _RaycastedItemColliders;
        private Dictionary<Collider2D, IGameObjectHoverable> _ItemColliderDictionary;
        private ItemMenuHoverable itemMenuHoverable;
        private Camera mainCamera;
        private bool somePlayerRegistered;
        private bool crossingDoor;
        private ulong startSceneTimestamp;
        private bool pendingChapterEndLoadScene;


        public struct PendingCharacterInteraction
        {
            public bool pending;
            public bool ended;
            public readonly bool fastCrossAvailable;
            public readonly InteractionUsage usage;

            public PendingCharacterInteraction(in InteractionUsage interaction, bool fastCrossAvailable)
            {
                pending = true;
                ended = false;
                usage = interaction;
                this.fastCrossAvailable = fastCrossAvailable;
            }
        }


        #region "Services"


        public static void GetPlayerListService(out ReadOnlySpan<PlayableCharScript> rolist)
        {
            rolist = _singleton._Player_List;
        }

        public static void ObtainScenarioItemsService(out IReadOnlyDictionary<GameItem, GameElementClass> dict)
        {
            if (_singleton != null)
            {
                dict = _singleton._ItemDictionary;
            }
            else
            {
                dict = null;
            }
        }

        public void GetNearestWP(Vector2 position, float maxRadius, out int candidate_index,
            out Vector2 candidate_pos)
        {
            GameEventCombi combi = new();
            Span<GameEventCombi> gameEventCombis = MemoryMarshal.CreateSpan(ref combi, 1);


            float minDistance = float.PositiveInfinity;
            candidate_pos = Vector2.zero;
            candidate_index = -1;

            for (int i = 0; i < _WP_Info_List.Count; ++i)
            {
                WaypointInfo wpinfo = _WP_Info_List[i];
            

                bool pass;

                switch(wpinfo.Reachability)
                {
                    case WaypointReachability.REACHABLE_ALWAYS:
                        pass = true;
                        break;
                    case WaypointReachability.REACHABLE_WHEN_COMBI:
                        VARMAP_LevelMaster.TRY_UNCHAIN_CONDITION(wpinfo.CrossingConditions, true, out bool empty, out _, out pass);
                        pass |= empty;
                        break;
                    default:
                        pass = false;
                        break;
                }

                if (pass)
                {
                    Vector2 wp_pos = wpinfo.Position;
                    float dist = Vector2.Distance(wp_pos, position);

                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        candidate_pos = wp_pos;
                        candidate_index = i;
                    }
                }
            }

            /* Its better to cancel with ONE comparison at the end than do this comparison on each element */
            if (minDistance > maxRadius)
            {
                candidate_index = -1;
            }
        }

        public static void GetWaypointListService(out IReadOnlyList<WaypointInfo> infos)
        {
            if (_singleton != null)
            {
                infos = _singleton._WP_Info_List;
            }
            else
            {
                infos = null;
            }
        }


        public static void ItemRegisterService(bool register, GameElementClass instance)
        {
            if (_singleton != null)
            {
                if (register)
                {
                    _singleton._ItemDictionary.Add(instance.ItemID, instance);
                    _singleton._ItemColliderDictionary[instance.My2DCollider] = instance;
                }
                else
                {
                    _singleton._ItemDictionary.Remove(instance.ItemID);
                    _singleton._ItemColliderDictionary.Remove(instance.My2DCollider);
                }
            }
        }

        public static void MonoRegisterService(PlayableCharScript mono, bool add)
        {
            if (_singleton != null)
            {
                if (add)
                {
                    _singleton._Player_List[(int)mono.CharType] = mono;
                    _singleton.somePlayerRegistered = true;
                }
                else
                {
                    _singleton._Player_List[(int)mono.CharType] = null;
                }
            }
        }

        public static void DoorRegisterService(GameItem doorItem, bool add, in DoorInfo doorInfo)
        {
            if (_singleton != null)
            {
                if (add)
                {
                    _singleton._Door_Dict.Add(doorItem, doorInfo);
                }
                else
                {
                    _singleton._Door_Dict.Remove(doorItem);
                }
            }
        }

        

        public static void PlayerWaypointUpdateService(CharacterType character, int waypointIndex, bool isFinal)
        {
            if (!_singleton) return;
            if (_singleton.crossingDoor) return;

            WaypointIdTupleStruct wpTuple = new WaypointIdTupleStruct(WaypointIDTupleType.WAYPOINT_ID_TUPLE_INDEX, string.Empty, waypointIndex);

            VARMAP_LevelMaster.SET_ELEM_PLAYER_ACTUAL_WAYPOINT((int)character, in wpTuple);

            /* Actions when reaching a waypoint which is not final and don't stop character */
            WaypointInfo wpinfo = _singleton._WP_Info_List[waypointIndex];

            if(!(wpinfo.StopCharacterOnAction || isFinal))
            {
                VARMAP_LevelMaster.TRY_UNCHAIN_CONDITION(wpinfo.ActionOnStepConditions, false, out _, out _, out _);
            }
        }

        public static void ItemReachedWaypointService(GameItem item)
        {
            if (!_singleton) return;

            VARMAP_LevelMaster.NOTIFY_ENDED_ACTION(NotifyAction.NOTIFY_MOVEMENT);

            if (ResourceDialogsAtlasClass.IsItemCharacter(item, out CharacterType character))
            {
                _singleton._PendingCharInteractions[(int)character].ended =
                    _singleton._PendingCharInteractions[(int)character].pending;
            }
        }

        public static void CancelPendingActionService(GameItem item, int waypointIndex)
        {
            if (!_singleton) return;

            if (ResourceDialogsAtlasClass.IsItemCharacter(item, out CharacterType character))
            {
                _singleton._PendingCharInteractions[(int)character].ended = false;
                _singleton._PendingCharInteractions[(int)character].pending = false;

                /* If waypoint is different from -1, command a simple movement */
                if(waypointIndex != -1)
                {
                    int furthestWaypoint = _singleton.CheckFurthestReachableWaypoint(character, waypointIndex);
                    InteractionUsage usage = InteractionUsage.CreatePlayerMove(character, furthestWaypoint);

                    VARMAP_LevelMaster.MOVE_ITEM_TO_WAYPOINT(ResourceDialogsAtlasClass.GetItemForCharacter(character), furthestWaypoint, out bool accepted);
                    if (accepted)
                    {
                        _singleton._PendingCharInteractions[(int)character] = new PendingCharacterInteraction(in usage, false);
                    }
                }
            }
        }



        public static void LoadRoomAsActionService(Room room, int waypointIndex, string waypointTag, int chapterNr)
        {
            if (!_singleton) return;

            WaypointIdTupleStruct wpTuple;

            if(waypointTag == string.Empty)
            {
                wpTuple = new WaypointIdTupleStruct(WaypointIDTupleType.WAYPOINT_ID_TUPLE_INDEX, string.Empty, waypointIndex);
            }
            else
            {
                wpTuple = new WaypointIdTupleStruct(WaypointIDTupleType.WAYPOINT_ID_TUPLE_TAG, waypointTag, -1);
            }

            for (int i = 0; i < (int)CharacterType.CHARACTER_TOTAL; ++i)
            {
                VARMAP_LevelMaster.SET_ELEM_PLAYER_ACTUAL_WAYPOINT(i, in wpTuple);
            }
            VARMAP_LevelMaster.CANCEL_PICKABLE_ITEM();
            VARMAP_LevelMaster.SET_PLAYER_SELECTED(CharacterType.CHARACTER_NONE);
            VARMAP_LevelMaster.SET_CHAPTER_SHOW_NR(chapterNr);

            _singleton.crossingDoor = true;

            VARMAP_LevelMaster.LOAD_ROOM(room, false, out _);
        }





        #endregion


        #region "Internal Services"

        public static void WPListRegister(IReadOnlyList<WaypointInfo> waypointInfoList)
        {
            if (_singleton)
            {
                _singleton._WP_Info_List = waypointInfoList;
            }
        }


        #endregion



        private void Awake()
        {
            if (_singleton)
            {
                Destroy(gameObject);
            }
            else
            {
                _singleton = this;

                Initializations();
            }

        }

        private void Start()
        {
            mainCamera = Camera.main;
            VARMAP_LevelMaster.SET_PLAYER_SELECTED(CharacterType.CHARACTER_NONE);
            VARMAP_LevelMaster.REG_GAMESTATUS(_GameStatusChanged);
            VARMAP_LevelMaster.MODULE_LOADING_COMPLETED(GameModules.MODULE_LevelMaster);
        }

        private IEnumerator LoadCoroutine()
        {
            crossingDoor = false;
            
            while (!somePlayerRegistered)
            {
                yield return ResourceAtlasClass.WaitForNextFrame;
            }
            yield return ResourceAtlasClass.WaitForNextFrame;

            foreach (var t in _Player_List)
            {
                if (!t) continue;
                
                VARMAP_LevelMaster.SET_PLAYER_SELECTED(t.CharType);
                break;
            }

            VARMAP_LevelMaster.MODULE_LOADING_COMPLETED(GameModules.MODULE_LevelMaster);
        }

        private void Update()
        {
            BusyState busyState = VARMAP_LevelMaster.GET_BUSY_STATE();
            ref readonly MousePropertiesStruct mouse = ref VARMAP_LevelMaster.GET_MOUSE_PROPERTIES();

            
            UpdateHoverElements(in mouse);

            if (busyState != BusyState.GAME_NOT_BUSY) return;
            
            Game_Status gstatus = VARMAP_LevelMaster.GET_GAMESTATUS();
               
            ref readonly KeyStruct keys = ref VARMAP_LevelMaster.GET_PRESSED_KEYS();

            switch (gstatus)
            {
                case Game_Status.GAME_STATUS_PLAY:
                    Update_Play(gstatus, in mouse, in keys);
                    break;
                case Game_Status.GAME_STATUS_CHAPTER_SHOW:
                    ulong deltaTime = VARMAP_LevelMaster.GET_ELAPSED_TIME_MS() - startSceneTimestamp;
                    if(deltaTime >= GameFixedConfig.FADE_BLACK_TIMEOUT_LONG_MS && pendingChapterEndLoadScene)
                    {
                        pendingChapterEndLoadScene = false;
                        Tuple<Room, string> roomAndWaypoint = LevelOptionsClass.CHAPTER_TO_ROOM_AND_INIT_WP[VARMAP_LevelMaster.GET_CHAPTER_SHOW_NR()];
                        VARMAP_LevelMaster.LOAD_ROOM_AS_ACTION(roomAndWaypoint.Item1, -1, roomAndWaypoint.Item2, -1);
                    }
                    break;
                case Game_Status.GAME_STATUS_PLAY_ITEM_MENU:
                case Game_Status.GAME_STATUS_PLAY_MEMENTO:
                    if (keys.isKeyCycleReleased(KeyFunctions.KEYFUNC_INVENTORY))
                    {
                        VARMAP_LevelMaster.CHANGE_GAME_MODE(Game_Status.GAME_STATUS_PLAY, out _);
                    }
                    break;

                default:
                    break;
            }
        }

        private void OnDestroy()
        {
            if (_singleton == this)
            {
                _singleton = null;
                VARMAP_LevelMaster.UNREG_GAMESTATUS(_GameStatusChanged);
            }
        }


        private void Initializations()
        {
            _Player_List = new PlayableCharScript[(int)CharacterType.CHARACTER_TOTAL];
            _ItemDictionary = new Dictionary<GameItem, GameElementClass>(GameFixedConfig.MAX_POOLED_ITEMS);
            _Door_Dict = new(GameFixedConfig.MAX_SCENE_DOORS);
            _RaycastedItems = new(GameFixedConfig.MAX_RAYCASTED_ITEMS);
            _PrevRaycastedItems = new(GameFixedConfig.MAX_RAYCASTED_ITEMS);
            _RaycastedItemColliders = new RaycastHit2D[GameFixedConfig.MAX_RAYCASTED_ITEMS];
            _ItemColliderDictionary = new(GameFixedConfig.MAX_POOLED_ITEMS);


            _LayerOnlyPlayers = 0x1 << LayerMask.NameToLayer("PlayerLayer");
            _LayerPlayersAndItemsNPC = _LayerOnlyPlayers | (0x1 << LayerMask.NameToLayer("ItemLayer"));

            _playMouseArea = new Rect(0, 0, Screen.safeArea.width, Screen.safeArea.height * GameFixedConfig.GAME_ZONE_HEIGHT_PERCENT);

            _PendingCharInteractions = new PendingCharacterInteraction[(int)CharacterType.CHARACTER_TOTAL];
            _HoveredElem = LevelElemInfo.EMPTY;
            _HoveredPending = new(GameFixedConfig.MAX_RAYCASTED_ITEMS);

            itemMenuHoverable = new();

            somePlayerRegistered = false;
        }





        private void Update_Play(Game_Status gstatus, in MousePropertiesStruct mouse, in KeyStruct keys)
        {
            for(int i = 0; i < (int)CharacterType.CHARACTER_TOTAL; i++)
            {
                ref readonly PendingCharacterInteraction pending = ref _PendingCharInteractions[i];

                if(pending.ended)
                {
                    ExecutePlayerEndOfInteraction((CharacterType)i);
                }
            }

            UpdateMouseEvents(gstatus, in mouse, in keys);
        }

        private void UpdateHoverElements(in MousePropertiesStruct mouse)
        {
            Ray ray = mainCamera.ScreenPointToRay(new(mouse.posPixels.x,mouse.posPixels.y));
            int matches = Physics2D.RaycastNonAlloc(ray.origin, ray.direction, _RaycastedItemColliders, float.PositiveInfinity, _LayerPlayersAndItemsNPC);

            _HoveredPending.Clear();
            _RaycastedItems.Clear();

            if (_playMouseArea.Contains(mouse.posPixels))
            {
                for (int i = 0; i < matches; ++i)
                {
                    if (_ItemColliderDictionary.TryGetValue(_RaycastedItemColliders[i].collider, out IGameObjectHoverable hoverable))
                    {
                        _RaycastedItems.Add(hoverable);
                    }
                }


                /* Add Item menu selected element as one more */
                GameItem menuItemHovered = VARMAP_LevelMaster.GET_ITEM_MENU_HOVER();
                if (menuItemHovered != GameItem.ITEM_NONE)
                {
                    ref readonly ItemInfo itemInfo = ref ItemsInteractionsClass.GetItemInfo(menuItemHovered);
                    string labelName = ResourceDialogsClass.GetName(itemInfo.name);

                    itemMenuHoverable.SetHoverInfo(new LevelElemInfo(menuItemHovered, GameItemFamily.ITEM_FAMILY_TYPE_OBJECT, labelName, -1, 0, true));
                    _RaycastedItems.Add(itemMenuHoverable);
                }
            }

            /* Remain only items which are not common between previous and actual cycle  */
            /* This will make system forget about elements which are in continuous hover or absence of */
            _PrevRaycastedItems.SymmetricExceptWithNonAlloc(_RaycastedItems);

            /* If there is at least one difference, recalculate */
            if (_PrevRaycastedItems.Count > 0)
            {
                /* Actuals (+) Differences = Actuals (+) Previous */
                _PrevRaycastedItems.UnionWithNonAlloc(_RaycastedItems);

                foreach (IGameObjectHoverable hoverable in _PrevRaycastedItems)
                {
                    LevelElemInfo hoverableInfo = hoverable.GetHoverableLevelElemInfo();

                    /* Enter (or ReEnter) */
                    if (_RaycastedItems.Contains(hoverable))
                    {
                        GameElementOverService(in hoverableInfo, true);
                    }
                    /* Exit */
                    else
                    {
                        GameElementOverService(in hoverableInfo, false);
                    }
                }
            }

            /* Take actual ones, which will be used as previous */
            _PrevRaycastedItems.Clear();
            _PrevRaycastedItems.UnionWithNonAlloc(_RaycastedItems);
        }


        private void UpdateMouseEvents(Game_Status gstatus, in MousePropertiesStruct mouse, in KeyStruct keys)
        {
            if (_playMouseArea.Contains(mouse.posPixels))
            {
                UpdateCharItemMouseEvents(in mouse, in keys);
            }
        }
        
        private void GameElementOverService(in LevelElemInfo info, bool enableMask)
        {
            bool changed = false;

            /* Add/Remove and update */
            if (info.active & enableMask)
            {
                _ = _HoveredPending.Add(info);
            }
            else
            {
                if ((_HoveredElem.family == info.family) && (_HoveredElem.item == info.item))
                {
                    _HoveredElem = LevelElemInfo.EMPTY;
                    changed = true;
                }
            }

            foreach (LevelElemInfo iteratedInfo in _HoveredPending)
            {
                if ((iteratedInfo.family > GameItemFamily.ITEM_FAMILY_TYPE_NONE) &&
                    (
                        (_HoveredElem.family < iteratedInfo.family) ||
                        (_HoveredElem.family == iteratedInfo.family) && (_HoveredElem.hoverPriority < iteratedInfo.hoverPriority)
                    )
                   )
                {
                    _HoveredElem = iteratedInfo;
                    changed = true;
                }
            }

            if (changed)
            {
                bool activate;
                LevelElemLabelInfo newLabel;

                if (_HoveredElem.item != GameItem.ITEM_NONE)
                {
                    string name = _HoveredElem.name;
                    activate = true;
                    newLabel = new(name, _HoveredElem.family);
                }
                else
                {
                    activate = false;
                    newLabel = LevelElemLabelInfo.EMPTY;
                }
                 

                VARMAP_LevelMaster.LABEL_ELEM_HOVER(activate, in newLabel);
            }
        }

        

        private void UpdateCharItemMouseEvents(in MousePropertiesStruct mouse, in KeyStruct keys)
        {
            GameItem chosenItem = VARMAP_LevelMaster.GET_PICKABLE_ITEM_CHOSEN();
            CharacterType playerSelected = VARMAP_LevelMaster.GET_PLAYER_SELECTED();

            bool mapActive = VARMAP_LevelMaster.GET_MAP_ACTIVE();

            
            /* If no items menu or just a menu opened */
            if (keys.isKeyCycleReleased(KeyFunctions.KEYFUNC_INVENTORY) && !mapActive)
            {
                if ((chosenItem == GameItem.ITEM_NONE) && (playerSelected != CharacterType.CHARACTER_NONE))
                {
                    VARMAP_LevelMaster.CHANGE_GAME_MODE(Game_Status.GAME_STATUS_PLAY_ITEM_MENU, out _);
                }
                else
                {
                    VARMAP_LevelMaster.CANCEL_PICKABLE_ITEM();
                }
            }
            /* Fast track */
            else if (keys.isKeyCyclePressed(KeyFunctions.KEYFUNC_DOUBLETAP) &&
                     (_HoveredElem.family is GameItemFamily.ITEM_FAMILY_TYPE_DOOR or GameItemFamily.ITEM_FAMILY_TYPE_MAP_POINT))
            {
                ref PendingCharacterInteraction pendingInter =
                    ref _PendingCharInteractions[(int)playerSelected];
                
                ref readonly InteractionUsage pendingUsage = ref _PendingCharInteractions[(int)playerSelected].usage;
                
                if (pendingInter.ended || (pendingUsage.type != ItemInteractionType.INTERACTION_CROSS_DOOR) || (!pendingInter.fastCrossAvailable)) return;
                
                CrossDoor(pendingUsage.itemDest);
                pendingInter.pending = false;
            }
            else if (keys.isKeyCycleReleased(KeyFunctions.KEYFUNC_SELECT))
            {
                bool isPlayerMovement = false;
                bool isInteractionWithHoveredItem = false;

                /* If there is a hovered element, interact with it */
                if (_HoveredElem.family != GameItemFamily.ITEM_FAMILY_TYPE_NONE)
                {
                    if(ResourceDialogsAtlasClass.IsItemCharacter(_HoveredElem.item, out CharacterType selectedChar))
                    {
                        if((_HoveredElem.family == GameItemFamily.ITEM_FAMILY_TYPE_PLAYER) && (chosenItem == GameItem.ITEM_NONE) && (playerSelected == selectedChar))
                        {
                            isPlayerMovement = true;
                        }
                        else
                        {
                            isInteractionWithHoveredItem = true;
                        }
                    }
                    else
                    {
                        isInteractionWithHoveredItem = true;
                    }
                }
                /* Selected player or item */
                else if (playerSelected != CharacterType.CHARACTER_NONE)
                {
                    isPlayerMovement = true;
                }

                if(isInteractionWithHoveredItem)
                {
                    CheckInteractionWithHoveredItem(playerSelected, chosenItem, in _HoveredElem);
                }
                else if (isPlayerMovement)
                {
                    CheckPlayerMovementOrder(in mouse, playerSelected);
                }
            }
            else
            {
                /**/
            }
        }

        private void CheckInteractionWithHoveredItem(CharacterType playerSelected, GameItem chosenItem, in LevelElemInfo hovered)
        {
            InteractionUsage usage = default;
            bool accepted = false;
            bool fastCrossAvailable = false;

            switch (hovered.family)
            {
                case GameItemFamily.ITEM_FAMILY_TYPE_PLAYER:
                    if ((chosenItem != GameItem.ITEM_NONE) && (playerSelected != CharacterType.CHARACTER_NONE))
                    {
                        accepted = InteractWithItem(playerSelected, chosenItem, ref usage, in hovered);
                    }
                    else
                    {
                        /* Item to Character "Dict" */
                        if(ResourceDialogsAtlasClass.IsItemCharacter(hovered.item, out CharacterType selectedChar))
                        {
                            VARMAP_LevelMaster.SET_PLAYER_SELECTED(selectedChar);
                        }
                        
                        VARMAP_LevelMaster.CANCEL_PICKABLE_ITEM();
                    }
                    break;

                case GameItemFamily.ITEM_FAMILY_TYPE_OBJECT:
                case GameItemFamily.ITEM_FAMILY_TYPE_NPC:
                    accepted = InteractWithItem(playerSelected, chosenItem, ref usage, in hovered);
                    break;


                case GameItemFamily.ITEM_FAMILY_TYPE_DOOR:
                case GameItemFamily.ITEM_FAMILY_TYPE_MAP_POINT:
                    accepted = InteractWithDoor(playerSelected, ref usage, in hovered);
                    fastCrossAvailable = CheckFastCross(in usage, hovered.waypoint);
                    fastCrossAvailable &= accepted;
                    break;

            }

            if (accepted)
            {
                _PendingCharInteractions[(int)playerSelected] = new PendingCharacterInteraction(in usage, fastCrossAvailable);
            }
        }


        private bool InteractWithItem(CharacterType playerSelected,GameItem chosenItem, ref InteractionUsage usage, in LevelElemInfo hovered)
        {
            bool accepted = false;

            if (playerSelected != CharacterType.CHARACTER_NONE)
            {
                if (chosenItem == GameItem.ITEM_NONE)
                {
                    UserInputInteraction userInteraction = VARMAP_LevelMaster.GET_USER_INPUT_INTERACTION();

                    switch (userInteraction)
                    {
                        case UserInputInteraction.INPUT_INTERACTION_TAKE:
                            usage = InteractionUsage.CreateTakeItem(playerSelected, hovered.item, hovered.waypoint);
                            break;
                        case UserInputInteraction.INPUT_INTERACTION_TALK:
                            usage = InteractionUsage.CreateTalkItem(playerSelected, hovered.item, hovered.waypoint);
                            break;
                        default:
                            usage = InteractionUsage.CreateObserveItem(playerSelected, hovered.item, hovered.waypoint);
                            break;
                    }
                }
                else
                {
                    usage = InteractionUsage.CreateUseItemWithItem(playerSelected, chosenItem,
                        hovered.item, hovered.waypoint);
                }

                VARMAP_LevelMaster.PEEK_ITEM(in usage, out InteractionUsageOutcome outcome);

                int proposedWaypointIndex = GetWaypointIndexFromTag(playerSelected, outcome.waypointTag, usage.destWaypoint_index);

                int furthestWaypointIndex = CheckFurthestReachableWaypoint(playerSelected, proposedWaypointIndex);

              
                /* If path is shorter than expected, convert into single move operation */
                if (furthestWaypointIndex != proposedWaypointIndex)
                {
                    usage = InteractionUsage.CreatePlayerMove(playerSelected, furthestWaypointIndex);
                }

                VARMAP_LevelMaster.MOVE_ITEM_TO_WAYPOINT(ResourceDialogsAtlasClass.GetItemForCharacter(playerSelected), furthestWaypointIndex, out accepted);
            }

            return accepted;
        }

        private bool InteractWithDoor(CharacterType playerSelected, ref InteractionUsage usage, in LevelElemInfo hovered)
        {
            bool accepted = false;

            if (playerSelected != CharacterType.CHARACTER_NONE)
            {
                usage = InteractionUsage.CreateCrossDoor(playerSelected, hovered.item, hovered.waypoint);

                VARMAP_LevelMaster.PEEK_ITEM(in usage, out InteractionUsageOutcome outcome);

                int proposedWaypointIndex = GetWaypointIndexFromTag(playerSelected, outcome.waypointTag, usage.destWaypoint_index);

                int furthestWaypoint = CheckFurthestReachableWaypoint(playerSelected, proposedWaypointIndex);

                /* Convert in simple move if something forbids reaching final waypoint */
                if (furthestWaypoint != proposedWaypointIndex)
                {
                    usage = InteractionUsage.CreatePlayerMove(playerSelected, furthestWaypoint);
                }

                VARMAP_LevelMaster.MOVE_ITEM_TO_WAYPOINT(ResourceDialogsAtlasClass.GetItemForCharacter(playerSelected), furthestWaypoint, out accepted);
                VARMAP_LevelMaster.CANCEL_PICKABLE_ITEM();
            }

            return accepted;
        }

        private void CheckPlayerMovementOrder(in MousePropertiesStruct mouse, CharacterType selectedCharacter)
        {
            GetNearestWP(mouse.pos1, GameFixedConfig.DISTANCE_MOUSE_FURTHEST_WP, out int candidate_index, out Vector2 candidate_pos);

            if (candidate_index >= 0)
            {
                int furthestWaypoint = CheckFurthestReachableWaypoint(selectedCharacter, candidate_index);
                InteractionUsage usage = InteractionUsage.CreatePlayerMove(selectedCharacter, furthestWaypoint);

                VARMAP_LevelMaster.MOVE_ITEM_TO_WAYPOINT(ResourceDialogsAtlasClass.GetItemForCharacter(selectedCharacter), furthestWaypoint, out bool accepted);
                if (accepted)
                {
                    _PendingCharInteractions[(int)selectedCharacter] = new PendingCharacterInteraction(in usage, false);
                }
            }
        }

        private void ExecutePlayerEndOfInteraction(CharacterType character)
        {
            ref PendingCharacterInteraction charPendingAction = ref _PendingCharInteractions[(int)character];
            ref readonly InteractionUsage usage = ref charPendingAction.usage;

            /* Now interact if buffered */
            if (charPendingAction.pending)
            {
                WaypointInfo wpinfo = _WP_Info_List[_Player_List[(int)character].Waypoint];
                ReadOnlySpan<UnchainConditions> actionWhenCross = wpinfo.ActionOnStepConditions;

                VARMAP_LevelMaster.TRY_UNCHAIN_CONDITION(actionWhenCross, false, out _, out bool somePerformed, out _);

                if ((!(somePerformed && wpinfo.StopCharacterOnAction)) && (usage.type != ItemInteractionType.INTERACTION_MOVE))
                {
                    /* Check if it is available and is still in original position */
                    bool validTransaction = IsItemAvailable(usage.itemDest);
                    validTransaction &= _ItemDictionary[usage.itemDest].ExposedWaypoint == usage.destWaypoint_index;

                    if (validTransaction)
                    {
                        /* Use Item is also Take Item */
                        VARMAP_LevelMaster.USE_ITEM(in usage, out InteractionUsageOutcome outcome);

                        if ((usage.type == ItemInteractionType.INTERACTION_CROSS_DOOR) && (!outcome.ok))
                        {
                            /* May sound strange, if no special conditions, door can be crossed */
                            CrossDoor(usage.itemDest);
                        }

                        VARMAP_LevelMaster.CANCEL_PICKABLE_ITEM();
                    }
                }
            }

            /* Pending and ended no more */
            charPendingAction.pending = false;
            charPendingAction.ended = false;
        }

        private int CheckFurthestReachableWaypoint(CharacterType playerSource, int destWaypointIndex)
        {
            int waypointSrc = _Player_List[(int)playerSource].Waypoint;
            int waypointDst = destWaypointIndex;
            int iteratedWaypoint = waypointSrc;
            int furthestIndex = waypointSrc;

            while (iteratedWaypoint != waypointDst)
            {
                WaypointInfo wpInfo = _WP_Info_List[iteratedWaypoint];

                VARMAP_LevelMaster.TRY_UNCHAIN_CONDITION(wpInfo.ActionOnStepConditions, true, out _, out bool somePerformed, out _);

                /* Make possible to scape backwards from an action triggered waypoint */
                if (somePerformed && wpInfo.StopCharacterOnAction && (iteratedWaypoint != waypointSrc)) break;
                
                /* Point to next Waypoint */
                iteratedWaypoint = _WP_Info_List[iteratedWaypoint].Solution.TravelTo[waypointDst];

                if (iteratedWaypoint != -1)
                {
                    wpInfo = _WP_Info_List[iteratedWaypoint];

                    VARMAP_LevelMaster.TRY_UNCHAIN_CONDITION(wpInfo.CrossingConditions, true, out bool empty, out _, out bool occurred);
                    occurred |= empty;


                    if (occurred)
                    {
                        furthestIndex = iteratedWaypoint;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }

            return furthestIndex;
        }

        private static bool CheckFastCross(in InteractionUsage usage, int doorWaypoint)
        {
            if (usage.destWaypoint_index != doorWaypoint) return false;
            
            VARMAP_LevelMaster.PEEK_ITEM(in usage, out InteractionUsageOutcome outcome);

            /* Doors work upside down. If no outcome, it means they can be crossed as have no attached actions */
            return !outcome.ok;
        }

        private void PlayerEntryWalk()
        {
            GameEventCombi eventCombi = new GameEventCombi(GameEvent.EVENT_MASTER_CHANGE_ROOM, false);
            ReadOnlySpan<GameEventCombi> stackCombi = MemoryMarshal.CreateReadOnlySpan(ref eventCombi, 1);

            VARMAP_LevelMaster.IS_EVENT_COMBI_OCCURRED(stackCombi, out bool occurred);

            if(occurred)
            {
                Room room = VARMAP_LevelMaster.GET_ACTUAL_ROOM();

                for (int i=0; i < _Player_List.Length; ++i)
                {
                    if (!_Player_List[i]) continue;
                    
                    ReadOnlySpan<InitialWalkInfo> walkInfos = LevelOptionsClass.GetInitialWalkInfo(room);

                    foreach (InitialWalkInfo walkInfo in walkInfos)
                    {
                        if ((walkInfo.waypointFrom == _WP_Info_List[_Player_List[i].Waypoint].Tag)&&(walkInfo.waypointFrom != walkInfo.waypointTo))
                        {
                            int wpTo = WaypointInfo.SearchWaypointIndexFromTag(_WP_Info_List, walkInfo.waypointTo);

                            if (wpTo == -1)
                            {
                                Debug.LogError($"Waypoint tag {walkInfo.waypointTo} mentioned in a walkInfo (initial walk) not found in room");
                                continue;
                            }

                            InteractionUsage usage = InteractionUsage.CreatePlayerMove((CharacterType)i, wpTo);

                            VARMAP_LevelMaster.MOVE_ITEM_TO_WAYPOINT(ResourceDialogsAtlasClass.GetItemForCharacter(_Player_List[i].CharType), wpTo, out bool accepted);
                            if (accepted)
                            {
                                _PendingCharInteractions[i] = new PendingCharacterInteraction(in usage, false);
                            }
                            break;
                        }
                    }
                }
                
            }
        }

        private void CrossDoor(GameItem doorItem)
        {
            DoorInfo doorInfo = _Door_Dict[doorItem];

            WaypointIdTupleStruct waypointIdTuple = new(WaypointIDTupleType.WAYPOINT_ID_TUPLE_TAG, doorInfo.waypointLeadTo, -1);

            for (int i = 0; i < (int)CharacterType.CHARACTER_TOTAL; ++i)
            {
                VARMAP_LevelMaster.SET_ELEM_PLAYER_ACTUAL_WAYPOINT(i, in waypointIdTuple);
            }
            VARMAP_LevelMaster.CANCEL_PICKABLE_ITEM();
            VARMAP_LevelMaster.SET_PLAYER_SELECTED(CharacterType.CHARACTER_NONE);

            crossingDoor = true;

            VARMAP_LevelMaster.LOAD_ROOM(doorInfo.roomLeadTo, false, out _);
        }

        private void ClearHovered()
        {
            _PrevRaycastedItems.Clear();
            _RaycastedItems.Clear();
            _HoveredPending.Clear();
            _HoveredElem = LevelElemInfo.EMPTY;
            GameElementOverService(in LevelElemInfo.EMPTY, false);
        }
        private bool IsItemAvailable(GameItem item)
        {
            bool available;
            bool found = _ItemDictionary.TryGetValue(item, out GameElementClass itemInstance);

            if (found)
            {
                available = itemInstance.IsAvailable;
            }
            else
            {
                available = false;
            }

            return available;
        }

        private int GetWaypointIndexFromTag(CharacterType actualCharacter, string waypointTag, int defaultIndex)
        {
            int retVal;

            if(waypointTag == string.Empty)
            {
                retVal = defaultIndex;
            }
            else if(waypointTag == "_self")
            {
                retVal = _Player_List[(int)actualCharacter].Waypoint;
            }
            else
            {
                retVal = WaypointInfo.SearchWaypointIndexFromTag(_WP_Info_List, waypointTag);
            }

            return retVal;
        }

        private void _GameStatusChanged(ChangedEventType evtype, in Game_Status oldval, in Game_Status newval)
        {
            _ = evtype;

            if (newval == oldval) return;
            
            ClearHovered();
            
            switch (newval)
            {
                case Game_Status.GAME_STATUS_CHANGING_ROOM:
                    Array.Clear(_Player_List, 0, _Player_List.Length);
                    _ItemDictionary.Clear();
                    _Door_Dict.Clear();
                    Array.Clear(_RaycastedItemColliders, 0, _RaycastedItemColliders.Length);
                    _ItemColliderDictionary.Clear();
                    somePlayerRegistered = false;

                    Array.Clear(_PendingCharInteractions, 0, _PendingCharInteractions.Length);
                    
                    VARMAP_LevelMaster.CANCEL_PICKABLE_ITEM();
                    VARMAP_LevelMaster.LABEL_ELEM_HOVER(false, in LevelElemLabelInfo.EMPTY);

                    _WP_Info_List = null;
                    break;
                case Game_Status.GAME_STATUS_LOADING:
                    StartCoroutine(LoadCoroutine());
                    break;

                case Game_Status.GAME_STATUS_PLAY:
                    /* Player entry */
                    if(oldval == Game_Status.GAME_STATUS_LOADING)
                    {
                        PlayerEntryWalk();
                    }
                    break;

                case Game_Status.GAME_STATUS_CHAPTER_SHOW:
                    startSceneTimestamp = VARMAP_LevelMaster.GET_ELAPSED_TIME_MS();
                    pendingChapterEndLoadScene = true;
                    break;

                default:
                    break;
            }
        }
    }
}

