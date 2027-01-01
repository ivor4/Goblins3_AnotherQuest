using UnityEngine;
using Gob3AQ.VARMAP.Types;
using System;
using System.Collections.Generic;
using Gob3AQ.VARMAP.Types.Cards;

namespace Gob3AQ.Brain.ItemsInteraction
{ 
    public static class ItemsInteractionsClass
    {
        public static ref readonly MementoParentInfo GetMementoParentInfo(MementoParent mementoParent)
        {
            if ((uint)mementoParent >= (uint)MementoParent.MEMENTO_PARENT_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetMementoParentInfo: Invalid memento parent item {mementoParent}");
                return ref MementoParentInfo.EMPTY;
            }
            else
            {
                return ref _MementoParentInfo[(int)mementoParent];
            }
        }

        public static ref readonly MementoInfo GetMementoInfo(Memento memento)
        {
            if ((uint)memento >= (uint)Memento.MEMENTO_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetMementoInfo: Invalid memento item {memento}");
                return ref MementoInfo.EMPTY;
            }
            else
            {
                return ref _MementoInfo[(int)memento];
            }
        }

        public static GameItem GetItemFromPickable(GamePickableItem pickable)
        {
            if((uint)pickable >= (uint)GamePickableItem.ITEM_PICK_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetItemFromPickable: Invalid pickable item {pickable}");
                return GameItem.ITEM_NONE;
            }
            else
            {
                return _PickableToItem[(int)pickable];
            }
        }

        public static GameSprite GetSpriteFromPickable(GamePickableItem pickable)
        {
            if ((uint)pickable >= (uint)GamePickableItem.ITEM_PICK_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetSpriteFromPickable: Invalid pickable item {pickable}");
                return GameSprite.SPRITE_NONE;
            }
            else
            {
                return _PickableSprite[(int)pickable];
            }
        }

        public static ref readonly ItemInfo GetItemInfo(GameItem item)
        {
            if((uint)item >= (uint)GameItem.ITEM_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetItemInfo: Invalid item {item}");
                return ref ItemInfo.EMPTY;
            }
            else
            {
                return ref _ItemInfo[(int)item];
            }
        }

        public static ref readonly UnchainInfo GetUnchainInfo(UnchainConditions condition)
        {
            if ((uint)condition >= (uint)UnchainConditions.UNCHAIN_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetItemInfo: Invalid item {condition}");
                return ref UnchainInfo.EMPTY;
            }
            else
            {
                return ref _UnchainConditions[(int)condition];
            }
        }

        public static ref readonly ActionConditionsInfo GetActionConditionsInfo(ActionConditions conditions)
        {
            if ((uint)conditions >= (uint)ActionConditions.COND_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetItemInfo: Invalid item {conditions}");
                return ref ActionConditionsInfo.EMPTY;
            }
            else
            {
                return ref _ActionConditions[(int)conditions];
            }
        }

        public static ref readonly ActionInfo GetActionInfo(GameAction action)
        {
            if ((uint)action >= (uint)GameAction.ACTION_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetActionInfo: Invalid action {action}");
                return ref ActionInfo.EMPTY;
            }
            else
            {
                return ref _ActionInfo[(int)action];
            }
        }

        public static ref readonly DetailInfo GetDetailInfo(DetailType detailType)
        {
            if ((uint)detailType >= (uint)DetailType.DETAIL_TOTAL)
            {
                Debug.LogError($"[ItemsInteractionsClass] GetDetailInfo: Invalid detail type {detailType}");
                return ref DetailInfo.EMPTY;
            }
            else
            {
                return ref _DetailInfo[(int)detailType];
            }
        }


        private static readonly UnchainInfo[] _UnchainConditions = new UnchainInfo[(int)UnchainConditions.UNCHAIN_TOTAL]
        {
            /* > ATG 1 START < */
            new( /* UNCHAIN_NONE */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_NONE}), 

            new( /* UNCHAIN_ROOM1_INITIAL_MEMENTO_1 */
            false,false,true,new(GameEvent.EVENT_FIRST, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_EVENT_INITIAL_MEMENTO, GameAction.ACTION_MEMENTO_INITIAL_MEMENTO}), 

            new( /* UNCHAIN_HIVE1_OPEN_CHEST_2 */
            false,true,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_CHEST_OPENED, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_SET_SPRITE_CHEST_OPENED, GameAction.ACTION_SPAWN_HIVE1_PERFUME}), 

            new( /* UNCHAIN_HIVE1_CLOSE_CHEST_2 */
            false,true,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_CHEST_OPENED, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_SET_SPRITE_CHEST_CLOSED, GameAction.ACTION_DESPAWN_HIVE1_PERFUME}), 

            new( /* UNCHAIN_CARDS_PICKABLE_TAKE_1 */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_CARDS_PICKABLE_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_HIVE1_CARDS}), 

            new( /* UNCHAIN_HIVE1_OPEN_WARDROBE_1 */
            false,true,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_WARDROBE_OPENED, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_SPAWN_HIVE1_WARDROBE_OPENED, GameAction.ACTION_DESPAWN_HIVE1_WARDROBE}), 

            new( /* UNCHAIN_HIVE1_OPEN_WARDROBE_2 */
            false,true,false,new(GameEvent.EVENT_SOAP_PICKABLE_TAKEN, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_WARDROBE_OPENED, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_SOAP}), 

            new( /* UNCHAIN_HIVE1_CLOSE_WARDROBE_1 */
            false,true,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_WARDROBE_OPENED, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_SPAWN_HIVE1_WARDROBE, GameAction.ACTION_DESPAWN_HIVE1_WARDROBE_OPENED}), 

            new( /* UNCHAIN_HIVE1_CLOSE_WARDROBE_2 */
            false,true,false,new(GameEvent.EVENT_SOAP_PICKABLE_TAKEN, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_WARDROBE_OPENED, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESPAWN_SOAP}), 

            new( /* UNCHAIN_SOAP_PICKABLE_TAKE_1 */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_SOAP_PICKABLE_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_SOAP}), 

            new( /* UNCHAIN_REME_DAY */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_REME_MOVED, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SPAWN_REME_DAY}), 

            new( /* UNCHAIN_PHARMACY_DOOR_AVAIL */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SPAWN_PHARMACY_DOOR}), 

            new( /* UNCHAIN_MANYO_OWNER */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SPAWN_MANYO_OWNER_DAY}), 

            new( /* UNCHAIN_MANYO_OWNER_NIGHT */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[1]{GameAction.ACTION_SPAWN_MANYO_OWNER_NIGHT}), 

            new( /* UNCHAIN_UMBRELLA_TAKE_1 */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_UMBRELLA_PICKABLE_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_UMBRELLA}), 

            new( /* UNCHAIN_ITEM_HIVE1_POOR_MAN_WC_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_MANYO_LOOK_FOR_RECIPE_MISSION, false), new(GameEvent.EVENT_HIVE1_VALVE_ACTIVATED, true)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[1]{GameAction.ACTION_SPAWN_HIVE1_POOR_MAN_WC}), 

            new( /* UNCHAIN_ITEM_HIVE1_ROACH_HEAD_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_COCKROACH_CHEATED, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SPAWN_HIVE1_ROACH_HEAD}), 

            new( /* UNCHAIN_ITEM_HIVE1_ROACH_HEAD_DESPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_COCKROACH_SCARED, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_DESPAWN_HIVE1_ROACH_HEAD}), 

            new( /* UNCHAIN_REBUILD_COCHROACH_SCARED */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_COCKROACH_SCARED, false), new(GameEvent.EVENT_COCKROACH_CHEATED, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_EVENT_REBUILD_ROACH_SCARED}), 

            new( /* UNCHAIN_ITEM_HIVE1_SHOELACE_TAKE_1 */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_HIVE1_SHOELACE_PICKABLE_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_HIVE1_SHOELACE}), 

            new( /* UNCHAIN_ITEM_HIVE1_VALVE_BOX_DESPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_VALVE_BOX_OPENED, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_DESTROY_HIVE1_VALVE_BOX, GameAction.ACTION_SPAWN_HIVE1_VALVE}), 

            new( /* UNCHAIN_ITEM_HIVE1_MAN_WC_CURED_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_HIVE1_VALVE_ACTIVATED, false), new(GameEvent.EVENT_TALKED_ARTURO_HALL_INN_COMPLETED, true)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[1]{GameAction.ACTION_SPAWN_HIVE1_MAN_WC_CURED}), 

            new( /* UNCHAIN_INK_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_INKWELL_WASTED, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_DESPAWN_INKWELL, GameAction.ACTION_SPAWN_INK}), 

            new( /* UNCHAIN_FIK_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[2]{GameAction.ACTION_SPAWN_FIK_1, GameAction.ACTION_SPWAN_GERMAN_1}), 

            new( /* UNCHAIN_MANYO_BCKG_DIALOGUE */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[1]{GameAction.ACTION_DIALOGUE_MANYO_BCKG}), 

            new( /* UNCHAIN_POOR_MAN_WC_BCKG_DIALOGUE */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_MANYO_LOOK_FOR_RECIPE_MISSION, false), new(GameEvent.EVENT_HIVE1_VALVE_ACTIVATED, true)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TALK_POOR_MAN_WC_BCKG}), 

            new( /* UNCHAIN_EXTRAPERLO_DOOR */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SAID_PHRASE, true)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[1]{GameAction.ACTION_SPAWN_EXTRAPERLO_DOOR}), 

            new( /* UNCHAIN_SHOW_EXTRAPERLO_DOOR_OPENED */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SAID_PHRASE, false)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[3]{GameAction.ACTION_SPAWN_EXTRAPERLO_WALL, GameAction.ACTION_DESPAWN_EXTRAPERLO_DOOR, GameAction.ACTION_SPAWN_EXTRAPERLO_DOOR_REAL}), 

            new( /* UNCHAIN_SET_SPRITE_WATER_FLOWING_DAY */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_ANIMATE_WATER_FLOWING_DAY}), 

            new( /* UNCHAIN_SET_SPRITE_WATER_FLOWING_NIGHT */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[1]{GameAction.ACTION_ANIMATE_WATER_FLOWING_NIGHT}), 

            new( /* UNCHAINER_ITEM_OBJECT_OLIVE_BOWL_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_WAITER_EXTRAPERLO_GAVE_OLIVES, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_ITEM_OBJECT_OLIVE_BOWL}), 

            new( /* UNCHAINER_ITEM_OBJECT_BEER_FULL_SPAWN */
            false,true,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_BEER_JAR_READY, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_ITEM_OBJECT_BEER_FULL}), 

            new( /* UNCHAINER_DIALOG_MAINCHAR_NEED_ORINE */
            true,false,false,new(GameEvent.EVENT_NEED_ORINE_SAID, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NEED_ORINE_SAID, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[3]{GameAction.ACTION_EVENT_NEED_ORINE_SAID, GameAction.ACTION_OBTAIN_FULL_BLADDER, GameAction.ACTION_DIALOGUE_SIMPLE_MAINCHAR_NEED_ORINE}), 

            new( /* UNCHAIN_SILVANA_GARDEN_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_ORINE_FLOWER, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_SILVANA_GARDEN}), 

            new( /* UNCHAINER_DIALOG_SILVANA_MAINCHAR_GARDEN_LONG */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_TALK_DIALOG_SILVANA_GARDEN_2}), 

            new( /* UNCHAIN_RECAP_EXTRAPERLO_GARDEN_IN_ROOM */
            true,false,false,new(GameEvent.EVENT_PENDING_RECAP_EXTRAPERLO_GARDEN, true), 
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_RECAP_EXTRAPERLO_GARDEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_DIALOGUE_MAINCHAR_RECAP_EXTRAPERLO, GameAction.ACTION_EVENT_REMOVE_PENDING_RECAP_EXTRAPERLO_GARDEN}), 

            new( /* UNCHAIN_ENTRY_DIALOG_DREAM_1 */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_DREAM_1, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[3]{GameAction.ACTION_EVENT_REMOVE_PENDING_DREAM_1, GameAction.ACTION_DIALOGUE_MAINCHAR_ENTRY_DREAM_1, GameAction.ACTION_EVENT_PENDING_DESCRIBE_DREAM_FRAMEWORK}), 

            new( /* UNCHAIN_PLAY_SOUND_CHAPTER_IN */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_PLAY_SOUND_CHAPTER_IN}), 

            new( /* UNCHAIN_CLEAR_EPHIMERAL_ON */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_EVENT_EPHIMERAL_OFF}), 

            new( /* UNCHAIN_ENTRY_DIALOG_DREAM_1_FRAMEWORK */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_DESCRIBE_DREAM_FRAMEWORK, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_EVENT_REMOVE_DESCRIBE_DREAM_FRAMEWORK, GameAction.ACTION_DIALOGUE_MAINCHAR_ENTRY_DREAM_1_FRAMEWORK}), 

            new( /* UNCHAIN_ENTRY_DIALOG_DREAM_1_BED_PILAR */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_TALK_DIALOG_PILAR_BED_DREAM_1}), 

            new( /* UNCHAIN_SOUND_FEMALE_CRY */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SOUND_DREAM_FEMALE_CRY}), 

            new( /* UNCHAIN_ALTER_EGO_DREAM_1_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_ALTER_EGO_DREAM_1_TALKED, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_ALTER_EGO}), 

            new( /* UNCHAINER_ITEM_FIG_TAKE_1 */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_FIG_PICKABLE_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_ITEM_FIG}), 

            new( /* UNCHAIN_RECAP_DREAM_1 */
            true,false,false,new(GameEvent.EVENT_PENDING_RECAP_DREAM_1, true), 
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_RECAP_DREAM_1, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_DIALOGUE_MAINCHAR_RECAP_DREAM_1, GameAction.ACTION_EVENT_CLEAR_PENDING_RECAP_DREAM_1}), 

            new( /* UNCHAIN_SOUND_WATER_FLOWING */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_PLAY_SOUND_WATER_FLOW}), 

            new( /* UNCHAIN_REME_BLOCKS_PATH */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_REME_MOVED, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[4]{GameAction.ACTION_ANIMATE_REME_BLOCK_PATH, GameAction.ACTION_MOVE_MAINCHAR_TO_FALLBACK_REME, GameAction.ACTION_DIALOGUE_REME_BLOCKING_PATH, GameAction.ACTION_MEMENTO_REME_1}), 

            new( /* UNCHAINER_ITEM_PICKABLE_COIN25_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_COIN25_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_ITEM_PICKABLE_COIN25}), 

            new( /* UNCHAIN_ITEM_HIVE_ROOM_KEY_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE_ROOM_KEY_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_ITEM_PICKABLE_HIVE_ROOM_KEY}), 

            new( /* UNCHAIN_SPAWN_SERVICE_LOCKED_DOOR */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_KEY_ON_SERVICE_DOOR, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SPAWN_SERVICE_DOOR_LOCKED}), 

            new( /* UNCHAIN_SPAWN_SERVICE_OPENED_DOOR */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_KEY_ON_SERVICE_DOOR, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SPAWN_SERVICE_DOOR_OPENED}), 

            new( /* UNCHAINER_ITEM_MIX_JAR_TAKE_1 */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_MIX_JAR_PICKABLE_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_ITEM_MIX_JAR}), 

            new( /* UNCHAINER_ITEM_PICKABLE_TAR_CAN_TAKE_1 */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_PICKABLE_TAR_CAN_PICKABLE_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_ITEM_PICKABLE_TAR_CAN}), 

            new( /* UNCHAINER_UNCLICKABLE_CLATTERING_COIN */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_GUMBALL_TAKEN, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_UNCLICKABLE_CLATTERING_COIN}), 

            new( /* UNCHAIN_DESTROY_CLATTERING_COIN */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_COIN_IN_CRACK, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_CLATTERING_COIN}), 

            new( /* UNCHAIN_SPAWN_COIN_IN_CRACK */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_COIN_IN_CRACK, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_COIN_IN_CRACK}), 

            new( /* UNCHAIN_DESTROY_TAR_CAN */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_PICKABLE_TAR_CAN_PICKABLE_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_DESTROY_TAR_CAN}), 

            new( /* UNCHIAN_UNCLICKABLE_GIANT_ROACH */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_UNCLICKABLE_GIANT_ROACH}), 

            new( /* UNCHAIN_UNSPAWN_KEY_SCRATCHER */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_DESPAWN_KEY_SCRATCHER, GameAction.ACTION_DESPAWN_RUST_UNITS_GENERATOR}), 

            new( /* UNCHAIN_RUST_POWDER_SPAWN */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_SCRATCHED_RUSTY_SPRING, false), new(GameEvent.EVENT_OBTAINED_RUST_POWDER, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_SPAWN_RUST_POWDER}), 

            new( /* UNCHAIN_FALLBACK_SET_SPRITE_RUST_POWDER */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_SCRATCHED_RUSTY_SPRING, false), new(GameEvent.EVENT_OBTAINED_RUST_POWDER, true)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_FALLBACK_SET_SPRITE_RUST_POWDER}), 

            new( /* UNCHAIN_RECOVER_JUG_LIQUID_VALUE */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_CUSTOM_RECOVER_JUG_LIQUID_VALUE}), 

            new( /* UNCHAIN_SERVICE_ROOM_JAR_INIT_STATE */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_CUSTOM_SERVICE_ROOM_JAR_INIT_STATE}), 

            new( /* UNCHAIN_ROACHES_MOB_TRIGGER */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_ROACHES_MOB_STARTED, false), new(GameEvent.EVENT_REME_MOVED, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[9]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_MOVE_MAINCHAR_OBSERVE_SWARM, GameAction.ACTION_ANIMATE_REME_HEAR, GameAction.ACTION_WAIT_2S, GameAction.ACTION_ANIMATION_ROACH_MOB, GameAction.ACTION_DESPAWN_REME_1, GameAction.ACTION_DIALOGUE_MAINCHAR_AFTERMATH_ROACH_SWARM, GameAction.ACTION_ZOOM_ALL_END_GARDEN_SCENE, GameAction.ACTION_EVENT_REME_MOVED}), 

            new( /* UNCHAIN_STREET1_FACHADE_ONLY_NIGHT */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_NIGHT, 
            new GameAction[2]{GameAction.ACTION_HIDE_STREET1_FACHADE, GameAction.ACTION_HIDE_STREET1_BLIND}), 

            new( /* UNCHAIN_STREET1_FACHADE_ONLY_DAY */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[2]{GameAction.ACTION_SHOW_STREET1_FACHADE, GameAction.ACTION_SHOW_STREET1_BLIND}), 

            new( /* UNCHAIN_STREET2_PEOPLE_ONLY_DAY */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SHOW_STREET1_FACHADE}), 

            new( /* UNCHAIN_PLAY_SOUND_PHARMACY_VISIT_ENTER */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_PLAY_SOUND_PHARMACY_VISIT_ENTER}), 

            new( /* UNCHAIN_SPAWN_ROOSTER_PANCHO */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[3]{new(GameEvent.EVENT_KIDS_SAID_PANCHO_MISSING, false), new(GameEvent.EVENT_PANCHO_CAUGHT, true), new(GameEvent.EVENT_PANCHO_GAME_STARTED, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SPAWN_ROOSTER_PANCHO}), 

            new( /* UNCHAIN_RESET_PANCHO_GAME */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_RESET_EVENT_PANCHO_GAME_STARTED, GameAction.ACTION_RESET_EVENT_PANCHO_FLEE}), 

            new( /* UNCHAIN_ROOSTER_GAME_START */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[3]{new(GameEvent.EVENT_KIDS_SAID_PANCHO_MISSING, false), new(GameEvent.EVENT_PANCHO_GAME_STARTED, true), new(GameEvent.EVENT_PANCHO_CAUGHT, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[5]{GameAction.ACTION_EVENT_PANCHO_GAME_STARTED, GameAction.ACTION_PLAY_SOUND_ROOSTER_SCARED, GameAction.ACTION_ANIMATE_ROOSTER_CACKLE, GameAction.ACTION_DIALOGUE_MAINCHAR_COMMENT_ROOSTER_GAME_START, GameAction.ACTION_CUSTOM_FN_PANCHO_ROOSTER_GAME_START}), 

            new( /* UNCHAIN_SPAWN_ROOSTER_PANCHO_WITH_KIDS */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_DELIVERED_KIDS, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[2]{GameAction.ACTION_SPAWN_ROOSTER_PANCHO, GameAction.ACTION_UNCLICKABLE_ROOSTER}), 

            new( /* UNCHAIN_BAD_DOG_RAISE */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_BAD_DOG_ARISE, true), new(GameEvent.EVENT_DOG_FIGHTING_ROOSTER, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[3]{GameAction.ACTION_EVENT_BAD_DOG_ARISE, GameAction.ACTION_ANIMATE_BAD_DOG_PRESET_STEADY_ARISE, GameAction.ACTION_ANIMATE_BAD_DOG_RISE}), 

            new( /* UNCHAIN_BAD_DOG_SIT */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_DOG_FIGHTING_ROOSTER, true), new(GameEvent.EVENT_BAD_DOG_ARISE, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[3]{GameAction.ACTION_EVENT_CLEAR_BAD_DOG_ARISE, GameAction.ACTION_ANIMATE_BAD_DOG_PRESET_STEADY_SIT, GameAction.ACTION_ANIMATE_BAD_DOG_SIT}), 

            new( /* UNCHAIN_BAD_DOG_BARK */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_DOG_FIGHTING_ROOSTER, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[5]{GameAction.ACTION_ANIMATE_BAD_DOG_BARK, GameAction.ACTION_ANIMATE_MAINCHAR_EVADE, GameAction.ACTION_MOVE_MAINCHAR_TO_FALLBACK_REME, GameAction.ACTION_DIALOGUE_MAINCHAR_EVADE_BAD_DOG, GameAction.ACTION_EVENT_BAD_DOG_SCARED_MAINCHAR}), 

            new( /* UNCHAIN_CAN_GET_THROUGH_DOG */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_DOG_FIGHTING_ROOSTER, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_NONE}), 

            new( /* UNCHAIN_BAD_DOG_START_ARISE */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_DOG_FIGHTING_ROOSTER, true), new(GameEvent.EVENT_BAD_DOG_ARISE, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[2]{GameAction.ACTION_ANIMATE_BAD_DOG_PRESET_STEADY_ARISE, GameAction.ACTION_ANIMATE_BAD_DOG_RISE}), 

            new( /* UNCHAIN_CAR_FACTORY_BOOTLID_OPENED */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_CAR_FACTORY_BOOTLID_OPENED, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_ANIMATE_CAR_FACTORY_BOOTLID_OPENED}), 

            new( /* UNCHAIN_CAN_GET_THROUGH_REME */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_REME_MOVED, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_NONE}), 

            new( /* UNCHAIN_DOG_FIGHT_ROOSTER */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_DOG_FIGHTING_ROOSTER, false), new(GameEvent.EVENT_BATTERY_TAKEN, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[2]{GameAction.ACTION_DOG_UNCLICKABLE, GameAction.ACTION_ANIMATION_DOG_FIGHT_ROOSTER}), 

            new( /* UNCHAIN_CAR_FACTORY_BONNET_OPENED */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_CAR_FACTORY_BONNET_OPENED, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_ANIMATE_CAR_FACTORY_BONNET_OPENED}), 

            new( /* UNCHAIN_DESPAWN_BATTERY_CLAMPS */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_TAKEN, true), new(GameEvent.EVENT_REMOVED_BATTERY_CLAMPS, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[2]{GameAction.ACTION_DESPAWN_BATTERY_CLAMPS, GameAction.ACTION_SET_SPRITE_BATTERY_CLAMPS_REMOVED}), 

            new( /* UNCHAIN_DESPAWN_BATTERY_CAR */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_TAKEN, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[3]{GameAction.ACTION_SET_SPRITE_BATTERY_REMOVED, GameAction.ACTION_UNCLICKABLE_CAR_BATTERY, GameAction.ACTION_DESPAWN_BATTERY_CLAMPS}), 

            new( /* UNCHAIN_DOG_FIGHT_AFTERMATH_DOG */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_TAKEN, false)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[2]{GameAction.ACTION_ANIMATE_BAD_DOG_RESTING, GameAction.ACTION_DOG_UNCLICKABLE}), 

            new( /* UNCHAIN_DOG_FIGHT_AFTERMATH_PANCHO */
            true,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_TAKEN, false), new(GameEvent.EVENT_PANCHO_CAUGHT_AFTER_FIGHT, true)}, 
            MomentType.MOMENT_MORNING, 
            new GameAction[1]{GameAction.ACTION_SPAWN_ROOSTER_PANCHO}), 

            new( /* UNCHAIN_LAST */
            false,false,false,new(GameEvent.EVENT_NONE, false), 
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY, 
            new GameAction[1]{GameAction.ACTION_NONE}), 

            /* > ATG 1 END < */
        };



        private static readonly ActionConditionsInfo[] _ActionConditions = new ActionConditionsInfo[(int)ActionConditions.COND_TOTAL]
        {
            /* > ATG 2 START < */
            new( /* COND_OK */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_NONE,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_NONE,"",
            new GameAction[1]{GameAction.ACTION_NONE}), 

            new( /* COND_OPEN_CHEST */
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_CHEST_OPENED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_EVENT_OPEN_CHEST, GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_SIDE, GameAction.ACTION_PLAY_SOUND_CHEST_OPEN_CLOSE}), 

            new( /* COND_CLOSE_CHEST */
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_CHEST_OPENED, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_EVENT_CANCEL_OPEN_CHEST, GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_SIDE, GameAction.ACTION_PLAY_SOUND_CHEST_OPEN_CLOSE}), 

            new( /* COND_TAKE_CARDS */
            new GameEventCombi[1]{new(GameEvent.EVENT_CARDS_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_OBTAIN_HIVE1_CARDS, GameAction.ACTION_EVENT_CARDS_PICKABLE_TAKEN}), 

            new( /* COND_OPEN_HIVE1_WARDROBE */
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_WARDROBE_OPENED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_EVENT_OPEN_WARDROBE, GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_BACKWARDS, GameAction.ACTION_PLAY_SOUND_WARDROBE_OPEN_CLOSE}), 

            new( /* COND_CLOSE_HIVE1_WARDROBE */
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_WARDROBE_OPENED, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_EVENT_CANCEL_OPEN_WARDROBE, GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_BACKWARDS, GameAction.ACTION_PLAY_SOUND_WARDROBE_OPEN_CLOSE}), 

            new( /* COND_TALK_REME_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_REME_1}), 

            new( /* COND_OBSERVE_HIVE1_AD_BOARD_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[3]{GameAction.ACTION_DIALOGUE_HIVE1_AD_BOARD_1, GameAction.ACTION_EVENT_HIVE1_AD_OBSERVED, GameAction.ACTION_MEMENTO_JOB_FIND_1_2}), 

            new( /* COND_EXIT_HIVE1_HALL_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_AD_BOARD_OBSERVED_1, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_CROSS_DOOR,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_EXIT_HIVE1_HALL_1}), 

            new( /* COND_TAKE_SOAP */
            new GameEventCombi[1]{new(GameEvent.EVENT_SOAP_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_OBTAIN_SOAP, GameAction.ACTION_EVENT_SOAP_PICKABLE_TAKEN, GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_BACKWARDS}), 

            new( /* COND_USE_CARDS_REME */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_CARDS_PICKABLE,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_USE_CARDS_REME}), 

            new( /* COND_USE_HIVE1_BED */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DECISION_SLEEP}), 

            new( /* COND_GO_STREET1_SOUTH_NEIGH */
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_EXTRAPERLO_INVITATION_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_NONE,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_CROSS_DOOR,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_NOT_GO_SOUTH_NEIGH}), 

            new( /* COND_TALK_PHARMACIST_WITH_REME */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[5]{GameAction.ACTION_ANIMATE_SET_STEADY_PHARMACIST_AND_REME_LISTEN, GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_BACKWARDS, GameAction.ACTION_ANIMATE_MAINCHAR_STEADY_BACKWARDS, GameAction.ACTION_ANIMATE_PHARMACIST_AND_REME_STEADY_TO_LISTEN, GameAction.ACTION_DIALOGUE_TALK_PHARMACIST_WITH_REME}), 

            new( /* COND_USE_RECIPE_IDEA_PHARMACIST */
            new GameEventCombi[1]{new(GameEvent.EVENT_MANYO_LOOK_FOR_RECIPE_MISSION, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_IDEA_RECIPE,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[6]{GameAction.ACTION_ANIMATE_SET_STEADY_PHARMACIST_AND_REME_LISTEN, GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_BACKWARDS, GameAction.ACTION_ANIMATE_MAINCHAR_STEADY_BACKWARDS, GameAction.ACTION_ANIMATE_PHARMACIST_AND_REME_STEADY_TO_LISTEN, GameAction.ACTION_EVENT_USED_RECIPE_IDEA_PHARMACIST, GameAction.ACTION_DIALOGUE_TALK_PHARMACIST_WITH_REME_RECIPE_OPT}), 

            new( /* COND_TRY_TALK_PHARMACIST */
            new GameEventCombi[1]{new(GameEvent.EVENT_PHARMACY_EMPTY, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TRY_TALK_PHARMACIST}), 

            new( /* COND_OBSERVE_PHARMACIST_WITH_REME */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_REME_YELLING_ASSASIN, GameAction.ACTION_DIALOGUE_OBSERVE_REME_AND_PHARMACIST}), 

            new( /* COND_TALK_DEER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TALK_DEER}), 

            new( /* COND_TALK_MANYO_OWNER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[3]{GameAction.ACTION_ANIMATE_MANYO_LISTENING_STEADY, GameAction.ACTION_ANIMATE_MANYO_LEAN_TO_LISTEN, GameAction.ACTION_DIALOGUE_TALK_MANYO_OWNER}), 

            new( /* COND_USE_WORK_IDEA_MANYO_OWNER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_IDEA_FIND_JOB,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[4]{GameAction.ACTION_ANIMATE_MANYO_LISTENING_STEADY, GameAction.ACTION_ANIMATE_MANYO_LEAN_TO_LISTEN, GameAction.ACTION_EVENT_USED_WORK_IDEA_MANYO, GameAction.ACTION_DIALOGUE_OPTION_MANYO_WORK}), 

            new( /* COND_TAKE_UMBRELLA_MORNING */
            new GameEventCombi[1]{new(GameEvent.EVENT_UMBRELLA_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TAKE_UMBRELLA_MORNING}), 

            new( /* COND_TAKE_UMBRELLA_NIGHT */
            new GameEventCombi[1]{new(GameEvent.EVENT_UMBRELLA_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_NIGHT,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_DIALOGUE_TAKE_UMBRELLA_NIGHT, GameAction.ACTION_OBTAIN_UMBRELLA, GameAction.ACTION_EVENT_UMBRELLA_PICKABLE_TAKEN}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_POOR_MAN_WC */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_POOR_MAN_WC}), 

            new( /* COND_TALK_POOR_MAN_WC */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TALK_POOR_MAN_WC}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_ROACH */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_HIVE1_ROACH}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_PIPE */
            new GameEventCombi[1]{new(GameEvent.EVENT_POOR_MAN_WC_NEED_WATER, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_HIVE1_PIPE}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_PIPE_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_POOR_MAN_WC_NEED_WATER, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_OBSERVE_HIVE1_PIPE_2, GameAction.ACTION_EVENT_PIPE_OBSERVATION_1}), 

            new( /* COND_TAKE_HIVE1_ROACH_HEAD */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_TAKE_HIVE1_ROACH_HEAD, GameAction.ACTION_EVENT_COCKROACH_SCARED}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_VALVE_BOX */
            new GameEventCombi[1]{new(GameEvent.EVENT_PIPE_OBSERVATION_2, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_VALVE_BOX}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE */
            new GameEventCombi[1]{new(GameEvent.EVENT_PIPE_OBSERVATION_1, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_BACKALLEY_PIPE}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_PIPE_OBSERVATION_1, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_OBSERVE_BACKALLEY_PIPE_2, GameAction.ACTION_EVENT_PIPE_OBSERVATION_2}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_VALVE_BOX_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_PIPE_OBSERVATION_2, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_VALVE_BOX_2}), 

            new( /* COND_TAKE_VALVE_BOX_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_PIPE_OBSERVATION_2, false)}, 
            MomentType.MOMENT_NIGHT,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_TAKE_VALVE_BOX_1, GameAction.ACTION_EVENT_VALVE_BOX_NEED_OPEN}), 

            new( /* COND_TAKE_VALVE_BOX_MORNING */
            new GameEventCombi[1]{new(GameEvent.EVENT_PIPE_OBSERVATION_2, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TAKE_VALVE_BOX_MORNING}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_SHOELACE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_SHOEALCE}), 

            new( /* COND_TAKE_ITEM_HIVE1_SHOELACE_NOT */
            new GameEventCombi[1]{new(GameEvent.EVENT_VALVE_BOX_NEED_OPEN, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TAKE_SHOEALCE_NOT}), 

            new( /* COND_TAKE_ITEM_HIVE1_SHOELACE_NOT_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_VALVE_BOX_NEED_OPEN, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TAKE_SHOEALCE_NOT_2}), 

            new( /* COND_TAKE_ITEM_HIVE1_SHOELACE */
            new GameEventCombi[1]{new(GameEvent.EVENT_VALVE_BOX_NEED_OPEN, false)}, 
            MomentType.MOMENT_NIGHT,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_DIALOGUE_TAKE_SHOEALCE, GameAction.ACTION_OBTAIN_HIVE1_SHOELACE, GameAction.ACTION_EVENT_SHOELACE_PICKABLE_TAKEN}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_VALVE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_VALVE}), 

            new( /* COND_USE_SHOELACE_VALVE_BOX */
            new GameEventCombi[1]{new(GameEvent.EVENT_VALVE_BOX_OPENED, true)}, 
            MomentType.MOMENT_NIGHT,CharacterType.CHARACTER_MAIN,GameItem.ITEM_HIVE1_SHOELACE,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_USE_SHOELACE_VALVE_BOX, GameAction.ACTION_EVENT_VALVE_BOX_OPENED}), 

            new( /* COND_TAKE_HIVE1_VALVE */
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_VALVE_ACTIVATED, true)}, 
            MomentType.MOMENT_NIGHT,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_TAKE_HIVE1_VALVE, GameAction.ACTION_EVENT_VALVE_ACTIVATED}), 

            new( /* COND_TAKE_HIVE1_VALVE_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_VALVE_ACTIVATED, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TAKE_HIVE1_VALVE_2}), 

            new( /* COND_OBSERVE_ITEM_HIVE1_MAN_WC_CURED */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_MAN_WC_CURED}), 

            new( /* COND_TALK_ITEM_HIVE1_MAN_WC_CURED */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TALK_MAN_WC_CURED}), 

            new( /* COND_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_INVITATION_REVEALED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_OBSERVE_INVITATION_DETAIL_1, GameAction.ACTION_EVENT_OBSERVED_INVITATION_RELIEF}), 

            new( /* COND_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_INVITATION_REVEALED, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_OBSERVE_INVITATION_DETAIL_2, GameAction.ACTION_EVENT_INVITATION_UNDERSTOOD_PHRASE}), 

            new( /* COND_OBSERVE_ITEM_PHARMACY_INKWELL */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_PHARMACY_INKWELL}), 

            new( /* COND_OBSERVE_ITEM_PHARMACY_INK */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_PHARMACY_INK}), 

            new( /* COND_TAKE_INKWELL_NOT_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_OBSERVED_INVITATION_RELIEF, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TAKE_INKWELL_NOT_1}), 

            new( /* COND_TAKE_INKWELL_NOT_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_OBSERVED_INVITATION_RELIEF, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_TAKE_INKWELL_NOT_2, GameAction.ACTION_EVENT_INKWELL_NOT_TOUCH_WARN}), 

            new( /* COND_TAKE_INKWELL_NOT_3 */
            new GameEventCombi[1]{new(GameEvent.EVENT_OBSERVED_INVITATION_RELIEF, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_EXTRAPERLO_INVITATION,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_TAKE_INKWELL_NOT_3, GameAction.ACTION_EVENT_INKWELL_NOT_TOUCH_WARN}), 

            new( /* COND_USE_UMBRELLA_INKWELL */
            new GameEventCombi[1]{new(GameEvent.EVENT_INKWELL_NOT_TOUCH_WARN, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_CITY1_UMBRELLA,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_USE_UMBRELLA_INKWELL}), 

            new( /* COND_USE_INVITATION_INK */
            new GameEventCombi[1]{new(GameEvent.EVENT_INVITATION_REVEALED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_EXTRAPERLO_INVITATION,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_USE_INVITATION_INK, GameAction.ACTION_EVENT_INVITATION_REVEALED}), 

            new( /* COND_USE_INVITATION_INK_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_INVITATION_REVEALED, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_EXTRAPERLO_INVITATION,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_USE_INVITATION_INK_2}), 

            new( /* COND_TALK_FIK */
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SAID_PHRASE, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_FIK}), 

            new( /* COND_TRY_CROSS_EXTRAPERLO_DOOR */
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SAID_PHRASE, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_CROSS_DOOR,"",
            new GameAction[1]{GameAction.ACTION_TALK_FIK_NOT_CROSS}), 

            new( /* COND_TALK_WAITER_NO_INVITATION */
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SHOWN_NEW_INVITATION, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_WAITER_NO_INVITATION}), 

            new( /* COND_USE_OLD_INVITATION_W_WAITER */
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SHOWN_NEW_INVITATION, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_EXTRAPERLO_INVITATION,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_TALK_WAITER_OLD_INVITATION}), 

            new( /* COND_TALK_UNKNOWN_WOMEN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_UNKNOWN_WOMEN}), 

            new( /* COND_TAKE_UNKNOWN_WOMEN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_TAKE_UNKNOWN_WOMEN}), 

            new( /* COND_OBSERVE_ITEM_NPC_ARTURO_EXTRAPERLO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_NONE,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_NPC_ARTURO_EXTRAPERLO}), 

            new( /* COND_TALK_ITEM_NPC_ARTURO_EXTRAPERLO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_DIALOG_ARTURO_EXTRAPERLO}), 

            new( /* COND_TALK_ITEM_NPC_CLOWN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_DIALOG_CLOWN_EXTRAPERLO}), 

            new( /* COND_TALK_ITEM_NPC_SILVANA_EXTRAPERLO */
            new GameEventCombi[2]{new(GameEvent.EVENT_DRUNK_STATE, true), new(GameEvent.EVENT_OLIVE_OFFERED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[3]{GameAction.ACTION_ANIMATE_SILVANA_CLOSING_BOOK_1, GameAction.ACTION_ANIMATE_SILVANA_CLOSING_BOOK_2, GameAction.ACTION_TALK_DIALOG_SILVANA_EXTRAPERLO}), 

            new( /* COND_OBSERVE_INVITATION_CORNER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOG_OBSERVE_INVITATION_CORNER}), 

            new( /* COND_TAKE_INVITATION_CORNER */
            new GameEventCombi[2]{new(GameEvent.EVENT_EXTRAPERLO_SHOWN_OLD_INVITATION, false), new(GameEvent.EVENT_EXTRAPERLO_INV_FOLDED_CORNERS, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_LOSE_INVALID_EXTRAPERLO_INVITATION, GameAction.ACTION_EARN_EXTRAPERLO_INVITATION_FOLDED, GameAction.ACTION_EVENT_FOLDED_INVITATION, GameAction.ACTION_DIALOG_MANIPULATE_INVITATION_CORNER}), 

            new( /* COND_USE_NEW_INVITATION_W_WAITER */
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SHOWN_NEW_INVITATION, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_EXTRAPERLO_INVITATION_FOLDED,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[3]{GameAction.ACTION_DIALOGUE_WAITER_USE_NEW_INVITATION, GameAction.ACTION_EVENT_SHOWN_NEW_INVITATION, GameAction.ACTION_LOSE_NEW_EXTRAPERLO_INVITATION}), 

            new( /* COND_TALK_WAITER_W_INVITATION */
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SHOWN_NEW_INVITATION, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_DIALOG_WAITER_W_INVITATION}), 

            new( /* COND_OBSERVE_ITEM_OBJECT_OLIVE_BOWL */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_OBJECT_OLIVE_BOWL}), 

            new( /* COND_TAKE_OLIVE_FROM_BOWL */
            new GameEventCombi[1]{new(GameEvent.EVENT_TOOK_OLIVE_FROM_BOWL, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_ANIMATE_MAINCHAR_TAKE_OLIVE, GameAction.ACTION_EVENT_TOOK_OLIVE_FROM_BOWL, GameAction.ACTION_OBTAIN_ITEM_PICKABLE_OLIVE}), 

            new( /* COND_TAKE_OLIVE_FROM_BOWL_ALREADY */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_DONT_WANT_MORE}), 

            new( /* COND_OBSERVE_ITEM_OBJECT_BEER_FULL */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_OBJECT_BEER_FULL}), 

            new( /* COND_TAKE_BEER_FIRST_ROUND */
            new GameEventCombi[2]{new(GameEvent.EVENT_BEER_JAR_READY, false), new(GameEvent.EVENT_BEER_FIRST_ROUND, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[5]{GameAction.ACTION_DESPAWN_ITEM_OBJECT_BEER_FULL, GameAction.ACTION_EVENT_REMOVE_BEER_PLACED, GameAction.ACTION_ANIMATE_MAINCHAR_DRINK_BEER, GameAction.ACTION_EVENT_DRINK_FIRST_BEER_ROUND, GameAction.ACTION_EVENT_DRUNK_STATE}), 

            new( /* COND_TAKE_BEER_SECOND_ROUND */
            new GameEventCombi[2]{new(GameEvent.EVENT_BEER_JAR_READY, false), new(GameEvent.EVENT_BEER_SECOND_ROUND, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[5]{GameAction.ACTION_DIALOGUE_SIMPLE_SECOND_BEER_COMMENT, GameAction.ACTION_DESPAWN_ITEM_OBJECT_BEER_FULL, GameAction.ACTION_EVENT_REMOVE_BEER_PLACED, GameAction.ACTION_ANIMATE_MAINCHAR_DRINK_BEER, GameAction.ACTION_EVENT_DRINK_SECOND_BEER_ROUND}), 

            new( /* COND_TAKE_BEER_THIRD_ROUND */
            new GameEventCombi[2]{new(GameEvent.EVENT_BEER_JAR_READY, false), new(GameEvent.EVENT_BEER_THIRD_ROUND, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[5]{GameAction.ACTION_DESPAWN_ITEM_OBJECT_BEER_FULL, GameAction.ACTION_EVENT_REMOVE_BEER_PLACED, GameAction.ACTION_ANIMATE_MAINCHAR_DRINK_BEER, GameAction.ACTION_EVENT_DRINK_THIRD_BEER_ROUND, GameAction.ACTION_DIALOGUE_SIMPLE_AFTER_THIRD_BEER_COMMENT}), 

            new( /* COND_TALK_CLOWN_DRUNK */
            new GameEventCombi[2]{new(GameEvent.EVENT_DRUNK_STATE, false), new(GameEvent.EVENT_BEER_THIRD_ROUND, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_CLOWN_DRUNK}), 

            new( /* COND_TALK_ARTURO_DRUNK */
            new GameEventCombi[2]{new(GameEvent.EVENT_DRUNK_STATE, false), new(GameEvent.EVENT_BEER_THIRD_ROUND, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_ARTURO_DRUNK}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_OLIVE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_OLIVE}), 

            new( /* COND_TALK_SILVANA_DRUNK */
            new GameEventCombi[2]{new(GameEvent.EVENT_DRUNK_STATE, false), new(GameEvent.EVENT_OLIVE_OFFERED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[3]{GameAction.ACTION_ANIMATE_SILVANA_CLOSING_BOOK_1, GameAction.ACTION_ANIMATE_SILVANA_CLOSING_BOOK_2, GameAction.ACTION_TALK_DIALOG_SILVANA_DRUNK}), 

            new( /* COND_TALK_SILVANA_OLIVE */
            new GameEventCombi[2]{new(GameEvent.EVENT_DRUNK_STATE, false), new(GameEvent.EVENT_OLIVE_OFFERED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_OLIVE,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[3]{GameAction.ACTION_ANIMATE_SILVANA_CLOSING_BOOK_1, GameAction.ACTION_ANIMATE_SILVANA_CLOSING_BOOK_2, GameAction.ACTION_TALK_DIALOG_SILVANA_OLIVE}), 

            new( /* COND_OBSERVE_ITEM_INNOCENT_PLANT */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_INNOCENT_PLANT}), 

            new( /* COND_OBSERVE_BLADDER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_BLADDER}), 

            new( /* COND_USE_BLADDER_WITH_PLANT */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_BLADDER,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[4]{GameAction.ACTION_LOSE_FULL_BLADDER, GameAction.ACTION_ZOOM_PEE_ZONE, GameAction.ACTION_EVENT_USED_ORINE_FLOWER, GameAction.ACTION_DIALOGUE_ABOUT_PEE_PLANT}), 

            new( /* COND_TALK_ITEM_NPC_SILVANA_EXTRAPERLO_GARD_SEAT */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_DIALOG_SILVANA_GARDEN_2}), 

            new( /* COND_USE_BED_PENDING_DREAM_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_DREAM_1, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_ANIMATE_MAINCHAR_SIT_BED, GameAction.ACTION_ZOOM_LAMP_BED, GameAction.ACTION_SCENE_CHAPTER_SHOW_1}), 

            new( /* COND_OBSERVE_ITEM_DREAM_RADIO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_DREAM_RADIO}), 

            new( /* COND_TAKE_DREAM_RADIO_ON */
            new GameEventCombi[1]{new(GameEvent.EVENT_EPHIMERAL_ON, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_EVENT_EPHIMERAL_ON, GameAction.ACTION_SOUND_RADIO_DREAM_1}), 

            new( /* COND_TAKE_DREAM_RADIO_OFF */
            new GameEventCombi[1]{new(GameEvent.EVENT_EPHIMERAL_ON, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_EVENT_EPHIMERAL_OFF, GameAction.ACTION_SOUND_STOP_RADIO_DREAM_1}), 

            new( /* COND_OBSERVE_ITEM_CLASSROOM_PORTRAIT */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_NONE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_CLASSROOM_PORTRAIT}), 

            new( /* COND_OBSERVE_ITEM_DREAM_CLOCK */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_NONE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_DREAM_CLOCK}), 

            new( /* COND_OBSERVE_ITEM_NPC_SULTAN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_NPC_SULTAN}), 

            new( /* COND_OBSERVE_ITEM_NPC_PILAR_DREAM_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_NPC_PILAR_DREAM_1}), 

            new( /* COND_TALK_SULTAN_DREAM_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_SULTAN_ATE_FOOD, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_SULTAN_1}), 

            new( /* COND_TALK_ITEM_NPC_PILAR_DREAM_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_DIALOG_PILAR_DREAM_1}), 

            new( /* COND_DOG_DID_NOT_EAT */
            new GameEventCombi[1]{new(GameEvent.EVENT_SULTAN_ATE_FOOD, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_CROSS_DOOR,"",
            new GameAction[1]{GameAction.ACTION_DIALOG_SULTAN_DID_NOT_EAT}), 

            new( /* COND_TALK_ITEM_NPC_ALTER_EGO_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[1]{GameAction.ACTION_TALK_DIALOG_ALTER_EGO_DREAM_1}), 

            new( /* COND_OBSERVE_ITEM_NPC_ALTER_EGO_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOG_OBSERVE_ALTER_EGO_DREAM_1}), 

            new( /* COND_OBSERVE_ITEM_FIG */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_FIG}), 

            new( /* COND_TAKE_ITEM_FIG */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_OBTAIN_ITEM_FIG, GameAction.ACTION_EVENT_FIG_PICKABLE_OBTAINED}), 

            new( /* COND_USE_FIG_SULTAN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN_DREAM,GameItem.ITEM_PICKABLE_FIG,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[8]{GameAction.ACTION_PLAY_SOUND_DOG_BARKING, GameAction.ACTION_ANIMATE_SULTAN_BARKING, GameAction.ACTION_EVENT_SULTAN_ATE_FOOD, GameAction.ACTION_LOSE_FIG, GameAction.ACTION_ANIMATE_MAINCHAR_DUCK_OFFERING, GameAction.ACTION_ANIMATE_SULTAN_EATING, GameAction.ACTION_DIALOGUE_MAINCHAR_FAREWELL_DREAM_1, GameAction.ACTION_EVENT_PENDING_RECAP_DREAM_1}), 

            new( /* COND_USE_SOAP_REME */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_SOAP_PICKABLE,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_REME_SOAP}), 

            new( /* COND_OBSERVE_UNDER_BED */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_SCENE_UNDER_BED}), 

            new( /* COND_OBSERVE_ROOM_KEY_NOT_TAKEN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ROOM_KEY_NOT_TAKEN}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_COIN25 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_COIN25}), 

            new( /* COND_TAKE_ITEM_PICKABLE_COIN25 */
            new GameEventCombi[1]{new(GameEvent.EVENT_COIN25_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_DIALOGUE_TAKE_ITEM_PICKABLE_COIN25, GameAction.ACTION_OBTAIN_ITEM_PICKABLE_COIN25, GameAction.ACTION_EVENT_COIN25_PICKABLE_TAKEN, GameAction.ACTION_DESTROY_ITEM_PICKABLE_COIN25}), 

            new( /* COND_TAKE_HIVE_ROOM_KEY_PICKABLE */
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE_ROOM_KEY_PICKABLE_TAKEN, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[3]{GameAction.ACTION_OBTAIN_ITEM_PICKABLE_HIVE_ROOM_KEY, GameAction.ACTION_EVENT_HIVE_ROOM_KEY_TAKEN, GameAction.ACTION_DESTROY_ITEM_PICKABLE_HIVE_ROOM_KEY}), 

            new( /* COND_OBSERVE_DOOR_SERVICE_HIVE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_DOOR_SERVICE_HIVE}), 

            new( /* COND_TRY_CROSS_SERVICE_DOOR_LOCKED */
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_KEY_ON_SERVICE_DOOR, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TRY_CROSS_DOOR_SERVICE_HIVE}), 

            new( /* COND_USE_HIVE_KEY_SERVICE_DOOR */
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_KEY_ON_SERVICE_DOOR, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_KEY_HIVE_ROOM,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[11]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_MOVE_MAINCHAR_TO_UNLOCK_HIVE_POS, GameAction.ACTION_ANIMATE_MAINCHAR_UNLOCKING_DOOR, GameAction.ACTION_PLAY_SOUND_KEY_UNLOCKS_DOOR, GameAction.ACTION_WAIT_2S, GameAction.ACTION_DESTROY_SERVICE_DOOR_LOCKED, GameAction.ACTION_EVENT_USED_KEY_ON_SERVICE_DOOR, GameAction.ACTION_LOSE_ITEM_HIVE_KEY, GameAction.ACTION_OBTAIN_ITEM_PICKABLE_HIVE_KEY_BROKEN, GameAction.ACTION_REMOVE_GAME_ANIMATION_MODE, GameAction.ACTION_DIALOG_AFTER_BREAK_KEY}), 

            new( /* COND_OBSERVE_ITEM_GUMBALL_MACHINE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_GUMBALL_MACHINE}), 

            new( /* COND_OBSERVE_ITEM_MIX_JAR */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_MIX_JAR}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_TAR_CAN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_TAR_CAN}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_HIVE_KEY_BROKEN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_HIVE_KEY_BROKEN}), 

            new( /* COND_OBSERVE_ITEM_SQUAT_WC */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[2]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_SQUAT_WC, GameAction.ACTION_MEMENTO_ROACHES_1}), 

            new( /* COND_OBSERVE_ITEM_SQUAT_WC_AFTER_INCIDENT */
            new GameEventCombi[1]{new(GameEvent.EVENT_REME_MOVED, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_DIALOG_OBSERVE_ITEM_SQUAT_WC_AFTER_INCIDENT}), 

            new( /* COND_USE_25COIN_GUMBALL_MACHINE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_COIN25,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[12]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_ANIMATE_MAINCHAR_MANIP_BACK, GameAction.ACTION_PLAY_SOUND_USE_COIN, GameAction.ACTION_WAIT_0p5S, GameAction.ACTION_PLAY_SOUND_USE_GUMBALL_MACHINE, GameAction.ACTION_WAIT_6S, GameAction.ACTION_OBTAIN_ITEM_PICKABLE_GUMBALL, GameAction.ACTION_LOSE_ITEM_COIN25, GameAction.ACTION_EVENT_ITEM_GUMBALL_TAKEN, GameAction.ACTION_MOVE_MAINCHAR_TO_TALK_POINT, GameAction.ACTION_REMOVE_GAME_ANIMATION_MODE, GameAction.ACTION_DIALOGUE_OBTAINED_GUMBALL}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_GUMBALL */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_GUMBALL}), 

            new( /* COND_OBSERVE_COIN_IN_CRACK */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_COIN_IN_CRACK}), 

            new( /* COND_TRY_TAKE_COIN_IN_CRACK */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TRY_TAKE_COIN_IN_CRACK}), 

            new( /* COND_TAKE_TAR_CAN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[5]{GameAction.ACTION_ANIMATE_MAINCHAR_GRAB_CORNERFRONT, GameAction.ACTION_EVENT_ITEM_PICKABLE_TAR_CAN_PICKABLE_TAKEN, GameAction.ACTION_DESTROY_TAR_CAN, GameAction.ACTION_OBTAIN_ITEM_TAR_CAN, GameAction.ACTION_DIALOGUE_OBTAIN_TAR_CAN}), 

            new( /* COND_USE_IDEA_ROACHES_REME */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_IDEA_ROACHES,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[2]{GameAction.ACTION_EVENT_USED_IDEA_ROACHES_REME, GameAction.ACTION_DIALOGUE_REME_IN_OPT_ROACHES}), 

            new( /* COND_COMBINE_IDEAS_REME_ROACHES */
            new GameEventCombi[1]{new(GameEvent.EVENT_REME_SAID_SCARED_ROACHES, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_IDEA_ROACHES,ItemInteractionType.INTERACTION_COMBINE,"",
            new GameAction[3]{GameAction.ACTION_DIALOGUE_COMBINE_IDEA_REME_ROACHES, GameAction.ACTION_MEMENTO_ROACHES_2, GameAction.ACTION_EVENT_THOUGHT_ROACHES_MEMENTO_REME}), 

            new( /* COND_COMBINE_IDEAS_ROACHES_REME */
            new GameEventCombi[1]{new(GameEvent.EVENT_REME_SAID_SCARED_ROACHES, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_IDEA_REME,ItemInteractionType.INTERACTION_COMBINE,"",
            new GameAction[3]{GameAction.ACTION_DIALOGUE_COMBINE_IDEA_REME_ROACHES, GameAction.ACTION_MEMENTO_ROACHES_2, GameAction.ACTION_EVENT_THOUGHT_ROACHES_MEMENTO_REME}), 

            new( /* COND_OBSERVE_LAB_MAGAZINE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[3]{GameAction.ACTION_DIALOGUE_OBSERVE_LAB_MAGAZINE, GameAction.ACTION_EVENT_READ_LAB_MAGAZINE, GameAction.ACTION_MEMENTO_HIVE_LAB_2}), 

            new( /* COND_USE_ROACHES_IDEA_W_EXPERIMENT_TABLE */
            new GameEventCombi[1]{new(GameEvent.EVENT_THOUGHT_ROACHES_MEMENTO_REME, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_IDEA_ROACHES,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[5]{GameAction.ACTION_EVENT_USED_IDEA_ROACHES_EXPERIMENT_TABLE, GameAction.ACTION_SCENE_HIVE_LAB, GameAction.ACTION_MEMENTO_HIVE_LAB_1, GameAction.ACTION_DIALOGUE_MAINCHAR_LETS_EXPERIMENT, GameAction.ACTION_ANIMATE_MAINCHAR_ABOUT_ENJOY}), 

            new( /* COND_OBSERVE_EXPERIMENT_TABLE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_EXPERIMENT_TABLE}), 

            new( /* COND_TAKE_EXPERIMENT_TABLE_NOT */
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_IDEA_ROACHES_EXPERIMENT_TABLE, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TAKE_EXPERIMENT_TABLE}), 

            new( /* COND_TAKE_EXPERIMENT_TABLE_NOT2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_MAINCHAR_MUST_RETURN_JUG}), 

            new( /* COND_TAKE_EXPERIMENT_TABLE */
            new GameEventCombi[2]{new(GameEvent.EVENT_USED_IDEA_ROACHES_EXPERIMENT_TABLE, false), new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_ANIMATE_MAINCHAR_ABOUT_ENJOY, GameAction.ACTION_SCENE_HIVE_LAB}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_LAB_FLOORWASHER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_LAB_FLOORWASHER}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_LAB_DETERGENT */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_LAB_DETERGENT}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_LAB_INSECTICIDE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_LAB_INSECTICIDE}), 

            new( /* COND_OBSERVE_ITEM_PICKABLE_LAB_VARNISH */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_LAB_VARNISH}), 

            new( /* COND_OBSERVE_ITEM_RUSTY_SPRING */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_RUSTY_SPRING}), 

            new( /* COND_USE_BROKEN_KEY_RUSTY_SPRING */
            new GameEventCombi[2]{new(GameEvent.EVENT_READ_LAB_MAGAZINE, false), new(GameEvent.EVENT_SCRATCHED_RUSTY_SPRING, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_HIVE_KEY_BROKEN,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[11]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_SPAWN_KEY_SCRATCHER, GameAction.ACTION_ANIMATE_KEY_SCRATCHER, GameAction.ACTION_ANIMATE_KEY_SCRATCHER_2, GameAction.ACTION_PLAY_SOUND_METAL_SCRATCHING, GameAction.ACTION_SPAWN_RUST_UNITS_GENERATOR, GameAction.ACTION_WAIT_4S, GameAction.ACTION_DESPAWN_KEY_SCRATCHER, GameAction.ACTION_WAIT_2S, GameAction.ACTION_EVENT_SCRATCHED_RUSTY_SPRING, GameAction.ACTION_REMOVE_GAME_ANIMATION_MODE}), 

            new( /* COND_USE_BROKEN_KEY_RUSTY_SPRING_NOT */
            new GameEventCombi[1]{new(GameEvent.EVENT_READ_LAB_MAGAZINE, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_HIVE_KEY_BROKEN,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_NONSENSE_NOT_THOUGHT}), 

            new( /* COND_USE_BROKEN_KEY_RUSTY_SPRING_NOT_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_SCRATCHED_RUSTY_SPRING, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_HIVE_KEY_BROKEN,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_NONSENSE_NOT_THOUGHT}), 

            new( /* COND_OBSERVE_ITEM_RUST_POWDER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_ITEM_RUST_POWDER}), 

            new( /* COND_TAKE_ITEM_RUST_POWDER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_DESPAWN_RUST_POWDER, GameAction.ACTION_OBTAIN_RUST_POWDER, GameAction.ACTION_EVENT_OBTAINED_RUST_POWDER, GameAction.ACTION_DESPAWN_RUST_UNITS_GENERATOR}), 

            new( /* COND_TAKE_FLOORWASHER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_PICK_EXTPICKABLE_FLOORWASHER}), 

            new( /* COND_TAKE_DETERGENT */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_PICK_EXTPICKABLE_DETERGENT}), 

            new( /* COND_TAKE_INSECTICIDE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_PICK_EXTPICKABLE_INSECTICIDE}), 

            new( /* COND_TAKE_VARNISH */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_PICK_EXTPICKABLE_VARNISH}), 

            new( /* COND_USE_FLOORWASHER_JUG */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_LAB_FLOORWASHER,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_USE_FLOORWASHER_JUG}), 

            new( /* COND_USE_DETERGENT_JUG */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_LAB_DETERGENT,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_USE_DETERGENT_JUG}), 

            new( /* COND_USE_INSECTICIDE_JUG */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_LAB_INSECTICIDE,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_USE_INSECTICIDE_JUG}), 

            new( /* COND_USE_VARNISH_JUG */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_LAB_VARNISH,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_USE_VARNISH_JUG}), 

            new( /* COND_USE_RUST_JUG */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_RUST_POWDER,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_USE_RUST_JUG}), 

            new( /* COND_OBSERVE_IMPERFECT_MIX_JAR */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_IMPERFECT_MIX_JAR}), 

            new( /* COND_OBSERVE_PERFECT_MIX_JAR */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_PERFECT_MIX_JAR}), 

            new( /* COND_TAKE_IMPERFECT_MIX_JAR */
            new GameEventCombi[3]{new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, true), new(GameEvent.EVENT_LAB_STARTED_MIX, false), new(GameEvent.EVENT_LAB_PERFECT_MIX, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[5]{GameAction.ACTION_ANIMATE_MAINCHAR_GRAB_CORNERFRONT, GameAction.ACTION_OBTAIN_ITEM_IMPERFECT_MIX_JAR, GameAction.ACTION_DESPAWN_IMPERFECT_MIX_JAR, GameAction.ACTION_EVENT_MIX_JAR_IN_INVENTORY, GameAction.ACTION_CUSTOM_RESET_LAB_MISC_VALUES}), 

            new( /* COND_TAKE_PERFECT_MIX_JAR */
            new GameEventCombi[2]{new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, true), new(GameEvent.EVENT_LAB_PERFECT_MIX, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[6]{GameAction.ACTION_ANIMATE_MAINCHAR_GRAB_CORNERFRONT, GameAction.ACTION_OBTAIN_ITEM_PERFECT_MIX_JAR, GameAction.ACTION_DESPAWN_PERFECT_MIX_JAR, GameAction.ACTION_EVENT_MIX_JAR_IN_INVENTORY, GameAction.ACTION_STOP_SOUND_MIX_JAR_BUBBLES, GameAction.ACTION_CUSTOM_RESET_LAB_MISC_VALUES}), 

            new( /* COND_USE_IMPERFECT_MIX_JAR_SQUAT_WC */
            new GameEventCombi[1]{new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_IMPERFECT_MIX_JAR,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[4]{GameAction.ACTION_LOSE_IMPERFECT_MIX_JAR, GameAction.ACTION_CLEAR_EVENT_LAB_STARTED_MIX, GameAction.ACTION_EARN_EMPTY_MIX_JAR, GameAction.ACTION_ANIMATION_POUR_GREEN_MIX}), 

            new( /* COND_USE_EMPTY_MIX_JAR_LAB_DESK */
            new GameEventCombi[2]{new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, false), new(GameEvent.EVENT_ROACHES_MOB_STARTED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_MIX_JAR,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[5]{GameAction.ACTION_DIALOGUE_MAINCHAR_TRY_AGAIN_LAB, GameAction.ACTION_ANIMATE_MAINCHAR_GRAB_CORNERFRONT, GameAction.ACTION_LOSE_EMPTY_MIX_JAR, GameAction.ACTION_CLEAR_EVENT_MIX_JAR_IN_INVENTORY, GameAction.ACTION_SPAWN_MIX_JAR}), 

            new( /* COND_USE_PERFECT_MIX_JAR_SQUAT_WC */
            new GameEventCombi[3]{new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, false), new(GameEvent.EVENT_ROACHES_MOB_STARTED, true), new(GameEvent.EVENT_LAB_PERFECT_MIX, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_PERFECT_MIX_JAR,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[11]{GameAction.ACTION_LOSE_PERFECT_MIX_JAR, GameAction.ACTION_EARN_EMPTY_MIX_JAR, GameAction.ACTION_CLEAR_EVENT_MIX_JAR_IN_INVENTORY, GameAction.ACTION_CLEAR_EVENT_LAB_STARTED_MIX, GameAction.ACTION_ANIMATION_POUR_RED_MIX, GameAction.ACTION_EVENT_ROACHES_MOB_STARTED, GameAction.ACTION_DIALOGUE_MAINCHAR_LETS_FLEE_FROM_SRV_ROOM, GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_WAIT_0p5S, GameAction.ACTION_MOVE_MAINCHAR_EXIT_SRV_ROOM, GameAction.ACTION_CHANGE_SCENE_HIVE_CORRIDOR}), 

            new( /* COND_AVOID_USE_BED_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_MANYO_LOOK_FOR_RECIPE_MISSION, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_MAINCHAR_NOT_NEED_SLEEP}), 

            new( /* COND_OBSERVE_MANYO_OWNER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_MANYO_OWNER}), 

            new( /* COND_TALK_MATRIARCH */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[3]{GameAction.ACTION_ANIMATE_MATRIARCH_SET_STEADY_LISTEN, GameAction.ACTION_ANIMATE_MATRIARCH_STEADY_TO_LISTEN, GameAction.ACTION_DIALOGUE_MATRIARCH}), 

            new( /* COND_USE_RECIPE_IDEA_MATRIARCH */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_IDEA_RECIPE,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[4]{GameAction.ACTION_ANIMATE_MATRIARCH_SET_STEADY_LISTEN, GameAction.ACTION_ANIMATE_MATRIARCH_STEADY_TO_LISTEN, GameAction.ACTION_EVENT_USED_RECIPE_IDEA_MATRIARCH, GameAction.ACTION_DIALOGUE_MATRIARCH_RECIPE_OPT}), 

            new( /* COND_OBSERVE_MATRIARCH */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_MATRIARCH}), 

            new( /* COND_OBSERVE_SLUM_KIDS */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_SLUM_KIDS}), 

            new( /* COND_TALK_SLUM_KIDS */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[5]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_BACKWARDS, GameAction.ACTION_ANIMATE_MAINCHAR_STEADY_BACKWARDS, GameAction.ACTION_ANIMATE_SLUM_KIDS_SET_STEADY_LISTEN, GameAction.ACTION_ANIMATE_SLUM_KIDS_STEADY_TO_LISTEN, GameAction.ACTION_DIALOGUE_SLUM_KIDS_INTRO}), 

            new( /* COND_OBSERVE_ROOSTER_PANCHO_IN_GAME */
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_CAUGHT, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"_self",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_PANCHO_IN_GAME}), 

            new( /* COND_OBSERVE_ROOSTER_PANCHO_IN_INVENTORY */
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_CAUGHT, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_PANCHO_IN_INVENTORY}), 

            new( /* COND_TAKE_ROOSTER_PANCHO_IN_GAME */
            new GameEventCombi[3]{new(GameEvent.EVENT_PANCHO_FLEE, true), new(GameEvent.EVENT_PANCHO_GAME_STARTED, false), new(GameEvent.EVENT_PANCHO_CAUGHT, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[5]{GameAction.ACTION_ANIMATION_ROOSTER_GRAB, GameAction.ACTION_EVENT_PANCHO_CAUGHT, GameAction.ACTION_RESET_EVENT_PANCHO_GAME_STARTED, GameAction.ACTION_DESTROY_PANCHO_ROOSTER, GameAction.ACTION_OBTAIN_PANCHO_ITEM}), 

            new( /* COND_USE_ROOSTER_KIDS */
            new GameEventCombi[3]{new(GameEvent.EVENT_PANCHO_DELIVERED_KIDS, true), new(GameEvent.EVENT_PANCHO_CAUGHT, false), new(GameEvent.EVENT_BATTERY_DELIVERED, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[9]{GameAction.ACTION_ANIMATION_ROOSTER_DELIVER, GameAction.ACTION_EVENT_PANCHO_DELIVERED_KIDS, GameAction.ACTION_LOSE_PANCHO_ITEM, GameAction.ACTION_MEMENTO_SLUM_PEOPLE_3, GameAction.ACTION_SPAWN_ROOSTER_PANCHO, GameAction.ACTION_UNCLICKABLE_ROOSTER, GameAction.ACTION_ANIMATE_SLUM_KIDS_SET_STEADY_LISTEN, GameAction.ACTION_ANIMATE_SLUM_KIDS_STEADY_TO_LISTEN, GameAction.ACTION_DIALOGUE_MAINCHAR_DELIVER_ROOSTER_TO_KIDS}), 

            new( /* COND_USE_ROOSTER_KIDS_NOT */
            new GameEventCombi[3]{new(GameEvent.EVENT_PANCHO_DELIVERED_KIDS, true), new(GameEvent.EVENT_PANCHO_CAUGHT, false), new(GameEvent.EVENT_BATTERY_DELIVERED, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_NOT_RETURNING_ROOSTER}), 

            new( /* COND_TALK_HUSTLER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TALK,"",
            new GameAction[2]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_BACKWARDS, GameAction.ACTION_DIALOGUE_HUSTLER_INTRO}), 

            new( /* COND_OBSERVE_HUSTLER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_HUSTLER}), 

            new( /* COND_USE_SOAP_HUSTLER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_SOAP_PICKABLE,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[2]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_BACKWARDS, GameAction.ACTION_DIALOGUE_HUSTLER_SOAP}), 

            new( /* COND_USE_BROKEN_KEY_HUSTLER */
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_TAKEN, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_HIVE_KEY_BROKEN,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[3]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_BACKWARDS, GameAction.ACTION_EVENT_BATTERY_MISSION_STARTED, GameAction.ACTION_DIALOGUE_HUSTLER_OPTION_BROKEN_KEY}), 

            new( /* COND_OBSERVE_BAD_DOG */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_BAD_DOG}), 

            new( /* COND_OBSERVE_CAR_FACTORY */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_CAR_FACTORY}), 

            new( /* COND_OBSERVE_NOT_INTERESTED_CAR */
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"carobserve",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_NOT_INTERESTED_CONTENTS_CAR}), 

            new( /* COND_TAKE_NOT_INTERESTED_CAR */
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, true)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"carobserve",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_NOT_INTERESTED_CONTENTS_CAR}), 

            new( /* COND_TAKE_BOOTLID_CLOSED */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, false), new(GameEvent.EVENT_CAR_FACTORY_BOOTLID_OPENED, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_BACKWARDS, GameAction.ACTION_EVENT_CAR_FACTORY_BOOTLID_OPENED, GameAction.ACTION_ANIMATE_CAR_FACTORY_PRESET_STEADY_OPENED, GameAction.ACTION_ANIMATE_CAR_FACTORY_BOOTLID_OPEN}), 

            new( /* COND_TAKE_BOOTLID_OPENED */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, false), new(GameEvent.EVENT_CAR_FACTORY_BOOTLID_OPENED, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_BACKWARDS, GameAction.ACTION_EVENT_CLEAR_CAR_FACTORY_BOOTLID_OPENED, GameAction.ACTION_ANIMATE_CAR_FACTORY_PRESET_STEADY_CLOSED, GameAction.ACTION_ANIMATE_CAR_FACTORY_BOOTLID_CLOSE}), 

            new( /* COND_OBSERVE_BOOTLID_OPENED */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, false), new(GameEvent.EVENT_CAR_FACTORY_BOOTLID_OPENED, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_CHANGE_SCENE_TRUNK_CAR_FACTORY}), 

            new( /* COND_OBSERVE_BOOTLID_WIRES */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_CAR_BOOT_LID_WIRES}), 

            new( /* COND_USE_ROOSTER_DOG_BOWL */
            new GameEventCombi[2]{new(GameEvent.EVENT_DOG_FIGHTING_ROOSTER, true), new(GameEvent.EVENT_PANCHO_CAUGHT, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[6]{GameAction.ACTION_ANIMATION_ROOSTER_PLACE_DOG_BOWL, GameAction.ACTION_EVENT_DOG_FIGHTING_ROOSTER, GameAction.ACTION_LOSE_PANCHO_ITEM, GameAction.ACTION_DOG_UNCLICKABLE, GameAction.ACTION_ANIMATION_DOG_FIGHT_ROOSTER, GameAction.ACTION_DIALOGUE_MAINCHAR_COMMENT_ROOSTER_DOG_FIGHT}), 

            new( /* COND_OBSERVE_DOG_BOWL */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_DOG_BOWL}), 

            new( /* COND_TAKE_BONNET_CLOSED */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, false), new(GameEvent.EVENT_CAR_FACTORY_BONNET_OPENED, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_SIDE, GameAction.ACTION_EVENT_CAR_FACTORY_BONNET_OPENED, GameAction.ACTION_ANIMATE_CAR_FACTORY_BONNET_PRESET_STEADY_OPENED, GameAction.ACTION_ANIMATE_CAR_FACTORY_BONNET_OPEN}), 

            new( /* COND_TAKE_BONNET_OPENED */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, false), new(GameEvent.EVENT_CAR_FACTORY_BONNET_OPENED, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_SIDE, GameAction.ACTION_EVENT_CLEAR_CAR_FACTORY_BONNET_OPENED, GameAction.ACTION_ANIMATE_CAR_FACTORY_BONNET_PRESET_STEADY_CLOSED, GameAction.ACTION_ANIMATE_CAR_FACTORY_BONNET_CLOSE}), 

            new( /* COND_OBSERVE_BONNET_OPENED */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, false), new(GameEvent.EVENT_CAR_FACTORY_BONNET_OPENED, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_CHANGE_SCENE_MOTOR_CAR_FACTORY}), 

            new( /* COND_TAKE_BATTERY_WITH_CLAMPS */
            new GameEventCombi[2]{new(GameEvent.EVENT_REMOVED_BATTERY_CLAMPS, true), new(GameEvent.EVENT_BATTERY_TAKEN, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[2]{GameAction.ACTION_EVENT_TRIED_REMOVE_BATTERY, GameAction.ACTION_DIALOGUE_TRIED_TAKE_BATTERY_CLAMPS}), 

            new( /* COND_OBSERVE_BATTERY */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_CAR_BATTERY}), 

            new( /* COND_TAKE_BATTERY_CLAMPS */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_TAKEN, true), new(GameEvent.EVENT_REMOVED_BATTERY_CLAMPS, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_SET_SPRITE_BATTERY_CLAMPS_REMOVED, GameAction.ACTION_DESPAWN_BATTERY_CLAMPS, GameAction.ACTION_EVENT_REMOVED_BATTERY_CLAMPS, GameAction.ACTION_DIALOGUE_COMMENT_BATTERY_TERMINALS_OUT}), 

            new( /* COND_TAKE_BATERY_WITHOUT_CLAMPS */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_TAKEN, true), new(GameEvent.EVENT_REMOVED_BATTERY_CLAMPS, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[5]{GameAction.ACTION_EVENT_BATTERY_TAKEN, GameAction.ACTION_UNCLICKABLE_CAR_BATTERY, GameAction.ACTION_SET_SPRITE_BATTERY_REMOVED, GameAction.ACTION_OBTAIN_BATTERY_ITEM, GameAction.ACTION_DIALOGUE_COMMENT_BATTERY_OUT}), 

            new( /* COND_TAKE_ROOSTER_PANCHO_AFTER_FIGHT */
            new GameEventCombi[2]{new(GameEvent.EVENT_PANCHO_CAUGHT_AFTER_FIGHT, true), new(GameEvent.EVENT_BATTERY_TAKEN, false)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[4]{GameAction.ACTION_ANIMATION_ROOSTER_GRAB, GameAction.ACTION_EVENT_PANCHO_CAUGHT_AFTER_FIGHT, GameAction.ACTION_DESTROY_PANCHO_ROOSTER, GameAction.ACTION_OBTAIN_PANCHO_ITEM}), 

            new( /* COND_USE_BATTERY_HUSTLER */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_TAKEN, false), new(GameEvent.EVENT_BATTERY_DELIVERED, true)}, 
            MomentType.MOMENT_MORNING,CharacterType.CHARACTER_MAIN,GameItem.ITEM_PICKABLE_CAR_BATTERY,ItemInteractionType.INTERACTION_USE,"",
            new GameAction[2]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_BACKWARDS, GameAction.ACTION_DIALOGUE_HUSTLER_GIVE_BATTERY}), 

            new( /* COND_OBSERVE_LOCKPICK */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_OBSERVE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_OBSERVE_LOCKPICK}), 

            new( /* COND_TAKE_DOG_BOWL */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_MAIN,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_TAKE,"",
            new GameAction[1]{GameAction.ACTION_DIALOGUE_TAKE_DOG_BOWL}), 

            new( /* COND_LAST */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            MomentType.MOMENT_ANY,CharacterType.CHARACTER_NONE,GameItem.ITEM_NONE,ItemInteractionType.INTERACTION_NONE,"",
            new GameAction[1]{GameAction.ACTION_NONE}), 

            /* > ATG 2 END < */
        };




        private static readonly ItemInfo[] _ItemInfo = new ItemInfo[(int)GameItem.ITEM_TOTAL]
        {
            /* > ATG 3 START < */
            new ( /* ITEM_PLAYER_MAIN */
            NameType.NAME_CHAR_MAIN,GameItemFamily.ITEM_FAMILY_TYPE_PLAYER,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_MAINCHAR_STEADY}),
            GameSprite.SPRITE_NONE,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_MAINCHAR,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_HIVE1_CHEST */
            NameType.NAME_ITEM_SECR_DESK,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(2){GameSprite.SPRITE_ITEM_CHEST_OPENED, GameSprite.SPRITE_ITEM_CHEST_CLOSED}),
            GameSprite.SPRITE_ITEM_CHEST_CLOSED,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OPEN_CHEST, ActionConditions.COND_CLOSE_CHEST}),

            new ( /* ITEM_CARDS_PICKABLE */
            NameType.NAME_ITEM_CARDS,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_ITEM_CARDS}),
            GameSprite.SPRITE_ITEM_CARDS,true,false,false,GameSprite.SPRITE_ITEM_CARDS_PICKABLE,GamePickableItem.ITEM_PICK_CARDS_PICKABLE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_TAKE_CARDS}),

            new ( /* ITEM_HIVE1_WARDROBE */
            NameType.NAME_ITEM_WARDROBE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OPEN_HIVE1_WARDROBE}),

            new ( /* ITEM_HIVE1_WARDROBE_OPENED */
            NameType.NAME_ITEM_WARDROBE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_ITEM_WARDROBE_OPENED}),
            GameSprite.SPRITE_ITEM_WARDROBE_OPENED,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_CLOSE_HIVE1_WARDROBE}),

            new ( /* ITEM_GENERIC_DOOR1 */
            NameType.NAME_ITEM_CROSS,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_HIVE1_NPC_REME */
            NameType.NAME_NPC_REME,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_REME_STEADY}),
            GameSprite.SPRITE_REME_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[4]{ActionConditions.COND_TALK_REME_1, ActionConditions.COND_USE_CARDS_REME, ActionConditions.COND_USE_SOAP_REME, ActionConditions.COND_USE_IDEA_ROACHES_REME}),

            new ( /* ITEM_GENERIC_DOOR2 */
            NameType.NAME_ITEM_CROSS,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_GENERIC_DOOR3 */
            NameType.NAME_ITEM_CROSS,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_HIVE1_PERFUME */
            NameType.NAME_ITEM_PERFUME,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_HIVE1_AD_BOARD */
            NameType.NAME_ITEM_AD_BOARD,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_HIVE1_AD_BOARD_1}),

            new ( /* ITEM_HIVE1_EXIT_DOOR */
            NameType.NAME_ITEM_CROSS,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_EXIT_HIVE1_HALL_1}),

            new ( /* ITEM_HIVE1_BASIN */
            NameType.NAME_ITEM_BASIN,GameItemFamily.ITEM_FAMILY_TYPE_NONE,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_SOAP_PICKABLE */
            NameType.NAME_ITEM_SOAP,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_SOAP}),
            GameSprite.SPRITE_PICKABLE_SOAP,true,false,false,GameSprite.SPRITE_PICKABLE_SOAP,GamePickableItem.ITEM_PICK_SOAP_PICKABLE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_TAKE_SOAP}),

            new ( /* ITEM_HIVE1_BED */
            NameType.NAME_ITEM_BED,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_AVOID_USE_BED_1, ActionConditions.COND_USE_BED_PENDING_DREAM_1, ActionConditions.COND_USE_HIVE1_BED}),

            new ( /* ITEM_STREET1_STH_DOOR */
            NameType.NAME_SOUTH_NEIGHBORHOOD,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_GO_STREET1_SOUTH_NEIGH}),

            new ( /* ITEM_STREET1_CENTER_DOOR */
            NameType.NAME_CITY_CENTER,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_STREET2_PERIPH_DOOR */
            NameType.NAME_CITY_PERIPH,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_PHARMACY_DOOR */
            NameType.NAME_PHARMACY,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_PHARMACY_REME_ILL_AND_PHARM */
            NameType.NAME_PHARMACIST_AND_REME,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_REME_WITH_PARHMACIST_STEADY}),
            GameSprite.SPRITE_REME_WITH_PARHMACIST_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_TALK_PHARMACIST_WITH_REME, ActionConditions.COND_OBSERVE_PHARMACIST_WITH_REME, ActionConditions.COND_USE_RECIPE_IDEA_PHARMACIST}),

            new ( /* ITEM_PHARMACY_NPC_OWNER */
            NameType.NAME_PHARMACIST,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_NPC_PHARMACY_OWNER}),
            GameSprite.SPRITE_NPC_PHARMACY_OWNER,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_TRY_TALK_PHARMACIST}),

            new ( /* ITEM_CITY1_UMBRELLA */
            NameType.NAME_UMBRELLA,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_CITY1_MANYO_UMBRELLA}),
            GameSprite.SPRITE_CITY1_MANYO_UMBRELLA,true,false,false,GameSprite.SPRITE_PICKABLE_UMBRELLA,GamePickableItem.ITEM_PICK_CITY1_UMBRELLA,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_TAKE_UMBRELLA_MORNING, ActionConditions.COND_TAKE_UMBRELLA_NIGHT}),

            new ( /* ITEM_ELMANYO_DOOR */
            NameType.NAME_ELMANYO,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_ELMANYO_OWNER */
            NameType.NAME_OWNER,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_MANYO_BOSS_STEADY}),
            GameSprite.SPRITE_MANYO_BOSS_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_TALK_MANYO_OWNER, ActionConditions.COND_OBSERVE_MANYO_OWNER, ActionConditions.COND_USE_WORK_IDEA_MANYO_OWNER}),

            new ( /* ITEM_STUFFED_DEER */
            NameType.NAME_STUFFED_DEER,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_TALK_DEER}),

            new ( /* ITEM_ELMANYO_OWNER_NIGHT */
            NameType.NAME_OWNER,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_TALK_MANYO_OWNER}),

            new ( /* ITEM_ELMANYO_CROWD */
            NameType.NAME_CROWD,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_HIVE1_POOR_MAN_WC */
            NameType.NAME_POOR_MAN_WC,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HIVE1_POOR_MAN_STEADY}),
            GameSprite.SPRITE_HIVE1_POOR_MAN_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_HIVE1_POOR_MAN_WC, ActionConditions.COND_TALK_POOR_MAN_WC}),

            new ( /* ITEM_HIVE1_ROACH_HEAD */
            NameType.NAME_ROACH,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HIVE1_ROACH_HEAD}),
            GameSprite.SPRITE_HIVE1_ROACH_HEAD,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_HIVE1_ROACH, ActionConditions.COND_TAKE_HIVE1_ROACH_HEAD}),

            new ( /* ITEM_HIVE1_PIPE */
            NameType.NAME_PIPE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_HIVE1_PIPE, ActionConditions.COND_OBSERVE_ITEM_HIVE1_PIPE_2}),

            new ( /* ITEM_HIVE1_VALVE_BOX */
            NameType.NAME_VALVE_BOX,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[5]{ActionConditions.COND_OBSERVE_ITEM_HIVE1_VALVE_BOX, ActionConditions.COND_OBSERVE_ITEM_HIVE1_VALVE_BOX_2, ActionConditions.COND_TAKE_VALVE_BOX_1, ActionConditions.COND_TAKE_VALVE_BOX_MORNING, ActionConditions.COND_USE_SHOELACE_VALVE_BOX}),

            new ( /* ITEM_HIVE1_BACKALLEY_PIPE */
            NameType.NAME_PIPE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE, ActionConditions.COND_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE_2}),

            new ( /* ITEM_HIVE1_SHOELACE */
            NameType.NAME_SHOELACE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HIVE1_SHOELACE}),
            GameSprite.SPRITE_HIVE1_SHOELACE,true,false,false,GameSprite.SPRITE_SHOELACE_PICKABLE,GamePickableItem.ITEM_PICK_HIVE1_SHOELACE,DetailType.PREFAB_NONE,false,
            new ActionConditions[4]{ActionConditions.COND_OBSERVE_ITEM_HIVE1_SHOELACE, ActionConditions.COND_TAKE_ITEM_HIVE1_SHOELACE, ActionConditions.COND_TAKE_ITEM_HIVE1_SHOELACE_NOT, ActionConditions.COND_TAKE_ITEM_HIVE1_SHOELACE_NOT_2}),

            new ( /* ITEM_HIVE1_VALVE */
            NameType.NAME_VALVE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HIVE1_VALVE_BOX_OPENED}),
            GameSprite.SPRITE_HIVE1_VALVE_BOX_OPENED,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_OBSERVE_ITEM_HIVE1_VALVE, ActionConditions.COND_TAKE_HIVE1_VALVE, ActionConditions.COND_TAKE_HIVE1_VALVE_2}),

            new ( /* ITEM_HIVE1_MAN_WC_CURED */
            NameType.NAME_ARTURO,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_ARTURO_STEADY}),
            GameSprite.SPRITE_ARTURO_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_HIVE1_MAN_WC_CURED, ActionConditions.COND_TALK_ITEM_HIVE1_MAN_WC_CURED}),

            new ( /* ITEM_EXTRAPERLO_INVITATION */
            NameType.NAME_INVITATION,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,true,false,false,GameSprite.SPRITE_PICKABLE_EXTRAPERLO,GamePickableItem.ITEM_PICK_EXTRAPERLO_INVITATION,DetailType.PREFAB_DETAIL_EXTRAPERLO,true,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_EXTRAPERLO_INVITATION_DETAIL */
            NameType.NAME_ANNOTATION,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL_1, ActionConditions.COND_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL_2}),

            new ( /* ITEM_PHARMACY_INKWELL */
            NameType.NAME_INKWELL,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PHARMACY_INKWELL_NORMAL}),
            GameSprite.SPRITE_PHARMACY_INKWELL_NORMAL,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[5]{ActionConditions.COND_OBSERVE_ITEM_PHARMACY_INKWELL, ActionConditions.COND_TAKE_INKWELL_NOT_1, ActionConditions.COND_TAKE_INKWELL_NOT_2, ActionConditions.COND_TAKE_INKWELL_NOT_3, ActionConditions.COND_USE_UMBRELLA_INKWELL}),

            new ( /* ITEM_PHARMACY_INK */
            NameType.NAME_INK,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PHARMACY_INKWELL_WASTED}),
            GameSprite.SPRITE_PHARMACY_INKWELL_WASTED,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_OBSERVE_ITEM_PHARMACY_INK, ActionConditions.COND_USE_INVITATION_INK, ActionConditions.COND_USE_INVITATION_INK_2}),

            new ( /* ITEM_NPC_FIK */
            NameType.NAME_FIK,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_FIK_STANDING}),
            GameSprite.SPRITE_FIK_STANDING,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_TALK_FIK}),

            new ( /* ITEM_DOOR_EXTRAPERLO */
            NameType.NAME_ITEM_CROSS,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_TRY_CROSS_EXTRAPERLO_DOOR}),

            new ( /* ITEM_FOREGROUND_EXTRP_WALL */
            NameType.NAME_ITEM_CROSS,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_FOREGROUND_EXTRAPERLO_WALL}),
            GameSprite.SPRITE_FOREGROUND_EXTRAPERLO_WALL,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_HIVE1_WATER_FLOWING */
            NameType.NAME_WATER_FLOWING,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(2){GameSprite.SPRITE_WATER_FLOW_BACKALLEY, GameSprite.SPRITE_WATER_FLOW_BACKALLEY_NIGHT}),
            GameSprite.SPRITE_WATER_FLOW_BACKALLEY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_DOOR_EXTRAPERLO_REAL */
            NameType.NAME_ITEM_CROSS,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_EXTRAPERLO_DOOR_OPENED}),
            GameSprite.SPRITE_EXTRAPERLO_DOOR_OPENED,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_NPC_GERMAN */
            NameType.NAME_GERMAN,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_GERMAN_WAITING}),
            GameSprite.SPRITE_GERMAN_WAITING,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_NPC_WAITER */
            NameType.NAME_WAITER,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_WAITER_STEADY}),
            GameSprite.SPRITE_WAITER_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[4]{ActionConditions.COND_TALK_WAITER_NO_INVITATION, ActionConditions.COND_USE_OLD_INVITATION_W_WAITER, ActionConditions.COND_USE_NEW_INVITATION_W_WAITER, ActionConditions.COND_TALK_WAITER_W_INVITATION}),

            new ( /* ITEM_NPC_UNKNOWN_WOMEN */
            NameType.NAME_UNKNOWN_GIRLS,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_UNKNOWN_WOMEN_STEADY}),
            GameSprite.SPRITE_UNKNOWN_WOMEN_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_TALK_UNKNOWN_WOMEN, ActionConditions.COND_TAKE_UNKNOWN_WOMEN}),

            new ( /* ITEM_NPC_ARTURO_EXTRAPERLO */
            NameType.NAME_ARTURO,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_ARTURO_STEADY}),
            GameSprite.SPRITE_ARTURO_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_OBSERVE_ITEM_NPC_ARTURO_EXTRAPERLO, ActionConditions.COND_TALK_ARTURO_DRUNK, ActionConditions.COND_TALK_ITEM_NPC_ARTURO_EXTRAPERLO}),

            new ( /* ITEM_NPC_CLOWN */
            NameType.NAME_CLOWN,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_CLOWN_STEADY}),
            GameSprite.SPRITE_CLOWN_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_TALK_CLOWN_DRUNK, ActionConditions.COND_TALK_ITEM_NPC_CLOWN}),

            new ( /* ITEM_NPC_SILVANA_EXTRAPERLO */
            NameType.NAME_SILVANA,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_SILVANA_STEADY_READING}),
            GameSprite.SPRITE_SILVANA_STEADY_READING,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_TALK_SILVANA_DRUNK, ActionConditions.COND_TALK_ITEM_NPC_SILVANA_EXTRAPERLO, ActionConditions.COND_TALK_SILVANA_OLIVE}),

            new ( /* ITEM_EXTRAPERLO_INVITATION_FOLDED */
            NameType.NAME_INVITATION,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_EXTRAPERLO_FOLDED}),
            GameSprite.SPRITE_PICKABLE_EXTRAPERLO_FOLDED,true,false,false,GameSprite.SPRITE_PICKABLE_EXTRAPERLO_FOLDED,GamePickableItem.ITEM_PICK_EXTRAPERLO_INVITATION_FOLDED,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_EXTRAPERLO_INVITATION_CORNER */
            NameType.NAME_CORNER,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_INVITATION_CORNER, ActionConditions.COND_TAKE_INVITATION_CORNER}),

            new ( /* ITEM_OBJECT_OLIVE_BOWL */
            NameType.NAME_OLIVE_BOWL,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_EXTRAPERLO_OLIVE_BOWL}),
            GameSprite.SPRITE_EXTRAPERLO_OLIVE_BOWL,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_OBSERVE_ITEM_OBJECT_OLIVE_BOWL, ActionConditions.COND_TAKE_OLIVE_FROM_BOWL, ActionConditions.COND_TAKE_OLIVE_FROM_BOWL_ALREADY}),

            new ( /* ITEM_OBJECT_BEER_FULL */
            NameType.NAME_BEER_FULL,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BEER_FULL}),
            GameSprite.SPRITE_BEER_FULL,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[4]{ActionConditions.COND_OBSERVE_ITEM_OBJECT_BEER_FULL, ActionConditions.COND_TAKE_BEER_FIRST_ROUND, ActionConditions.COND_TAKE_BEER_SECOND_ROUND, ActionConditions.COND_TAKE_BEER_THIRD_ROUND}),

            new ( /* ITEM_PICKABLE_OLIVE */
            NameType.NAME_OLIVE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_OLIVE}),
            GameSprite.SPRITE_PICKABLE_OLIVE,true,false,false,GameSprite.SPRITE_PICKABLE_OLIVE,GamePickableItem.ITEM_PICK_PICKABLE_OLIVE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_OLIVE}),

            new ( /* ITEM_INNOCENT_PLANT */
            NameType.NAME_INNOCENT_PLANT,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_INNOCENT_PLANT, ActionConditions.COND_USE_BLADDER_WITH_PLANT}),

            new ( /* ITEM_PICKABLE_BLADDER */
            NameType.NAME_FULL_BLADDER,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_BLADDER}),
            GameSprite.SPRITE_PICKABLE_BLADDER,true,false,false,GameSprite.SPRITE_PICKABLE_BLADDER,GamePickableItem.ITEM_PICK_PICKABLE_BLADDER,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_BLADDER}),

            new ( /* ITEM_NPC_SILVANA_EXTRAPERLO_GARD */
            NameType.NAME_SILVANA,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_SILVANA_STEADY_STANDING}),
            GameSprite.SPRITE_SILVANA_STEADY_STANDING,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_NPC_SILVANA_EXTRAPERLO_GARD_SEAT */
            NameType.NAME_SILVANA,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_SILVANA_SEATED_GARDEN_STEADY}),
            GameSprite.SPRITE_SILVANA_SEATED_GARDEN_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OK, ActionConditions.COND_TALK_ITEM_NPC_SILVANA_EXTRAPERLO_GARD_SEAT}),

            new ( /* ITEM_PAMFRY */
            NameType.NAME_CLIENT,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PAMFRY_SHOUTING}),
            GameSprite.SPRITE_PAMFRY_SHOUTING,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_FIK_EXTRAPERLO_GARDEN */
            NameType.NAME_FIK,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_FIK_STANDING}),
            GameSprite.SPRITE_FIK_STANDING,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_MAINCHAR_DREAM */
            NameType.NAME_CHAR_MAIN,GameItemFamily.ITEM_FAMILY_TYPE_PLAYER,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_NONE}),
            GameSprite.SPRITE_NONE,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_MAINCHAR_DREAM,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_DREAM_RADIO */
            NameType.NAME_RADIO,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_OBSERVE_ITEM_DREAM_RADIO, ActionConditions.COND_TAKE_DREAM_RADIO_ON, ActionConditions.COND_TAKE_DREAM_RADIO_OFF}),

            new ( /* ITEM_CLASSROOM_PORTRAIT */
            NameType.NAME_PORTRAIT,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_ITEM_CLASSROOM_PORTRAIT}),

            new ( /* ITEM_DREAM_CLOCK */
            NameType.NAME_CLOCK,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_ITEM_DREAM_CLOCK}),

            new ( /* ITEM_NPC_SULTAN */
            NameType.NAME_SULTAN,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_SULTAN_STEADY}),
            GameSprite.SPRITE_SULTAN_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_OBSERVE_ITEM_NPC_SULTAN, ActionConditions.COND_TALK_SULTAN_DREAM_1, ActionConditions.COND_USE_FIG_SULTAN}),

            new ( /* ITEM_NPC_PILAR_DREAM_1 */
            NameType.NAME_PILAR,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PILAR_STEADY}),
            GameSprite.SPRITE_PILAR_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_NPC_PILAR_DREAM_1, ActionConditions.COND_TALK_ITEM_NPC_PILAR_DREAM_1}),

            new ( /* ITEM_NPC_ALTER_EGO_1 */
            NameType.NAME_ALTER_EGO1,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_ALTER_EGO_STEADY}),
            GameSprite.SPRITE_ALTER_EGO_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_TALK_ITEM_NPC_ALTER_EGO_1, ActionConditions.COND_OBSERVE_ITEM_NPC_ALTER_EGO_1}),

            new ( /* ITEM_DOOR_DREAM_1_EXIT */
            NameType.NAME_ITEM_CROSS,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_DOG_DID_NOT_EAT}),

            new ( /* ITEM_BLANK */
            NameType.NAME_CHAR_MAIN,GameItemFamily.ITEM_FAMILY_TYPE_PLAYER,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_PICKABLE_FIG */
            NameType.NAME_FIG,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_FIG}),
            GameSprite.SPRITE_PICKABLE_FIG,true,false,false,GameSprite.SPRITE_PICKABLE_FIG,GamePickableItem.ITEM_PICK_PICKABLE_FIG,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_FIG, ActionConditions.COND_TAKE_ITEM_FIG}),

            new ( /* ITEM_PINPOINT_MAP */
            NameType.NAME_PINPOINT_MAP,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PINPOINT_MAP}),
            GameSprite.SPRITE_PINPOINT_MAP,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_PINPOINT_MAP,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_MAP_POINT_PERIPH_NEIGH */
            NameType.NAME_CITY_PERIPH,GameItemFamily.ITEM_FAMILY_TYPE_MAP_POINT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_MAP_POINT_CITY_CENTER */
            NameType.NAME_CITY_CENTER,GameItemFamily.ITEM_FAMILY_TYPE_MAP_POINT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_MAP_POINT_SOUTH_NEIGH */
            NameType.NAME_SOUTH_NEIGHBORHOOD,GameItemFamily.ITEM_FAMILY_TYPE_MAP_POINT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_GO_STREET1_SOUTH_NEIGH}),

            new ( /* ITEM_UNDER_BED */
            NameType.NAME_UNDER_BED,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_UNDER_BED}),

            new ( /* ITEM_PICKABLE_KEY_HIVE_ROOM */
            NameType.NAME_HIVE_ROOM_KEY,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_KEY_UNDER_BED}),
            GameSprite.SPRITE_KEY_UNDER_BED,true,false,false,GameSprite.SPRITE_PICKABLE_HIVE_ROOM_KEY,GamePickableItem.ITEM_PICK_PICKABLE_KEY_HIVE_ROOM,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ROOM_KEY_NOT_TAKEN, ActionConditions.COND_TAKE_HIVE_ROOM_KEY_PICKABLE}),

            new ( /* ITEM_PICKABLE_COIN25 */
            NameType.NAME_COIN25,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_COIN25}),
            GameSprite.SPRITE_PICKABLE_COIN25,true,false,false,GameSprite.SPRITE_PICKABLE_COIN25,GamePickableItem.ITEM_PICK_PICKABLE_COIN25,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_COIN25, ActionConditions.COND_TAKE_ITEM_PICKABLE_COIN25}),

            new ( /* ITEM_DOOR_SERVICE_HIVE */
            NameType.NAME_DOOR_SERVICE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_OBSERVE_DOOR_SERVICE_HIVE, ActionConditions.COND_TRY_CROSS_SERVICE_DOOR_LOCKED, ActionConditions.COND_USE_HIVE_KEY_SERVICE_DOOR}),

            new ( /* ITEM_DOOR_SERVICE_HIVE_OPENED */
            NameType.NAME_DOOR_SERVICE,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(2){GameSprite.SPRITE_SERVICE_DOOR_OPENED_DAY, GameSprite.SPRITE_SERVICE_DOOR_OPENED_NIGHT}),
            GameSprite.SPRITE_SERVICE_DOOR_OPENED_DAY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_GUMBALL_MACHINE */
            NameType.NAME_GUMBALL_MACHINE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_GUMBALL_MACHINE, ActionConditions.COND_USE_25COIN_GUMBALL_MACHINE}),

            new ( /* ITEM_PICKABLE_MIX_JAR */
            NameType.NAME_MIX_JAR,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(4){GameSprite.SPRITE_JUG_EMPTY, GameSprite.SPRITE_PICKABLE_MIX_JAR_IMPERFECT, GameSprite.SPRITE_PICKABLE_MIX_JAR_PERFECT, GameSprite.SPRITE_MIX_JAR_PERFECT_SWIRLING}),
            GameSprite.SPRITE_JUG_EMPTY,true,false,false,GameSprite.SPRITE_PICKABLE_MIX_JAR,GamePickableItem.ITEM_PICK_PICKABLE_MIX_JAR,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_ITEM_MIX_JAR}),

            new ( /* ITEM_PICKABLE_TAR_CAN */
            NameType.NAME_TAR_CAN,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_TAR_CAN}),
            GameSprite.SPRITE_TAR_CAN,true,false,false,GameSprite.SPRITE_PICKABLE_TAR_CAN,GamePickableItem.ITEM_PICK_PICKABLE_TAR_CAN,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_TAR_CAN, ActionConditions.COND_TAKE_TAR_CAN}),

            new ( /* ITEM_PICKABLE_HIVE_KEY_BROKEN */
            NameType.NAME_HIVE_KEY_BROKEN,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_HIVE_ROOM_KEY_BROKEN}),
            GameSprite.SPRITE_PICKABLE_HIVE_ROOM_KEY_BROKEN,true,false,false,GameSprite.SPRITE_PICKABLE_HIVE_ROOM_KEY_BROKEN,GamePickableItem.ITEM_PICK_PICKABLE_HIVE_KEY_BROKEN,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_HIVE_KEY_BROKEN}),

            new ( /* ITEM_SQUAT_WC */
            NameType.NAME_SQUAT_WC,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[4]{ActionConditions.COND_OBSERVE_ITEM_SQUAT_WC_AFTER_INCIDENT, ActionConditions.COND_OBSERVE_ITEM_SQUAT_WC, ActionConditions.COND_USE_IMPERFECT_MIX_JAR_SQUAT_WC, ActionConditions.COND_USE_PERFECT_MIX_JAR_SQUAT_WC}),

            new ( /* ITEM_PICKABLE_GUMBALL */
            NameType.NAME_GUMBALL,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_GUMBALL}),
            GameSprite.SPRITE_PICKABLE_GUMBALL,true,false,false,GameSprite.SPRITE_PICKABLE_GUMBALL,GamePickableItem.ITEM_PICK_PICKABLE_GUMBALL,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_GUMBALL}),

            new ( /* ITEM_CLATTERING_COIN */
            NameType.NAME_COIN25,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_COIN25}),
            GameSprite.SPRITE_PICKABLE_COIN25,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_COIN_IN_CRACK */
            NameType.NAME_COIN25,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_COIN_IN_CRACK}),
            GameSprite.SPRITE_COIN_IN_CRACK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_COIN_IN_CRACK, ActionConditions.COND_TRY_TAKE_COIN_IN_CRACK}),

            new ( /* ITEM_WINDOW_GIANT_ROACH */
            NameType.NAME_GIANT_ROACH,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_WINDOW_GIANT_ROACH}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_IDEA_FIND_JOB */
            NameType.NAME_MEMENTO_FIND_JOB_1,GameItemFamily.ITEM_FAMILY_TYPE_IDEA,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_MEMENTO_JOB}),
            GameSprite.SPRITE_MEMENTO_JOB,true,true,false,GameSprite.SPRITE_MEMENTO_JOB,GamePickableItem.ITEM_PICK_IDEA_FIND_JOB,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_IDEA_REME */
            NameType.NAME_MEMENTO_REME,GameItemFamily.ITEM_FAMILY_TYPE_IDEA,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_MEMENTO_REME}),
            GameSprite.SPRITE_MEMENTO_REME,true,true,false,GameSprite.SPRITE_MEMENTO_REME,GamePickableItem.ITEM_PICK_IDEA_REME,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_COMBINE_IDEAS_REME_ROACHES}),

            new ( /* ITEM_IDEA_ROACHES */
            NameType.NAME_MEMENTO_ROACHES,GameItemFamily.ITEM_FAMILY_TYPE_IDEA,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_MEMENTO_ROACHES}),
            GameSprite.SPRITE_MEMENTO_ROACHES,true,true,false,GameSprite.SPRITE_MEMENTO_ROACHES,GamePickableItem.ITEM_PICK_IDEA_ROACHES,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_COMBINE_IDEAS_ROACHES_REME}),

            new ( /* ITEM_LAB_MAGAZINE */
            NameType.NAME_LAB_MAGAZINE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_BLANK,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_LAB_MAGAZINE}),

            new ( /* ITEM_LAB_WORKDESK */
            NameType.NAME_LAB_WORKDESK,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_BLANK,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[6]{ActionConditions.COND_USE_ROACHES_IDEA_W_EXPERIMENT_TABLE, ActionConditions.COND_OBSERVE_EXPERIMENT_TABLE, ActionConditions.COND_TAKE_EXPERIMENT_TABLE_NOT, ActionConditions.COND_TAKE_EXPERIMENT_TABLE_NOT2, ActionConditions.COND_TAKE_EXPERIMENT_TABLE, ActionConditions.COND_USE_EMPTY_MIX_JAR_LAB_DESK}),

            new ( /* ITEM_PICKABLE_LAB_FLOORWASHER */
            NameType.NAME_FLOORWASHER,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HIVE1_LAB_FLOORWASHER}),
            GameSprite.SPRITE_HIVE1_LAB_FLOORWASHER,true,false,true,GameSprite.SPRITE_HIVE1_LAB_FLOORWASHER,GamePickableItem.ITEM_PICK_PICKABLE_LAB_FLOORWASHER,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_LAB_FLOORWASHER, ActionConditions.COND_TAKE_FLOORWASHER}),

            new ( /* ITEM_PICKABLE_LAB_DETERGENT */
            NameType.NAME_DETERGENT,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HIVE1_LAB_DETERGENT}),
            GameSprite.SPRITE_HIVE1_LAB_DETERGENT,true,false,true,GameSprite.SPRITE_HIVE1_LAB_DETERGENT,GamePickableItem.ITEM_PICK_PICKABLE_LAB_DETERGENT,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_LAB_DETERGENT, ActionConditions.COND_TAKE_DETERGENT}),

            new ( /* ITEM_PICKABLE_LAB_INSECTICIDE */
            NameType.NAME_INSECTICIDE,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HIVE1_LAB_INSECTICIDE}),
            GameSprite.SPRITE_HIVE1_LAB_INSECTICIDE,true,false,true,GameSprite.SPRITE_HIVE1_LAB_INSECTICIDE,GamePickableItem.ITEM_PICK_PICKABLE_LAB_INSECTICIDE,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_LAB_INSECTICIDE, ActionConditions.COND_TAKE_INSECTICIDE}),

            new ( /* ITEM_PICKABLE_LAB_VARNISH */
            NameType.NAME_VARNISH,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HIVE1_LAB_VARNISH}),
            GameSprite.SPRITE_HIVE1_LAB_VARNISH,true,false,true,GameSprite.SPRITE_HIVE1_LAB_VARNISH,GamePickableItem.ITEM_PICK_PICKABLE_LAB_VARNISH,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_PICKABLE_LAB_VARNISH, ActionConditions.COND_TAKE_VARNISH}),

            new ( /* ITEM_RUSTY_SPRING */
            NameType.NAME_RUSTY_SPRING,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[4]{ActionConditions.COND_OBSERVE_ITEM_RUSTY_SPRING, ActionConditions.COND_USE_BROKEN_KEY_RUSTY_SPRING, ActionConditions.COND_USE_BROKEN_KEY_RUSTY_SPRING_NOT, ActionConditions.COND_USE_BROKEN_KEY_RUSTY_SPRING_NOT_2}),

            new ( /* ITEM_PICKABLE_RUST_POWDER */
            NameType.NAME_RUST_POWDER,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,true,false,false,GameSprite.SPRITE_PICKABLE_RUST_POWDER,GamePickableItem.ITEM_PICK_PICKABLE_RUST_POWDER,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_ITEM_RUST_POWDER, ActionConditions.COND_TAKE_ITEM_RUST_POWDER}),

            new ( /* ITEM_KEY_SCRATCHER */
            NameType.NAME_HIVE_ROOM_KEY,GameItemFamily.ITEM_FAMILY_TYPE_NONE,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_HIVE_ROOM_KEY_BROKEN}),
            GameSprite.SPRITE_PICKABLE_HIVE_ROOM_KEY_BROKEN,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_RUST_UNITS_GENERATOR */
            NameType.NAME_RUST_POWDER,GameItemFamily.ITEM_FAMILY_TYPE_NONE,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_LAB_JUG */
            NameType.NAME_MIX_JAR,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(2){GameSprite.SPRITE_JUG_EMPTY, GameSprite.SPRITE_JUG_LIQUID_MASK}),
            GameSprite.SPRITE_JUG_EMPTY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[7]{ActionConditions.COND_OBSERVE_ITEM_MIX_JAR, ActionConditions.COND_USE_FLOORWASHER_JUG, ActionConditions.COND_USE_DETERGENT_JUG, ActionConditions.COND_USE_INSECTICIDE_JUG, ActionConditions.COND_USE_VARNISH_JUG, ActionConditions.COND_USE_RUST_JUG, ActionConditions.COND_OK}),

            new ( /* ITEM_PICKABLE_IMPERFECT_MIX_JAR */
            NameType.NAME_IMPERFECT_MIX_JAR,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_MIX_JAR_IMPERFECT}),
            GameSprite.SPRITE_PICKABLE_MIX_JAR_IMPERFECT,true,false,false,GameSprite.SPRITE_PICKABLE_MIX_JAR_IMPERFECT,GamePickableItem.ITEM_PICK_PICKABLE_IMPERFECT_MIX_JAR,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_IMPERFECT_MIX_JAR, ActionConditions.COND_TAKE_IMPERFECT_MIX_JAR}),

            new ( /* ITEM_PICKABLE_PERFECT_MIX_JAR */
            NameType.NAME_PERFECT_MIX_JAR,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_MIX_JAR_PERFECT}),
            GameSprite.SPRITE_PICKABLE_MIX_JAR_PERFECT,true,false,false,GameSprite.SPRITE_PICKABLE_MIX_JAR_PERFECT,GamePickableItem.ITEM_PICK_PICKABLE_PERFECT_MIX_JAR,DetailType.PREFAB_NONE,false,
            new ActionConditions[2]{ActionConditions.COND_OBSERVE_PERFECT_MIX_JAR, ActionConditions.COND_TAKE_PERFECT_MIX_JAR}),

            new ( /* ITEM_DECO_STREET1_FACHADE */
            NameType.NAME_CHAR_MAIN,GameItemFamily.ITEM_FAMILY_TYPE_NONE,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_CITY1_STREET1_MOV_FACHADE}),
            GameSprite.SPRITE_NONE,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_DECO_STREET1_BLIND */
            NameType.NAME_CHAR_MAIN,GameItemFamily.ITEM_FAMILY_TYPE_NONE,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_CITY1_STREET1_MOV_BLIND}),
            GameSprite.SPRITE_NONE,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_MAP_POINT_SLUM_FACTORY */
            NameType.NAME_SLUM_FACTORY,GameItemFamily.ITEM_FAMILY_TYPE_MAP_POINT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_NPC_MATRIARCH */
            NameType.NAME_MATRIARCH,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_MATRIARCH_STEADY}),
            GameSprite.SPRITE_MATRIARCH_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_TALK_MATRIARCH, ActionConditions.COND_USE_RECIPE_IDEA_MATRIARCH, ActionConditions.COND_OBSERVE_MATRIARCH}),

            new ( /* ITEM_IDEA_RECIPE */
            NameType.NAME_MEMENTO_RECIPE_MISSION,GameItemFamily.ITEM_FAMILY_TYPE_IDEA,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_MEMENTO_RECIPE}),
            GameSprite.SPRITE_MEMENTO_RECIPE,true,true,false,GameSprite.SPRITE_MEMENTO_RECIPE,GamePickableItem.ITEM_PICK_IDEA_RECIPE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_NPC_SLUM_KIDS */
            NameType.NAME_SLUM_KIDS,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_SLUM_KIDS_STEADY}),
            GameSprite.SPRITE_SLUM_KIDS_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[4]{ActionConditions.COND_OBSERVE_SLUM_KIDS, ActionConditions.COND_TALK_SLUM_KIDS, ActionConditions.COND_USE_ROOSTER_KIDS, ActionConditions.COND_USE_ROOSTER_KIDS_NOT}),

            new ( /* ITEM_IDEA_SLUM_PEOPLE */
            NameType.NAME_MEMENTO_SLUM_PEOPLE,GameItemFamily.ITEM_FAMILY_TYPE_IDEA,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_MEMENTO_SLUM_PEOPLE}),
            GameSprite.SPRITE_MEMENTO_SLUM_PEOPLE,true,true,false,GameSprite.SPRITE_MEMENTO_SLUM_PEOPLE,GamePickableItem.ITEM_PICK_IDEA_SLUM_PEOPLE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_PICKABLE_ROOSTER_PANCHO */
            NameType.NAME_ROOSTER_PANCHO,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_ROOSTER_PANCHO_STEADY}),
            GameSprite.SPRITE_ROOSTER_PANCHO_STEADY,true,false,false,GameSprite.SPRITE_PICKABLE_ROOSTER,GamePickableItem.ITEM_PICK_PICKABLE_ROOSTER_PANCHO,DetailType.PREFAB_NONE,false,
            new ActionConditions[4]{ActionConditions.COND_OBSERVE_ROOSTER_PANCHO_IN_GAME, ActionConditions.COND_TAKE_ROOSTER_PANCHO_IN_GAME, ActionConditions.COND_OBSERVE_ROOSTER_PANCHO_IN_INVENTORY, ActionConditions.COND_TAKE_ROOSTER_PANCHO_AFTER_FIGHT}),

            new ( /* ITEM_DOOR_FISHERMEN */
            NameType.NAME_PORCH,GameItemFamily.ITEM_FAMILY_TYPE_DOOR,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            new ( /* ITEM_HUSTLER */
            NameType.NAME_HUSTLER,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_HUSTLER_STEADY}),
            GameSprite.SPRITE_HUSTLER_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[5]{ActionConditions.COND_TALK_HUSTLER, ActionConditions.COND_OBSERVE_HUSTLER, ActionConditions.COND_USE_SOAP_HUSTLER, ActionConditions.COND_USE_BROKEN_KEY_HUSTLER, ActionConditions.COND_USE_BATTERY_HUSTLER}),

            new ( /* ITEM_BAD_DOG */
            NameType.NAME_BAD_DOG,GameItemFamily.ITEM_FAMILY_TYPE_NPC,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BAD_DOG_STEADY}),
            GameSprite.SPRITE_BAD_DOG_STEADY,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_BAD_DOG}),

            new ( /* ITEM_DOG_BOWL */
            NameType.NAME_DOG_BOWL,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_USE_ROOSTER_DOG_BOWL, ActionConditions.COND_OBSERVE_DOG_BOWL, ActionConditions.COND_TAKE_DOG_BOWL}),

            new ( /* ITEM_CAR_FACTORY */
            NameType.NAME_CAR,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_CAR_FACTORY}),

            new ( /* ITEM_CAR_FACTORY_BONNET */
            NameType.NAME_CAR_BONNET,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[5]{ActionConditions.COND_OBSERVE_NOT_INTERESTED_CAR, ActionConditions.COND_TAKE_NOT_INTERESTED_CAR, ActionConditions.COND_TAKE_BONNET_CLOSED, ActionConditions.COND_TAKE_BONNET_OPENED, ActionConditions.COND_OBSERVE_BONNET_OPENED}),

            new ( /* ITEM_CAR_FACTORY_BOOT_LID */
            NameType.NAME_CAR_BOOT_LID,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_CAR_FACTORY_BOOTLID_OPENED}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[5]{ActionConditions.COND_OBSERVE_NOT_INTERESTED_CAR, ActionConditions.COND_TAKE_NOT_INTERESTED_CAR, ActionConditions.COND_TAKE_BOOTLID_CLOSED, ActionConditions.COND_TAKE_BOOTLID_OPENED, ActionConditions.COND_OBSERVE_BOOTLID_OPENED}),

            new ( /* ITEM_CAR_BOOT_LID_WIRES */
            NameType.NAME_WIRES,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_BOOTLID_WIRES}),

            new ( /* ITEM_PICKABLE_CAR_BATTERY */
            NameType.NAME_CAR_BATTERY,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(2){GameSprite.SPRITE_CAR_BATTERY_CLAMPS_REMOVED, GameSprite.SPRITE_CAR_BATTERY_REMOVED}),
            GameSprite.SPRITE_BLANK,true,false,false,GameSprite.SPRITE_PICKABLE_CAR_BATTERY,GamePickableItem.ITEM_PICK_PICKABLE_CAR_BATTERY,DetailType.PREFAB_NONE,false,
            new ActionConditions[3]{ActionConditions.COND_TAKE_BATTERY_WITH_CLAMPS, ActionConditions.COND_OBSERVE_BATTERY, ActionConditions.COND_TAKE_BATERY_WITHOUT_CLAMPS}),

            new ( /* ITEM_BATTERY_CLAMP */
            NameType.NAME_BATTERY_CLAMP,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_BLANK}),
            GameSprite.SPRITE_BLANK,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_TAKE_BATTERY_CLAMPS}),

            new ( /* ITEM_PICKABLE_LOCKPICK */
            NameType.NAME_LOCKPICK,GameItemFamily.ITEM_FAMILY_TYPE_OBJECT,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_PICKABLE_LOCKPICK}),
            GameSprite.SPRITE_PICKABLE_LOCKPICK,true,false,false,GameSprite.SPRITE_PICKABLE_LOCKPICK,GamePickableItem.ITEM_PICK_PICKABLE_LOCKPICK,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OBSERVE_LOCKPICK}),

            new ( /* ITEM_LAST */
            NameType.NAME_NPC_LAST,GameItemFamily.ITEM_FAMILY_TYPE_NONE,new(new HashSet<GameSprite>(1){GameSprite.SPRITE_LAST}),
            GameSprite.SPRITE_LAST,false,false,false,GameSprite.SPRITE_NONE,GamePickableItem.ITEM_PICK_NONE,DetailType.PREFAB_NONE,false,
            new ActionConditions[1]{ActionConditions.COND_OK}),

            /* > ATG 3 END < */
        };

        private static readonly GameItem[] _PickableToItem = new GameItem[(int)GamePickableItem.ITEM_PICK_TOTAL]
        {
            /* > ATG 4 START < */
            GameItem.ITEM_CARDS_PICKABLE,	/* ITEM_PICK_CARDS_PICKABLE */
            GameItem.ITEM_SOAP_PICKABLE,	/* ITEM_PICK_SOAP_PICKABLE */
            GameItem.ITEM_CITY1_UMBRELLA,	/* ITEM_PICK_CITY1_UMBRELLA */
            GameItem.ITEM_HIVE1_SHOELACE,	/* ITEM_PICK_HIVE1_SHOELACE */
            GameItem.ITEM_EXTRAPERLO_INVITATION,	/* ITEM_PICK_EXTRAPERLO_INVITATION */
            GameItem.ITEM_EXTRAPERLO_INVITATION_FOLDED,	/* ITEM_PICK_EXTRAPERLO_INVITATION_FOLDED */
            GameItem.ITEM_PICKABLE_OLIVE,	/* ITEM_PICK_PICKABLE_OLIVE */
            GameItem.ITEM_PICKABLE_BLADDER,	/* ITEM_PICK_PICKABLE_BLADDER */
            GameItem.ITEM_PICKABLE_FIG,	/* ITEM_PICK_PICKABLE_FIG */
            GameItem.ITEM_PICKABLE_KEY_HIVE_ROOM,	/* ITEM_PICK_PICKABLE_KEY_HIVE_ROOM */
            GameItem.ITEM_PICKABLE_COIN25,	/* ITEM_PICK_PICKABLE_COIN25 */
            GameItem.ITEM_PICKABLE_MIX_JAR,	/* ITEM_PICK_PICKABLE_MIX_JAR */
            GameItem.ITEM_PICKABLE_TAR_CAN,	/* ITEM_PICK_PICKABLE_TAR_CAN */
            GameItem.ITEM_PICKABLE_HIVE_KEY_BROKEN,	/* ITEM_PICK_PICKABLE_HIVE_KEY_BROKEN */
            GameItem.ITEM_PICKABLE_GUMBALL,	/* ITEM_PICK_PICKABLE_GUMBALL */
            GameItem.ITEM_IDEA_FIND_JOB,	/* ITEM_PICK_IDEA_FIND_JOB */
            GameItem.ITEM_IDEA_REME,	/* ITEM_PICK_IDEA_REME */
            GameItem.ITEM_IDEA_ROACHES,	/* ITEM_PICK_IDEA_ROACHES */
            GameItem.ITEM_PICKABLE_LAB_FLOORWASHER,	/* ITEM_PICK_PICKABLE_LAB_FLOORWASHER */
            GameItem.ITEM_PICKABLE_LAB_DETERGENT,	/* ITEM_PICK_PICKABLE_LAB_DETERGENT */
            GameItem.ITEM_PICKABLE_LAB_INSECTICIDE,	/* ITEM_PICK_PICKABLE_LAB_INSECTICIDE */
            GameItem.ITEM_PICKABLE_LAB_VARNISH,	/* ITEM_PICK_PICKABLE_LAB_VARNISH */
            GameItem.ITEM_PICKABLE_RUST_POWDER,	/* ITEM_PICK_PICKABLE_RUST_POWDER */
            GameItem.ITEM_PICKABLE_IMPERFECT_MIX_JAR,	/* ITEM_PICK_PICKABLE_IMPERFECT_MIX_JAR */
            GameItem.ITEM_PICKABLE_PERFECT_MIX_JAR,	/* ITEM_PICK_PICKABLE_PERFECT_MIX_JAR */
            GameItem.ITEM_IDEA_RECIPE,	/* ITEM_PICK_IDEA_RECIPE */
            GameItem.ITEM_IDEA_SLUM_PEOPLE,	/* ITEM_PICK_IDEA_SLUM_PEOPLE */
            GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,	/* ITEM_PICK_PICKABLE_ROOSTER_PANCHO */
            GameItem.ITEM_PICKABLE_CAR_BATTERY,	/* ITEM_PICK_PICKABLE_CAR_BATTERY */
            GameItem.ITEM_PICKABLE_LOCKPICK,	/* ITEM_PICK_PICKABLE_LOCKPICK */
            /* > ATG 4 END < */
        };

        private static readonly GameSprite[] _PickableSprite = new GameSprite[(int)GamePickableItem.ITEM_PICK_TOTAL]
        {
            /* > ATG 5 START < */
            GameSprite.SPRITE_ITEM_CARDS_PICKABLE,	/* ITEM_PICK_CARDS_PICKABLE */
            GameSprite.SPRITE_PICKABLE_SOAP,	/* ITEM_PICK_SOAP_PICKABLE */
            GameSprite.SPRITE_PICKABLE_UMBRELLA,	/* ITEM_PICK_CITY1_UMBRELLA */
            GameSprite.SPRITE_SHOELACE_PICKABLE,	/* ITEM_PICK_HIVE1_SHOELACE */
            GameSprite.SPRITE_PICKABLE_EXTRAPERLO,	/* ITEM_PICK_EXTRAPERLO_INVITATION */
            GameSprite.SPRITE_PICKABLE_EXTRAPERLO_FOLDED,	/* ITEM_PICK_EXTRAPERLO_INVITATION_FOLDED */
            GameSprite.SPRITE_PICKABLE_OLIVE,	/* ITEM_PICK_PICKABLE_OLIVE */
            GameSprite.SPRITE_PICKABLE_BLADDER,	/* ITEM_PICK_PICKABLE_BLADDER */
            GameSprite.SPRITE_PICKABLE_FIG,	/* ITEM_PICK_PICKABLE_FIG */
            GameSprite.SPRITE_PICKABLE_HIVE_ROOM_KEY,	/* ITEM_PICK_PICKABLE_KEY_HIVE_ROOM */
            GameSprite.SPRITE_PICKABLE_COIN25,	/* ITEM_PICK_PICKABLE_COIN25 */
            GameSprite.SPRITE_PICKABLE_MIX_JAR,	/* ITEM_PICK_PICKABLE_MIX_JAR */
            GameSprite.SPRITE_PICKABLE_TAR_CAN,	/* ITEM_PICK_PICKABLE_TAR_CAN */
            GameSprite.SPRITE_PICKABLE_HIVE_ROOM_KEY_BROKEN,	/* ITEM_PICK_PICKABLE_HIVE_KEY_BROKEN */
            GameSprite.SPRITE_PICKABLE_GUMBALL,	/* ITEM_PICK_PICKABLE_GUMBALL */
            GameSprite.SPRITE_MEMENTO_JOB,	/* ITEM_PICK_IDEA_FIND_JOB */
            GameSprite.SPRITE_MEMENTO_REME,	/* ITEM_PICK_IDEA_REME */
            GameSprite.SPRITE_MEMENTO_ROACHES,	/* ITEM_PICK_IDEA_ROACHES */
            GameSprite.SPRITE_HIVE1_LAB_FLOORWASHER,	/* ITEM_PICK_PICKABLE_LAB_FLOORWASHER */
            GameSprite.SPRITE_HIVE1_LAB_DETERGENT,	/* ITEM_PICK_PICKABLE_LAB_DETERGENT */
            GameSprite.SPRITE_HIVE1_LAB_INSECTICIDE,	/* ITEM_PICK_PICKABLE_LAB_INSECTICIDE */
            GameSprite.SPRITE_HIVE1_LAB_VARNISH,	/* ITEM_PICK_PICKABLE_LAB_VARNISH */
            GameSprite.SPRITE_PICKABLE_RUST_POWDER,	/* ITEM_PICK_PICKABLE_RUST_POWDER */
            GameSprite.SPRITE_PICKABLE_MIX_JAR_IMPERFECT,	/* ITEM_PICK_PICKABLE_IMPERFECT_MIX_JAR */
            GameSprite.SPRITE_PICKABLE_MIX_JAR_PERFECT,	/* ITEM_PICK_PICKABLE_PERFECT_MIX_JAR */
            GameSprite.SPRITE_MEMENTO_RECIPE,	/* ITEM_PICK_IDEA_RECIPE */
            GameSprite.SPRITE_MEMENTO_SLUM_PEOPLE,	/* ITEM_PICK_IDEA_SLUM_PEOPLE */
            GameSprite.SPRITE_PICKABLE_ROOSTER,	/* ITEM_PICK_PICKABLE_ROOSTER_PANCHO */
            GameSprite.SPRITE_PICKABLE_CAR_BATTERY,	/* ITEM_PICK_PICKABLE_CAR_BATTERY */
            GameSprite.SPRITE_PICKABLE_LOCKPICK,	/* ITEM_PICK_PICKABLE_LOCKPICK */
            /* > ATG 5 END < */
        };

        private static readonly MementoParentInfo[] _MementoParentInfo = new MementoParentInfo[(int)MementoParent.MEMENTO_PARENT_TOTAL]
        {
            /* > ATG 6 START < */
            /* MEMENTO_PARENT_JOB_FIND_1 */
            new(
            NameType.NAME_MEMENTO_FIND_JOB_1,GameSprite.SPRITE_MEMENTO_JOB,GameItem.ITEM_IDEA_FIND_JOB,CharacterType.CHARACTER_MAIN,
            new Memento[3]{Memento.MEMENTO_JOB_FIND_1_1, Memento.MEMENTO_JOB_FIND_1_2, Memento.MEMENTO_JOB_FIND_1_3}
            ),

            /* MEMENTO_PARENT_REME */
            new(
            NameType.NAME_MEMENTO_REME,GameSprite.SPRITE_MEMENTO_REME,GameItem.ITEM_IDEA_REME,CharacterType.CHARACTER_MAIN,
            new Memento[2]{Memento.MEMENTO_REME_1, Memento.MEMENTO_REME_2}
            ),

            /* MEMENTO_PARENT_RECIPE_MISSION */
            new(
            NameType.NAME_MEMENTO_RECIPE_MISSION,GameSprite.SPRITE_MEMENTO_RECIPE,GameItem.ITEM_IDEA_RECIPE,CharacterType.CHARACTER_MAIN,
            new Memento[3]{Memento.MEMENTO_RECIPE_MISSION_1, Memento.MEMENTO_RECIPE_MISSION_2, Memento.MEMENTO_RECIPE_MISSION_3}
            ),

            /* MEMENTO_PARENT_ROACHES */
            new(
            NameType.NAME_MEMENTO_ROACHES,GameSprite.SPRITE_MEMENTO_ROACHES,GameItem.ITEM_IDEA_ROACHES,CharacterType.CHARACTER_MAIN,
            new Memento[2]{Memento.MEMENTO_ROACHES_1, Memento.MEMENTO_ROACHES_2}
            ),

            /* MEMENTO_PARENT_HIVE_LAB */
            new(
            NameType.NAME_MEMENTO_HIVE_LAB,GameSprite.SPRITE_MEMENTO_HIVE_LAB,GameItem.ITEM_NONE,CharacterType.CHARACTER_MAIN,
            new Memento[3]{Memento.MEMENTO_HIVE_LAB_1, Memento.MEMENTO_HIVE_LAB_2, Memento.MEMENTO_HIVE_LAB_3}
            ),

            /* MEMENTO_PARENT_SLUM_PEOPLE */
            new(
            NameType.NAME_MEMENTO_SLUM_PEOPLE,GameSprite.SPRITE_MEMENTO_SLUM_PEOPLE,GameItem.ITEM_IDEA_SLUM_PEOPLE,CharacterType.CHARACTER_MAIN,
            new Memento[6]{Memento.MEMENTO_SLUM_PEOPLE_1, Memento.MEMENTO_SLUM_PEOPLE_2, Memento.MEMENTO_SLUM_PEOPLE_3, Memento.MEMENTO_SLUM_PEOPLE_4, Memento.MEMENTO_SLUM_PEOPLE_5, Memento.MEMENTO_SLUM_PEOPLE_6}
            ),

            /* MEMENTO_PARENT_POOR_MAN_WC */
            new(
            NameType.NAME_MEMENTO_PARENT_POOR_MAN_WC,GameSprite.SPRITE_MEMENTO_POOR_MAN_WC,GameItem.ITEM_NONE,CharacterType.CHARACTER_MAIN,
            new Memento[3]{Memento.MEMENTO_POOR_MAN_WC_1, Memento.MEMENTO_POOR_MAN_WC_2, Memento.MEMENTO_POOR_MAN_WC_3}
            ),

            /* MEMENTO_PARENT_LAST */
            new(
            NameType.NAME_NPC_LAST,GameSprite.SPRITE_NONE,GameItem.ITEM_NONE,CharacterType.CHARACTER_MAIN,
            new Memento[1]{Memento.MEMENTO_LAST}
            ),

            /* > ATG 6 END < */
        };

        private static readonly MementoInfo[] _MementoInfo = new MementoInfo[(int)Memento.MEMENTO_TOTAL]
        {
            /* > ATG 7 START < */
            /* MEMENTO_JOB_FIND_1_1 */
            new(MementoParent.MEMENTO_PARENT_JOB_FIND_1,DialogPhrase.PHRASE_MEMENTO_FIND_JOB_1,false),
            /* MEMENTO_JOB_FIND_1_2 */
            new(MementoParent.MEMENTO_PARENT_JOB_FIND_1,DialogPhrase.PHRASE_OBSERVE_HIVE1_AD_BOARD_1,false),
            /* MEMENTO_JOB_FIND_1_3 */
            new(MementoParent.MEMENTO_PARENT_JOB_FIND_1,DialogPhrase.PHRASE_MEMENTO_FIND_JOB_3,false),
            /* MEMENTO_REME_1 */
            new(MementoParent.MEMENTO_PARENT_REME,DialogPhrase.PHRASE_MEMENTO_REME_1,false),
            /* MEMENTO_REME_2 */
            new(MementoParent.MEMENTO_PARENT_REME,DialogPhrase.PHRASE_MEMENTO_REME_2,false),
            /* MEMENTO_ROACHES_1 */
            new(MementoParent.MEMENTO_PARENT_ROACHES,DialogPhrase.PHRASE_MEMENTO_ROACHES_1,false),
            /* MEMENTO_ROACHES_2 */
            new(MementoParent.MEMENTO_PARENT_ROACHES,DialogPhrase.PHRASE_MEMENTO_ROACHES_2,false),
            /* MEMENTO_HIVE_LAB_1 */
            new(MementoParent.MEMENTO_PARENT_HIVE_LAB,DialogPhrase.PHRASE_MEMENTO_HIVE_LAB_1,false),
            /* MEMENTO_HIVE_LAB_2 */
            new(MementoParent.MEMENTO_PARENT_HIVE_LAB,DialogPhrase.PHRASE_MEMENTO_HIVE_LAB_2,false),
            /* MEMENTO_HIVE_LAB_3 */
            new(MementoParent.MEMENTO_PARENT_HIVE_LAB,DialogPhrase.PHRASE_MEMENTO_HIVE_LAB_3,true),
            /* MEMENTO_RECIPE_MISSION_1 */
            new(MementoParent.MEMENTO_PARENT_RECIPE_MISSION,DialogPhrase.PHRASE_MEMENTO_RECIPE_MISSION_1,false),
            /* MEMENTO_RECIPE_MISSION_2 */
            new(MementoParent.MEMENTO_PARENT_RECIPE_MISSION,DialogPhrase.PHRASE_MEMENTO_RECIPE_MISSION_2,false),
            /* MEMENTO_RECIPE_MISSION_3 */
            new(MementoParent.MEMENTO_PARENT_RECIPE_MISSION,DialogPhrase.PHRASE_MEMENTO_RECIPE_MISSION_3,false),
            /* MEMENTO_SLUM_PEOPLE_1 */
            new(MementoParent.MEMENTO_PARENT_SLUM_PEOPLE,DialogPhrase.PHRASE_MEMENTO_SLUM_PEOPLE_1,false),
            /* MEMENTO_SLUM_PEOPLE_2 */
            new(MementoParent.MEMENTO_PARENT_SLUM_PEOPLE,DialogPhrase.PHRASE_MEMENTO_SLUM_PEOPLE_2,false),
            /* MEMENTO_SLUM_PEOPLE_3 */
            new(MementoParent.MEMENTO_PARENT_SLUM_PEOPLE,DialogPhrase.PHRASE_MEMENTO_SLUM_PEOPLE_3,false),
            /* MEMENTO_SLUM_PEOPLE_4 */
            new(MementoParent.MEMENTO_PARENT_SLUM_PEOPLE,DialogPhrase.PHRASE_MEMENTO_SLUM_PEOPLE_4,false),
            /* MEMENTO_SLUM_PEOPLE_5 */
            new(MementoParent.MEMENTO_PARENT_SLUM_PEOPLE,DialogPhrase.PHRASE_MEMENTO_SLUM_PEOPLE_5,false),
            /* MEMENTO_SLUM_PEOPLE_6 */
            new(MementoParent.MEMENTO_PARENT_SLUM_PEOPLE,DialogPhrase.PHRASE_MEMENTO_SLUM_PEOPLE_6,false),
            /* MEMENTO_POOR_MAN_WC_1 */
            new(MementoParent.MEMENTO_PARENT_POOR_MAN_WC,DialogPhrase.PHRASE_MEMENTO_POOR_MAN_WC_1,false),
            /* MEMENTO_POOR_MAN_WC_2 */
            new(MementoParent.MEMENTO_PARENT_POOR_MAN_WC,DialogPhrase.PHRASE_MEMENTO_POOR_MAN_WC_2,false),
            /* MEMENTO_POOR_MAN_WC_3 */
            new(MementoParent.MEMENTO_PARENT_POOR_MAN_WC,DialogPhrase.PHRASE_MEMENTO_POOR_MAN_WC_3,true),
            /* MEMENTO_LAST */
            new(MementoParent.MEMENTO_PARENT_LAST,DialogPhrase.PHRASE_NONE,false),
            /* > ATG 7 END < */
        };

        private static readonly DetailInfo[] _DetailInfo = new DetailInfo[(int)DetailType.DETAIL_TOTAL]
        {
            /* > ATG 8 START < */
            new(PrefabEnum.PREFAB_DETAIL_EXTRAPERLO), /* PREFAB_DETAIL_EXTRAPERLO */ 
            new(PrefabEnum.PREFAB_MAINCHARACTER), /* PREFAB_MAINCHAR */ 
            new(PrefabEnum.PREFAB_MAINCHARACTER_SEATED), /* PREFAB_MAINCHAR_SEATED */ 
            new(PrefabEnum.PREFAB_MAINCHARACTER_DREAM), /* PREFAB_MAINCHAR_DREAM */ 
            new(PrefabEnum.PREFAB_MAINCHARACTER_BED), /* PREFAB_MAINCHAR_BED */ 
            new(PrefabEnum.PREFAB_PINPOINT_MAP), /* PREFAB_PINPOINT_MAP */ 
            new(PrefabEnum.PREFAB_RUST_UNIT), /* PREFAB_RUST_UNIT */ 
            new(PrefabEnum.PREFAB_NONE), /* DETAIL_LAST */ 
            /* > ATG 8 END < */
        };

        private static readonly ActionInfo[] _ActionInfo = new ActionInfo[(int)GameAction.ACTION_TOTAL]
        {
            /* > ATG 9 START < */
            new( /* ACTION_NONE */
            false,ActionType.ACTION_TYPE_NONE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DAY_MOMENT_DAY */
            false,ActionType.ACTION_TYPE_CHANGE_MOMENT_DAY,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_MORNING,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DAY_MOMENT_NIGHT */
            false,ActionType.ACTION_TYPE_CHANGE_MOMENT_DAY,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_NIGHT,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_INITIAL_MEMENTO */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_FIRST, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_INITIAL_MEMENTO */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_JOB_FIND_1_1,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SET_SPRITE_CHEST_OPENED */
            false,ActionType.ACTION_TYPE_SET_SPRITE,GameItem.ITEM_HIVE1_CHEST,GameSprite.SPRITE_ITEM_CHEST_OPENED,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_HIVE1_CARDS */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_CARDS_PICKABLE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_HIVE1_PERFUME */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_HIVE1_PERFUME,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SET_SPRITE_CHEST_CLOSED */
            false,ActionType.ACTION_TYPE_SET_SPRITE,GameItem.ITEM_HIVE1_CHEST,GameSprite.SPRITE_ITEM_CHEST_CLOSED,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_HIVE1_CARDS */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_CARDS_PICKABLE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_HIVE1_PERFUME */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_HIVE1_PERFUME,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_HIVE1_CARDS */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_CARDS_PICKABLE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_HIVE1_CARDS */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_CARDS_PICKABLE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_HIVE1_WARDROBE_OPENED */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_HIVE1_WARDROBE_OPENED,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_HIVE1_WARDROBE */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_HIVE1_WARDROBE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_SOAP */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_SOAP_PICKABLE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_HIVE1_WARDROBE */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_HIVE1_WARDROBE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_HIVE1_WARDROBE_OPENED */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_HIVE1_WARDROBE_OPENED,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_SOAP */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_SOAP_PICKABLE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_JOB_FIND_1_2 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_JOB_FIND_1_2,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_SOAP */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_SOAP_PICKABLE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_SOAP */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_SOAP_PICKABLE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DECISION_SLEEP */
            false,ActionType.ACTION_TYPE_DECISION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_SLEEP_1,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_REME_DAY */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_HIVE1_NPC_REME,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_PHARMACY_DOOR */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_PHARMACY_DOOR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_MANYO_OWNER_DAY */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_ELMANYO_OWNER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_MANYO_OWNER_NIGHT */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_ELMANYO_OWNER_NIGHT,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_JOB_FIND_1_3 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_JOB_FIND_1_3,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_RECEIPT_MISSION */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_RECIPE_MISSION_1,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_UMBRELLA */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_CITY1_UMBRELLA,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_UMBRELLA */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_CITY1_UMBRELLA,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_HIVE1_POOR_MAN_WC */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_HIVE1_POOR_MAN_WC,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_POOR_MAN_WC_1 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_POOR_MAN_WC_1,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_HIVE1_ROACH_HEAD */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_HIVE1_ROACH_HEAD,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_HIVE1_ROACH_HEAD */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_HIVE1_ROACH_HEAD,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_REBUILD_ROACH_SCARED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_COCKROACH_SCARED, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_HIVE1_SHOELACE */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_HIVE1_SHOELACE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_HIVE1_SHOELACE */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_HIVE1_SHOELACE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_HIVE1_VALVE_BOX */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_HIVE1_VALVE_BOX,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_HIVE1_VALVE */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_HIVE1_VALVE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_HIVE1_MAN_WC_CURED */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_HIVE1_MAN_WC_CURED,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_EXTRAPERLO_INVITATION */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_EXTRAPERLO_INVITATION,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_INKWELL */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_PHARMACY_INKWELL,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_INK */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_PHARMACY_INK,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_REME_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_REME_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_HIVE1_AD_BOARD_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_HIVE1_AD_BOARD_1,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_USE_PERFUME */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_USE_HIVE1_PERFUME,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_USE_PERFUME_NOT_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_USE_HIVE1_PERFUME_NOT_1,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_USE_PERFUME_NOT_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_USE_HIVE1_PERFUME_NOT_2,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_USE_CARDS_REME */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_REME_CARDS,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_EXIT_HIVE1_HALL_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_DIALOG_EXIT_HIVE1_HALL_1,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_NOT_GO_SOUTH_NEIGH */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_WONT_GO_SOUTH_NEIGH,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TALK_PHARMACIST_WITH_REME */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_PHARMACIST_WITH_REME_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TALK_PHARMACIST_WITH_REME_RECIPE_OPT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_IN_OPT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_PHARMACIST_WITH_REME,DialogOption.DIALOG_OPTION_PHARMACIST_WITH_REME_RECIPE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TRY_TALK_PHARMACIST */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_TRY_TALK_PHARMACIST_1,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_PHARMACIST_AND_REME_STEADY_TO_LISTEN */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PHARMACY_REME_ILL_AND_PHARM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_FOUR,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SET_STEADY_PHARMACIST_AND_REME_LISTEN */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PHARMACY_REME_ILL_AND_PHARM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_PHARMACIST_AND_REME_LISTEN_TO_STEADY */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PHARMACY_REME_ILL_AND_PHARM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_FIVE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SET_STEADY_PHARMACIST_AND_REME_STEADY */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PHARMACY_REME_ILL_AND_PHARM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TALK_DEER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_HELLO_DEER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TALK_MANYO_OWNER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_MANYO_OWNER_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_UMBRELLA_MORNING */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_MANYO_UMBRELLA,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_UMBRELLA_NIGHT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_DIALOG_UMBRELLA_TAKEN,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MANYO_BCKG */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_BCKG,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_MANYO_BCKG_CROWD,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_POOR_MAN_WC */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_POOR_MAN_WC,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TALK_POOR_MAN_WC_BCKG */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_BCKG,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_HIVE1_BCKG_POOR_MAN_WC,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TALK_POOR_MAN_WC */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_HIVE1_POOR_MAN_WC_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_HIVE1_ROACH */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_ROACH,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_HIVE1_PIPE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_HIVE1_PIPE_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_PIPE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_HIVE1_ROACH_HEAD */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TAKE_ITEM_HIVE1_ROACH_HEAD,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_VALVE_BOX */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_VALVE_BOX,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_BACKALLEY_PIPE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_BACKALLEY_PIPE_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE_2,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_VALVE_BOX_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_VALVE_BOX_2,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_VALVE_BOX_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TAKE_VALVE_BOX_CLOSED,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_VALVE_BOX_MORNING */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TAKE_VALVE_BOX_CLOSED_MORNING,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_SHOEALCE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_SHOELACE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_SHOEALCE_NOT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NO_REASON_TO_DO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_SHOEALCE_NOT_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NO_REASON_TO_DO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_SHOEALCE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TAKE_ITEM_HIVE1_SHOELACE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_VALVE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_VALVE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_USE_SHOELACE_VALVE_BOX */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_USE_SHOELACE_VALVE_BOX,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_HIVE1_VALVE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_USE_HIVE1_VALVE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_HIVE1_VALVE_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_USE_HIVE1_VALVE_NOT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_MAN_WC_CURED */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_HIVE1_MAN_WC_CURED,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TALK_MAN_WC_CURED */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_ARTURO_HALL_INN_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_INVITATION_DETAIL_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL_BLURR,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_INVITATION_DETAIL_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_PHARMACY_INKWELL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PHARMACY_INKWELL,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_PHARMACY_INK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PHARMACY_INK,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_INKWELL_NOT_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NO_REASON_TO_DO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_INKWELL_NOT_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_PHARMACIST_NOT_TAKE_INKWELL,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_INKWELL_NOT_3 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_PHARMACIST_NOT_TAKE_INKWELL,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_USE_UMBRELLA_INKWELL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_USE_UMBRELLA_WITH_INKWELL,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_USE_INVITATION_INK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_USE_INVITATION_WITH_INK,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_USE_INVITATION_INK_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_USE_INVITATION_WITH_INK_ALREADY,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_OPEN_CHEST */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_CHEST_OPENED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CANCEL_OPEN_CHEST */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_CHEST_OPENED, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CARDS_PICKABLE_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_CARDS_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_OPEN_WARDROBE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_WARDROBE_OPENED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CANCEL_OPEN_WARDROBE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_WARDROBE_OPENED, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_HIVE1_AD_OBSERVED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_AD_BOARD_OBSERVED_1, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_SOAP_PICKABLE_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_SOAP_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_UMBRELLA_PICKABLE_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_UMBRELLA_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PIPE_OBSERVATION_1 */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PIPE_OBSERVATION_1, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PIPE_OBSERVATION_2 */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PIPE_OBSERVATION_2, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_COCKROACH_SCARED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_COCKROACH_SCARED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_VALVE_BOX_NEED_OPEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_VALVE_BOX_NEED_OPEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_SHOELACE_PICKABLE_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_HIVE1_SHOELACE_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_VALVE_BOX_OPENED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_VALVE_BOX_OPENED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_VALVE_ACTIVATED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE1_VALVE_ACTIVATED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_OBSERVED_INVITATION_RELIEF */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_OBSERVED_INVITATION_RELIEF, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_INVITATION_UNDERSTOOD_PHRASE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_INVITATION_UNDERSTOOD_PHRASE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_INKWELL_NOT_TOUCH_WARN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_INKWELL_NOT_TOUCH_WARN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_INVITATION_REVEALED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_INVITATION_REVEALED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_MANYO_LOOK_FOR_RECIPE_MISSION */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_MANYO_LOOK_FOR_RECIPE_MISSION, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_POOR_MAN_WC_NEEDS_WATER */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_POOR_MAN_WC_NEED_WATER, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_TALKED_ARTURO_HALL_PUB */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_TALKED_ARTURO_HALL_PUB, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_TALKED_ARTURO_HALL_COMPLETED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_TALKED_ARTURO_HALL_INN_COMPLETED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_INVITATION_PICKABLE_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_EXTRAPERLO_INVITATION_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_INKWELL_WASTED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_INKWELL_WASTED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOG_USELESS_OBSERVE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONSENSE_OBSERVE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOG_USELESS_TALK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONSENSE_TALK,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOG_USELESS_ACTION */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONSENSE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_REME_TEST */
            true,ActionType.ACTION_TYPE_NONE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_FIK_1 */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_NPC_FIK,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_FIK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_FIK_1_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_EXTRAPERLO_SAID_PHRASE */
            true,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SAID_PHRASE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_FIK_NOT_CROSS */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_FIK_NOT_CROSS_DOOR,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_EXTRAPERLO_DOOR */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_DOOR_EXTRAPERLO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_EXTRAPERLO_WALL */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_FOREGROUND_EXTRP_WALL,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_EXTRAPERLO_DOOR */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_DOOR_EXTRAPERLO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_EXTRAPERLO_DOOR_REAL */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_DOOR_EXTRAPERLO_REAL,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_WATER_FLOWING_DAY */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_HIVE1_WATER_FLOWING,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_WATER_FLOWING_NIGHT */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_HIVE1_WATER_FLOWING,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_GERMAN */
            false,ActionType.ACTION_TYPE_NONE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPWAN_GERMAN_1 */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_NPC_GERMAN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_SHOWN_OLD_INVITATION */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SHOWN_OLD_INVITATION, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_FOLD_CORNERS */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_INV_FOLDED_CORNERS, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_SHOWN_NEW_INVITATION */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SHOWN_NEW_INVITATION, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_WAITER_NO_INVITATION */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_WAITER_1_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_WAITER_OLD_INVITATION */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_WAITER_USE_OLD_INVITATION,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_UNKNOWN_WOMEN */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_UNKNOWN_GIRLS_1,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TAKE_UNKNOWN_WOMEN */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TAKE_UNKNOWN_WOMEN,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_NPC_ARTURO_EXTRAPERLO */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_NPC_ARTURO_EXTRAPERLO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_ARTURO_EXTRAPERLO */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_ARTURO_EXTRAPERLO_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_START_TEST_CARD_GAME */
            false,ActionType.ACTION_TYPE_START_CARD_GAME,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_TEST), 

            new( /* ACTION_EVENT_WIN_CARDS_ARTURO */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_WON_CARDS_ARTURO, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_CLOWN_EXTRAPERLO */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_CLOWN_EXTRAPERLO_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SILVANA_CLOSING_BOOK_1 */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SILVANA_EXTRAPERLO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SILVANA_CLOSING_BOOK_2 */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SILVANA_EXTRAPERLO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_SILVANA_EXTRAPERLO */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SILVANA_EXTRAPERLO_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SILVANA_OPENING_BOOK_1 */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SILVANA_EXTRAPERLO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SILVANA_OPENING_BOOK_2 */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SILVANA_EXTRAPERLO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_SILVANA_REFUSED_MAINCHAR */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SILVANA_REFUSED_MAINCHAR, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_INVALID_EXTRAPERLO_INVITATION */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_EXTRAPERLO_INVITATION,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EARN_EXTRAPERLO_INVITATION_FOLDED */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_EXTRAPERLO_INVITATION_FOLDED,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_FOLDED_INVITATION */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_INV_FOLDED_CORNERS, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOG_OBSERVE_INVITATION_CORNER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_INVITATION_CORNER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOG_MANIPULATE_INVITATION_CORNER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MANIPULATE_INVITATION_CORNER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_NEW_EXTRAPERLO_INVITATION */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_EXTRAPERLO_INVITATION_FOLDED,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_WAITER_USE_NEW_INVITATION */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_WAITER_USE_NEW_INVITATION,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_WAITER_W_INVITATION */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_WAITER_W_INVITATION_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_WAITER_SERVE_OLIVES */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_WAITER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_DISH */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_DISH_PLACED,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_OLIVES_PLACED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_WAITER_EXTRAPERLO_GAVE_OLIVES, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_OBJECT_OLIVE_BOWL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_OBJECT_OLIVE_BOWL,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_ITEM_OBJECT_OLIVE_BOWL */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_OBJECT_OLIVE_BOWL,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_TAKE_OLIVE */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_EAT_CHEW */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_WAITER_SERVE_JAR */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_WAITER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_BEER_PLACED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BEER_JAR_READY, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_REMOVE_BEER_PLACED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BEER_JAR_READY, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_OBJECT_BEER_FULL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_OBJECT_BEER_FULL,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_ITEM_OBJECT_BEER_FULL */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_OBJECT_BEER_FULL,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_ITEM_OBJECT_BEER_FULL */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_OBJECT_BEER_FULL,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_DRINK_BEER */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_DRUNK_STATE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_DRUNK_STATE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_DRINK_FIRST_BEER_ROUND */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BEER_FIRST_ROUND, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_DRINK_SECOND_BEER_ROUND */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BEER_SECOND_ROUND, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_SIMPLE_SECOND_BEER_COMMENT */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_COMMENT_SECOND_BEER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_DRINK_THIRD_BEER_ROUND */
            true,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BEER_THIRD_ROUND, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_SIMPLE_AFTER_THIRD_BEER_COMMENT */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_COMMENT_AFTER_THIRD_BEER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_CLOWN_DRUNK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_CLOWN_DRUNK,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_ARTURO_DRUNK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_ARTURO_DRUNK_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_START_DRUNK_TEST_CARD_GAME */
            false,ActionType.ACTION_TYPE_START_CARD_GAME,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_TEST_DRUNK), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_OLIVE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_OLIVE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_PICKABLE_OLIVE */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_OLIVE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_TOOK_OLIVE_FROM_BOWL */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_TOOK_OLIVE_FROM_BOWL, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_DONT_WANT_MORE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_DONT_WANT_MORE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_SILVANA_DRUNK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SILVANA_DRUNK,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_SILVANA_OLIVE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SILVANA_OLIVE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_OLIVE_OFFERED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_OLIVE_OFFERED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SCENE_EXTRAPERLO_TERRACE */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.CITY1_EXTRAPERLO3,"initial",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_DRUNK_STATE_REMOVE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_DRUNK_STATE, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_WAYPOINT_WAITER_TERRACE */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_NPC_WAITER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"WaiterOut",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_SIMPLE_MAINCHAR_NEED_ORINE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_NEED_ORINE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_NEED_ORINE_SAID */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NEED_ORINE_SAID, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_INNOCENT_PLANT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_INNOCENT_PLANT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_BLADDER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_BLADDER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_FULL_BLADDER */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_BLADDER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_ABOUT_PEE_PLANT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_MAINCHAR_PEE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_SILVANA_GARDEN */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_USED_ORINE_FLOWER */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_ORINE_FLOWER, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_AFTER_PEE */
            false,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"AfterPee",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SILVANA_SHOCKED_ANGRY */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_SILVANA_OBSERVE_PEE */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SILVANA_OBSERVE_PEE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_PEE_ZONE */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_RIGHT",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_SILVANA_SHOCKED_ZONE */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_LEFT",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_FULL_BLADDER */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_BLADDER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_GARDEN_OUT */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_ALL",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_SILVANA_GARDEN_TALK_APROACH */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"SilvanaTalks",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_SILVANA_GARDEN_1 */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SILVANA_GARDEN_1,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SCENE_EXTRAPERLO_TERRACE_2 */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.CITY1_EXTRAPERLO3_2,"initial",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_SILVANA_GARDEN_2 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SILVANA_GARDEN_2_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_PAMFRY_1 */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_PAMFRY_1,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_PAMFRY_APPEAR */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PAMFRY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"PamfryRun1",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_PAMFRY_FLIP */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PAMFRY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"PamfryRunFlip",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_PAMFRY_RUNNING */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PAMFRY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_PAMFRY_RUN */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PAMFRY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"PamfryRun2",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_PAMFRY_CLIMBING */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PAMFRY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_PAMFRY_DIE_1 */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PAMFRY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_PAMFRY_DIE_2 */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PAMFRY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_GUNSHOT */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_GUNSHOT,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_PAMFRY_DEATH */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_PAMFRY_END",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SET_GAME_ANIMATION_MODE */
            true,ActionType.ACTION_TYPE_SET_TO_ANIMATION_MODE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_REMOVE_GAME_ANIMATION_MODE */
            true,ActionType.ACTION_TYPE_REMOVE_ANIMATION_MODE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_FIK_TO_SHOT */
            false,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_FIK_EXTRAPERLO_GARDEN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"PamfryRun1",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_FIK_SHOOTING */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_FIK_SHOOTING",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_FIK_SHOOTING */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_FIK_SHOOTING,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_GERMAN_SHOUTING_GARDEN */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_GERMAN_SHOUTING_GARDEN,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_SILVANA_ASKING_BILL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SILVANA_ASKING_BILL,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_ALL_END_GARDEN_SCENE */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_ALL",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SCENE_BACK_TO_HIVE1_ROOM */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.HIVE1_ROOM_1,"recap_extraperlo",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PENDING_RECAP_EXTRAPERLO_GARDEN */
            true,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_RECAP_EXTRAPERLO_GARDEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_RECAP_EXTRAPERLO */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_MAINCHAR_RECAP_EXTRAPERLO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_REMOVE_PENDING_RECAP_EXTRAPERLO_GARDEN */
            true,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_RECAP_EXTRAPERLO_GARDEN, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PENDING_DREAM_1 */
            true,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_DREAM_1, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_SIT_BED */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_LAMP_BED */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_LAMP",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SCENE_CHAPTER_SHOW_1 */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_MORNING,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.CHAPTER_SHOW,"initial",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_DREAM_RADIO */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_DREAM_RADIO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_ENTRY_DREAM_1 */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_ENTRY_DIALOG_DREAM_1,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_REMOVE_PENDING_DREAM_1 */
            true,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_DREAM_1, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SOUND_RADIO_DREAM_1 */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_RADIO_PRE_WAR_1,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SOUND_STOP_RADIO_DREAM_1 */
            false,ActionType.ACTION_TYPE_STOP_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_RADIO_PRE_WAR_1,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_EPHIMERAL_ON */
            true,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EPHIMERAL_ON, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_EPHIMERAL_OFF */
            true,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_EPHIMERAL_ON, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_CHAPTER_IN */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_CHAPTER_IN,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_CLASSROOM_PORTRAIT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_CLASSROOM_PORTRAIT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_DREAM_CLOCK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_DREAM_CLOCK,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PENDING_DESCRIBE_DREAM_FRAMEWORK */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_DESCRIBE_DREAM_FRAMEWORK, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_REMOVE_DESCRIBE_DREAM_FRAMEWORK */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_DESCRIBE_DREAM_FRAMEWORK, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_ENTRY_DREAM_1_FRAMEWORK */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_ENTRY_DREAM_1_FRAMEWORK,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_NPC_SULTAN */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_NPC_SULTAN,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_NPC_PILAR_DREAM_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_NPC_PILAR_DREAM_1,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_SULTAN_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SULTAN_1,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_PILAR_DREAM_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_PILAR_DREAM_1,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MAINCHAR_DREAM_INVISIBLE */
            false,ActionType.ACTION_TYPE_INVISIBLE,GameItem.ITEM_MAINCHAR_DREAM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,1,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MAINCHAR_DREAM_VISIBLE */
            false,ActionType.ACTION_TYPE_VISIBLE,GameItem.ITEM_MAINCHAR_DREAM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_PILAR_STEADY */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_PILAR_DREAM_1,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_PILAR_KISSING */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_PILAR_DREAM_1,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",false,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SCENE_DREAM1_BEDROOM_NIGHT */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_MORNING,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.DREAM_1_BEDROOM_NIGHT,"initial",null,null,0,540,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_PILAR_BED_DREAM_1 */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_PILAR_BED_DREAM_1,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_WINDOW */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_WINDOW",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SCENE_DREAM1_CORRIDOR_NIGHT */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_MORNING,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.DREAM_1_CORRIDOR_NIGHT,"initial",null,null,0,540,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SOUND_DREAM_FEMALE_CRY */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_DREAM_FEMALE_CRY,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOG_SULTAN_DID_NOT_EAT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_SULTAN_DID_NOT_EAT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_TALK_DIALOG_ALTER_EGO_DREAM_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_ALTER_EGO_DREAM_1,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_ALTER_EGO_DISAPPEAR */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_ALTER_EGO_1,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_ALTER_EGO */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_NPC_ALTER_EGO_1,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_ALTER_EGO */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_NPC_ALTER_EGO_1,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_ALTER_EGO_DREAM_1_TALKED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_ALTER_EGO_DREAM_1_TALKED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOG_OBSERVE_ALTER_EGO_DREAM_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ALTER_EGO_DREAM_1,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_FIG */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_FIG,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_ITEM_FIG */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_PICKABLE_FIG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_FIG */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_FIG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN_DREAM,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_FIG_PICKABLE_OBTAINED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_FIG_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_DOG_BARKING */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_DOG_BARKING,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SULTAN_BARKING */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SULTAN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_SULTAN_ATE_FOOD */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_SULTAN_ATE_FOOD, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_FIG */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_FIG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SULTAN_EATING */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SULTAN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_DUCK_OFFERING */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_MAINCHAR_DREAM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_EIGHT,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_FAREWELL_DREAM_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_FAREWELL_DREAM_1,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PENDING_RECAP_DREAM_1 */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_RECAP_DREAM_1, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CLEAR_PENDING_RECAP_DREAM_1 */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PENDING_RECAP_DREAM_1, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_RECAP_DREAM_1 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_RECAP_DREAM_1,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_WATER_FLOW */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_AMBIENCE_WATER_FLOW,Room.ROOM_NONE,"",true,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_REME_BLOCK_PATH */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_HIVE1_NPC_REME,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_MAINCHAR_TO_FALLBACK_REME */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"fallback",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_REME_BLOCKING_PATH */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_REME_BLOCKING_PATH,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_REME_SOAP */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_REME_SOAP,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SCENE_UNDER_BED */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.UNDER_BED,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ROOM_KEY_NOT_TAKEN */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_BCKG,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ROOM_KEY_UNTAKEN,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_COIN25 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_BCKG,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_COIN25,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_ITEM_PICKABLE_COIN25 */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_BCKG,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TAKE_ITEM_PICKABLE_COIN25,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_ITEM_PICKABLE_COIN25 */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_PICKABLE_COIN25,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_PICKABLE_COIN25 */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_COIN25,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_ITEM_PICKABLE_COIN25 */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_PICKABLE_COIN25,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_COIN25_PICKABLE_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_COIN25_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_ITEM_PICKABLE_HIVE_ROOM_KEY */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_PICKABLE_KEY_HIVE_ROOM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_PICKABLE_HIVE_ROOM_KEY */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_KEY_HIVE_ROOM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_ITEM_PICKABLE_HIVE_ROOM_KEY */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_PICKABLE_KEY_HIVE_ROOM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_HIVE_ROOM_KEY_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_HIVE_ROOM_KEY_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_ANY_ITEM_TAKE */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_ANY_ITEM_TAKE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_DOOR_SERVICE_HIVE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_DOOR_SERVICE_HIVE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TRY_CROSS_DOOR_SERVICE_HIVE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TRY_CROSS_SERVICE_DOOR,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_UNLOCKING_DOOR */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FIVE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_MAINCHAR_TO_UNLOCK_HIVE_POS */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"unlockPos",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_WAIT_2S */
            true,ActionType.ACTION_TYPE_WAIT_MS,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,2000,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_KEY_UNLOCKS_DOOR */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_KEY_UNLOCKS_DOOR,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOG_AFTER_BREAK_KEY */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_AFTER_BREAKING_KEY,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_USED_KEY_ON_SERVICE_DOOR */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_KEY_ON_SERVICE_DOOR, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_SERVICE_DOOR_LOCKED */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_DOOR_SERVICE_HIVE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_SERVICE_DOOR_OPENED */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_DOOR_SERVICE_HIVE_OPENED,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_SERVICE_DOOR_LOCKED */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_DOOR_SERVICE_HIVE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_GUMBALL_MACHINE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_GUMBALL_MACHINE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_MIX_JAR */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_MIX_JAR,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_ITEM_MIX_JAR */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_PICKABLE_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_MIX_JAR */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_TAR_CAN */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_TAR_CAN,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_ITEM_PICKABLE_TAR_CAN */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_PICKABLE_TAR_CAN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_PICKABLE_TAR_CAN */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_TAR_CAN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_HIVE_KEY_BROKEN */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_HIVE_KEY_BROKEN,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_ITEM_PICKABLE_HIVE_KEY_BROKEN */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_HIVE_KEY_BROKEN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_PICKABLE_HIVE_KEY_BROKEN */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_HIVE_KEY_BROKEN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_ITEM_HIVE_KEY */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_KEY_HIVE_ROOM,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_SQUAT_WC */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_OBSERVE_SQUAT_WC,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_MANIP_BACK */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_SIX,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_USE_COIN */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_USE_COIN,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_USE_GUMBALL_MACHINE */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_USE_GUMBALL_MACHINE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_WAIT_6S */
            true,ActionType.ACTION_TYPE_WAIT_MS,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,6000,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_WAIT_0p5S */
            true,ActionType.ACTION_TYPE_WAIT_MS,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,500,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_UNCLICKABLE_CLATTERING_COIN */
            false,ActionType.ACTION_TYPE_UNCLICKABLE,GameItem.ITEM_CLATTERING_COIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",true,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_GUMBALL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_GUMBALL,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_PICKABLE_GUMBALL */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_GUMBALL,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_ITEM_COIN25 */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_COIN25,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_ITEM_GUMBALL_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_GUMBALL_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_MAINCHAR_TO_TALK_POINT */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"talkPoint",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CLATTERING_COIN */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CLATTERING_COIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBTAINED_GUMBALL */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_OBTAINED_GUMBALL,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_COIN_IN_CRACK */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_COIN_IN_CRACK, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_CLATTERING_COIN */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_CLATTERING_COIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVED_CLATTERING_COIN_ROLL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVED_CLATTERING_COIN_ROLL,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_COIN_IN_CRACK */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_COIN_IN_CRACK,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_COIN_IN_CRACK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_COIN_IN_CRACK,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TRY_TAKE_COIN_IN_CRACK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TRY_TAKE_COIN_IN_CRACK,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ZOOM_COIN_ROLL */
            true,ActionType.ACTION_TYPE_SET_ZOOM_REGION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"ZOOM_COIN_ROLL",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_GRAB_CORNERFRONT */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_PLAYER_GRAB_FRONT,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_TAR_CAN_GRABBED */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PICKABLE_TAR_CAN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBTAIN_TAR_CAN */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBTAIN_TAR_CAN,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_ITEM_PICKABLE_TAR_CAN_PICKABLE_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_ITEM_PICKABLE_TAR_CAN_PICKABLE_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_TAR_CAN */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_PICKABLE_TAR_CAN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_TAR_CAN */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_TAR_CAN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_ROACH_GROWL */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_GIANT_ROACH_GROWL,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_UNCLICKABLE_GIANT_ROACH */
            false,ActionType.ACTION_TYPE_UNCLICKABLE,GameItem.ITEM_WINDOW_GIANT_ROACH,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",true,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_GIANT_ROACH_CLIMB */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_WINDOW_GIANT_ROACH,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_REME_1 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_REME_1,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_ROACHES_1 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_ROACHES_1,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_REME_2 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_REME_2,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_USED_IDEA_ROACHES_REME */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_IDEA_ROACHES_REME, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_COMBINE_IDEA_REME_ROACHES */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_COMBINE_IDEA_REME_ROACHES,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_REME_SAID_SCARED_ROACHES */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_REME_SAID_SCARED_ROACHES, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_ROACHES_2 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_ROACHES_2,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_THOUGHT_ROACHES_MEMENTO_REME */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_THOUGHT_ROACHES_MEMENTO_REME, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_NONSENSE_COMBINE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_NONSENSE_COMBINE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_NONSENSE_USE_IDEA */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_NONSENSE_USE_IDEA,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_REME_IN_OPT_ROACHES */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_IN_OPT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_REME,DialogOption.DIALOG_REME_ROACHES_OPTION,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_LAB_MAGAZINE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_OBSERVE_LAB_MAGAZINE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_EXPERIMENT_TABLE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_EXPERIMENT_TABLE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_HIVE_LAB_2 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_HIVE_LAB_2,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_EXPERIMENT_TABLE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TAKE_EXPERIMENT_TABLE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_USED_IDEA_ROACHES_EXPERIMENT_TABLE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_IDEA_ROACHES_EXPERIMENT_TABLE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_HIVE_LAB_1 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_HIVE_LAB_1,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SCENE_HIVE_LAB */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.HIVE1_LAB,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_LETS_EXPERIMENT */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_LETS_EXPERIMENT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_ABOUT_ENJOY */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_NINE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_LAB_FLOORWASHER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_LAB_FLOORWASHER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_LAB_DETERGENT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_LAB_DETERGENT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_LAB_INSECTICIDE */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_LAB_INSECTICIDE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_PICKABLE_LAB_VARNISH */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_PICKABLE_LAB_VARNISH,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_RUSTY_SPRING */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_RUSTY_SPRING,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_READ_LAB_MAGAZINE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_READ_LAB_MAGAZINE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_OBTAINED_RUST_POWDER */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_OBTAINED_RUST_POWDER, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_ITEM_RUST_POWDER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_ITEM_RUST_POWDER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_SCRATCHED_RUSTY_SPRING */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_SCRATCHED_RUSTY_SPRING, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_NONSENSE_NOT_THOUGHT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONSENSE_NOT_THOUGHT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_KEY_SCRATCHER */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_KEY_SCRATCHER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,1,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_KEY_SCRATCHER */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_KEY_SCRATCHER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_KEY_SCRATCHER */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_KEY_SCRATCHER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_KEY_SCRATCHER_2 */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_KEY_SCRATCHER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_METAL_SCRATCHING */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_METAL_SCRATCHING,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_RUST_UNITS_GENERATOR */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_RUST_UNITS_GENERATOR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_RUST_UNITS_GENERATOR */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_RUST_UNITS_GENERATOR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_WAIT_4S */
            true,ActionType.ACTION_TYPE_WAIT_MS,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,4000,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_RUST_POWDER */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_PICKABLE_RUST_POWDER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_RUST_POWDER */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_RUST_POWDER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_RUST_POWDER */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_PICKABLE_RUST_POWDER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_FALLBACK_SET_SPRITE_RUST_POWDER */
            false,ActionType.ACTION_TYPE_SET_SPRITE,GameItem.ITEM_PICKABLE_RUST_POWDER,GameSprite.SPRITE_PICKABLE_RUST_POWDER,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PICK_EXTPICKABLE_FLOORWASHER */
            false,ActionType.ACTION_TYPE_PICK_EXT_PICKABLE,GameItem.ITEM_PICKABLE_LAB_FLOORWASHER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PICK_EXTPICKABLE_DETERGENT */
            false,ActionType.ACTION_TYPE_PICK_EXT_PICKABLE,GameItem.ITEM_PICKABLE_LAB_DETERGENT,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PICK_EXTPICKABLE_INSECTICIDE */
            false,ActionType.ACTION_TYPE_PICK_EXT_PICKABLE,GameItem.ITEM_PICKABLE_LAB_INSECTICIDE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PICK_EXTPICKABLE_VARNISH */
            false,ActionType.ACTION_TYPE_PICK_EXT_PICKABLE,GameItem.ITEM_PICKABLE_LAB_VARNISH,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_USE_FLOORWASHER_JUG */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_LAB_ADD_FLOORWASHER,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_USE_DETERGENT_JUG */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_LAB_ADD_DETERGENT,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_USE_INSECTICIDE_JUG */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_LAB_ADD_INSECTICIDE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_USE_VARNISH_JUG */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_LAB_ADD_VARNISH,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_USE_RUST_JUG */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_LAB_ADD_RUST,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_FLOORWASHER_JUG */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_FLOORWASHER_JUG,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_DETERGENT_JUG */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_DETERGENT_JUG,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_INSECTICIDE_JUG */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_INSECTICIDE_JUG,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_VARNISH_JUG */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_VARNISH_JUG,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_RUST_JUG */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_RUST_JUG,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CUSTOM_RESET_LAB_MISC_VALUES */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_RESET_LAB_MISC_VALUES,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CUSTOM_RECOVER_JUG_LIQUID_VALUE */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_RECOVER_LAB_MISC_VALUES,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CUSTOM_UPDATE_JUG_LIQUID_VALUE */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,2000,CustomFunction.CUSTOM_FUNCTION_UPDATE_JUG_LIQUID,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CUSTOM_LAB_POST_CHECK_VALUE */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_LAB_POST_CHECK,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_COMMENT_PERFECT_MIX_LAB */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_COMMENT_PERFECT_MIX_LAB,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_LAB_PERFECT_MIX */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_LAB_PERFECT_MIX, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_HIVE_LAB_3 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_HIVE_LAB_3,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_NONSENSE_NOTYET */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_NONSENSE_NOTYET,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TRY_USE_WITH_COMPLETE_JUG_MIX */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TRY_USE_WITH_COMPLETE_JUG_MIX,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_RUST_POWDER */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_RUST_POWDER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_NONSENSE_TOO_MUCH */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_NONSENSE_TOO_MUCH,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_LAB_WORKDESK */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_LAB_WORKDESK,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_LAB_STARTED_MIX */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_LAB_STARTED_MIX, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_MIX_JAR_IN_INVENTORY */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CUSTOM_SERVICE_ROOM_JAR_INIT_STATE */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_SERVICE_JAR_INIT_STATE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_MIX_JAR */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_PICKABLE_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_MIX_JAR */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_PICKABLE_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_IMPERFECT_MIX_JAR */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_PICKABLE_IMPERFECT_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_PERFECT_MIX_JAR */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_PICKABLE_PERFECT_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_IMPERFECT_MIX_JAR */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_IMPERFECT_MIX_JAR,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_PERFECT_MIX_JAR */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_PERFECT_MIX_JAR,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_MIX_JAR_BUBBLES_LOOP */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_MIX_JAR_BUBBLES,Room.ROOM_NONE,"",true,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_STOP_SOUND_MIX_JAR_BUBBLES */
            false,ActionType.ACTION_TYPE_STOP_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_MIX_JAR_BUBBLES,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_IMPERFECT_MIX_JAR */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_IMPERFECT_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_PERFECT_MIX_JAR */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_PERFECT_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_POUR_GREEN_MIX */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_PLAYER_POUR_GREEN_MIX,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_POUR_RED_MIX */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_PLAYER_POUR_RED_MIX,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CLEAR_EVENT_LAB_STARTED_MIX */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_LAB_STARTED_MIX, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CLEAR_EVENT_MIX_JAR_IN_INVENTORY */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_MIX_JAR_IN_INVENTORY, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EARN_EMPTY_MIX_JAR */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_IMPERFECT_MIX_JAR */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_IMPERFECT_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_PERFECT_MIX_JAR */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_PERFECT_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_EMPTY_MIX_JAR */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_MIX_JAR,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_TRY_AGAIN_LAB */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_TRY_AGAIN_LAB,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_MUST_RETURN_JUG */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_MUST_RETURN_JUG,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_LETS_FLEE_FROM_SRV_ROOM */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_LETS_FLEE_FROM_SRV_ROOM,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_ROACHES_MOB_STARTED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_ROACHES_MOB_STARTED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_MAINCHAR_EXIT_SRV_ROOM */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"serviceEntry",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CHANGE_SCENE_HIVE_CORRIDOR */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.HIVE1_CORRIDOR_1,"serviceExit",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_MAINCHAR_OBSERVE_SWARM */
            true,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"observeSwarm",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_ROACH_MOB */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_ROACH_MOB,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_REME_HEAR */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_HIVE1_NPC_REME,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_AFTERMATH_ROACH_SWARM */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_AFTERMATH_ROACH_SWARM,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_REME_1 */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_HIVE1_NPC_REME,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_REME_MOVED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_REME_MOVED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_DIALOG_OBSERVE_ITEM_SQUAT_WC_AFTER_INCIDENT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_DIALOG_OBSERVE_ITEM_SQUAT_WC_AFTER_INCIDENT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_NOT_NEED_SLEEP */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_NOT_NEED_SLEEP,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_PICKING_BACKWARDS */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TEN,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_PICKING_SIDE */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_WARDROBE_OPEN_CLOSE */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_WARDROBE_OPEN_CLOSE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_CHEST_OPEN_CLOSE */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_CHEST_OPEN_CLOSE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SHOW_STREET1_FACHADE */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_DECO_STREET1_FACHADE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SHOW_STREET1_BLIND */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_DECO_STREET1_BLIND,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_HIDE_STREET1_FACHADE */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_DECO_STREET1_FACHADE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_HIDE_STREET1_BLIND */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_DECO_STREET1_BLIND,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_MANYO_OWNER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_MANYO_OWNER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MANYO_LISTENING_STEADY */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_ELMANYO_OWNER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MANYO_LEAN_TO_LISTEN */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_ELMANYO_OWNER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MANYO_LEAN_STEADY */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_ELMANYO_OWNER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MANYO_LISTEN_TO_LEAN */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_ELMANYO_OWNER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_FOUR,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_USED_WORK_IDEA_MANYO */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_WORK_IDEA_MANYO, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OPTION_MANYO_WORK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_IN_OPT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_MANYO_OWNER,DialogOption.DIALOG_OPTION_MANYO_WORK_NOTE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_REME_AND_PHARMACIST */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_REME_AND_PHARMACIST,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_REME_YELLING_ASSASIN */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_PHARMACIST_WITH_REME_ASSASIN,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_SET_STEADY_BACKWARDS */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_STEADY_BACKWARDS */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_SET_STEADY_NORMAL */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_PHARMACY_VISIT_ENTER */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_PHARMACY_VISIT_ENTER,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PHARMACIST_GAVE_RECIPE_CLUE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PHARMACIST_GAVE_RECIPE_CLUE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_RECIPE_MISSION_2 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_RECIPE_MISSION_2,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MATRIARCH_SET_STEADY_LISTEN */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_MATRIARCH,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MATRIARCH_STEADY_TO_LISTEN */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_MATRIARCH,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MATRIARCH_SET_STEADY_STEADY */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_MATRIARCH,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MATRIARCH_LISTEN_TO_STEADY */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_MATRIARCH,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MATRIARCH */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_MATRIARCH_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_USED_RECIPE_IDEA_PHARMACIST */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_RECIPE_IDEA_PHARMACIST, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_USED_RECIPE_IDEA_MATRIARCH */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_RECIPE_IDEA_MATRIARCH, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MATRIARCH_RECIPE_OPT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_IN_OPT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_MATRIARCH,DialogOption.DIALOG_OPTION_MATRIARCH_RECIPE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_RECIPE_MISSION_3 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_RECIPE_MISSION_3,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_MATRIARCH */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_MATRIARCH,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_SLUM_KIDS */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_SLUM_KIDS,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_SLUM_KIDS_INTRO */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SLUM_KIDS_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SLUM_KIDS_SET_STEADY_LISTEN */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SLUM_KIDS,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SLUM_KIDS_SET_STEADY_STEADY */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SLUM_KIDS,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SLUM_KIDS_STEADY_TO_LISTEN */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SLUM_KIDS,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_SLUM_KIDS_LISTEN_TO_STEADY */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_NPC_SLUM_KIDS,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_SLUM_PEOPLE_1 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_SLUM_PEOPLE_1,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_SLUM_PEOPLE_2 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_SLUM_PEOPLE_2,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_KIDS_SAID_PANCHO_MISSING */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_KIDS_SAID_PANCHO_MISSING, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_ROOSTER_PANCHO */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_ROOSTER_PANCHO */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PANCHO_CAUGHT */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_CAUGHT, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PANCHO_GAME_STARTED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_GAME_STARTED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_RESET_EVENT_PANCHO_GAME_STARTED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_GAME_STARTED, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_RESET_EVENT_PANCHO_FLEE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_FLEE, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_ROOSTER_SCARED */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_ROOSTER_SCARED,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_ROOSTER_CACKLE */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_COMMENT_ROOSTER_GAME_START */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_COMMENT_ROOSTER_GAME_START,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CUSTOM_FN_PANCHO_ROOSTER_GAME_START */
            false,ActionType.ACTION_TYPE_EXEC_CUSTOM_FN,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_ROOSTER_GAME_START,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_PLAY_SOUND_ROOSTER_FLAPPING */
            false,ActionType.ACTION_TYPE_PLAY_SOUND,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_ROOSTER_FLAPPING,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_COMMENT_ROOSTER_GAME_LOST */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_COMMENT_ROOSTER_GAME_LOST,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_PANCHO_IN_GAME */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_PANCHO_IN_GAME,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MOVE_PANCHO_TO_FLEE */
            false,ActionType.ACTION_TYPE_MOVE_TO_WAYPOINT,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"roosterFlee",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PANCHO_FLEE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_FLEE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_ROOSTER_GRAB */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_GRAB_ROOSTER,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESTROY_PANCHO_ROOSTER */
            false,ActionType.ACTION_TYPE_DESTROY,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_PANCHO_ITEM */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_PANCHO_IN_INVENTORY */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_PANCHO_IN_INVENTORY,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PANCHO_DELIVERED_KIDS */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_DELIVERED_KIDS, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_PANCHO_ITEM */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_ROOSTER_DELIVER */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_DELIVER_ROOSTER,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_SLUM_PEOPLE_3 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_SLUM_PEOPLE_3,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_DELIVER_ROOSTER_TO_KIDS */
            true,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SLUM_KIDS_DELIVER_ROOSTER,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_UNCLICKABLE_ROOSTER */
            false,ActionType.ACTION_TYPE_UNCLICKABLE,GameItem.ITEM_PICKABLE_ROOSTER_PANCHO,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",true,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_HUSTLER_INTRO */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_HUSTLER_INTRO,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_HUSTLER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_HUSTLER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_HUSTLER_SOAP */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_HUSTLER_SOAP,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_BATTERY_MISSION_STARTED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_HUSTLER_OPTION_BROKEN_KEY */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_IN_OPT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_HUSTLER,DialogOption.DIALOG_OPTION_HUSTLER_BROKEN_KEY,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_SLUM_PEOPLE_4 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_SLUM_PEOPLE_4,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_BAD_DOG */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_BAD_DOG,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_BAD_DOG_ARISE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BAD_DOG_ARISE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CLEAR_BAD_DOG_ARISE */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BAD_DOG_ARISE, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_BAD_DOG_RISE */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_BAD_DOG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_BAD_DOG_SIT */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_BAD_DOG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_BAD_DOG_PRESET_STEADY_ARISE */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_BAD_DOG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_BAD_DOG_PRESET_STEADY_SIT */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_BAD_DOG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_BAD_DOG_BARK */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_BAD_DOG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_MAINCHAR_EVADE */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_PLAYER_MAIN,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_EVADE_BAD_DOG */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_EVADE_BAD_DOG,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_CAR_FACTORY */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_CAR_FACTORY,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_NOT_INTERESTED_CONTENTS_CAR */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NOT_INTERESTED_CONTENTS_CAR,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_BOOTLID_OPEN */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BOOT_LID,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_BOOTLID_CLOSE */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BOOT_LID,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_BOOTLID_OPENED */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BOOT_LID,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CAR_FACTORY_BOOTLID_OPENED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_CAR_FACTORY_BOOTLID_OPENED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CLEAR_CAR_FACTORY_BOOTLID_OPENED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_CAR_FACTORY_BOOTLID_OPENED, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_PRESET_STEADY_OPENED */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BOOT_LID,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_PRESET_STEADY_CLOSED */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BOOT_LID,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CHANGE_SCENE_TRUNK_CAR_FACTORY */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_MORNING,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.TRUNK_CAR_FACTORY,"initial",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_CAR_BOOT_LID_WIRES */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_CAR_BOOT_LID_WIRES,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_BATTERY_TAKEN */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_TAKEN, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_DOG_FIGHTING_ROOSTER */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_DOG_FIGHTING_ROOSTER, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_NOT_RETURNING_ROOSTER */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NOT_RETURNING_ROOSTER,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_ROOSTER_PLACE_DOG_BOWL */
            true,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_PLACE_ROOSTER_DOG_BOWL,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_DOG_BOWL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_DOG_BOWL,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_MAINCHAR_COMMENT_ROOSTER_DOG_FIGHT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_MAINCHAR_COMMENT_ROOSTER_DOG_FIGHT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATION_DOG_FIGHT_ROOSTER */
            false,ActionType.ACTION_TYPE_START_ANIMATION,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_DOG_FIGHT_ROOSTER,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_BAD_DOG_SCARED_MAINCHAR */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BAD_DOG_SCARED_MAINCHAR, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CAR_FACTORY_BONNET_OPENED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_CAR_FACTORY_BONNET_OPENED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_CLEAR_CAR_FACTORY_BONNET_OPENED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_CAR_FACTORY_BONNET_OPENED, true)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_BONNET_OPEN */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BONNET,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_BONNET_CLOSE */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BONNET,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_BONNET_OPENED */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BONNET,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_BONNET_PRESET_STEADY_OPENED */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BONNET,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_CAR_FACTORY_BONNET_PRESET_STEADY_CLOSED */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_CAR_FACTORY_BONNET,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"storeOnly",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_CHANGE_SCENE_MOTOR_CAR_FACTORY */
            false,ActionType.ACTION_TYPE_SCENE_CHANGE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_MORNING,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.MOTOR_CAR_FACTORY,"initial",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_TRIED_REMOVE_BATTERY */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_TRIED_REMOVE_BATTERY, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_REMOVED_BATTERY_CLAMPS */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_REMOVED_BATTERY_CLAMPS, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TRIED_TAKE_BATTERY_CLAMPS */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TRIED_TAKE_BATTERY_CLAMPS,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_CAR_BATTERY */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_CAR_BATTERY,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SET_SPRITE_BATTERY_CLAMPS_REMOVED */
            false,ActionType.ACTION_TYPE_SET_SPRITE,GameItem.ITEM_PICKABLE_CAR_BATTERY,GameSprite.SPRITE_CAR_BATTERY_CLAMPS_REMOVED,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_COMMENT_BATTERY_TERMINALS_OUT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_COMMENT_BATTERY_TERMINALS_OUT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SPAWN_BATTERY_CLAMPS */
            false,ActionType.ACTION_TYPE_SPAWN,GameItem.ITEM_BATTERY_CLAMP,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DESPAWN_BATTERY_CLAMPS */
            false,ActionType.ACTION_TYPE_DESPAWN,GameItem.ITEM_BATTERY_CLAMP,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_UNCLICKABLE_CAR_BATTERY */
            false,ActionType.ACTION_TYPE_UNCLICKABLE,GameItem.ITEM_PICKABLE_CAR_BATTERY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",true,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_SET_SPRITE_BATTERY_REMOVED */
            false,ActionType.ACTION_TYPE_SET_SPRITE,GameItem.ITEM_PICKABLE_CAR_BATTERY,GameSprite.SPRITE_CAR_BATTERY_REMOVED,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_COMMENT_BATTERY_OUT */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_COMMENT_BATTERY_OUT,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_BATTERY_ITEM */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_CAR_BATTERY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DOG_UNCLICKABLE */
            false,ActionType.ACTION_TYPE_UNCLICKABLE,GameItem.ITEM_BAD_DOG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",true,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_BAD_DOG_RESTING */
            false,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_BAD_DOG,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_THREE,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_PANCHO_CAUGHT_AFTER_FIGHT */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_CAUGHT_AFTER_FIGHT, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_EVENT_BATTERY_DELIVERED */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_DELIVERED, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LOSE_ITEM_BATTERY */
            false,ActionType.ACTION_TYPE_LOSE_ITEM,GameItem.ITEM_PICKABLE_CAR_BATTERY,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_HUSTLER_GIVE_BATTERY */
            false,ActionType.ACTION_TYPE_START_DIALOGUE_IN_OPT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_HUSTLER,DialogOption.DIALOG_OPTION_DIALOG_HUSTLER_GIVE_BATTERY,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_ANIMATE_HUSTLER_MAINPULATE */
            true,ActionType.ACTION_TYPE_TRIGGER_ITEM_ANIMATION,GameItem.ITEM_HUSTLER,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_TWO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_OBSERVE_LOCKPICK */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_OBSERVE_LOCKPICK,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_OBTAIN_ITEM_PICKABLE_LOCKPICK */
            false,ActionType.ACTION_TYPE_EARN_ITEM,GameItem.ITEM_PICKABLE_LOCKPICK,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_MAIN,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_DIALOGUE_TAKE_DOG_BOWL */
            false,ActionType.ACTION_TYPE_START_DIALOGUE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_SIMPLE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_TAKE_DOG_BOWL,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_KIDS_TALKED_ILL_FATHER_SET */
            false,ActionType.ACTION_TYPE_EVENT,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_KIDS_TALKED_ILL_FATHER, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_SLUM_PEOPLE_5 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_SLUM_PEOPLE_5,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_MEMENTO_SLUM_PEOPLE_6 */
            false,ActionType.ACTION_TYPE_MEMENTO,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_SLUM_PEOPLE_6,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            new( /* ACTION_LAST */
            false,ActionType.ACTION_TYPE_NONE,GameItem.ITEM_NONE,GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE,Memento.MEMENTO_NONE,
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)}, 
            DecisionType.DECISION_NONE,MomentType.MOMENT_ANY,DialogType.DIALOG_NONE,DialogOption.DIALOG_OPTION_NONE,DialogPhrase.PHRASE_NONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,GameAnimation.ANIMATION_NONE,GameSound.SOUND_NONE,Room.ROOM_NONE,"",null,null,0,0,CustomFunction.CUSTOM_FUNCTION_NONE,CardGameID.CARD_GAME_NONE), 

            /* > ATG 9 END < */
        };
    }
}
