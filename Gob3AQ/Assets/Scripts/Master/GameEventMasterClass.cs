using Gob3AQ.Brain.CustomFunctions;
using Gob3AQ.Brain.ItemsInteraction;
using Gob3AQ.Brain.LevelOptions;
using Gob3AQ.FixedConfig;
using Gob3AQ.ResourceAtlas;
using Gob3AQ.VARMAP.GameEventMaster;
using Gob3AQ.VARMAP.Types;
using Gob3AQ.Waypoint.Network;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Gob3AQ.GameEventMaster
{

#if UNITY_INCLUDE_TESTS
    public partial class GameEventMasterClass : MonoBehaviour
#else
    public class GameEventMasterClass : MonoBehaviour
#endif
    {
        private struct ActionOrder
        {
            public GameAction action;
            public Action callback;
            public bool performedAndWaiting;

            public ActionOrder(GameAction action, Action callback)
            {
                this.action = action;
                this.callback = callback;
                performedAndWaiting = false;
            }
        }

        private struct DelayedActionOrder
        {
            public ActionOrder actionOrder;
            public long remaining_ms;

            public DelayedActionOrder(ActionOrder actionOrder, int delay_ms)
            {
                this.actionOrder = actionOrder;
                remaining_ms = delay_ms;
            }
        }

        private static GameEventMasterClass _singleton;

        /// <summary>
        /// Events which were modified on last cycle
        /// </summary>
        private HashSet<GameEvent> _bufferedEvents;
        /// <summary>
        /// Entries to remove after processing (auxiliar)
        /// </summary>
        private HashSet<UnchainConditions> _removePendingHash;
        /// <summary>
        /// Keys to remove after processing (auxiliar)
        /// </summary>
        private HashSet<GameEvent> _removePendingKey;
        /// <summary>
        /// Unchain conditions which need to be reviewed on each Scene load
        /// </summary>
        private HashSet<UnchainConditions> _itemRelatedUnchainers;
        /// <summary>
        /// Compound conditions of whole game which are still pending and items of this scene
        /// </summary>
        private Dictionary<GameEvent, HashSet<UnchainConditions>> _pendingUnchainDict;
        /// <summary>
        /// Reverse dictionary of pending unchainers to their needed events
        /// </summary>
        private Dictionary<UnchainConditions, HashSet<GameEvent>> _reversePendingUnchainDict;
        /// <summary>
        /// Timestamp for periodic background tasks execution
        /// </summary>
        private ulong _bckgActionsTimestamp;
        private ulong _prevTimestamp;
        private ulong _waitActionTimestamp;
        private List<ActionOrder> _pendingActions;
        private List<DelayedActionOrder> _pendingDelayedActions; 
        private NotifyAction _actionEndedFlag;
        private NotifyAction _actionExpectedFlag;
        private MementoStatus[] _mementoStatusArray;
        private MementoStatus[] _mementoParentStatusArray;
        private IReadOnlyList<WaypointInfo> _WP_Info;

        


        public static void GetMementosStatusService(out ReadOnlySpan<MementoStatus> statusSpan, out ReadOnlySpan<MementoStatus> parentStatusSpan)
        {
            statusSpan = Array.Empty<MementoStatus>();
            parentStatusSpan = Array.Empty<MementoStatus>();

            if (!_singleton) return;

            statusSpan = _singleton._mementoStatusArray;
            parentStatusSpan = _singleton._mementoParentStatusArray;

            Array.Clear(_singleton._mementoParentStatusArray, 0, _singleton._mementoParentStatusArray.Length);            

            for (Memento memento = 0; memento < Memento.MEMENTO_TOTAL; ++memento)
            {
                GetArrayIndexAndPos((int)memento, out int arraypos, out int elembit);
                ref readonly MultiBitFieldStruct mbfs = ref VARMAP_GameEventMaster.GET_ELEM_UNLOCKED_MEMENTO(arraypos);
                bool occurred = mbfs.GetIndividualBool(elembit);

                ref readonly MementoInfo memInfo = ref ItemsInteractionsClass.GetMementoInfo(memento);
                GetArrayIndexAndPos((int)memInfo.parent, out arraypos, out elembit);

                mbfs = ref VARMAP_GameEventMaster.GET_ELEM_UNWATCHED_PARENT_MEMENTO(arraypos);
                bool unwatched = mbfs.GetIndividualBool(elembit);

                bool completed = occurred & memInfo.final;

                _singleton._mementoStatusArray[(int)memento] = new MementoStatus(occurred, completed, unwatched);

                ref MementoStatus parentVal = ref _singleton._mementoParentStatusArray[(int)memInfo.parent];

                parentVal = new MementoStatus(parentVal.unlocked | occurred, parentVal.completed | completed, parentVal.unwatched | unwatched);
            }
        }


        public static void IsEventCombiOccurredService(ReadOnlySpan<GameEventCombi> combi, out bool occurred)
        {
            occurred = true;

            if (combi[0].eventType != GameEvent.EVENT_NONE)
            {
                for (int i = 0; i < combi.Length && occurred; i++)
                {
                    IsEventOccurred(combi[i].eventType, out bool evOccurred);
                    evOccurred ^= combi[i].eventNOT; // If condition is NOT, invert result
                    occurred &= evOccurred;
                }
            }
        }

        public static void TryUnchainConditionService(ReadOnlySpan<UnchainConditions> condition, bool onlyPeek, out bool empty, out bool somePerformed, out bool allPerformed)
        {
            somePerformed = false;
            allPerformed = false;
            empty = true;

            if(condition.Length == 0) return;
            if (condition[0] == UnchainConditions.UNCHAIN_NONE) return;
            if (!_singleton) return;

            allPerformed = true;
            empty = false;

            for (int i = 0; i < condition.Length; ++i)
            {
                ref readonly UnchainInfo unchainInfo = ref ItemsInteractionsClass.GetUnchainInfo(condition[i]);
                bool accepted = _singleton.TryUnchainAction(in unchainInfo, onlyPeek);
                somePerformed |= accepted;
                allPerformed &= accepted;
            }
        }

        public static void CommitEventService(ReadOnlySpan<GameEventCombi> combi)
        {
            if (_singleton != null)
            {
                ReadOnlySpan<MultiBitFieldStruct> events_in = VARMAP_GameEventMaster.GET_SHADOW_ARRAY_EVENTS_OCCURRED();
                Span<MultiBitFieldStruct> events_out = stackalloc MultiBitFieldStruct[events_in.Length];
                events_in.CopyTo(events_out);
                bool somethingChanged = false;

                for (int i = 0; i < combi.Length; ++i)
                {
                    ref readonly GameEventCombi combiInfo = ref combi[i];

                    if (combiInfo.eventType != GameEvent.EVENT_NONE)
                    {
                        int evIndex = (int)combiInfo.eventType;

                        /* Set in VARMAP */
                        GetArrayIndexAndPos(evIndex, out int arraypos, out int elembit);

                        ref MultiBitFieldStruct mbfs = ref events_out[arraypos];

                        bool prevValue = mbfs.GetIndividualBool(elembit);
                        bool newValue = !combiInfo.eventNOT;

                        mbfs.SetIndividualBool(elembit, newValue);

                        if (newValue != prevValue)
                        {
                            _singleton._bufferedEvents.Add(combiInfo.eventType);
                            somethingChanged = true;
                        }
                    }
                }

                if (somethingChanged)
                {
                    VARMAP_GameEventMaster.SET_ARRAY_EVENTS_OCCURRED(events_out);
                    BusyState busyState = VARMAP_GameEventMaster.GET_SHADOW_BUSY_STATE();
                    busyState = UpdateBusyState(busyState, true, false);
                    VARMAP_GameEventMaster.SET_BUSY_STATE(busyState);
                }
            }
        }

        public static void MementoParentWatchedService(MementoParent mementoParent)
        {
            GetArrayIndexAndPos((int)mementoParent, out int arraypos, out int elembit);
            MultiBitFieldStruct mbfs = VARMAP_GameEventMaster.GET_SHADOW_ELEM_UNWATCHED_PARENT_MEMENTO(arraypos);
            bool prevValue = mbfs.GetIndividualBool(elembit);
            mbfs.SetIndividualBool(elembit, false);

            if (prevValue)
            {
                VARMAP_GameEventMaster.SET_ELEM_UNWATCHED_PARENT_MEMENTO(arraypos, in mbfs);
                BusyState busyState = VARMAP_GameEventMaster.GET_SHADOW_BUSY_STATE();
                busyState = UpdateBusyState(busyState, true, false);
                VARMAP_GameEventMaster.SET_BUSY_STATE(busyState);
            }
        }


        private static void CommitMementoService(Memento memento)
        {
            GetArrayIndexAndPos((int)memento, out int arraypos, out int elembit);
            MultiBitFieldStruct mbfs = VARMAP_GameEventMaster.GET_SHADOW_ELEM_UNLOCKED_MEMENTO(arraypos);
            bool prevValue = mbfs.GetIndividualBool(elembit);
            mbfs.SetIndividualBool(elembit, true);

            if (!prevValue)
            {
                VARMAP_GameEventMaster.SET_ELEM_UNLOCKED_MEMENTO(arraypos, in mbfs);

                ref readonly MementoInfo memInfo = ref ItemsInteractionsClass.GetMementoInfo(memento);
                GetArrayIndexAndPos((int)memInfo.parent, out arraypos, out elembit);

                mbfs = VARMAP_GameEventMaster.GET_SHADOW_ELEM_UNWATCHED_PARENT_MEMENTO(arraypos);
                mbfs.SetIndividualBool(elembit, true);

                VARMAP_GameEventMaster.SET_ELEM_UNWATCHED_PARENT_MEMENTO(arraypos, in mbfs);

                BusyState busyState = VARMAP_GameEventMaster.GET_SHADOW_BUSY_STATE();
                busyState = UpdateBusyState(busyState, true, false);
                VARMAP_GameEventMaster.SET_BUSY_STATE(busyState);

                VARMAP_GameEventMaster.SHOW_PUSH_NOTIFICATION(DialogPhrase.PHRASE_PUSH_OBTAIN_MEMENTO, PushNotificationType.PUSH_NOTIFICATION_EARN_MEMENTO);

                if(memInfo.final)
                {
                    VARMAP_GameEventMaster.SHOW_PUSH_NOTIFICATION(DialogPhrase.PHRASE_PUSH_COMPLETE_MEMENTO, PushNotificationType.PUSH_NOTIFICATION_COMPLETE_MEMENTO);
                }
            }
        }

        public static void PerformActionService(ReadOnlySpan<GameAction> actions, Action callback)
        {
            if (!_singleton) return;

            bool somethingAdded = false;

            for (int i=0; i < actions.Length; ++i)
            {
                if (actions[i] != GameAction.ACTION_NONE)
                {
                    var usedCallback =
                        /* Only execute callback on last action, to avoid multiple calls when there are more than one action */
                        i < (actions.Length - 1) ? null : callback;

                    somethingAdded = true;

                    _singleton._pendingActions.Add(new ActionOrder(actions[i], usedCallback));
                }
            }

            if (somethingAdded)
            {
                BusyState busyState = VARMAP_GameEventMaster.GET_SHADOW_BUSY_STATE();
                busyState = UpdateBusyState(busyState, false, true);
                VARMAP_GameEventMaster.SET_BUSY_STATE(busyState);
            }
        }

        public static void NotifyEndedActionService(NotifyAction notify)
        {
            if(_singleton)
            {
                _singleton._actionEndedFlag |= notify;
            }
        }

        public static void ExecuteExitRoomCondsService(Room room)
        {
            if (!_singleton) return;
            
            if (room == Room.ROOM_NONE) return;
            
            ref readonly RoomInfo roomInfo = ref ResourceAtlasClass.GetRoomInfo(room);

            foreach (UnchainConditions unchainConditions in roomInfo.exitConditions)
            {
                ref readonly UnchainInfo unchainInfo = ref ItemsInteractionsClass.GetUnchainInfo(unchainConditions);
                _singleton.TryUnchainAction(in unchainInfo, false);
            }
        }


        /// <summary>
        /// Based on 64 bit bitfield, gets decomposition of array element and bit position
        /// </summary>
        /// <param name="index">total index [0, ARRAY_TOTAL*64)</param>
        /// <param name="arrayIndex">index/64 operation</param>
        /// <param name="bitPos">index % 64 operation</param>
        private static void GetArrayIndexAndPos(int index, out int arrayIndex, out int bitPos)
        {
            arrayIndex = index >> 6;
            bitPos = index & 0x3F;
        }

        private static void IsEventOccurred(GameEvent ev, out bool occurred)
        {
            int evIndex = (int)ev;

            GetArrayIndexAndPos(evIndex, out int arraypos, out int itembit);

            ref readonly MultiBitFieldStruct mbfs = ref VARMAP_GameEventMaster.GET_ELEM_EVENTS_OCCURRED(arraypos);

            occurred = mbfs.GetIndividualBool(itembit);
        }

        private static BusyState UpdateBusyState(BusyState actualState, bool newEvents, bool newActions)
        {
            BusyState retState = actualState;

            retState |= newEvents ? BusyState.GAME_PROCESSING_EVENTS : BusyState.GAME_NOT_BUSY;
            retState |= newActions ? BusyState.GAME_PROCESSING_ACTIONS : BusyState.GAME_NOT_BUSY;

            return retState;
        }

        private void Awake()
        {
            if (_singleton)
            {
                Destroy(this);
                return;
            }
            else
            {
                _singleton = this;

                _pendingUnchainDict = new(GameFixedConfig.MAX_PENDING_UNCHAINERS);
                _reversePendingUnchainDict = new(GameFixedConfig.MAX_PENDING_UNCHAINERS);

                _removePendingKey = new HashSet<GameEvent>(GameFixedConfig.MAX_PENDING_UNCHAINERS);
                _removePendingHash = new HashSet<UnchainConditions>(GameFixedConfig.MAX_PENDING_UNCHAINERS);

                _bufferedEvents = new(GameFixedConfig.MAX_BUFFERED_EVENTS);

                _itemRelatedUnchainers = new(GameFixedConfig.MAX_PENDING_UNCHAINERS);
                _pendingActions = new(GameFixedConfig.MAX_BUFFERED_EVENTS);
                _pendingDelayedActions = new(GameFixedConfig.MAX_BUFFERED_EVENTS);

                _actionEndedFlag = NotifyAction.NOTIFY_NONE;
                _actionExpectedFlag = NotifyAction.NOTIFY_NONE;

                _mementoStatusArray = new MementoStatus[(int)Memento.MEMENTO_TOTAL];
                _mementoParentStatusArray = new MementoStatus[(int)MementoParent.MEMENTO_PARENT_TOTAL];
            }
        }

        private void Start()
        {
            if (!_singleton) return;
            
            VARMAP_GameEventMaster.REG_GAMESTATUS(_GameStatusChanged);
            Room room = VARMAP_GameEventMaster.GET_ACTUAL_ROOM();
            StartCoroutine(Initial_Loading_Task_Coroutine());
        }

        /* This module is executed just after GameMaster (which will not interfere by services or variable with this module) */
        /* Therefore here in Update are processed changed events from last cycle (which is desirable scenario) */
        private void Update()
        {
            ulong timestamp;
            bool processingEvents;
            bool processingActions;
            BusyState prevBusyState;
            BusyState actualBusyState;

            timestamp = VARMAP_GameEventMaster.GET_ELAPSED_TIME_MS();

            ExecuteBackgroundActions(timestamp);

            processingEvents = _bufferedEvents.Count != 0;

            prevBusyState = VARMAP_GameEventMaster.GET_SHADOW_BUSY_STATE();
            actualBusyState = BusyState.GAME_NOT_BUSY;

            ProcessPendingEvents(ref processingEvents);
            processingActions = ProcessPendingActions(timestamp);

            actualBusyState = UpdateBusyState(actualBusyState, processingEvents, processingActions);

            if (prevBusyState != actualBusyState)
            {
                VARMAP_GameEventMaster.SET_BUSY_STATE(actualBusyState);
            }

            _prevTimestamp = timestamp;
        }


        void OnDestroy()
        {
            if (_singleton == this)
            {
                _singleton = null;
                VARMAP_GameEventMaster.UNREG_GAMESTATUS(_GameStatusChanged);
            }
        }

        private IEnumerator Initial_Loading_Task_Coroutine()
        {
            bool completed = false;
            int unchainer_index = 0;


            while (!completed)
            {
                yield return ResourceAtlasClass.WaitForNextFrame;
                VARMAP_GameEventMaster.IS_MODULE_LOADED(GameModules.MODULE_ItemMaster, out completed);
            }

            completed = false;

            while (!completed)
            {
                yield return ResourceAtlasClass.WaitForNextFrame;
                VARMAP_GameEventMaster.IS_MODULE_LOADED(GameModules.MODULE_GameMenu, out completed);
            }

            completed = false;

            while (!completed)
            {
                completed = Initial_Loading_Task_Cycle(unchainer_index);
                ++unchainer_index;
            }

            VARMAP_GameEventMaster.MODULE_LOADING_COMPLETED(GameModules.MODULE_GameEventMaster);
        }

        private bool Initial_Loading_Task_Cycle(int index)
        {
            bool ended;

            /* Retrieve all Unchainers */
            GameEventCombi eventCombi = new GameEventCombi(GameEvent.EVENT_NONE, false);
            Span<GameEventCombi> ignoreIfCondition = MemoryMarshal.CreateSpan(ref eventCombi, 1);

            if (index < (int)UnchainConditions.UNCHAIN_TOTAL)
            {
                UnchainConditions unchainer = (UnchainConditions)index;
                ref readonly UnchainInfo unchainer_info = ref ItemsInteractionsClass.GetUnchainInfo(unchainer);
                bool pending;

                /* Check if ignoreif condition comply (NONE means never ignore) */
                if (unchainer_info.onlyByRequest)
                {
                    pending = false;
                }
                else if (unchainer_info.ignoreif.eventType != GameEvent.EVENT_NONE)
                {
                    ignoreIfCondition[0] = unchainer_info.ignoreif;
                    IsEventCombiOccurredService(ignoreIfCondition, out bool occurred);

                    pending = !occurred;
                }
                else
                {
                    pending = true;
                }

                if (pending)
                {
                    /* In case this points to an item, check if item is involved in room */
                    if (!unchainer_info.isOneShot)
                    {
                        /* Store for Scene Load (not in initial load) */
                        _itemRelatedUnchainers.Add(unchainer);
                    }
                    else
                    {
                        AddUnchainerEventsToPending(unchainer, in unchainer_info);
                    }
                }

                ended = false;
            }
            else
            {
                ended = true;
            }

            return ended;
        }

        

        private IEnumerator Scene_Loading_Task_Coroutine(Room room)
        {
            bool completed = false;

            while (!completed)
            {
                yield return ResourceAtlasClass.WaitForNextFrame;
                VARMAP_GameEventMaster.IS_MODULE_LOADED(GameModules.MODULE_ItemMaster, out completed);
            }



            HashSet<UnchainConditions> _itemRelatedUnchainersToRemove = new(GameFixedConfig.MAX_PENDING_UNCHAINERS);

            foreach(UnchainConditions unchainer in _itemRelatedUnchainers)
            {
                Scene_Loading_Task_ItemUnchainers_Cycle(unchainer, room, _itemRelatedUnchainersToRemove);
            }
            yield return ResourceAtlasClass.WaitForNextFrame;

            foreach(UnchainConditions unchainerToRemove in _itemRelatedUnchainersToRemove)
            {
                _itemRelatedUnchainers.Remove(unchainerToRemove);
            }

            /* Now it's time to check all pending ones to execute */
            /* Don't insert yields between this for and remove operation, as Update() may interfere */
            foreach (KeyValuePair<UnchainConditions, HashSet<GameEvent>> kvp in _reversePendingUnchainDict)
            {
                UnchainInfo unchainer_info = ItemsInteractionsClass.GetUnchainInfo(kvp.Key);

                if (TryUnchainAction(in unchainer_info, false))
                {
                    if (!unchainer_info.repeat)
                    {
                        _removePendingHash.Add(kvp.Key);
                    }
                }
            }

            foreach(UnchainConditions unchainer in _removePendingHash)
            {
                RemoveUnchainerEventsFromPending(unchainer);
            }
            _removePendingHash.Clear();

            while(VARMAP_GameEventMaster.GET_SHADOW_BUSY_STATE() != BusyState.GAME_NOT_BUSY)
            {
                yield return ResourceAtlasClass.WaitForNextFrame;
            }

            VARMAP_GameEventMaster.GET_WP_LIST(out _WP_Info);

            VARMAP_GameEventMaster.MODULE_LOADING_COMPLETED(GameModules.MODULE_GameEventMaster);
        }

        private void Scene_Loading_Task_ItemUnchainers_Cycle(UnchainConditions unchainer, Room room, HashSet<UnchainConditions> itemRemoveSet)
        {
            ref readonly RoomInfo roomInfo = ref ResourceAtlasClass.GetRoomInfo(room);
            ref readonly UnchainInfo unchainer_info = ref ItemsInteractionsClass.GetUnchainInfo(unchainer);
            bool pending;

            /* Retrieve all Unchainers */
            GameEventCombi eventCombi = new GameEventCombi(GameEvent.EVENT_NONE, false);
            Span<GameEventCombi> ignoreIfCondition = MemoryMarshal.CreateSpan(ref eventCombi, 1);

            /* Check if ignoreif condition comply (NONE means never ignore) */
            if (unchainer_info.ignoreif.eventType != GameEvent.EVENT_NONE)
            {
                ignoreIfCondition[0] = unchainer_info.ignoreif;
                IsEventCombiOccurredService(ignoreIfCondition, out bool occurred);

                pending = !occurred;
            }
            else
            {
                pending = true;
            }

            if(!pending)
            {
                itemRemoveSet.Add(unchainer);
            }

            bool hasItemsInRoom = false;

            if (pending)
            {
                foreach (GameAction action in unchainer_info.UnchainActions)
                {
                    ref readonly ActionInfo actionInfo = ref ItemsInteractionsClass.GetActionInfo(action);
                    if ((actionInfo.targetItem != GameItem.ITEM_NONE) && roomInfo.items[actionInfo.targetItem])
                    {
                        hasItemsInRoom = true;

                        /* If it needs to spawn, make it invisible by the moment */
                        if (actionInfo.type == ActionType.ACTION_TYPE_SPAWN)
                        {
                            ActionInfo pre_despawn_action = ActionInfo.CreateDespawnAction(actionInfo.targetItem);
                            VARMAP_GameEventMaster.ACTION_TO_ITEM(in pre_despawn_action);
                        }
                    }
                }
            }

            if (hasItemsInRoom && pending)
            {
                AddUnchainerEventsToPending(unchainer, in unchainer_info);
            }
            else
            {
                /* It may be still pending from last scene */
                RemoveUnchainerEventsFromPending(unchainer);
            }
        }

        private void ProcessPendingEvents(ref bool processingEvents)
        {
            /* Iterate in buffered changes to call invokes, based on dictionary which has been working until now */
            /* Whatever these invoke do, will work on the alternate dictionary (which is the official new for this cycle) */
            /* >Only one per cycle< */
            if (processingEvents)
            {
                GameEvent eventWithChanges = GameEvent.EVENT_NONE;
                foreach (GameEvent gameEvent in _bufferedEvents)
                {
                    eventWithChanges = gameEvent;
                    break;
                }
                _bufferedEvents.Remove(eventWithChanges);

                if (_pendingUnchainDict.TryGetValue(eventWithChanges, out HashSet<UnchainConditions> unchainers))
                {
                    /* Try unchain for related unchainers to this event */
                    foreach (UnchainConditions unchainer in unchainers)
                    {
                        ref readonly UnchainInfo unchainerInfo = ref ItemsInteractionsClass.GetUnchainInfo(unchainer);

                        /* If it is completed, add to remove list */
                        if (TryUnchainAction(in unchainerInfo, false))
                        {
                            if (!unchainerInfo.repeat)
                            {
                                _removePendingHash.Add(unchainer);
                            }
                        }
                    }

                    /* Remove outside previous foreach loop */
                    foreach (UnchainConditions unchainerToRemove in _removePendingHash)
                    {
                        RemoveUnchainerEventsFromPending(unchainerToRemove);
                    }
                    _removePendingHash.Clear();
                }
            }
            else
            {
                /* Master pending events (when there is no pending work) */
                Span<GameEventCombi> stackCheck = stackalloc GameEventCombi[2];

                stackCheck[0] = new GameEventCombi(GameEvent.EVENT_MASTER_CHANGE_MOMENT_DAY, false);
                IsEventCombiOccurredService(stackCheck[..1], out bool aftermath_change_day);
                stackCheck[0] = new GameEventCombi(GameEvent.EVENT_MASTER_CHANGE_ROOM, false);
                IsEventCombiOccurredService(stackCheck[..1], out bool aftermath_change_room);

                if ((aftermath_change_day || aftermath_change_room) && (VARMAP_GameEventMaster.GET_GAMESTATUS() == Game_Status.GAME_STATUS_PLAY))
                {
                    stackCheck[0] = new GameEventCombi(GameEvent.EVENT_MASTER_CHANGE_MOMENT_DAY, true);
                    stackCheck[1] = new GameEventCombi(GameEvent.EVENT_MASTER_CHANGE_ROOM, true);
                    CommitEventService(stackCheck);

                    processingEvents = true;
                }
            }
        }

        private bool ProcessPendingActions(ulong timestamp)
        {
            bool stop = false;
            bool processingActions = (_pendingDelayedActions.Count + _pendingActions.Count) != 0;

            /* Delayed actions (Executed in parallel once launched). They were previously on _pendingActions list */
            for(int i = _pendingDelayedActions.Count - 1; i >= 0; --i)
            {
                DelayedActionOrder delayedAction = _pendingDelayedActions[i];
                ulong delta = timestamp - _prevTimestamp;
                delayedAction.remaining_ms -= (long)delta;
                if (delayedAction.remaining_ms <= 0)
                {
                    /* Execute action and remove from list */
                    /* Delayed actions cannot be await */
                    _ = ExecuteAction(timestamp, delayedAction.actionOrder.action, true);
                    _pendingDelayedActions.RemoveAt(i);

                    delayedAction.actionOrder.callback?.Invoke();
                }
                else
                {
                    _pendingDelayedActions[i] = delayedAction;   /* Rewrite, it's a structure */
                }
            }


            while ((_pendingActions.Count > 0) && (!stop))
            {
                ActionOrder actionOrder = _pendingActions[0];
                bool endedAction;

                ref readonly ActionInfo actionInfo = ref ItemsInteractionsClass.GetActionInfo(actionOrder.action);

                if (!actionOrder.performedAndWaiting)
                {
                    _actionEndedFlag = NotifyAction.NOTIFY_NONE;
                    _actionExpectedFlag = NotifyAction.NOTIFY_NONE;

                    actionOrder.performedAndWaiting = true;

                    /* Will be marked as ended as it will no longer belong pending actions queue and cannot be await */
                    if (actionInfo.delay_ms != 0)
                    {
                        _pendingDelayedActions.Add(new DelayedActionOrder(actionOrder, actionInfo.delay_ms));
                        stop = false;
                        endedAction = true;
                    }
                    else
                    {
                        stop = ExecuteAction(timestamp, actionOrder.action, false);
                        endedAction = !stop;
                    }
                    
                    _pendingActions[0] = actionOrder;   /* Rewrite, it's a structure */
                }
                else
                {
                    /* If pending timeout */
                    if((_actionExpectedFlag & NotifyAction.NOTIFY_TIMEOUT) == NotifyAction.NOTIFY_TIMEOUT)
                    {
                        ulong delta = timestamp - _waitActionTimestamp;

                        if(delta >= (ulong)actionInfo.intOption1)
                        {
                            _actionEndedFlag |= NotifyAction.NOTIFY_TIMEOUT;
                        }
                    }

                    endedAction = (_actionEndedFlag & _actionExpectedFlag) == _actionExpectedFlag;
                    stop = !endedAction;
                }

                /* If action was not required to be waited or is an action which does not need wait */
                if (endedAction)
                {
                    string status = actionInfo.delay_ms != 0 ? "Delayed" : "Ended";
                    Debug.Log($"{status} action: {actionOrder.action}");

                    _pendingActions.RemoveAt(0);

                    /* If there is a callback, execute it and stop processing more actions until next cycle, to avoid multiple calls in same frame */
                    if (actionInfo.delay_ms == 0)
                    {
                        actionOrder.callback?.Invoke();
                    }
                }
            }

            return processingActions;
        }

        private void AddUnchainerEventsToPending(UnchainConditions unchainer, in UnchainInfo unchainer_info)
        {
            if (!_reversePendingUnchainDict.ContainsKey(unchainer))
            {
                foreach (GameEventCombi eventCombi in unchainer_info.NeededEvents)
                {
                    /* If key is already there, add to HashSet (won't duplicate) */
                    if (_pendingUnchainDict.TryGetValue(eventCombi.eventType, out HashSet<UnchainConditions> hash))
                    {
                        hash.Add(unchainer);
                    }
                    else
                    {
                        _pendingUnchainDict[eventCombi.eventType] = new(GameFixedConfig.MAX_PENDING_UNCHAINERS)
                            { unchainer };
                    }

                    if (_reversePendingUnchainDict.TryGetValue(unchainer, out HashSet<GameEvent> reverseHash))
                    {
                        reverseHash.Add(eventCombi.eventType);
                    }
                    else
                    {
                        _reversePendingUnchainDict[unchainer] = new(GameFixedConfig.MAX_PENDING_UNCHAINERS)
                            { eventCombi.eventType};
                    }
                }
            }
        }

        private void RemoveUnchainerEventsFromPending(UnchainConditions unchainer)
        {
            /* Remove from pending, as item is not in this room */
            if (_reversePendingUnchainDict.TryGetValue(unchainer, out HashSet<GameEvent> reverseHash))
            {
                /* Remove outside previous foreach loop */
                foreach (GameEvent unchainerNeededEvent in reverseHash)
                {
                    _pendingUnchainDict[unchainerNeededEvent].Remove(unchainer);
                    if (_pendingUnchainDict[unchainerNeededEvent].Count == 0)
                    {
                        _removePendingKey.Add(unchainerNeededEvent);
                    }
                }
                _reversePendingUnchainDict.Remove(unchainer);

                foreach (GameEvent gameEventToRemove in _removePendingKey)
                {
                    _pendingUnchainDict.Remove(gameEventToRemove);
                }
                _removePendingKey.Clear();
            }
        }

        private bool TryUnchainAction(in UnchainInfo info, bool onlyPeek)
        {
            ReadOnlySpan<GameEventCombi> neededEvents = info.NeededEvents;
            IsEventCombiOccurredService(neededEvents, out bool occurred);
            occurred &= IsMomentValid(info.momentType);

            /* If occurred, execute it */
            if (occurred && !onlyPeek)
            {
                PerformActionService(info.UnchainActions, null);
            }

            return occurred;
        }

        private bool ExecuteAction(ulong timestamp, GameAction action, bool isDelayed)
        {
            bool mustWait = false;
            NotifyAction notifyAction = NotifyAction.NOTIFY_NONE;

            if (action != GameAction.ACTION_NONE)
            {
                ref readonly ActionInfo info = ref ItemsInteractionsClass.GetActionInfo(action);
                bool error;

                ActionType actionTypeOverride = info.type;

                /* Downgrade dialog to background dialog when it has been called from item menu */
                if((actionTypeOverride == ActionType.ACTION_TYPE_START_DIALOGUE) && 
                    ((VARMAP_GameEventMaster.GET_GAMESTATUS() == Game_Status.GAME_STATUS_PLAY_ITEM_MENU)|| (!LevelOptionsClass.GetRoomUsesDialogZoom(VARMAP_GameEventMaster.GET_ACTUAL_ROOM())))
                    )
                {
                    actionTypeOverride = ActionType.ACTION_TYPE_START_DIALOGUE_BCKG;
                }

                switch (actionTypeOverride)
                {
                    case ActionType.ACTION_TYPE_EVENT:
                        mustWait = info.waitForEnd;
                        CommitEventService(info.TargetEvents);
                        break;
                    case ActionType.ACTION_TYPE_MEMENTO:
                        CommitMementoService(info.targetMemento);
                        break;
                    case ActionType.ACTION_TYPE_CHANGE_MOMENT_DAY:
                        VARMAP_GameEventMaster.CHANGE_DAY_MOMENT(info.targetMomentOfDay);
                        break;
                    case ActionType.ACTION_TYPE_DECISION:
                        VARMAP_GameEventMaster.CHANGE_GAME_MODE(Game_Status.GAME_STATUS_PLAY_DECISION, out error);
                        if (!error)
                        {
                            VARMAP_GameEventMaster.SHOW_DECISION(info.targetDecision);
                        }
                        break;
                    case ActionType.ACTION_TYPE_START_DIALOGUE:
                        VARMAP_GameEventMaster.CHANGE_GAME_MODE(Game_Status.GAME_STATUS_PLAY_DIALOG, out error);
                        if (!error)
                        {
                            mustWait = info.waitForEnd;
                            notifyAction = NotifyAction.NOTIFY_DIALOG;
                            VARMAP_GameEventMaster.SHOW_DIALOGUE(info.targetDialog, DialogOption.DIALOG_OPTION_NONE, info.targetPhrase, GameItem.ITEM_NONE,false);
                        }
                        break;
                    case ActionType.ACTION_TYPE_START_DIALOGUE_BCKG:
                        mustWait = info.waitForEnd;
                        notifyAction = NotifyAction.NOTIFY_DIALOG;
                        VARMAP_GameEventMaster.SHOW_DIALOGUE(info.targetDialog, DialogOption.DIALOG_OPTION_NONE, info.targetPhrase, GameItem.ITEM_NONE, true);
                        break;
                    case ActionType.ACTION_TYPE_START_DIALOGUE_IN_OPT:
                        VARMAP_GameEventMaster.CHANGE_GAME_MODE(Game_Status.GAME_STATUS_PLAY_DIALOG, out error);
                        if (!error)
                        {
                            mustWait = info.waitForEnd;
                            notifyAction = NotifyAction.NOTIFY_DIALOG;
                            VARMAP_GameEventMaster.SHOW_DIALOGUE(info.targetDialog, info.targetDialogOption, info.targetPhrase, GameItem.ITEM_NONE, false);
                        }
                        break;
                    case ActionType.ACTION_TYPE_START_ANIMATION:
                        mustWait = info.waitForEnd;
                        notifyAction = NotifyAction.NOTIFY_ANIMATION;
                        VARMAP_GameEventMaster.START_ANIMATION(info.targetAnimation);
                        break;
                    case ActionType.ACTION_TYPE_PLAY_SOUND:
                        mustWait = info.waitForEnd;
                        notifyAction = NotifyAction.NOTIFY_SOUND;
                        bool loop = info.boolOption1.HasValue && info.boolOption1.Value;
                        VARMAP_GameEventMaster.PLAY_SOUND(info.targetSound, mustWait ? EndOfSoundPlayCallback : null, loop);
                        break;
                    case ActionType.ACTION_TYPE_STOP_SOUND:
                        mustWait = info.waitForEnd;
                        VARMAP_GameEventMaster.STOP_SOUND(info.targetSound);
                        break;
                    case ActionType.ACTION_TYPE_SCENE_CHANGE:
                        if(info.targetMomentOfDay != MomentType.MOMENT_ANY)
                        {
                            VARMAP_GameEventMaster.CHANGE_DAY_MOMENT(info.targetMomentOfDay);
                        }

                        if (info.targetRoom == Room.CHAPTER_SHOW)
                        {
                            VARMAP_GameEventMaster.LOAD_ROOM_AS_ACTION(info.targetRoom, -1, string.Empty, info.intOption1);
                        }
                        else
                        {
                            VARMAP_GameEventMaster.LOAD_ROOM_AS_ACTION(info.targetRoom, -1, info.targetWaypointTag, -1);
                        }
                        break;
                    case ActionType.ACTION_TYPE_START_CARD_GAME:
                        VARMAP_GameEventMaster.START_CARD_GAME(info.targetCardGame);
                        VARMAP_GameEventMaster.CHANGE_GAME_MODE(Game_Status.GAME_STATUS_PLAY_CARDS, out error);
                        break;
                    case ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION:
                        {
                            bool storeOnly = info.targetWaypointTag == "storeOnly";
                            mustWait = info.waitForEnd && !storeOnly;
                            notifyAction = NotifyAction.NOTIFY_ANIMATION;
                            bool immediate = info.boolOption2.HasValue && info.boolOption2.Value;
                            /* boolOption1 is flipX after animation */
                            VARMAP_GameEventMaster.ITEM_PERFORM_ANIMATION(info.targetItem, info.animTrigger, null, mustWait ? EndOfItemAnimationCallback : null, storeOnly, info.boolOption1, immediate);
                            break;
                        }
                    case ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT:
                        int wpIndex = WaypointInfo.SearchWaypointIndexFromTag(_WP_Info, info.targetWaypointTag);

                        if (wpIndex != -1)
                        {
                            VARMAP_GameEventMaster.MOVE_ITEM_TO_WAYPOINT(info.targetItem, wpIndex, out bool moveOk);
                            mustWait = info.waitForEnd & moveOk;
                            if(mustWait)
                            {
                                notifyAction = NotifyAction.NOTIFY_MOVEMENT;
                            }
                        }
                        else
                        {
                            Debug.LogError($"Waypoint with tag {info.targetWaypointTag} not found in actual Scenario");
                        }
                        break;
                    case ActionType.ACTION_TYPE_EXEC_CUSTOM_FN:
                        CustomFunctionsClass.CUSTOM_FN_DICT[info.customFunction]?.Invoke();
                        break;
                    case ActionType.ACTION_TYPE_SET_ZOOM_REGION:
                        GameObject foundZoomObject = GameObject.Find(info.targetWaypointTag);
                        if (foundZoomObject)
                        {
                            mustWait = info.waitForEnd;
                            notifyAction = NotifyAction.NOTIFY_ZOOM;
                            Bounds bounds = foundZoomObject.GetComponent<BoxCollider2D>().bounds;
                            VARMAP_GameEventMaster.ACTIVATE_FORCED_ZOOM_MODE(true, in bounds, 1f, GameFixedConfig.ZOOM_OUT_DURATION_MS);
                        }
                        else
                        {
                            Debug.LogError($"Zoom object {info.targetWaypointTag} not found");
                        }
                        break;
                    case ActionType.ACTION_TYPE_SET_TO_ANIMATION_MODE:
                        {
                            VARMAP_GameEventMaster.CHANGE_GAME_MODE(Game_Status.GAME_STATUS_PLAY_ANIMATION, out error);
                            mustWait = info.waitForEnd & !error;
                            break;
                        }
                    case ActionType.ACTION_TYPE_REMOVE_ANIMATION_MODE:
                        {
                            VARMAP_GameEventMaster.CHANGE_GAME_MODE(Game_Status.GAME_STATUS_PLAY, out error);
                            mustWait = info.waitForEnd & !error;
                            break;
                        }

                    case ActionType.ACTION_TYPE_PICK_EXT_PICKABLE:
                        {
                            VARMAP_GameEventMaster.MANAGE_EXT_PICKABLE_ITEM(info.targetItem);
                            break;
                        }

                    case ActionType.ACTION_TYPE_WAIT_MS:
                        {
                            _waitActionTimestamp = timestamp;
                            notifyAction = NotifyAction.NOTIFY_TIMEOUT;
                            mustWait = true;
                            break;
                        }
                    case ActionType.ACTION_TYPE_EARN_ITEM:
                        VARMAP_GameEventMaster.SHOW_PUSH_NOTIFICATION(DialogPhrase.PHRASE_PUSH_OBTAIN_ITEM, PushNotificationType.PUSH_NOTIFICATION_EARN_ITEM);
                        VARMAP_GameEventMaster.ACTION_TO_ITEM(in info);
                        break;
                    case ActionType.ACTION_TYPE_LOSE_ITEM:
                        VARMAP_GameEventMaster.SHOW_PUSH_NOTIFICATION(DialogPhrase.PHRASE_PUSH_LOSE_ITEM, PushNotificationType.PUSH_NOTIFICATION_LOSE_ITEM);
                        VARMAP_GameEventMaster.ACTION_TO_ITEM(in info);
                        break;
                    default:
                        VARMAP_GameEventMaster.ACTION_TO_ITEM(in info);
                        break;
                }
            }

            if(!isDelayed)
            {
                _actionExpectedFlag = notifyAction;
            }

            return mustWait;
        }

        private void ExecuteBackgroundActions(ulong timestamp)
        {
            VARMAP_GameEventMaster.IS_DIALOG_ACTIVE(out bool dialogActive);

            /* Reset timestamp when not in play mode or there is an active background dialog */
            if ((VARMAP_GameEventMaster.GET_GAMESTATUS() == Game_Status.GAME_STATUS_PLAY) && (!dialogActive))
            {
                if (timestamp - _bckgActionsTimestamp >= GameFixedConfig.BACKGROUND_ITEM_ACTIONS_MS)
                {
                    MomentType currentMoment = VARMAP_GameEventMaster.GET_DAY_MOMENT();
                    ref readonly RoomInfo roomInfo = ref ResourceAtlasClass.GetRoomInfo(VARMAP_GameEventMaster.GET_ACTUAL_ROOM());

                    foreach(UnchainConditions unchainer in roomInfo.backgroundConditions_periodic)
                    {
                        ref readonly UnchainInfo unchainInfo = ref ItemsInteractionsClass.GetUnchainInfo(unchainer);
                        TryUnchainAction(in unchainInfo, false);
                    }

                    _bckgActionsTimestamp = timestamp;
                }
            }
            else
            {
                _bckgActionsTimestamp = timestamp;
            }
        }
        
        private void EndOfItemAnimationCallback()
        {
            _actionEndedFlag |= NotifyAction.NOTIFY_ANIMATION;
        }

        private void EndOfSoundPlayCallback()
        {
            _actionEndedFlag |= NotifyAction.NOTIFY_SOUND;
        }

        private bool IsMomentValid(MomentType momentType)
        {
            bool valid;
            MomentType currentMoment = VARMAP_GameEventMaster.GET_DAY_MOMENT();
            if (momentType == MomentType.MOMENT_ANY)
            {
                valid = true;
            }
            else
            {
                valid = momentType == currentMoment;
            }
            return valid;
        }

        private void _GameStatusChanged(ChangedEventType evtype, in Game_Status oldval, in Game_Status newval)
        {
            _ = evtype;

            if (newval != oldval)
            {
                switch (newval)
                {
                    case Game_Status.GAME_STATUS_STOPPED:
                        _bufferedEvents.Clear();
                        _pendingActions.Clear();
                        _pendingDelayedActions.Clear();
                        break;
                    case Game_Status.GAME_STATUS_LOADING:
                        StartCoroutine(Scene_Loading_Task_Coroutine(VARMAP_GameEventMaster.GET_ACTUAL_ROOM()));
                        break;

                    case Game_Status.GAME_STATUS_PLAY:
                    case Game_Status.GAME_STATUS_CHAPTER_SHOW:
                        if(oldval == Game_Status.GAME_STATUS_LOADING)
                        {
                            /* Scene entry unchainers */
                            RoomInfo roomInfo = ResourceAtlasClass.GetRoomInfo(VARMAP_GameEventMaster.GET_ACTUAL_ROOM());

                            foreach (UnchainConditions unchainConditions in roomInfo.entryConditions)
                            {
                                TryUnchainAction(in ItemsInteractionsClass.GetUnchainInfo(unchainConditions), false);
                            }
                        }
                        break;

                    default:
                        break;
                }
            }
        }
    }
}