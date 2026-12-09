using Gob3AQ.Libs.Arith;
using Gob3AQ.VARMAP.Types.Cards;
using Gob3AQ.VARMAP.Variable.IstreamableNamespace;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;


namespace Gob3AQ.VARMAP.Types
{
    public enum ChangedEventType
    {
        CHANGED_EVENT_NONE,
        CHANGED_EVENT_SET,
        CHANGED_EVENT_SET_LIST_ELEM
    }

    public enum GameElementPhysicalState
    {
        PHYSICAL_STATE_STANDING,
        PHYSICAL_STATE_WALKING,
        PHYSICAL_STATE_WALKING_FINAL_COOLDOWN,  /* Only for pin point map */
        PHYSICAL_STATE_LOCKED
    }

    public enum KeyFunctionsIndex
    {
        KEYFUNC_INDEX_CHANGEACTION = 0,
        KEYFUNC_INDEX_SELECT = 1,
        KEYFUNC_INDEX_INVENTORY = 2,
        KEYFUNC_INDEX_ZOOM_UP = 3,
        KEYFUNC_INDEX_ZOOM_DOWN = 4,
        KEYFUNC_INDEX_DRAG = 5,
        KEYFUNC_INDEX_PAUSE = 6,
        KEYFUNC_INDEX_SKIPDIALOG = 7,
        KEYFUNC_INDEX_DOUBLETAP = 8,

        KEYFUNC_INDEX_TOTAL
    }

    [System.Flags]
    public enum KeyFunctions
    {
        KEYFUNC_NONE = 0,
        KEYFUNC_CHANGEACTION = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_CHANGEACTION,
        KEYFUNC_SELECT = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_SELECT,
        KEYFUNC_INVENTORY = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_INVENTORY,
        KEYFUNC_ZOOM_UP = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_ZOOM_UP,
        KEYFUNC_ZOOM_DOWN = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_ZOOM_DOWN,
        KEYFUNC_DRAG = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_DRAG,
        KEYFUNC_PAUSE = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_PAUSE,
        KEYFUNC_SKIPDIALOG = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_SKIPDIALOG,
        KEYFUNC_DOUBLETAP = 1 << KeyFunctionsIndex.KEYFUNC_INDEX_DOUBLETAP
    }

    public enum UserInputInteraction
    {
        INPUT_INTERACTION_TAKE,
        INPUT_INTERACTION_TALK,
        INPUT_INTERACTION_OBSERVE,

        INPUT_INTERACTION_TOTAL
    }


    public enum Game_Status
    {
        GAME_STATUS_STOPPED,
        GAME_STATUS_PLAY,
        GAME_STATUS_PLAY_DIALOG,
        GAME_STATUS_PLAY_ANIMATION,
        GAME_STATUS_PLAY_DECISION,
        GAME_STATUS_PLAY_MEMENTO,
        GAME_STATUS_PLAY_ITEM_MENU,
        GAME_STATUS_PLAY_CARDS,
        GAME_STATUS_PAUSE,
        GAME_STATUS_CHANGING_ROOM,
        GAME_STATUS_LOADING,
        GAME_STATUS_CHAPTER_SHOW
    }

    public enum PrefabEnum
    {
        PREFAB_NONE = -1,
        PREFAB_MEMENTO_ITEM,
        PREFAB_MAINCHARACTER,
        PREFAB_DETAIL_EXTRAPERLO,
        PREFAB_MAINCHARACTER_SEATED,
        PREFAB_MAINCHARACTER_DREAM,
        PREFAB_MAINCHARACTER_BED,
        PREFAB_PINPOINT_MAP,
        PREFAB_RUST_UNIT,

        PREFAB_TOTAL
    }

    [System.Flags]
    public enum BusyState
    {
        GAME_NOT_BUSY,
        GAME_PROCESSING_EVENTS = 0x1,
        GAME_PROCESSING_ACTIONS = 0x2,
    }

    [System.Flags]
    public enum NotifyAction
    {
        NOTIFY_NONE,
        NOTIFY_DIALOG = 0x1,
        NOTIFY_ANIMATION = 0x2,
        NOTIFY_SOUND = 0x4,
        NOTIFY_MOVEMENT = 0x8,
        NOTIFY_ZOOM = 0x10,
        NOTIFY_CHANGEMODE = 0x20,
        NOTIFY_TIMEOUT = 0x40
    }

    public enum PushNotificationType
    {
        PUSH_NOTIFICATION_EARN_MEMENTO,
        PUSH_NOTIFICATION_EARN_ITEM,
        PUSH_NOTIFICATION_COMPLETE_MEMENTO,
        PUSH_NOTIFICATION_LOSE_ITEM
    }

    public enum InventoryTabType
    {
        INVENTORY_TAB_ITEMS,
        INVENTORY_TAB_IDEAS
    }

    public enum WaypointIDTupleType
    {
        WAYPOINT_ID_TUPLE_INDEX,
        WAYPOINT_ID_TUPLE_TAG,
    }

    public enum NotifSortingLayer
    {
        Background,
        Default,
        Char_Items_Bckg,
        Char_Items_Bckg_2,
        Char_Items,
        Char_Items_Frgrnd,
        Foreground,
        UI
    }

    public enum LabLiquid
    {
        LAB_LIQUID_NONE = -1,
        LAB_LIQUID_FLOORWASHER,
        LAB_LIQUID_DETERGENT,
        LAB_LIQUID_INSECTICIDE,
        LAB_LIQUID_VARNISH,
        LAB_LIQUID_RUST,

        LAB_LIQUID_TOTAL
    }

    public enum MiscValuesIndex
    {
        MISC_VALUE_INDEX_NONE = -1,
        MISC_VALUE_INDEX_LAB_PORTION_VALS,

        MISC_VALUE_INDEX_TOTAL
    }

    public enum ItemExtensionFunction
    {
        ITEM_EXTENSION_FN_NONE = -1,
        ITEM_EXTENSION_FN_FILL_LAB_LIQUID,
        ITEM_EXTENSION_ROOSTER_PANCHO_GAME_START,

        ITEM_EXTENSION_FN_TOTAL
    }

    public readonly ref struct NumberPack
    {
        public readonly bool bool1;
        public readonly bool bool2;
        public readonly long long1;
        public readonly long long2;
        public readonly float float1;
        public readonly float float2;


        public NumberPack(bool bool1=false, bool bool2=false, long long1=0, long long2=0, float float1=0f, float float2=0f)
        {
            this.bool1 = bool1;
            this.bool2 = bool2;
            this.long1 = long1;
            this.long2 = long2;
            this.float1 = float1;
            this.float2 = float2;
        }
    }

    public struct LabLiquidConf
    {
        public const int MAX_HEIGHT_NR = 5;
        public int nFloorwasher;
        public int nDetergent;
        public int nInsecticide;
        public int nVarnish;
        public int nRust;
        public int height;
        public int nTotal;
        public bool isValid;

        public static readonly LabLiquidConf FULL = new LabLiquidConf(3, 1, 2, 0, 1, 5, 7, true);

        private LabLiquidConf(int nFloorwasher, int nDetergent, int nInsecticide, int nVarnish, int nRust, int height, int nTotal, bool isValid)
        {
            this.nFloorwasher = nFloorwasher;
            this.nDetergent = nDetergent;
            this.nInsecticide = nInsecticide;
            this.nVarnish = nVarnish;
            this.nRust = nRust;
            this.height = height;
            this.nTotal = nTotal;
            this.isValid = isValid;
        }

        public LabLiquidConf(in NumberPack numberPack)
        {
            ulong uval = (ulong)numberPack.long1;

            nFloorwasher = (int)(uval & 0x7ul);
            nDetergent = (int)((uval >> 4) & 0x7ul);
            nInsecticide = (int)((uval >> 8) & 0x7ul);
            nVarnish = (int)((uval >> 12) & 0x7ul);
            nRust = (int)((uval >> 16) & 0x7ul);
            height = (int)((uval >> 20) & 0x7ul);
            nTotal = (int)((uval >> 24) & 0xFul);
            isValid = (int)((uval >> 28) & 0x1ul) != 0;
        }

        public readonly NumberPack ToNumberPack(bool immediate)
        {
            NumberPack npack;

            ulong uval = (ulong)nFloorwasher & 0x7ul;
            uval |= ((ulong)nDetergent & 0x7ul) << 4;
            uval |= ((ulong)nInsecticide & 0x7ul) << 8;
            uval |= ((ulong)nVarnish & 0x7ul) << 12;
            uval |= ((ulong)nRust & 0x7ul) << 16;
            uval |= ((ulong)height & 0x7ul) << 20;
            uval |= ((ulong)nTotal & 0xFul) << 24;
            uval |= (isValid ? 0x1ul : 0x0ul) << 28;

            npack = new NumberPack(immediate, long1:(long)uval);

            return npack;
        }
    }

    public readonly struct PushNotificationInfo
    {
        public readonly PushNotificationType notifType;
        public readonly string message;

        public static readonly PushNotificationInfo EMPTY = new(PushNotificationType.PUSH_NOTIFICATION_LOSE_ITEM, string.Empty);

        public PushNotificationInfo(PushNotificationType notifType, string message)
        {
            this.notifType = notifType;
            this.message = message;
        }
    }

    public readonly struct MementoStatus
    {
        public readonly bool unlocked;
        public readonly bool completed;
        public readonly bool unwatched;

        public MementoStatus(bool unlocked, bool completed, bool unwatched)
        {
            this.unlocked = unlocked;
            this.completed = completed;
            this.unwatched = unwatched;
        }
    }

    public readonly struct InitialWalkInfo
    {
        public readonly string waypointFrom;
        public readonly string waypointTo;

        public static readonly InitialWalkInfo EMPTY = new(string.Empty, string.Empty);

        public InitialWalkInfo(string from, string to)
        {
            waypointFrom = from;
            waypointTo = to;
        }
    }
    
    public readonly struct TauntInfo
    {
        public readonly DialogPhrase phrase;
        public readonly GameItem phraseSrc;

        public TauntInfo(DialogPhrase phrase, GameItem phraseSrc)
        {
            this.phrase = phrase;
            this.phraseSrc = phraseSrc;
        }
    }

    public readonly struct CardGameInfo
    {
        public readonly IReadOnlyDictionary<CardGameEvent, TauntInfo> comments;
        public readonly int difficulty;
        public readonly int startingPlayer;
        public readonly GameAction actionWhenWin;
        public readonly GameAction actionWhenLose;
        private readonly CardType[] trickedCards;
        public ReadOnlySpan<CardType> TrickedCards => trickedCards;
        public readonly CardType gameSuit;
        
        public static readonly CardGameInfo EMPTY = new(new Dictionary<CardGameEvent, TauntInfo>(), 
            0, -1,GameAction.ACTION_NONE,GameAction.ACTION_NONE, Array.Empty<CardType>(), CardType.CARD_NONE);

        public CardGameInfo(Dictionary<CardGameEvent, TauntInfo> comments, int difficulty, int startingPlayer,
            GameAction actionWhenWin, GameAction actionWhenLose, CardType[] trickedCards, CardType gameSuit)
        {
            this.comments = comments;
            this.difficulty = difficulty;
            this.startingPlayer = startingPlayer;
            this.actionWhenWin = actionWhenWin;
            this.actionWhenLose = actionWhenLose;
            this.trickedCards = trickedCards;
            this.gameSuit = gameSuit;
        }
    }

    /* Used for display label and cursor icon */
    public readonly struct LevelElemLabelInfo
    {
        public readonly string name;
        public readonly GameItemFamily family;

        public static readonly LevelElemLabelInfo EMPTY = new(string.Empty, GameItemFamily.ITEM_FAMILY_TYPE_NONE);

        public LevelElemLabelInfo(string name, GameItemFamily family)
        {
            this.name = name;
            this.family = family;
        }
    }

    public readonly struct DoorInfo
    {
        public readonly Room roomLeadTo;
        public readonly string waypointLeadTo;

        public DoorInfo(Room roomLeadTo, string waypointLeadTo)
        {
            this.roomLeadTo = roomLeadTo;
            this.waypointLeadTo = waypointLeadTo;
        }
    }

    /* It is used in sets of HoverPending in LevelMaster, that is why needs to be IEquatable */
    public readonly struct LevelElemInfo : IEquatable<LevelElemInfo>
    {
        public readonly GameItem item;
        public readonly GameItemFamily family;
        public readonly string name;
        public readonly int hoverPriority;
        public readonly int waypoint;
        public readonly bool active;

        public static readonly LevelElemInfo EMPTY = new(GameItem.ITEM_NONE, GameItemFamily.ITEM_FAMILY_TYPE_NONE, string.Empty, -1, -100, false);

        public LevelElemInfo(GameItem item, GameItemFamily family, string name, int waypoint, int hoverPriority, bool active)
        {
            this.item = item;
            this.family = family;
            this.name = name;
            this.waypoint = waypoint;
            this.hoverPriority = hoverPriority;
            this.active = active;
        }

        public readonly bool Equals(LevelElemInfo other)
        {
            return item == other.item;
        }

        public override readonly bool Equals(object other)
        {
            return other is LevelElemInfo info && Equals(info);
        }

        public override readonly int GetHashCode()
        {
            return item.GetHashCode();
        }
    }

    public readonly struct RoomInfo
    {
        private readonly GameSprite[] backgrounds;
        private readonly GameSound[] backgroundMusic;
        public readonly ReadOnlyHashSet<GameSprite> sprites;
        public readonly ReadOnlyHashSet<GameItem> items;
        public readonly ReadOnlyHashSet<GameSound> sounds;
        public readonly ReadOnlyHashSet<DetailType> details;
        public readonly ReadOnlyHashSet<UnchainConditions> backgroundConditions_periodic;
        public readonly ReadOnlyHashSet<UnchainConditions> entryConditions;
        public readonly ReadOnlyHashSet<UnchainConditions> exitConditions;

        public ReadOnlySpan<GameSprite> Backgrounds => backgrounds;
        public ReadOnlySpan<GameSound> BackgroundMusic => backgroundMusic;

        public static readonly RoomInfo EMPTY = new(new GameSprite[0], new GameSound[0],new ReadOnlyHashSet<GameSprite>(new HashSet<GameSprite>(0)),
            new ReadOnlyHashSet<GameItem>(new HashSet<GameItem>(0)), new ReadOnlyHashSet<DetailType>(new HashSet<DetailType>(0)),
                new ReadOnlyHashSet<GameSound>(new HashSet<GameSound>(0)),
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(0)),
            new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(0)), new ReadOnlyHashSet<UnchainConditions>(new HashSet<UnchainConditions>(0)));

        public RoomInfo(GameSprite[] backgrounds, GameSound[] backgroundMusic, ReadOnlyHashSet<GameSprite> sprites,
            ReadOnlyHashSet<GameItem> items, ReadOnlyHashSet<DetailType> details, ReadOnlyHashSet<GameSound> sounds,
            ReadOnlyHashSet<UnchainConditions> backgroundConditions, ReadOnlyHashSet<UnchainConditions> entryCondtiions, ReadOnlyHashSet<UnchainConditions> exitConditions)
        {
            this.backgrounds = backgrounds;
            this.backgroundMusic = backgroundMusic;
            this.sprites = sprites;
            this.items = items;
            this.details = details;
            this.sounds = sounds;
            this.backgroundConditions_periodic = backgroundConditions;
            this.entryConditions = entryCondtiions;
            this.exitConditions = exitConditions;
        }
    }

    public readonly struct SpriteConfig
    {
        public readonly string path;
        public readonly string atlaspath;

        public static readonly SpriteConfig EMPTY = new(string.Empty, string.Empty);

        public SpriteConfig(string path, string atlaspath)
        {
            this.path = path;
            this.atlaspath = atlaspath;
        }
    }

    public readonly struct AnimationConfig
    {
        public readonly bool causesAnimationMode;

        public static readonly AnimationConfig EMPTY = new(false);

        public AnimationConfig(bool causesAnimationMode)
        {
            this.causesAnimationMode = causesAnimationMode;
        }
    }

    public readonly struct SoundConfig
    {
        public readonly SoundEffect effect;
        public readonly string path;
        public static readonly SoundConfig EMPTY = new(SoundEffect.EFFECT_NONE,string.Empty);

        public SoundConfig(SoundEffect effect, string path)
        {
            this.effect = effect;
            this.path = path;
        }
    }



    public readonly struct DialogConfig
    {
        public ReadOnlySpan<GameItem> Talkers => talkers;
        public ReadOnlySpan<DialogOption> Options => options;

        private readonly GameItem[] talkers;
        private readonly DialogOption[] options;

        public static readonly DialogConfig EMPTY = new(new GameItem[0],new DialogOption[0]);

        public DialogConfig(GameItem[] talkers, DialogOption[] options)
        {
            this.talkers = talkers;
            this.options = options;
        }
    }

    public readonly struct DialogOptionConfig
    {
        public readonly ReadOnlySpan<GameEventCombi> ConditionEvents => conditionEvents;
        public readonly ReadOnlySpan<GameAction> TriggeredActions => triggeredActions;
        public readonly ReadOnlySpan<DialogPhrase> Phrases => phrases;

        private readonly GameEventCombi[] conditionEvents;
        public readonly MomentType momentType;
        private readonly GameAction[] triggeredActions;
        public readonly DialogType dialogTriggered;
        public readonly bool randomized;
        private readonly DialogPhrase[] phrases;

        public static readonly DialogOptionConfig EMPTY = new(new GameEventCombi[0], MomentType.MOMENT_ANY,
            new GameAction[0], DialogType.DIALOG_NONE, false, new DialogPhrase[0]);

        public DialogOptionConfig(GameEventCombi[] conditionEvents, MomentType momentType, GameAction[] triggeredActions, DialogType dialogTriggered,
            bool randomized, DialogPhrase[] phrases)
        {
            this.conditionEvents = conditionEvents;
            this.momentType = momentType;
            this.triggeredActions = triggeredActions;
            this.dialogTriggered = dialogTriggered;
            this.randomized = randomized;
            this.phrases = phrases;
        }
    }

    public readonly struct DecisionConfig
    {
        private readonly DecisionOption[] options;

        public ReadOnlySpan<DecisionOption> Options => options;

        public static DecisionConfig EMPTY = new(new DecisionOption[0]);

        public DecisionConfig(DecisionOption[] options)
        {
            this.options = options;
        }
    }

    public readonly struct DecisionOptionConfig
    {
        public readonly DialogPhrase phrase;
        private readonly GameAction[] triggeredActions;
        public ReadOnlySpan<GameAction> TriggeredActions => triggeredActions;

        public static DecisionOptionConfig EMPTY = new(DialogPhrase.PHRASE_NONE, new GameAction[0]);

        public DecisionOptionConfig(DialogPhrase phrase, GameAction[] triggeredEvents)
        {
            this.phrase = phrase;
            this.triggeredActions = triggeredEvents;
        }
    }


    public readonly struct PhraseConfig
    {
        public readonly int talkerIndex;
        public readonly GameSound sound;
        private readonly AnimationTrigger[] animationTrigger;

        public ReadOnlySpan<AnimationTrigger> AnimationTrigger => animationTrigger;

        public static readonly PhraseConfig EMPTY = new(0,GameSound.SOUND_NONE, new AnimationTrigger[0]);

        public PhraseConfig(int talkerIndex, GameSound sound, AnimationTrigger[] animationTrigger)
        {
            this.talkerIndex = talkerIndex;
            this.sound = sound;
            this.animationTrigger = animationTrigger;
        }
    }

    public readonly struct PhraseContent
    {
        public readonly PhraseConfig config;
        public readonly string message;

        public static readonly PhraseContent EMPTY = new(in PhraseConfig.EMPTY, string.Empty);

        public PhraseContent(in PhraseConfig config, string message)
        {
            this.config = config;
            this.message = message;
        }
    }



    public readonly struct ItemInfo
    {
        public readonly NameType name;
        public readonly GameItemFamily family;
        public readonly ReadOnlyHashSet<GameSprite> sprites;
        public readonly GameSprite defaultSprite;
        public readonly bool isPickable;
        public readonly bool isIdea;
        public readonly bool isExtUsable;
        public readonly GameSprite pickableSprite;
        public readonly GamePickableItem pickableItem;
        public readonly DetailType detailType;
        public readonly bool isPrefabDetail;
        private readonly ActionConditions[] _conditions;

        public ReadOnlySpan<ActionConditions> conditions => _conditions;



        public static readonly ItemInfo EMPTY = new(NameType.NAME_NONE,GameItemFamily.ITEM_FAMILY_TYPE_NONE,new(new HashSet<GameSprite>(0)),
            GameSprite.SPRITE_NONE,false,false,false,GameSprite.SPRITE_NONE, GamePickableItem.ITEM_PICK_NONE,
            DetailType.PREFAB_NONE, false, Array.Empty<ActionConditions>());

        public ItemInfo(NameType name, GameItemFamily family, ReadOnlyHashSet<GameSprite> sprites,
            GameSprite defaultSprite, bool isPickable, bool isIdea, bool isExtUsable, GameSprite pickableSprite, GamePickableItem pickableItem,
            DetailType detailType, bool isPrefabDetail, ActionConditions[] conditions)
        {
            this.name = name;
            this.family = family;
            this.sprites = sprites;
            this.defaultSprite = defaultSprite;
            this.isPickable = isPickable;
            this.isIdea = isIdea;
            this.isExtUsable = isExtUsable;
            this.pickableSprite = pickableSprite;
            this.pickableItem = pickableItem;
            this.detailType = detailType;
            this.isPrefabDetail = isPrefabDetail;
            this._conditions = conditions;
        }
    }

    public readonly struct MementoParentInfo
    {
        public readonly NameType name;
        public readonly GameSprite sprite;
        public readonly GameItem associatedItem;
        public readonly CharacterType associatedChar;
        private readonly Memento[] children;

        public readonly ReadOnlySpan<Memento> Children => children;

        public static readonly MementoParentInfo EMPTY = new(NameType.NAME_NONE, GameSprite.SPRITE_NONE, GameItem.ITEM_NONE, CharacterType.CHARACTER_NONE, new Memento[0]);

        public MementoParentInfo(NameType name, GameSprite sprite, GameItem associatedItem, CharacterType associatedChar, Memento[] children)
        {
            this.name = name;
            this.sprite = sprite;
            this.associatedItem = associatedItem;
            this.associatedChar = associatedChar;
            this.children = children;
        }
    }

    public readonly struct MementoInfo
    {
        public readonly MementoParent parent;
        public readonly DialogPhrase phrase;
        public readonly bool final;

        public static readonly MementoInfo EMPTY = new(MementoParent.MEMENTO_PARENT_NONE, DialogPhrase.PHRASE_NONE, false);

        public MementoInfo(MementoParent parent, DialogPhrase phrase, bool final)
        {
            this.parent = parent;
            this.phrase = phrase;
            this.final = final;
        }
    }


    public readonly struct UnchainInfo
    {
        public readonly bool onlyByRequest;
        public readonly bool repeat;
        public readonly bool isOneShot;
        public readonly GameEventCombi ignoreif;
        private readonly GameEventCombi[] neededEvents;
        public readonly MomentType momentType;
        private readonly GameAction[] unchainActions;


        public ReadOnlySpan<GameEventCombi> NeededEvents => neededEvents;
        public ReadOnlySpan<GameAction> UnchainActions => unchainActions;



        public static readonly UnchainInfo EMPTY = new(false,false,true, GameEventCombi.EMPTY,
            new GameEventCombi[0],MomentType.MOMENT_ANY, new GameAction[0]);

        public UnchainInfo(bool onlyByRequest, bool repeat, bool isOneShot, GameEventCombi ignoreif, GameEventCombi[] neededEvents, MomentType momentType, GameAction[] unchainActions)
        {
            this.onlyByRequest = onlyByRequest;
            this.repeat = repeat;
            this.isOneShot = isOneShot;
            this.ignoreif = ignoreif;
            this.neededEvents = neededEvents;
            this.momentType = momentType;
            this.unchainActions = unchainActions;
        }

    }

    public readonly struct ActionInfo
    {
        public readonly bool waitForEnd;
        public readonly ActionType type;
        public readonly GameItem targetItem;
        public readonly GameSprite targetSprite;
        public readonly CharacterType targetCharacter;
        public readonly Memento targetMemento;
        private readonly GameEventCombi[] targetEvents;
        public readonly DecisionType targetDecision;
        public readonly MomentType targetMomentOfDay;
        public readonly DialogType targetDialog;
        public readonly DialogOption targetDialogOption;
        public readonly DialogPhrase targetPhrase;
        public readonly AnimationTrigger animTrigger;
        public readonly GameAnimation targetAnimation;
        public readonly GameSound targetSound;
        public readonly Room targetRoom;
        public readonly string targetWaypointTag;
        public readonly bool? boolOption1;
        public readonly bool? boolOption2;
        public readonly int intOption1;
        public readonly int delay_ms;
        public readonly CustomFunction customFunction;
        public readonly CardGameID targetCardGame;

        public ReadOnlySpan<GameEventCombi> TargetEvents => targetEvents;

        public static ActionInfo CreateDespawnAction(GameItem targetItem)
        {
            return new ActionInfo(false, ActionType.ACTION_TYPE_DESPAWN, targetItem, GameSprite.SPRITE_NONE,
                CharacterType.CHARACTER_NONE, Memento.MEMENTO_NONE, new GameEventCombi[0], DecisionType.DECISION_NONE,
                MomentType.MOMENT_ANY, DialogType.DIALOG_NONE, DialogOption.DIALOG_OPTION_NONE, DialogPhrase.PHRASE_NONE, AnimationTrigger.ANIMATION_TRIGGER_ZERO, GameAnimation.ANIMATION_NONE, GameSound.SOUND_NONE,
                Room.ROOM_NONE, string.Empty, null, null, 0, 0, CustomFunction.CUSTOM_FUNCTION_NONE, CardGameID.CARD_GAME_NONE);
        }

        public static readonly ActionInfo EMPTY = new(false, ActionType.ACTION_TYPE_NONE, GameItem.ITEM_NONE, GameSprite.SPRITE_NONE,
            CharacterType.CHARACTER_NONE, Memento.MEMENTO_NONE, new GameEventCombi[0], DecisionType.DECISION_NONE,
            MomentType.MOMENT_ANY, DialogType.DIALOG_NONE, DialogOption.DIALOG_OPTION_NONE, DialogPhrase.PHRASE_NONE, AnimationTrigger.ANIMATION_TRIGGER_ZERO, GameAnimation.ANIMATION_NONE, GameSound.SOUND_NONE,
            Room.ROOM_NONE, string.Empty, null, null, 0, 0, CustomFunction.CUSTOM_FUNCTION_NONE, CardGameID.CARD_GAME_NONE);

        public ActionInfo(bool waitForEnd, ActionType type, GameItem targetItem, GameSprite targetSprite, CharacterType targetCharacter, Memento targetMemento,
            GameEventCombi[] targetEvents, DecisionType targetDecision, MomentType targetMomentOfDay, DialogType targetDialog, DialogOption targetDialogOption,
            DialogPhrase targetPhrase, AnimationTrigger animTrigger, GameAnimation targetAnimation, GameSound targetSound, Room targetRoom, string targetWaypointTag,
            bool? boolOption1, bool? boolOption2, int intOption1, int delay_ms, CustomFunction customFunction, CardGameID targetCardGame)
        {
            this.waitForEnd = waitForEnd;
            this.type = type;
            this.targetItem = targetItem;
            this.targetSprite = targetSprite;
            this.targetCharacter = targetCharacter;
            this.targetMemento = targetMemento;
            this.targetEvents = targetEvents;
            this.targetDecision = targetDecision;
            this.targetMomentOfDay = targetMomentOfDay;
            this.targetDialog = targetDialog;
            this.targetDialogOption = targetDialogOption;
            this.targetPhrase = targetPhrase;
            this.animTrigger = animTrigger;
            this.targetAnimation = targetAnimation;
            this.targetSound = targetSound;
            this.targetRoom = targetRoom;
            this.targetWaypointTag = targetWaypointTag;
            this.boolOption1 = boolOption1;
            this.boolOption2 = boolOption2;
            this.intOption1 = intOption1;
            this.delay_ms = delay_ms;
            this.customFunction = customFunction;
            this.targetCardGame = targetCardGame;
        }
    }


    public readonly struct ActionConditionsInfo
    {
        private readonly GameEventCombi[] neededEvents;
        public readonly MomentType momentType;
        public readonly CharacterType srcChar;
        public readonly GameItem srcItem;
        public readonly ItemInteractionType actionCondType;
        public readonly string waypointTag;
        private readonly GameAction[] unchainActions;

        public ReadOnlySpan<GameEventCombi> NeededEvents => neededEvents;
        public ReadOnlySpan<GameAction> UnchainActions => unchainActions;


        public static readonly ActionConditionsInfo EMPTY = new(new GameEventCombi[0], MomentType.MOMENT_ANY, CharacterType.CHARACTER_NONE,
            GameItem.ITEM_NONE, ItemInteractionType.INTERACTION_NONE, string.Empty, new GameAction[0]);

        public ActionConditionsInfo(GameEventCombi[] events, MomentType momentType, CharacterType srcChar, GameItem srcItem,
            ItemInteractionType actionOK, string waypointTag, GameAction[] unchainActions)
        {
            neededEvents = events;
            this.momentType = momentType;
            this.srcChar = srcChar;
            this.srcItem = srcItem;
            actionCondType = actionOK;
            this.waypointTag = waypointTag;
            this.unchainActions = unchainActions;
        }
    }

    public readonly struct DetailInfo
    {
        public readonly PrefabEnum prefabPath;

        public static readonly DetailInfo EMPTY = new(PrefabEnum.PREFAB_NONE);
        public DetailInfo(PrefabEnum prefabEnum)
        {
            this.prefabPath = prefabEnum;
        }
    }


    public readonly ref struct InteractionUsageOutcome
    {
        public readonly bool ok;
        public readonly string waypointTag;
        public InteractionUsageOutcome(bool ok, string waypointTag)
        {
            this.ok = ok;
            this.waypointTag = waypointTag;
        }
    }

    public readonly struct InteractionUsage
    {
        public readonly ItemInteractionType type;
        public readonly CharacterType playerSource;
        public readonly GameItem itemSource;
        public readonly CharacterType playerDest;
        public readonly GameItem itemDest;
        public readonly int destListIndex;
        public readonly int destWaypoint_index;

        public static InteractionUsage CreatePlayerMove(CharacterType playerSource, int destWp_index)
        {
            return new InteractionUsage(ItemInteractionType.INTERACTION_MOVE, playerSource, GameItem.ITEM_NONE,
                CharacterType.CHARACTER_NONE, GameItem.ITEM_NONE, -1, destWp_index);
        }
        public static InteractionUsage CreateItemMove(GameItem item, int destWp_index)
        {
            return new InteractionUsage(ItemInteractionType.INTERACTION_MOVE, CharacterType.CHARACTER_NONE, item,
                CharacterType.CHARACTER_NONE, GameItem.ITEM_NONE, -1, destWp_index);
        }

        public static InteractionUsage CreateTakeItem(CharacterType playerSource, GameItem itemDest, int destWp_index)
        {
            return new InteractionUsage(ItemInteractionType.INTERACTION_TAKE, playerSource, GameItem.ITEM_NONE,
                CharacterType.CHARACTER_NONE, itemDest, -1, destWp_index);
        }

        public static InteractionUsage CreateCrossDoor(CharacterType playerSource, GameItem itemDest, int destWp_index)
        {
            return new InteractionUsage(ItemInteractionType.INTERACTION_CROSS_DOOR, playerSource, GameItem.ITEM_NONE,
                CharacterType.CHARACTER_NONE, itemDest, -1, destWp_index);
        }

        public static InteractionUsage CreateUseItemWithItem(CharacterType playerSource, GameItem itemSource,
            GameItem itemDest, int destWp_index)
        {
            return new InteractionUsage(ItemInteractionType.INTERACTION_USE, playerSource, itemSource,
                CharacterType.CHARACTER_NONE, itemDest, -1, destWp_index);
        }

        public static InteractionUsage CreateCombineItems(CharacterType playerSource, GameItem itemSource,
            GameItem itemDest, int destWp_index)
        {
            return new InteractionUsage(ItemInteractionType.INTERACTION_COMBINE, playerSource, itemSource,
                CharacterType.CHARACTER_NONE, itemDest, -1, destWp_index);
        }

        public static InteractionUsage CreateObserveItem(CharacterType playerSource, GameItem itemDest, int destWp_index)
        {
            return new InteractionUsage(ItemInteractionType.INTERACTION_OBSERVE, playerSource, GameItem.ITEM_NONE,
                CharacterType.CHARACTER_NONE, itemDest, -1, destWp_index);
        }

        public static InteractionUsage CreateTalkItem(CharacterType playerSource, GameItem itemDest, int destWp_index)
        {
            return new InteractionUsage(ItemInteractionType.INTERACTION_TALK, playerSource, GameItem.ITEM_NONE,
                CharacterType.CHARACTER_NONE, itemDest, -1, destWp_index);
        }



        public InteractionUsage(ItemInteractionType type, CharacterType playerSource, GameItem itemSource,
            CharacterType playerDest, GameItem itemDest, int doorIndex, int destWaypoint_index)
        {
            this.type = type;
            this.playerSource = playerSource;
            this.itemSource = itemSource;
            this.playerDest = playerDest;
            this.itemDest = itemDest;
            this.destListIndex = doorIndex;
            this.destWaypoint_index = destWaypoint_index;
        }
    }

    public readonly struct GameEventCombi
    {
        public readonly GameEvent eventType;
        public readonly bool eventNOT;

        public static readonly GameEventCombi EMPTY = new(GameEvent.EVENT_NONE, false);

        public GameEventCombi(GameEvent eventType, bool eventNOT)
        {
            this.eventType = eventType;
            this.eventNOT = eventNOT;
        }
    }



    public struct StreamableStringStruct : IStreamable
    {
        public readonly string Value => value;

        public readonly int size;
        private string value;

        public StreamableStringStruct(int str_length, string value)
        {
            size = str_length * sizeof(char);
            this.value = string.Empty;

            if(size <= 0)
            {
                throw new ArgumentException("Size must be greater than 0", nameof(size));
            }

            SetValue(value);
        }

        public void SetValue(string value)
        {
            if (value.Length > size)
            {
                value = value[..size];
            }
            this.value = value;
        }

        public static void StaticParseFromBytes(ref StreamableStringStruct gstruct, ref ReadOnlySpan<byte> reader)
        {
            ReadStreamSpan<byte> readZone = new(reader);

            string newVal = System.Text.Encoding.Unicode.GetString(readZone.ReadNext(gstruct.size)).TrimEnd('\0');

            gstruct.SetValue(newVal);
        }


        public static void StaticParseToBytes(in StreamableStringStruct gstruct, ref Span<byte> writer)
        {
            WriteStreamSpan<byte> writeZone = new WriteStreamSpan<byte>(writer);

            Span<byte> dst = writeZone.WriteNext(gstruct.size);
            ReadOnlySpan<byte> src = MemoryMarshal.AsBytes(gstruct.value.AsSpan());

            if (src.Length > gstruct.size)
            {
                src = src[..gstruct.size];
            }

            src.CopyTo(dst);

            if (src.Length < gstruct.size)
            {
                dst[src.Length..].Fill(0);
            }
        }

        public static IStreamable CreateNewInstance()
        {
            return new StreamableStringStruct(3, "STR");
        }

        public readonly int GetElemSize()
        {
            return size;
        }

        public void ParseFromBytes(ref ReadOnlySpan<byte> reader)
        {
            StaticParseFromBytes(ref this, ref reader);
        }

        public readonly void ParseToBytes(ref Span<byte> writer)
        {
            StaticParseToBytes(in this, ref writer);
        }
    }

    public struct WaypointIdTupleStruct : IStreamable
    {
        /* String part will not be stored or be part of hash!!! */

        public const int STRUCT_SIZE = 1 * sizeof(int);

        

        public WaypointIDTupleType type;
        public string tag;
        public int index;

        public WaypointIdTupleStruct(WaypointIDTupleType type, string tag, int index)
        {
            this.type = type;
            this.index = index;
            this.tag = tag;
        }

        public static void StaticParseFromBytes(ref WaypointIdTupleStruct gstruct, ref ReadOnlySpan<byte> reader)
        {
            ReadStreamSpan<byte> readZone = new(reader);

            gstruct.type = WaypointIDTupleType.WAYPOINT_ID_TUPLE_INDEX;
            gstruct.index = BitConverter.ToInt32(readZone.ReadNext(sizeof(int)));
            gstruct.tag = string.Empty;
        }


        public static void StaticParseToBytes(in WaypointIdTupleStruct gstruct, ref Span<byte> writer)
        {
            WriteStreamSpan<byte> writeZone = new WriteStreamSpan<byte>(writer);

            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(int)), gstruct.index);
        }

        public static IStreamable CreateNewInstance()
        {
            return new WaypointIdTupleStruct(WaypointIDTupleType.WAYPOINT_ID_TUPLE_INDEX, string.Empty, -1);
        }

        public readonly int GetElemSize()
        {
            return STRUCT_SIZE;
        }

        public void ParseFromBytes(ref ReadOnlySpan<byte> reader)
        {
            StaticParseFromBytes(ref this, ref reader);
        }

        public readonly void ParseToBytes(ref Span<byte> writer)
        {
            StaticParseToBytes(in this, ref writer);
        }
    }


    public struct MousePropertiesStruct : IStreamable
    {
        public const int STRUCT_SIZE = 2*2*sizeof(float) + 1*2 * sizeof(int);

        public Vector2 pos1;
        public Vector2 pos2;
        public Vector2Int posPixels;


        public static void StaticParseFromBytes(ref MousePropertiesStruct gstruct, ref ReadOnlySpan<byte> reader)
        {
            ReadStreamSpan<byte> readZone = new(reader);

            gstruct.pos1 = new Vector2(BitConverter.ToSingle(readZone.ReadNext(sizeof(float))), BitConverter.ToSingle(readZone.ReadNext(sizeof(float))));
            gstruct.pos2 = new Vector2(BitConverter.ToSingle(readZone.ReadNext(sizeof(float))), BitConverter.ToSingle(readZone.ReadNext(sizeof(float))));
            gstruct.posPixels = new Vector2Int(BitConverter.ToInt32(readZone.ReadNext(sizeof(int))), BitConverter.ToInt32(readZone.ReadNext(sizeof(int))));
        }

        public static void StaticParseToBytes(in MousePropertiesStruct gstruct, ref Span<byte> writer)
        {
            WriteStreamSpan<byte> writeZone = new WriteStreamSpan<byte>(writer);

            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.pos1.x);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.pos1.y);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.pos2.x);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.pos2.y);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(int)), gstruct.posPixels.x);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(int)), gstruct.posPixels.y);
        }

        public static IStreamable CreateNewInstance()
        {
            return new MousePropertiesStruct();
        }

        public readonly int GetElemSize()
        {
            return STRUCT_SIZE;
        }

        public void ParseFromBytes(ref ReadOnlySpan<byte> reader)
        {
            StaticParseFromBytes(ref this, ref reader);
        }

        public readonly void ParseToBytes(ref Span<byte> writer)
        {
            StaticParseToBytes(in this, ref writer);
        }
    }

    public struct CameraDispositionStruct : IStreamable
    {
        public const int STRUCT_SIZE = 2 * sizeof(float) + sizeof(float) + sizeof(byte);
        public Vector2 position;
        public float orthoSize;
        public Room room;

        public static void StaticParseFromBytes(ref CameraDispositionStruct gstruct, ref ReadOnlySpan<byte> reader)
        {
            ReadStreamSpan<byte> readZone = new ReadStreamSpan<byte>(reader);

            gstruct.position.x = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
            gstruct.position.y = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
            gstruct.orthoSize = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
            gstruct.room = (Room)readZone.ReadNext(sizeof(byte))[0];
        }

        public static void StaticParseToBytes(in CameraDispositionStruct gstruct, ref Span<byte> writer)
        {
            WriteStreamSpan<byte> writeZone = new WriteStreamSpan<byte>(writer);

            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.position.x);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.position.y);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.orthoSize);
            writeZone.WriteNext(sizeof(byte))[0] = (byte)gstruct.room;
        }

        /// <summary>
        /// Normally used to give a new instance to receive from parsed Bytes
        /// </summary>
        /// <returns>new instance of struct/class</returns>
        public static IStreamable CreateNewInstance()
        {
            return new CameraDispositionStruct();
        }

        public readonly int GetElemSize()
        {
            return STRUCT_SIZE;
        }


        public void ParseFromBytes(ref ReadOnlySpan<byte> reader)
        {
            StaticParseFromBytes(ref this, ref reader);
        }

        public void ParseToBytes(ref Span<byte> writer)
        {
            StaticParseToBytes(in this, ref writer);
        }
    }

    public struct Vector2Struct : IStreamable
    {
        public const int STRUCT_SIZE =  2 * sizeof(float);
        public Vector2 position;

        public static void StaticParseFromBytes(ref Vector2Struct gstruct, ref ReadOnlySpan<byte> reader)
        {
            ReadStreamSpan<byte> readZone = new ReadStreamSpan<byte>(reader);

            gstruct.position.x = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
            gstruct.position.y = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
        }

        public static void StaticParseToBytes(in Vector2Struct gstruct, ref Span<byte> writer)
        {
            WriteStreamSpan<byte> writeZone = new WriteStreamSpan<byte>(writer);

            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.position.x);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.position.y);
        }

        /// <summary>
        /// Normally used to give a new instance to receive from parsed Bytes
        /// </summary>
        /// <returns>new instance of struct/class</returns>
        public static IStreamable CreateNewInstance()
        {
            return new Vector2Struct();
        }

        public readonly int GetElemSize()
        {
            return STRUCT_SIZE;
        }


        public void ParseFromBytes(ref ReadOnlySpan<byte> reader)
        {
            StaticParseFromBytes(ref this, ref reader);
        }

        public void ParseToBytes(ref Span<byte> writer)
        {
            StaticParseToBytes(in this, ref writer);
        }
    }

    public struct MultiBitFieldStruct : IStreamable, IEquatable<MultiBitFieldStruct>
    {
        public const int STRUCT_SIZE = sizeof(ulong);
        private ulong bitfield;

        public static void StaticParseFromBytes(ref MultiBitFieldStruct gstruct, ref ReadOnlySpan<byte> reader)
        {
            ReadStreamSpan<byte> readZone = new ReadStreamSpan<byte>(reader);
            gstruct.bitfield = BitConverter.ToUInt64(readZone.ReadNext(sizeof(ulong)));
        }

        public static void StaticParseToBytes(in MultiBitFieldStruct gstruct, ref Span<byte> writer)
        {
            WriteStreamSpan<byte> writeZone = new WriteStreamSpan<byte>(writer);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(ulong)), gstruct.bitfield);
        }

        public MultiBitFieldStruct(MultiBitFieldStruct copyFrom)
        {
            bitfield = copyFrom.bitfield;
        }

        public readonly bool GetIndividualBool(int pos)
        {
            bool retVal;
            int pos_corrected;

            pos_corrected = pos & 0x3F;

            retVal = ((bitfield >> pos_corrected) & 0x1ul) != 0x0ul;


            return retVal;
        }


        public void SetIndividualBool(int pos, bool value)
        {
            int pos_corrected;
            ulong setbitval;

            pos_corrected = pos & 0x3F;

            setbitval = 0x1ul << pos_corrected;

            if (value)
            {
                bitfield |= setbitval;
            }
            else
            {
                bitfield &= ~setbitval;
            }
        }


        /// <summary>
        /// Normally used to give a new instance to receive from parsed Bytes
        /// </summary>
        /// <returns>new instance of struct/class</returns>
        public static IStreamable CreateNewInstance()
        {
            return new MultiBitFieldStruct();
        }

        public readonly int GetElemSize()
        {
            return STRUCT_SIZE;
        }


        public void ParseFromBytes(ref ReadOnlySpan<byte> reader)
        {
            StaticParseFromBytes(ref this, ref reader);
        }

        public readonly void ParseToBytes(ref Span<byte> writer)
        {
            StaticParseToBytes(in this, ref writer);
        }

        public override readonly string ToString()
        {
            string str = bitfield.ToString("X16");
            return str;
        }

        public bool Equals(MultiBitFieldStruct other)
        {
            return bitfield == other.bitfield;
        }
    }

    public struct GameOptionsStruct : IStreamable
    {
        public const int STRUCT_SIZE = sizeof(float) + 4 * sizeof(float);
        public float timeMultiplier; /* From computer to game world */
        public Color rectangleSelectionColor;

        public static void StaticParseFromBytes(ref GameOptionsStruct gstruct, ref ReadOnlySpan<byte> reader)
        {
            ReadStreamSpan<byte> readZone = new ReadStreamSpan<byte>(reader);
            

            gstruct.timeMultiplier = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));

            gstruct.rectangleSelectionColor.r = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
            gstruct.rectangleSelectionColor.g = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
            gstruct.rectangleSelectionColor.b = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
            gstruct.rectangleSelectionColor.a = BitConverter.ToSingle(readZone.ReadNext(sizeof(float)));
        }

        public static void StaticParseToBytes(in GameOptionsStruct gstruct, ref Span<byte> writer)
        {
            WriteStreamSpan<byte> writeZone = new WriteStreamSpan<byte>(writer);
            

            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.timeMultiplier);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.rectangleSelectionColor.r);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.rectangleSelectionColor.g);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.rectangleSelectionColor.b);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(float)), gstruct.rectangleSelectionColor.a);
        }

        /// <summary>
        /// Normally used to give a new instance to receive from parsed Bytes
        /// </summary>
        /// <returns>new instance of struct/class</returns>
        public static IStreamable CreateNewInstance()
        {
            return new GameOptionsStruct();
        }

        public readonly int GetElemSize()
        {
            return STRUCT_SIZE;
        }


        public void ParseFromBytes(ref ReadOnlySpan<byte> reader)
        {
            StaticParseFromBytes(ref this, ref reader);
        }

        public readonly void ParseToBytes(ref Span<byte> writer)
        {
            StaticParseToBytes(in this, ref writer);
        }
    }

    


    public struct KeyStruct : IStreamable
    {
        public const int STRUCT_SIZE = 3 * sizeof(uint);

        public KeyFunctions pressedKeys;
        public KeyFunctions cyclepressedKeys;
        public KeyFunctions cyclereleasedKeys;

        public static readonly KeyStruct KEY_EMPTY = default;

        public readonly int GetElemSize()
        {
            return STRUCT_SIZE;
        }

        public readonly bool isKeyBeingPressed(KeyFunctions key)
        {
            bool retVal = ((int)pressedKeys & (int)key) != 0;
            return retVal;
        }

        public readonly bool isKeyCyclePressed(KeyFunctions key)
        {
            bool retVal = ((int)cyclepressedKeys & (int)key) != 0;
            return retVal;
        }

        public readonly bool isKeyCycleReleased(KeyFunctions key)
        {
            bool retVal = ((int)cyclereleasedKeys & (int)key) != 0;
            return retVal;
        }

        public static void StaticParseFromBytes(ref KeyStruct gstruct, ref ReadOnlySpan<byte> reader)
        {
            ReadStreamSpan<byte> readZone = new ReadStreamSpan<byte>(reader);

            gstruct.pressedKeys = (KeyFunctions)BitConverter.ToUInt32(readZone.ReadNext(sizeof(uint)));
            gstruct.cyclepressedKeys = (KeyFunctions)BitConverter.ToUInt32(readZone.ReadNext(sizeof(uint)));
            gstruct.cyclereleasedKeys = (KeyFunctions)BitConverter.ToUInt32(readZone.ReadNext(sizeof(uint)));
        }

        public static void StaticParseToBytes(in KeyStruct gstruct, ref Span<byte> writer)
        {
            WriteStreamSpan<byte> writeZone = new WriteStreamSpan<byte>(writer);

            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(uint)), (uint)gstruct.pressedKeys);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(uint)), (uint)gstruct.cyclepressedKeys);
            BitConverter.TryWriteBytes(writeZone.WriteNext(sizeof(uint)), (uint)gstruct.cyclereleasedKeys);
        }

        public void ParseFromBytes(ref ReadOnlySpan<byte> reader)
        {
            StaticParseFromBytes(ref this, ref reader);
        }

        public readonly void ParseToBytes(ref Span<byte> writer)
        {
            StaticParseToBytes(in this, ref writer);
        }
    }
}
