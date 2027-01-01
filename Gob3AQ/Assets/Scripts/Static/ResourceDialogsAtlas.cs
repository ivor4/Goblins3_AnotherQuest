using Gob3AQ.VARMAP.Types;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gob3AQ.ResourceDialogsAtlas
{
    public static class ResourceDialogsAtlasClass
    {
        public static ref readonly DialogConfig GetDialogConfig(DialogType dialog)
        {
            if((uint)dialog < (uint)DialogType.DIALOG_TOTAL)
            {
                return ref _DialogConfig[(int)dialog];
            }
            else
            {
                Debug.LogError($"[ResourceDialogsAtlas] GetDialogConfig: Invalid dialog {dialog}");
                return ref DialogConfig.EMPTY;
            }
        }

        public static ref readonly DialogOptionConfig GetDialogOptionConfig(DialogOption option)
        {
            if((uint)option < (uint)DialogOption.DIALOG_OPTION_TOTAL)
            {
                return ref _DialogOptionConfig[(int)option];
            }
            else
            {
                Debug.LogError($"[ResourceDialogsAtlas] GetDialogOptionConfig: Invalid dialog option {option}");
                return ref DialogOptionConfig.EMPTY;
            }
        }

        public static ref readonly PhraseConfig GetPhraseConfig(DialogPhrase phrase)
        {
            if((uint)phrase < (uint)DialogPhrase.PHRASE_TOTAL)
            {
                return ref _PhraseConfig[(int)phrase];
            }
            else
            {
                Debug.LogError($"[ResourceDialogsAtlas] GetPhraseConfig: Invalid dialog phrase {phrase}");
                return ref PhraseConfig.EMPTY;
            }
        }

        public static bool IsItemCharacter(GameItem item, out CharacterType character)
        {
            if(ITEM_TO_CHAR_DICT.TryGetValue(item, out character))
            {
                return true;
            }
            else
            {
                character = CharacterType.CHARACTER_NONE;
                return false;
            }
        }

        public static GameItem GetItemForCharacter(CharacterType character)
        {
            if(CHAR_TO_ITEM_DICT.TryGetValue(character, out GameItem item))
            {
                return item;
            }
            else
            {
                Debug.LogError($"[ResourceDialogsAtlas] GetItemForCharacter: Invalid character {character}");
                return GameItem.ITEM_NONE;
            }
        }

        public static CharacterType GetCharacterForItem(GameItem item)
        {
            if (ITEM_TO_CHAR_DICT.TryGetValue(item, out CharacterType character))
            {
                return character;
            }
            else
            {
                Debug.LogError($"[ResourceDialogsAtlas] GetCharacterForItem: Invalid item {item}");
                return CharacterType.CHARACTER_NONE;
            }
        }


        private static readonly IReadOnlyDictionary<GameItem, CharacterType> ITEM_TO_CHAR_DICT = new Dictionary<GameItem, CharacterType>()
        {
            { GameItem.ITEM_PLAYER_MAIN, CharacterType.CHARACTER_MAIN },
            { GameItem.ITEM_MAINCHAR_DREAM, CharacterType.CHARACTER_MAIN_DREAM },
            { GameItem.ITEM_BLANK, CharacterType.CHARACTER_BLANK },
            { GameItem.ITEM_PINPOINT_MAP, CharacterType.CHARACTER_BLANK }
        };

        private static readonly IReadOnlyDictionary<CharacterType, GameItem> CHAR_TO_ITEM_DICT = new Dictionary<CharacterType, GameItem>()
        {
            { CharacterType.CHARACTER_MAIN, GameItem.ITEM_PLAYER_MAIN },
            { CharacterType.CHARACTER_MAIN_DREAM, GameItem.ITEM_MAINCHAR_DREAM },
            { CharacterType.CHARACTER_BLANK, GameItem.ITEM_PINPOINT_MAP }
        };



        private static readonly DialogConfig[] _DialogConfig = new DialogConfig[(int)DialogType.DIALOG_TOTAL]
        {
            /* > ATG 1 START < */
            new( /* DIALOG_SIMPLE */
            new GameItem[1]{GameItem.ITEM_NONE},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_SIMPLE}
            ),

            new( /* DIALOG_REME_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_NPC_REME},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_REME_INTRO}
            ),

            new( /* DIALOG_REME */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_NPC_REME},
            new DialogOption[4]{DialogOption.DIALOG_OPTION_REME_1, DialogOption.DIALOG_OPTION_REME_2, DialogOption.DIALOG_REME_ROACHES_OPTION, DialogOption.DIALOG_OPTION_REME_3}
            ),

            new( /* DIALOG_REME_CARDS */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_NPC_REME},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_REME_CARDS}
            ),

            new( /* DIALOG_PHARMACIST_WITH_REME_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_PHARMACY_REME_ILL_AND_PHARM},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_PHARMACIST_WITH_REME_INTRO}
            ),

            new( /* DIALOG_PHARMACIST_WITH_REME */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_PHARMACY_REME_ILL_AND_PHARM},
            new DialogOption[2]{DialogOption.DIALOG_OPTION_PHARMACIST_WITH_REME_RECIPE, DialogOption.DIALOG_OPTION_PHARMACIST_WITH_REME_BYE}
            ),

            new( /* DIALOG_PHARMACIST_WITH_REME_ASSASIN */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_PHARMACY_REME_ILL_AND_PHARM},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_PHARMACIST_WITH_REME_ASSASIN}
            ),

            new( /* DIALOG_TRY_TALK_PHARMACIST_1 */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_PHARMACY_NPC_OWNER},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_TRY_TALK_PHARMACIST}
            ),

            new( /* DIALOG_TRY_TALK_PHARMACIST_2 */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_PHARMACY_NPC_OWNER},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_PHARMACIST_BUSY}
            ),

            new( /* DIALOG_MANYO_OWNER_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_ELMANYO_OWNER},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_MANYO_ONWER_INTRO}
            ),

            new( /* DIALOG_MANYO_OWNER */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_ELMANYO_OWNER},
            new DialogOption[3]{DialogOption.DIALOG_OPTION_MANYO_WORK_NOTE, DialogOption.DIALOG_OPTION_MANYO_MENU_DAY, DialogOption.DIALOG_OPTION_MANYO_BYE}
            ),

            new( /* DIALOG_MANYO_UMBRELLA */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_ELMANYO_OWNER},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_MANYO_UMBRELLA}
            ),

            new( /* DIALOG_MANYO_BCKG_CROWD */
            new GameItem[1]{GameItem.ITEM_ELMANYO_CROWD},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_MANYO_BCKG_CROWD}
            ),

            new( /* DIALOG_HIVE1_BCKG_POOR_MAN_WC */
            new GameItem[1]{GameItem.ITEM_HIVE1_POOR_MAN_WC},
            new DialogOption[1]{DialogOption.DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTIONS}
            ),

            new( /* DIALOG_HIVE1_POOR_MAN_WC */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_POOR_MAN_WC},
            new DialogOption[4]{DialogOption.DIALOG_HIVE1_POOR_MAN_WC_OPTION_0, DialogOption.DIALOG_HIVE1_POOR_MAN_WC_OPTION_1, DialogOption.DIALOG_HIVE1_POOR_MAN_WC_OPTION_2, DialogOption.DIALOG_HIVE1_POOR_MAN_WC_OPTION_3}
            ),

            new( /* DIALOG_HIVE1_POOR_MAN_WC_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_POOR_MAN_WC},
            new DialogOption[1]{DialogOption.DIALOG_HIVE1_POOR_MAN_WC_OPTION_INTRO}
            ),

            new( /* DIALOG_ARTURO_HALL_INN */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_MAN_WC_CURED},
            new DialogOption[3]{DialogOption.DIALOG_ARTURO_HALL_INN_OPTION_0, DialogOption.DIALOG_ARTURO_HALL_INN_OPTION_1, DialogOption.DIALOG_ARTURO_HALL_INN_OPTION_2}
            ),

            new( /* DIALOG_ARTURO_HALL_INN_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_MAN_WC_CURED},
            new DialogOption[1]{DialogOption.DIALOG_ARTURO_HALL_INN_OPTION_INTRO}
            ),

            new( /* DIALOG_PHARMACIST_NOT_TAKE_INKWELL */
            new GameItem[1]{GameItem.ITEM_PHARMACY_NPC_OWNER},
            new DialogOption[1]{DialogOption.DIALOG_PHARMACIST_NOT_TAKE_INKWELL_OPTION_INTRO}
            ),

            new( /* DIALOG_USE_UMBRELLA_WITH_INKWELL */
            new GameItem[1]{GameItem.ITEM_PLAYER_MAIN},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_USE_UMBRELLA_WITH_INKWELL}
            ),

            new( /* DIALOG_USE_UMBRELLA_WITH_INKWELL_REACT */
            new GameItem[1]{GameItem.ITEM_PHARMACY_NPC_OWNER},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_USE_UMBRELLA_WITH_INKWELL_REACT}
            ),

            new( /* DIALOG_FIK_1 */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_FIK},
            new DialogOption[4]{DialogOption.DIALOG_FIK_1_OPTION_0, DialogOption.DIALOG_FIK_1_OPTION_1, DialogOption.DIALOG_FIK_1_OPTION_2, DialogOption.DIALOG_FIK_1_OPTION_3}
            ),

            new( /* DIALOG_FIK_1_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_FIK},
            new DialogOption[1]{DialogOption.DIALOG_FIK_1_OPTION_INTRO}
            ),

            new( /* DIALOG_FIK_2 */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_FIK},
            new DialogOption[4]{DialogOption.DIALOG_FIK_2_OPTION_0, DialogOption.DIALOG_FIK_2_OPTION_1, DialogOption.DIALOG_FIK_2_OPTION_2, DialogOption.DIALOG_FIK_2_OPTION_3}
            ),

            new( /* DIALOG_FIK_NOT_CROSS_DOOR */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_FIK},
            new DialogOption[1]{DialogOption.DIALOG_FIK_NOT_CROSS_OPTION_0}
            ),

            new( /* DIALOG_WAITER_1_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_WAITER},
            new DialogOption[1]{DialogOption.DIALOG_WAITER_OPTION_INTRO_1}
            ),

            new( /* DIALOG_WAITER_2_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_WAITER},
            new DialogOption[1]{DialogOption.DIALOG_WAITER_OPTION_INTRO_2}
            ),

            new( /* DIALOG_WAITER_USE_OLD_INVITATION */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_WAITER},
            new DialogOption[1]{DialogOption.DIALOG_WAITER_OPTION_USE_OLD_INVITATION}
            ),

            new( /* DIALOG_WAITER_USE_NEW_INVITATION */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_WAITER},
            new DialogOption[1]{DialogOption.DIALOG_WAITER_OPTION_USE_NEW_INVITATION}
            ),

            new( /* DIALOG_UNKNOWN_GIRLS_1 */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_UNKNOWN_WOMEN},
            new DialogOption[1]{DialogOption.DIALOG_UNKNOWN_GIRLS_OPTION_INTRO_1}
            ),

            new( /* DIALOG_ARTURO_EXTRAPERLO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_ARTURO_EXTRAPERLO},
            new DialogOption[4]{DialogOption.DIALOG_ARTURO_EXTRAPERLO_OPTION_0, DialogOption.DIALOG_ARTURO_EXTRAPERLO_OPTION_1, DialogOption.DIALOG_ARTURO_EXTRAPERLO_OPTION_2, DialogOption.DIALOG_FIK_1_OPTION_3}
            ),

            new( /* DIALOG_ARTURO_EXTRAPERLO_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_ARTURO_EXTRAPERLO},
            new DialogOption[1]{DialogOption.DIALOG_ARTURO_EXTRAPERLO_OPTION_INTRO}
            ),

            new( /* DIALOG_CLOWN_EXTRAPERLO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_CLOWN},
            new DialogOption[5]{DialogOption.DIALOG_CLOWN_EXTRAPERLO_OPTION_0, DialogOption.DIALOG_CLOWN_EXTRAPERLO_OPTION_1, DialogOption.DIALOG_CLOWN_EXTRAPERLO_OPTION_2, DialogOption.DIALOG_CLOWN_EXTRAPERLO_OPTION_3, DialogOption.DIALOG_FIK_1_OPTION_3}
            ),

            new( /* DIALOG_CLOWN_EXTRAPERLO_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_CLOWN},
            new DialogOption[1]{DialogOption.DIALOG_CLOWN_EXTRAPERLO_OPTION_INTRO}
            ),

            new( /* DIALOG_SILVANA_EXTRAPERLO */
            new GameItem[3]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO, GameItem.ITEM_NPC_CLOWN},
            new DialogOption[3]{DialogOption.DIALOG_SILVANA_EXTRAPERLO_OPTION_0, DialogOption.DIALOG_SILVANA_EXTRAPERLO_OPTION_1, DialogOption.DIALOG_SILVANA_EXTRAPERLO_OPTION_2}
            ),

            new( /* DIALOG_SILVANA_EXTRAPERLO_INTRO */
            new GameItem[3]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO, GameItem.ITEM_NPC_CLOWN},
            new DialogOption[1]{DialogOption.DIALOG_SILVANA_EXTRAPERLO_OPTION_INTRO}
            ),

            new( /* DIALOG_WAITER_W_INVITATION */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_WAITER},
            new DialogOption[4]{DialogOption.DIALOG_WAITER_W_INVITATION_OPTION_0, DialogOption.DIALOG_WAITER_W_INVITATION_OPTION_1, DialogOption.DIALOG_WAITER_OPTION_TERRACE, DialogOption.DIALOG_WAITER_W_INVITATION_OPTION_2}
            ),

            new( /* DIALOG_WAITER_W_INVITATION_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_WAITER},
            new DialogOption[1]{DialogOption.DIALOG_WAITER_W_INVITATION_OPTION_INTRO}
            ),

            new( /* DIALOG_CLOWN_DRUNK */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_CLOWN},
            new DialogOption[1]{DialogOption.DIALOG_CLOWN_DRUNK_OPTION_0}
            ),

            new( /* DIALOG_ARTURO_DRUNK_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_ARTURO_EXTRAPERLO},
            new DialogOption[1]{DialogOption.DIALOG_ARTURO_DRUNK_INTRO}
            ),

            new( /* DIALOG_ARTURO_DRUNK */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_ARTURO_EXTRAPERLO},
            new DialogOption[2]{DialogOption.DIALOG_ARTURO_DRUNK_OPTION_0, DialogOption.DIALOG_ARTURO_DRUNK_OPTION_1}
            ),

            new( /* DIALOG_SILVANA_DRUNK */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO},
            new DialogOption[2]{DialogOption.DIALOG_SILVANA_DRUNK_OPTION_0, DialogOption.DIALOG_SILVANA_DRUNK_OPTION_1}
            ),

            new( /* DIALOG_SILVANA_OLIVE */
            new GameItem[3]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO, GameItem.ITEM_NPC_CLOWN},
            new DialogOption[1]{DialogOption.DIALOG_SILVANA_OLIVE_OPTION_0}
            ),

            new( /* DIALOG_MAINCHAR_PEE */
            new GameItem[1]{GameItem.ITEM_PLAYER_MAIN},
            new DialogOption[1]{DialogOption.DIALOG_MAINCHAR_PEE_OPTION_0}
            ),

            new( /* DIALOG_SILVANA_OBSERVE_PEE */
            new GameItem[1]{GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD},
            new DialogOption[1]{DialogOption.DIALOG_SILVANA_OBSERVED_PEE_OPTION_0}
            ),

            new( /* DIALOG_SILVANA_GARDEN_1 */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD},
            new DialogOption[1]{DialogOption.DIALOG_SILVANA_GARDEN_1_OPTION_0}
            ),

            new( /* DIALOG_SILVANA_GARDEN_2 */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD_SEAT},
            new DialogOption[5]{DialogOption.DIALOG_SILVANA_GARDEN_2_OPTION_0, DialogOption.DIALOG_SILVANA_GARDEN_2_OPTION_1, DialogOption.DIALOG_SILVANA_GARDEN_2_OPTION_2, DialogOption.DIALOG_SILVANA_GARDEN_2_OPTION_3, DialogOption.DIALOG_SILVANA_GARDEN_2_OPTION_4}
            ),

            new( /* DIALOG_SILVANA_GARDEN_2_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD_SEAT},
            new DialogOption[1]{DialogOption.DIALOG_SILVANA_GARDEN_2_OPTION_INTRO}
            ),

            new( /* DIALOG_PAMFRY_1 */
            new GameItem[2]{GameItem.ITEM_PAMFRY, GameItem.ITEM_FIK_EXTRAPERLO_GARDEN},
            new DialogOption[1]{DialogOption.DIALOG_PAMFRY_1_OPTION_0}
            ),

            new( /* DIALOG_FIK_SHOOTING */
            new GameItem[1]{GameItem.ITEM_FIK_EXTRAPERLO_GARDEN},
            new DialogOption[1]{DialogOption.DIALOG_FIK_SHOOTING_OPTION_0}
            ),

            new( /* DIALOG_GERMAN_SHOUTING_GARDEN */
            new GameItem[1]{GameItem.ITEM_NPC_GERMAN},
            new DialogOption[1]{DialogOption.DIALOG_GERMAN_SHOUTING_GARDEN_OPTION_0}
            ),

            new( /* DIALOG_SILVANA_ASKING_BILL */
            new GameItem[1]{GameItem.ITEM_NPC_SILVANA_EXTRAPERLO_GARD_SEAT},
            new DialogOption[1]{DialogOption.DIALOG_SILVANA_ASKING_BILL_OPTION_0}
            ),

            new( /* DIALOG_MAINCHAR_RECAP_EXTRAPERLO */
            new GameItem[1]{GameItem.ITEM_PLAYER_MAIN},
            new DialogOption[1]{DialogOption.DIALOG_MAINCHAR_RECAP_EXTRAPERLO_OPTION_0}
            ),

            new( /* DIALOG_SULTAN_1 */
            new GameItem[2]{GameItem.ITEM_MAINCHAR_DREAM, GameItem.ITEM_NPC_SULTAN},
            new DialogOption[1]{DialogOption.DIALOG_SULTAN_OPTION_0}
            ),

            new( /* DIALOG_PILAR_DREAM_1 */
            new GameItem[2]{GameItem.ITEM_MAINCHAR_DREAM, GameItem.ITEM_NPC_PILAR_DREAM_1},
            new DialogOption[1]{DialogOption.DIALOG_PILAR_DREAM_1_OPTION_0}
            ),

            new( /* DIALOG_PILAR_BED_DREAM_1 */
            new GameItem[2]{GameItem.ITEM_MAINCHAR_DREAM, GameItem.ITEM_NPC_PILAR_DREAM_1},
            new DialogOption[1]{DialogOption.DIALOG_PILAR_BED_DREAM_1_OPTION_0}
            ),

            new( /* DIALOG_ALTER_EGO_DREAM_1 */
            new GameItem[2]{GameItem.ITEM_MAINCHAR_DREAM, GameItem.ITEM_NPC_ALTER_EGO_1},
            new DialogOption[1]{DialogOption.DIALOG_ALTER_EGO_DREAM_1_OPTION_0}
            ),

            new( /* DIALOG_REME_BLOCKING_PATH */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_NPC_REME},
            new DialogOption[1]{DialogOption.DIALOG_REME_BLOCKING_PATH_OPTION_0}
            ),

            new( /* DIALOG_REME_SOAP */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HIVE1_NPC_REME},
            new DialogOption[1]{DialogOption.DIALOG_REME_SOAP_OPTION_0}
            ),

            new( /* DIALOG_OBTAINED_GUMBALL */
            new GameItem[1]{GameItem.ITEM_PLAYER_MAIN},
            new DialogOption[1]{DialogOption.DIALOG_OBTAINED_GUMBALL_OPTION_0}
            ),

            new( /* DIALOG_OBSERVE_SQUAT_WC */
            new GameItem[1]{GameItem.ITEM_PLAYER_MAIN},
            new DialogOption[1]{DialogOption.DIALOG_OBSERVE_SQUAT_WC_OPTION_0}
            ),

            new( /* DIALOG_OBSERVE_LAB_MAGAZINE */
            new GameItem[1]{GameItem.ITEM_PLAYER_MAIN},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_OBSERVE_LAB_MAGAZINE_0}
            ),

            new( /* DIALOG_MATRIARCH_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_MATRIARCH},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_MATRIARCH_INTRO}
            ),

            new( /* DIALOG_MATRIARCH */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_MATRIARCH},
            new DialogOption[3]{DialogOption.DIALOG_OPTION_MATRIARCH_RECIPE, DialogOption.DIALOG_OPTION_MATRIARCH_WHATSCOOKING, DialogOption.DIALOG_OPTION_MATRIARCH_BYE}
            ),

            new( /* DIALOG_SLUM_KIDS_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SLUM_KIDS},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_SLUM_KIDS_INTRO}
            ),

            new( /* DIALOG_SLUM_KIDS */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SLUM_KIDS},
            new DialogOption[3]{DialogOption.DIALOG_OPTION_SLUM_KIDS_LOOKING_FOR, DialogOption.DIALOG_OPTION_SLUM_KIDS_FATHER_ILLNESS, DialogOption.DIALOG_OPTION_SLUM_KIDS_BYE}
            ),

            new( /* DIALOG_SLUM_KIDS_DELIVER_ROOSTER */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_NPC_SLUM_KIDS},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_SLUM_KIDS_DELIVER_ROOSTER}
            ),

            new( /* DIALOG_HUSTLER_INTRO */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HUSTLER},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_HUSTLER_INTRO}
            ),

            new( /* DIALOG_HUSTLER */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HUSTLER},
            new DialogOption[6]{DialogOption.DIALOG_OPTION_HUSTLER_OFFER, DialogOption.DIALOG_OPTION_HUSTLER_BROKEN_KEY, DialogOption.DIALOG_OPTION_HUSTLER_DOG_COMPLAIN, DialogOption.DIALOG_OPTION_HUSTLER_CLAMPS_COMPLAIN, DialogOption.DIALOG_OPTION_DIALOG_HUSTLER_GIVE_BATTERY, DialogOption.DIALOG_OPTION_HUSTLER_GOODBYE}
            ),

            new( /* DIALOG_HUSTLER_SOAP */
            new GameItem[2]{GameItem.ITEM_PLAYER_MAIN, GameItem.ITEM_HUSTLER},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_HUSTLER_SOAP}
            ),

            new( /* DIALOG_LAST */
            new GameItem[1]{GameItem.ITEM_NONE},
            new DialogOption[1]{DialogOption.DIALOG_OPTION_NONE}
            ),

            /* > ATG 1 END < */
        };

        private static readonly DialogOptionConfig[] _DialogOptionConfig = new DialogOptionConfig[(int)DialogOption.DIALOG_OPTION_TOTAL]
        {
            /* > ATG 2 START < */
            new( /* DIALOG_OPTION_SIMPLE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_NONE}
            ),
            new( /* DIALOG_OPTION_REME_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_REME,false,
            new DialogPhrase[3]{DialogPhrase.PHRASE_DIALOG_REME_INTRO_1, DialogPhrase.PHRASE_DIALOG_REME_INTRO_2, DialogPhrase.PHRASE_DIALOG_REME_INTRO_3}
            ),
            new( /* DIALOG_OPTION_REME_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_REME,false,
            new DialogPhrase[3]{DialogPhrase.PHRASE_DIALOG_REME_1_1, DialogPhrase.PHRASE_DIALOG_REME_1_2, DialogPhrase.PHRASE_DIALOG_REME_1_3}
            ),
            new( /* DIALOG_OPTION_REME_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_REME,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_REME_2_1, DialogPhrase.PHRASE_DIALOG_REME_2_2}
            ),
            new( /* DIALOG_OPTION_REME_3 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_REME_3_1}
            ),
            new( /* DIALOG_OPTION_REME_CARDS */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_USE_CARDS_REME_1, DialogPhrase.PHRASE_USE_CARDS_REME_2}
            ),
            new( /* DIALOG_OPTION_TRY_TALK_PHARMACIST */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_TRY_TALK_PHARMACIST_2,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_TRY_TALK_PHARMACIST_BUSY}
            ),
            new( /* DIALOG_OPTION_PHARMACIST_WITH_REME_ASSASIN */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_REME_YELLING_ASSASIN}
            ),
            new( /* DIALOG_OPTION_PHARMACIST_WITH_REME_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_PHARMACIST_WITH_REME,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_REME_AND_PHARMACIST_INTRO_1}
            ),
            new( /* DIALOG_OPTION_PHARMACIST_WITH_REME_RECIPE */
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_RECIPE_IDEA_PHARMACIST, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_EVENT_PHARMACIST_GAVE_RECIPE_CLUE, GameAction.ACTION_MEMENTO_RECIPE_MISSION_2},
            DialogType.DIALOG_PHARMACIST_WITH_REME,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_1, DialogPhrase.PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_2, DialogPhrase.PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_3, DialogPhrase.PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_4, DialogPhrase.PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_5}
            ),
            new( /* DIALOG_OPTION_PHARMACIST_WITH_REME_BYE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_NORMAL, GameAction.ACTION_ANIMATE_SET_STEADY_PHARMACIST_AND_REME_STEADY, GameAction.ACTION_ANIMATE_PHARMACIST_AND_REME_LISTEN_TO_STEADY},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_BYE}
            ),
            new( /* DIALOG_OPTION_PHARMACIST_BUSY */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,true,
            new DialogPhrase[2]{DialogPhrase.PHRASE_PHARMACIST_BUSY_1, DialogPhrase.PHRASE_PHARMACIST_BUSY_2}
            ),
            new( /* DIALOG_OPTION_MANYO_ONWER_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_MANYO_OWNER,true,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_MANYO_INTRO_1, DialogPhrase.PHRASE_DIALOG_MANYO_INTRO_2}
            ),
            new( /* DIALOG_OPTION_MANYO_WORK_NOTE */
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_WORK_IDEA_MANYO, false)},
            MomentType.MOMENT_MORNING,
            new GameAction[3]{GameAction.ACTION_MEMENTO_JOB_FIND_1_3, GameAction.ACTION_MEMENTO_RECEIPT_MISSION, GameAction.ACTION_EVENT_MANYO_LOOK_FOR_RECIPE_MISSION},
            DialogType.DIALOG_MANYO_OWNER,false,
            new DialogPhrase[7]{DialogPhrase.PHRASE_DIALOG_MANYO_WORK_NOTE_1, DialogPhrase.PHRASE_DIALOG_MANYO_WORK_NOTE_2, DialogPhrase.PHRASE_DIALOG_MANYO_WORK_NOTE_3, DialogPhrase.PHRASE_DIALOG_MANYO_WORK_NOTE_4, DialogPhrase.PHRASE_DIALOG_MANYO_WORK_NOTE_5, DialogPhrase.PHRASE_DIALOG_MANYO_WORK_NOTE_6, DialogPhrase.PHRASE_DIALOG_MANYO_WORK_NOTE_7}
            ),
            new( /* DIALOG_OPTION_MANYO_MENU_DAY */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_MANYO_OWNER,false,
            new DialogPhrase[6]{DialogPhrase.PHRASE_DIALOG_MANYO_MENU_DAY_1, DialogPhrase.PHRASE_DIALOG_MANYO_MENU_DAY_2, DialogPhrase.PHRASE_DIALOG_MANYO_MENU_DAY_3, DialogPhrase.PHRASE_DIALOG_MANYO_MENU_DAY_4, DialogPhrase.PHRASE_DIALOG_MANYO_MENU_DAY_5, DialogPhrase.PHRASE_DIALOG_MANYO_MENU_DAY_6}
            ),
            new( /* DIALOG_OPTION_MANYO_BYE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_ANIMATE_MANYO_LEAN_STEADY, GameAction.ACTION_ANIMATE_MANYO_LISTEN_TO_LEAN},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_MANYO_BYE_1}
            ),
            new( /* DIALOG_OPTION_MANYO_UMBRELLA */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_MANYO_UMBRELLA_NOT_1}
            ),
            new( /* DIALOG_OPTION_MANYO_BCKG_CROWD */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,true,
            new DialogPhrase[3]{DialogPhrase.PHRASE_DIALOG_MANYO_BCKG_CROWD_1, DialogPhrase.PHRASE_DIALOG_MANYO_BCKG_CROWD_2, DialogPhrase.PHRASE_DIALOG_MANYO_BCKG_CROWD_3}
            ),
            new( /* DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTIONS */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,true,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTION_2_0, DialogPhrase.PHRASE_DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTION_3_0}
            ),
            new( /* DIALOG_HIVE1_POOR_MAN_WC_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_HIVE1_POOR_MAN_WC,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_0_3}
            ),
            new( /* DIALOG_HIVE1_POOR_MAN_WC_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_HIVE1_POOR_MAN_WC,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_1_1}
            ),
            new( /* DIALOG_HIVE1_POOR_MAN_WC_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_EVENT_POOR_MAN_WC_NEEDS_WATER, GameAction.ACTION_MEMENTO_POOR_MAN_WC_1},
            DialogType.DIALOG_HIVE1_POOR_MAN_WC,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_0, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_1, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_2, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_3, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_4}
            ),
            new( /* DIALOG_HIVE1_POOR_MAN_WC_OPTION_3 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_3_0}
            ),
            new( /* DIALOG_HIVE1_POOR_MAN_WC_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_HIVE1_POOR_MAN_WC,true,
            new DialogPhrase[3]{DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_INTRO_0, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_INTRO_1, DialogPhrase.PHRASE_DIALOG_HIVE1_POOR_MAN_WC_INTRO_2}
            ),
            new( /* DIALOG_ARTURO_HALL_INN_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_EVENT_TALKED_ARTURO_HALL_PUB},
            DialogType.DIALOG_ARTURO_HALL_INN,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_0_3}
            ),
            new( /* DIALOG_ARTURO_HALL_INN_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_TALKED_ARTURO_HALL_PUB, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_EVENT_TALKED_ARTURO_HALL_COMPLETED, GameAction.ACTION_EVENT_INVITATION_PICKABLE_TAKEN, GameAction.ACTION_OBTAIN_EXTRAPERLO_INVITATION},
            DialogType.DIALOG_ARTURO_HALL_INN,false,
            new DialogPhrase[7]{DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_1, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_2, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_3, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_4, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_5, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_6}
            ),
            new( /* DIALOG_ARTURO_HALL_INN_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_2_0}
            ),
            new( /* DIALOG_ARTURO_HALL_INN_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_ARTURO_HALL_INN,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_INTRO_0, DialogPhrase.PHRASE_DIALOG_ARTURO_HALL_INN_INTRO_1}
            ),
            new( /* DIALOG_PHARMACIST_NOT_TAKE_INKWELL_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_PHARMACIST_NOT_TAKE_INKWELL_INTRO}
            ),
            new( /* DIALOG_OPTION_USE_UMBRELLA_WITH_INKWELL */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_EVENT_INKWELL_WASTED},
            DialogType.DIALOG_USE_UMBRELLA_WITH_INKWELL_REACT,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_USE_UMBRELLA_WITH_INKWELL}
            ),
            new( /* DIALOG_OPTION_USE_UMBRELLA_WITH_INKWELL_REACT */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_USE_UMBRELLA_WITH_INKWELL_OWNER, DialogPhrase.PHRASE_DIALOG_USE_UMBRELLA_WITH_INKWELL_OWNER_2}
            ),
            new( /* DIALOG_FIK_1_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_FIK_1,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_0_1}
            ),
            new( /* DIALOG_FIK_1_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_FIK_2,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_1_1, DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_1_2, DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_1_3}
            ),
            new( /* DIALOG_FIK_1_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[3]{DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_2_0, DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_2_1, DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_2_2}
            ),
            new( /* DIALOG_FIK_1_OPTION_3 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_FIK_1_OPTION_3_0}
            ),
            new( /* DIALOG_FIK_1_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_FIK_1,true,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_FIK_1_INTRO_0, DialogPhrase.PHRASE_DIALOG_FIK_1_INTRO_1}
            ),
            new( /* DIALOG_FIK_2_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_FIK_1,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_FIK_2_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_FIK_2_OPTION_0_1}
            ),
            new( /* DIALOG_FIK_2_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_FIK_1,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_FIK_2_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_FIK_2_OPTION_1_1}
            ),
            new( /* DIALOG_FIK_2_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_FIK_1,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_FIK_2_OPTION_2_0, DialogPhrase.PHRASE_DIALOG_FIK_2_OPTION_2_1}
            ),
            new( /* DIALOG_FIK_2_OPTION_3 */
            new GameEventCombi[1]{new(GameEvent.EVENT_INVITATION_UNDERSTOOD_PHRASE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_EVENT_EXTRAPERLO_SAID_PHRASE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_FIK_2_OPTION_3_0, DialogPhrase.PHRASE_DIALOG_FIK_2_OPTION_3_1}
            ),
            new( /* DIALOG_FIK_NOT_CROSS_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_FIK_NOT_CROSS}
            ),
            new( /* DIALOG_WAITER_OPTION_INTRO_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_WAITER_INTRO_1_0, DialogPhrase.PHRASE_DIALOG_WAITER_INTRO_1_1, DialogPhrase.PHRASE_DIALOG_WAITER_INTRO_1_2, DialogPhrase.PHRASE_DIALOG_WAITER_INTRO_1_3}
            ),
            new( /* DIALOG_WAITER_OPTION_INTRO_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_NONE}
            ),
            new( /* DIALOG_WAITER_OPTION_USE_OLD_INVITATION */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_EVENT_SHOWN_OLD_INVITATION},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[3]{DialogPhrase.PHRASE_DIALOG_WAITER_USE_OLD_INV_0, DialogPhrase.PHRASE_DIALOG_WAITER_USE_OLD_INV_1, DialogPhrase.PHRASE_DIALOG_WAITER_USE_OLD_INV_2}
            ),
            new( /* DIALOG_WAITER_OPTION_USE_NEW_INVITATION */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_WAITER_USE_NEW_INV_0, DialogPhrase.PHRASE_DIALOG_WAITER_USE_NEW_INV_1}
            ),
            new( /* DIALOG_UNKNOWN_GIRLS_OPTION_INTRO_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[3]{DialogPhrase.PHRASE_DIALOG_UNKNOWN_GIRLS_INTRO_1_0, DialogPhrase.PHRASE_DIALOG_UNKNOWN_GIRLS_INTRO_1_1, DialogPhrase.PHRASE_DIALOG_UNKNOWN_GIRLS_INTRO_1_2}
            ),
            new( /* DIALOG_ARTURO_EXTRAPERLO_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_ARTURO_EXTRAPERLO,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_0_3}
            ),
            new( /* DIALOG_ARTURO_EXTRAPERLO_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_START_TEST_CARD_GAME},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_1, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_2, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_3, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_4}
            ),
            new( /* DIALOG_ARTURO_EXTRAPERLO_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_WON_CARDS_ARTURO, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_ARTURO_EXTRAPERLO,false,
            new DialogPhrase[8]{DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_0, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_1, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_2, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_3, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_4, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_5, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_6, DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_7}
            ),
            new( /* DIALOG_ARTURO_EXTRAPERLO_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_ARTURO_EXTRAPERLO,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_ARTURO_EXTRAPERLO_INTRO}
            ),
            new( /* DIALOG_CLOWN_EXTRAPERLO_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_CLOWN_EXTRAPERLO,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_1, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_2, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_3, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_4}
            ),
            new( /* DIALOG_CLOWN_EXTRAPERLO_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_CLOWN_EXTRAPERLO,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_2_0, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_2_1}
            ),
            new( /* DIALOG_CLOWN_EXTRAPERLO_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_CLOWN_EXTRAPERLO,false,
            new DialogPhrase[8]{DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_0, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_2, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_4, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_5, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_6, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_7, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_8, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_9}
            ),
            new( /* DIALOG_CLOWN_EXTRAPERLO_OPTION_3 */
            new GameEventCombi[1]{new(GameEvent.EVENT_EXTRAPERLO_SILVANA_REFUSED_MAINCHAR, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_CLOWN_EXTRAPERLO,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_0, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_1, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_2, DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_3}
            ),
            new( /* DIALOG_CLOWN_EXTRAPERLO_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_CLOWN_EXTRAPERLO,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_CLOWN_EXTRAPERLO_INTRO}
            ),
            new( /* DIALOG_SILVANA_EXTRAPERLO_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_EVENT_SILVANA_REFUSED_MAINCHAR, GameAction.ACTION_ANIMATE_SILVANA_OPENING_BOOK_1, GameAction.ACTION_ANIMATE_SILVANA_OPENING_BOOK_2},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_0_LAUGH, DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_3}
            ),
            new( /* DIALOG_SILVANA_EXTRAPERLO_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_EVENT_SILVANA_REFUSED_MAINCHAR},
            DialogType.DIALOG_SILVANA_EXTRAPERLO,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_1_1}
            ),
            new( /* DIALOG_SILVANA_EXTRAPERLO_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_ANIMATE_SILVANA_OPENING_BOOK_1, GameAction.ACTION_ANIMATE_SILVANA_OPENING_BOOK_2},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_2_0}
            ),
            new( /* DIALOG_SILVANA_EXTRAPERLO_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_SILVANA_EXTRAPERLO,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_INTRO_0, DialogPhrase.PHRASE_DIALOG_SILVANA_EXTRAPERLO_INTRO_1}
            ),
            new( /* DIALOG_WAITER_W_INVITATION_OPTION_0 */
            new GameEventCombi[2]{new(GameEvent.EVENT_BEER_JAR_READY, true), new(GameEvent.EVENT_BEER_THIRD_ROUND, true)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_ANIMATE_WAITER_SERVE_JAR, GameAction.ACTION_PLAY_SOUND_DISH, GameAction.ACTION_EVENT_BEER_PLACED},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_0_1}
            ),
            new( /* DIALOG_WAITER_W_INVITATION_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_WAITER_EXTRAPERLO_GAVE_OLIVES, true)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_ANIMATE_WAITER_SERVE_OLIVES, GameAction.ACTION_PLAY_SOUND_DISH, GameAction.ACTION_EVENT_OLIVES_PLACED},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_1_1}
            ),
            new( /* DIALOG_WAITER_W_INVITATION_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_2_0}
            ),
            new( /* DIALOG_WAITER_W_INVITATION_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_WAITER_W_INVITATION,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_WAITER_W_INVITATION_INTRO_0, DialogPhrase.PHRASE_DIALOG_WAITER_W_INVITATION_INTRO_1}
            ),
            new( /* DIALOG_CLOWN_DRUNK_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_CLOWN_DRUNK_INTRO_1, DialogPhrase.PHRASE_DIALOG_CLOWN_DRUNK_INTRO_2}
            ),
            new( /* DIALOG_ARTURO_DRUNK_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_ARTURO_DRUNK,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_ARTURO_DRUNK_INTRO_1, DialogPhrase.PHRASE_DIALOG_ARTURO_DRUNK_INTRO_2}
            ),
            new( /* DIALOG_ARTURO_DRUNK_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_START_DRUNK_TEST_CARD_GAME},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_ARTURO_DRUNK_OPTION_0_0}
            ),
            new( /* DIALOG_ARTURO_DRUNK_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_MAINCHAR_GOOD_NIGHT_DRUNK}
            ),
            new( /* DIALOG_SILVANA_DRUNK_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_SILVANA_DRUNK,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_3, DialogPhrase.PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_4}
            ),
            new( /* DIALOG_SILVANA_DRUNK_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_ANIMATE_SILVANA_OPENING_BOOK_1, GameAction.ACTION_ANIMATE_SILVANA_OPENING_BOOK_2},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_MAINCHAR_GOOD_NIGHT_DRUNK}
            ),
            new( /* DIALOG_SILVANA_OLIVE_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_EVENT_OLIVE_OFFERED, GameAction.ACTION_ANIMATE_SILVANA_OPENING_BOOK_1, GameAction.ACTION_ANIMATE_SILVANA_OPENING_BOOK_2},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_3}
            ),
            new( /* DIALOG_WAITER_OPTION_TERRACE */
            new GameEventCombi[1]{new(GameEvent.EVENT_OLIVE_OFFERED, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_MOVE_WAYPOINT_WAITER_TERRACE, GameAction.ACTION_EVENT_DRUNK_STATE_REMOVE, GameAction.ACTION_SCENE_EXTRAPERLO_TERRACE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_3, DialogPhrase.PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_4}
            ),
            new( /* DIALOG_MAINCHAR_PEE_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[4]{GameAction.ACTION_MOVE_AFTER_PEE, GameAction.ACTION_ZOOM_SILVANA_SHOCKED_ZONE, GameAction.ACTION_ANIMATE_SILVANA_SHOCKED_ANGRY, GameAction.ACTION_DIALOGUE_SILVANA_OBSERVE_PEE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_ABOUT_PEE_PLANT, DialogPhrase.PHRASE_BLANK_PEE_SOUND}
            ),
            new( /* DIALOG_SILVANA_OBSERVED_PEE_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[4]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_ZOOM_GARDEN_OUT, GameAction.ACTION_MOVE_SILVANA_GARDEN_TALK_APROACH, GameAction.ACTION_TALK_DIALOG_SILVANA_GARDEN_1},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_SILVANA_OBSERVED_PEE}
            ),
            new( /* DIALOG_SILVANA_GARDEN_1_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_SCENE_EXTRAPERLO_TERRACE_2},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_3, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_4}
            ),
            new( /* DIALOG_SILVANA_GARDEN_2_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_SILVANA_GARDEN_2,false,
            new DialogPhrase[19]{DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_3, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_4, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_5, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_6, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_7, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_8, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_9, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_10, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_11, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_12, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_13, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_14, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_15, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_16, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_17, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_18}
            ),
            new( /* DIALOG_SILVANA_GARDEN_2_OPTION_1 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_SILVANA_GARDEN_2,false,
            new DialogPhrase[12]{DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_0, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_1, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_2, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_3, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_4, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_5, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_6, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_7, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_8, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_9, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_10, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_11}
            ),
            new( /* DIALOG_SILVANA_GARDEN_2_OPTION_2 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_SILVANA_GARDEN_2,false,
            new DialogPhrase[12]{DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_0, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_1, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_2, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_3, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_4, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_5, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_6, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_7, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_8, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_9, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_10, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_11}
            ),
            new( /* DIALOG_SILVANA_GARDEN_2_OPTION_3 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_SILVANA_GARDEN_2,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_3_0, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_3_1}
            ),
            new( /* DIALOG_SILVANA_GARDEN_2_OPTION_4 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_MOVE_PAMFRY_APPEAR, GameAction.ACTION_TALK_DIALOG_PAMFRY_1},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[7]{DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_0, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_1, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_2, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_3, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_4, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_5, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_6}
            ),
            new( /* DIALOG_SILVANA_GARDEN_2_OPTION_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_SILVANA_GARDEN_2,false,
            new DialogPhrase[3]{DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_0, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_1, DialogPhrase.PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_2}
            ),
            new( /* DIALOG_PAMFRY_1_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[12]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_MOVE_PAMFRY_FLIP, GameAction.ACTION_ANIMATE_PAMFRY_RUNNING, GameAction.ACTION_MOVE_PAMFRY_RUN, GameAction.ACTION_ZOOM_PAMFRY_DEATH, GameAction.ACTION_MOVE_FIK_TO_SHOT, GameAction.ACTION_ANIMATE_PAMFRY_CLIMBING, GameAction.ACTION_PLAY_SOUND_GUNSHOT, GameAction.ACTION_ANIMATE_PAMFRY_DIE_1, GameAction.ACTION_ANIMATE_PAMFRY_DIE_2, GameAction.ACTION_ZOOM_FIK_SHOOTING, GameAction.ACTION_DIALOGUE_FIK_SHOOTING},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_PAMFRY_1_OPTION_0_0}
            ),
            new( /* DIALOG_FIK_SHOOTING_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_DIALOGUE_GERMAN_SHOUTING_GARDEN},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_SHOOT_SOUND, DialogPhrase.PHRASE_DIALOG_PAMFRY_1_OPTION_0_1}
            ),
            new( /* DIALOG_GERMAN_SHOUTING_GARDEN_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_DIALOGUE_SILVANA_ASKING_BILL},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_PAMFRY_1_OPTION_0_2}
            ),
            new( /* DIALOG_SILVANA_ASKING_BILL_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[6]{GameAction.ACTION_ZOOM_ALL_END_GARDEN_SCENE, GameAction.ACTION_OBTAIN_HIVE1_CARDS, GameAction.ACTION_EVENT_CARDS_PICKABLE_TAKEN, GameAction.ACTION_EVENT_PENDING_RECAP_EXTRAPERLO_GARDEN, GameAction.ACTION_EVENT_PENDING_DREAM_1, GameAction.ACTION_SCENE_BACK_TO_HIVE1_ROOM},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_SILVANA_ASKING_BILL}
            ),
            new( /* DIALOG_MAINCHAR_RECAP_EXTRAPERLO_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_MAINCHAR_RECAP_EXTRAPERLO_1, DialogPhrase.PHRASE_MAINCHAR_RECAP_EXTRAPERLO_2}
            ),
            new( /* DIALOG_SULTAN_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_SULTAN_1_0, DialogPhrase.PHRASE_DIALOG_SULTAN_1_1}
            ),
            new( /* DIALOG_PILAR_DREAM_1_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[5]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_ANIMATE_PILAR_STEADY, GameAction.ACTION_MAINCHAR_DREAM_INVISIBLE, GameAction.ACTION_ANIMATE_PILAR_KISSING, GameAction.ACTION_SCENE_DREAM1_BEDROOM_NIGHT},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[6]{DialogPhrase.PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_3, DialogPhrase.PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_4, DialogPhrase.PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_5}
            ),
            new( /* DIALOG_PILAR_BED_DREAM_1_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_ZOOM_WINDOW, GameAction.ACTION_SCENE_DREAM1_CORRIDOR_NIGHT},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[9]{DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_3, DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_3_2, DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_4, DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_4_2, DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_5, DialogPhrase.PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_6}
            ),
            new( /* DIALOG_ALTER_EGO_DREAM_1_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_ANIMATE_ALTER_EGO_DISAPPEAR, GameAction.ACTION_EVENT_ALTER_EGO_DREAM_1_TALKED, GameAction.ACTION_DESPAWN_ALTER_EGO},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[11]{DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_1, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_2, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_3, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_4, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_5, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_6, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_7, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_8, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_9, DialogPhrase.PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_10}
            ),
            new( /* DIALOG_REME_BLOCKING_PATH_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_REME_BLOCKING_PATH_OPTION_0_0, DialogPhrase.PHRASE_DIALOG_REME_BLOCKING_PATH_OPTION_0_1}
            ),
            new( /* DIALOG_REME_SOAP_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_REME_SOAP_1, DialogPhrase.PHRASE_DIALOG_REME_SOAP_2}
            ),
            new( /* DIALOG_OBTAINED_GUMBALL_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[10]{GameAction.ACTION_SET_GAME_ANIMATION_MODE, GameAction.ACTION_ZOOM_COIN_ROLL, GameAction.ACTION_ANIMATE_CLATTERING_COIN, GameAction.ACTION_EVENT_COIN_IN_CRACK, GameAction.ACTION_DESTROY_CLATTERING_COIN, GameAction.ACTION_SPAWN_COIN_IN_CRACK, GameAction.ACTION_WAIT_0p5S, GameAction.ACTION_ZOOM_ALL_END_GARDEN_SCENE, GameAction.ACTION_REMOVE_GAME_ANIMATION_MODE, GameAction.ACTION_DIALOGUE_OBSERVED_CLATTERING_COIN_ROLL},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_OBTAINED_GUMBALL}
            ),
            new( /* DIALOG_OBSERVE_SQUAT_WC_OPTION_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_OBSERVE_ITEM_SQUAT_WC, DialogPhrase.PHRASE_OBSERVE_ITEM_SQUAT_WC_2}
            ),
            new( /* DIALOG_REME_ROACHES_OPTION */
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_IDEA_ROACHES_REME, false)},
            MomentType.MOMENT_ANY,
            new GameAction[4]{GameAction.ACTION_PLAY_SOUND_ROACH_GROWL, GameAction.ACTION_ANIMATE_GIANT_ROACH_CLIMB, GameAction.ACTION_MEMENTO_REME_2, GameAction.ACTION_EVENT_REME_SAID_SCARED_ROACHES},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_REME_ROACHES_1, DialogPhrase.PHRASE_DIALOG_REME_ROACHES_2, DialogPhrase.PHRASE_DIALOG_REME_ROACHES_3, DialogPhrase.PHRASE_DIALOG_REME_ROACHES_4}
            ),
            new( /* DIALOG_OPTION_OBSERVE_LAB_MAGAZINE_0 */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[5]{DialogPhrase.PHRASE_OBSERVE_LAB_MAGAZINE_1, DialogPhrase.PHRASE_OBSERVE_LAB_MAGAZINE_2, DialogPhrase.PHRASE_OBSERVE_LAB_MAGAZINE_3, DialogPhrase.PHRASE_OBSERVE_LAB_MAGAZINE_4, DialogPhrase.PHRASE_OBSERVE_LAB_MAGAZINE_5}
            ),
            new( /* DIALOG_OPTION_MATRIARCH_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_MATRIARCH,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_MATRIARCH_INTRO_1}
            ),
            new( /* DIALOG_OPTION_MATRIARCH_RECIPE */
            new GameEventCombi[1]{new(GameEvent.EVENT_USED_RECIPE_IDEA_MATRIARCH, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_MEMENTO_RECIPE_MISSION_3, GameAction.ACTION_MEMENTO_SLUM_PEOPLE_1},
            DialogType.DIALOG_MATRIARCH,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_MATRIARCH_RECIPE_1, DialogPhrase.PHRASE_MATRIARCH_RECIPE_2}
            ),
            new( /* DIALOG_OPTION_MATRIARCH_WHATSCOOKING */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_MATRIARCH,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_MATRIARCH_WHATSCOOKING_1, DialogPhrase.PHRASE_MATRIARCH_WHATSCOOKING_2}
            ),
            new( /* DIALOG_OPTION_MATRIARCH_BYE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_ANIMATE_MATRIARCH_SET_STEADY_STEADY, GameAction.ACTION_ANIMATE_MATRIARCH_LISTEN_TO_STEADY},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_MATRIARCH_BYE}
            ),
            new( /* DIALOG_OPTION_SLUM_KIDS_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_SLUM_KIDS,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_SLUM_KIDS_INTRO_1, DialogPhrase.PHRASE_SLUM_KIDS_INTRO_2}
            ),
            new( /* DIALOG_OPTION_SLUM_KIDS_LOOKING_FOR */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_MEMENTO_SLUM_PEOPLE_2, GameAction.ACTION_EVENT_KIDS_SAID_PANCHO_MISSING},
            DialogType.DIALOG_SLUM_KIDS,false,
            new DialogPhrase[3]{DialogPhrase.PHRASE_SLUM_KIDS_LOOKING_FOR_1, DialogPhrase.PHRASE_SLUM_KIDS_LOOKING_FOR_2, DialogPhrase.PHRASE_SLUM_KIDS_LOOKING_FOR_3}
            ),
            new( /* DIALOG_OPTION_SLUM_KIDS_BYE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[3]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_NORMAL, GameAction.ACTION_ANIMATE_SLUM_KIDS_SET_STEADY_STEADY, GameAction.ACTION_ANIMATE_SLUM_KIDS_LISTEN_TO_STEADY},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_SLUM_KIDS_BYE}
            ),
            new( /* DIALOG_OPTION_SLUM_KIDS_DELIVER_ROOSTER */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_ANIMATE_SLUM_KIDS_SET_STEADY_STEADY, GameAction.ACTION_ANIMATE_SLUM_KIDS_LISTEN_TO_STEADY},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_MAINCHAR_DELIVER_ROOSTER_TO_KIDS_1, DialogPhrase.PHRASE_MAINCHAR_DELIVER_ROOSTER_TO_KIDS_2}
            ),
            new( /* DIALOG_OPTION_HUSTLER_INTRO */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_HUSTLER,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DIALOG_HUSTLER_INTRO_1, DialogPhrase.PHRASE_DIALOG_HUSTLER_INTRO_2}
            ),
            new( /* DIALOG_OPTION_HUSTLER_OFFER */
            new GameEventCombi[1]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, true)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_HUSTLER,false,
            new DialogPhrase[4]{DialogPhrase.PHRASE_DIALOG_HUSTLER_SERVICE_OFFER_1, DialogPhrase.PHRASE_DIALOG_HUSTLER_SERVICE_OFFER_2, DialogPhrase.PHRASE_DIALOG_HUSTLER_SERVICE_OFFER_3, DialogPhrase.PHRASE_DIALOG_HUSTLER_SERVICE_OFFER_4}
            ),
            new( /* DIALOG_OPTION_HUSTLER_GOODBYE */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_NORMAL},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_DIALOG_HUSTLER_BYE}
            ),
            new( /* DIALOG_OPTION_HUSTLER_SOAP */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_NORMAL},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_USE_SOAP_HUSTLER_1, DialogPhrase.PHRASE_USE_SOAP_HUSTLER_2}
            ),
            new( /* DIALOG_OPTION_HUSTLER_BROKEN_KEY */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_MISSION_STARTED, false), new(GameEvent.EVENT_BATTERY_TAKEN, true)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_MEMENTO_SLUM_PEOPLE_4},
            DialogType.DIALOG_HUSTLER,false,
            new DialogPhrase[9]{DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_1, DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_2, DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_3, DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_4, DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_5, DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_6, DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_7, DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_8, DialogPhrase.PHRASE_USE_BROKEN_KEY_HUSTLER_9}
            ),
            new( /* DIALOG_OPTION_HUSTLER_DOG_COMPLAIN */
            new GameEventCombi[2]{new(GameEvent.EVENT_BAD_DOG_SCARED_MAINCHAR, false), new(GameEvent.EVENT_BATTERY_TAKEN, true)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_HUSTLER,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_DOG_COMPLAIN_1, DialogPhrase.PHRASE_DOG_COMPLAIN_2}
            ),
            new( /* DIALOG_OPTION_HUSTLER_CLAMPS_COMPLAIN */
            new GameEventCombi[2]{new(GameEvent.EVENT_TRIED_REMOVE_BATTERY, false), new(GameEvent.EVENT_BATTERY_TAKEN, true)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_HUSTLER,false,
            new DialogPhrase[2]{DialogPhrase.PHRASE_CLAMPS_COMPLAIN_1, DialogPhrase.PHRASE_CLAMPS_COMPLAIN_2}
            ),
            new( /* DIALOG_OPTION_DIALOG_HUSTLER_GIVE_BATTERY */
            new GameEventCombi[2]{new(GameEvent.EVENT_BATTERY_TAKEN, false), new(GameEvent.EVENT_BATTERY_DELIVERED, true)},
            MomentType.MOMENT_ANY,
            new GameAction[8]{GameAction.ACTION_ANIMATE_MAINCHAR_PICKING_BACKWARDS, GameAction.ACTION_LOSE_ITEM_BATTERY, GameAction.ACTION_EVENT_BATTERY_DELIVERED, GameAction.ACTION_ANIMATE_HUSTLER_MAINPULATE, GameAction.ACTION_LOSE_ITEM_PICKABLE_HIVE_KEY_BROKEN, GameAction.ACTION_OBTAIN_ITEM_PICKABLE_LOCKPICK, GameAction.ACTION_ANIMATE_MAINCHAR_SET_STEADY_NORMAL, GameAction.ACTION_MEMENTO_SLUM_PEOPLE_5},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[6]{DialogPhrase.PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_1, DialogPhrase.PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_2, DialogPhrase.PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_3, DialogPhrase.PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_4, DialogPhrase.PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_5, DialogPhrase.PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_6}
            ),
            new( /* DIALOG_OPTION_SLUM_KIDS_FATHER_ILLNESS */
            new GameEventCombi[1]{new(GameEvent.EVENT_PANCHO_DELIVERED_KIDS, false)},
            MomentType.MOMENT_ANY,
            new GameAction[2]{GameAction.ACTION_KIDS_TALKED_ILL_FATHER_SET, GameAction.ACTION_MEMENTO_SLUM_PEOPLE_6},
            DialogType.DIALOG_SLUM_KIDS,false,
            new DialogPhrase[7]{DialogPhrase.PHRASE_SLUM_KIDS_FATHER_ILLNESS_1, DialogPhrase.PHRASE_SLUM_KIDS_FATHER_ILLNESS_2, DialogPhrase.PHRASE_SLUM_KIDS_FATHER_ILLNESS_3, DialogPhrase.PHRASE_SLUM_KIDS_FATHER_ILLNESS_4, DialogPhrase.PHRASE_SLUM_KIDS_FATHER_ILLNESS_5, DialogPhrase.PHRASE_SLUM_KIDS_FATHER_ILLNESS_6, DialogPhrase.PHRASE_SLUM_KIDS_FATHER_ILLNESS_7}
            ),
            new( /* DIALOG_OPTION_LAST */
            new GameEventCombi[1]{new(GameEvent.EVENT_NONE, false)},
            MomentType.MOMENT_ANY,
            new GameAction[1]{GameAction.ACTION_NONE},
            DialogType.DIALOG_NONE,false,
            new DialogPhrase[1]{DialogPhrase.PHRASE_NONE}
            ),
            /* > ATG 2 END < */
        };

        private static readonly PhraseConfig[] _PhraseConfig = new PhraseConfig[(int)DialogPhrase.PHRASE_TOTAL]
        {
            /* > ATG 3 START < */
            new(0,GameSound.SOUND_MAINCHAR_NONSENSE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_NONSENSE */ 
            new(0,GameSound.SOUND_MAINCHAR_NONSENSE_OBSERVE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_NONSENSE_OBSERVE */ 
            new(0,GameSound.SOUND_MAINCHAR_NONSENSE_TALK, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_NONSENSE_TALK */ 
            new(0,GameSound.SOUND_NONSENSE_NOT_THOUGHT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_NONSENSE_NOT_THOUGHT */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_NONSENSE_COMBI */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_ALREADY_COMBI */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_GREAT_IDEA_COMBI */ 
            new(0,GameSound.SOUND_DIALOG_REME_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_INTRO_1 */ 
            new(1,GameSound.SOUND_DIALOG_REME_INTRO_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_INTRO_2 */ 
            new(0,GameSound.SOUND_DIALOG_REME_INTRO_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_INTRO_3 */ 
            new(0,GameSound.SOUND_DIALOG_REME_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_1_1 */ 
            new(1,GameSound.SOUND_DIALOG_REME_1_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_1_2 */ 
            new(1,GameSound.SOUND_DIALOG_REME_1_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_1_3 */ 
            new(0,GameSound.SOUND_DIALOG_REME_2_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_2_1 */ 
            new(1,GameSound.SOUND_DIALOG_REME_2_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_2_2 */ 
            new(0,GameSound.SOUND_DIALOG_REME_3_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_3_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_FIND_JOB_1 */ 
            new(0,GameSound.SOUND_OBSERVE_HIVE1_AD_BOARD_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_HIVE1_AD_BOARD_1 */ 
            new(0,GameSound.SOUND_DIALOG_EXIT_HIVE1_HALL_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_EXIT_HIVE1_HALL_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_HIVE1_PERFUME */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_HIVE1_PERFUME_NOT_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_HIVE1_PERFUME_NOT_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_CARDS_REME_1 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_CARDS_REME_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DECISION_NOT_SLEEP */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DECISION_SLEEP_DAY */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DECISION_SLEEP_NIGHT */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_WONT_GO_SOUTH_NEIGH */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TRY_TALK_PHARMACIST_BUSY */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_PHARMACIST_BUSY_1 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_PHARMACIST_BUSY_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_HELLO_DEER */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_INTRO_1 */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_INTRO_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_INTRO_2 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_WORK_NOTE_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_WORK_NOTE_1 */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_WORK_NOTE_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_WORK_NOTE_2 */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_WORK_NOTE_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_WORK_NOTE_3 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_WORK_NOTE_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_WORK_NOTE_4 */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_WORK_NOTE_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_WORK_NOTE_5 */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_WORK_NOTE_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_WORK_NOTE_6 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_WORK_NOTE_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_WORK_NOTE_7 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_MENU_DAY_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_MENU_DAY_1 */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_MENU_DAY_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_MENU_DAY_2 */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_MENU_DAY_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_MENU_DAY_3 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_MENU_DAY_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_MENU_DAY_4 */ 
            new(1,GameSound.SOUND_DIALOG_MANYO_MENU_DAY_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_MENU_DAY_5 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_MENU_DAY_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_MENU_DAY_6 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_BYE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_BYE_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_RECIPE_MISSION_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_FIND_JOB_3 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_UMBRELLA_NOT_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_UMBRELLA_TAKEN */ 
            new(1,GameSound.SOUND_REME_YELLING_ASSASIN, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_THREE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_REME_YELLING_ASSASIN */ 
            new(0,GameSound.SOUND_OBSERVE_REME_AND_PHARMACIST, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_REME_AND_PHARMACIST */ 
            new(1,GameSound.SOUND_DIALOG_REME_AND_PHARMACIST_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_AND_PHARMACIST_INTRO_1 */ 
            new(0,GameSound.SOUND_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_1 */ 
            new(1,GameSound.SOUND_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_2 */ 
            new(0,GameSound.SOUND_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_3 */ 
            new(1,GameSound.SOUND_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_4 */ 
            new(0,GameSound.SOUND_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_RECIPE_5 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_BYE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_AND_PHARMACIST_OPTION_BYE */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_MANYO_BCKG_CROWD_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_BCKG_CROWD_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_MANYO_BCKG_CROWD_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_BCKG_CROWD_2 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_MANYO_BCKG_CROWD_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_MANYO_BCKG_CROWD_3 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_POOR_MAN_WC */ 
            new(0,GameSound.SOUND_FART_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTION_0_0 */ 
            new(0,GameSound.SOUND_POOR_MAN_BCKG_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTION_1_0 */ 
            new(0,GameSound.SOUND_POOR_MAN_BCKG_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTION_2_0 */ 
            new(0,GameSound.SOUND_POOR_MAN_BCKG_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_BCKG_POOR_MAN_WC_OPTION_3_0 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_0_0 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_0_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_0_2 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_0_3 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_1_0 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_1_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_0 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_2 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_3 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_2_4 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_OPTION_3_0 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_INTRO_0 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_INTRO_1 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HIVE1_POOR_MAN_WC_INTRO_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_POOR_MAN_WC_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_POOR_MAN_WC_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_POOR_MAN_WC_3 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_ROACH */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_PIPE */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TAKE_ITEM_HIVE1_ROACH_HEAD */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_VALVE_BOX */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_BACKALLEY_PIPE_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_VALVE_BOX_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TAKE_VALVE_BOX_CLOSED */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TAKE_VALVE_BOX_CLOSED_MORNING */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_SHOELACE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_SHOELACE */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_NO_REASON_TO_DO */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TAKE_ITEM_HIVE1_SHOELACE */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_VALVE */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_SHOELACE_VALVE_BOX */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_HIVE1_VALVE */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_HIVE1_VALVE_NOT */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_HIVE1_MAN_WC_CURED */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_0_0 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_0_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_0_2 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_0_3 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_0 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_2 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_3 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_4 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_5 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_1_6 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_OPTION_2_0 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_INTRO_0 */ 
            new(1,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_HALL_INN_INTRO_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL_BLURR */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_EXTRAPERLO_INVITATION_DETAIL */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_PHARMACY_INKWELL */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_PHARMACY_INK */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PHARMACIST_NOT_TAKE_INKWELL_INTRO */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_USE_UMBRELLA_WITH_INKWELL */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_USE_UMBRELLA_WITH_INKWELL_OWNER */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_USE_UMBRELLA_WITH_INKWELL_OWNER_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_INVITATION_WITH_INK */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_INVITATION_WITH_INK_ALREADY */ 
            new(0,GameSound.SOUND_FIK_1_OP_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_0_0 */ 
            new(1,GameSound.SOUND_FIK_1_OP_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_0_1 */ 
            new(0,GameSound.SOUND_FIK_1_OP_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_1_0 */ 
            new(1,GameSound.SOUND_FIK_1_OP_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_1_1 */ 
            new(0,GameSound.SOUND_FIK_1_OP_1_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_1_2 */ 
            new(1,GameSound.SOUND_FIK_1_OP_1_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_THREE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_1_3 */ 
            new(0,GameSound.SOUND_FIK_1_OP_2_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_2_0 */ 
            new(1,GameSound.SOUND_FIK_1_OP_2_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_2_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TWO,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_2_2 */ 
            new(0,GameSound.SOUND_FIK_1_OP_3_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_OPTION_3_0 */ 
            new(1,GameSound.SOUND_FIK_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_INTRO_0 */ 
            new(1,GameSound.SOUND_FIK_INTRO_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_1_INTRO_1 */ 
            new(0,GameSound.SOUND_FIK_2_OP_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_FOUR,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_2_OPTION_0_0 */ 
            new(1,GameSound.SOUND_FIK_2_OP_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_THREE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_2_OPTION_0_1 */ 
            new(0,GameSound.SOUND_FIK_2_OP_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_FOUR,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_2_OPTION_1_0 */ 
            new(1,GameSound.SOUND_FIK_2_OP_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TWO,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_2_OPTION_1_1 */ 
            new(0,GameSound.SOUND_FIK_2_OP_2_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_FOUR,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_2_OPTION_2_0 */ 
            new(1,GameSound.SOUND_FIK_2_OP_2_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TWO,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_2_OPTION_2_1 */ 
            new(0,GameSound.SOUND_FIK_2_OP_3_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_2_OPTION_3_0 */ 
            new(1,GameSound.SOUND_FIK_2_OP_3_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_2_OPTION_3_1 */ 
            new(1,GameSound.SOUND_FIK_NOT_CROSS, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_FIK_NOT_CROSS */ 
            new(1,GameSound.SOUND_WAITER_INTRO_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_INTRO_1_0 */ 
            new(0,GameSound.SOUND_WAITER_INTRO_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_INTRO_1_1 */ 
            new(1,GameSound.SOUND_WAITER_INTRO_1_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_INTRO_1_2 */ 
            new(0,GameSound.SOUND_WAITER_INTRO_1_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_INTRO_1_3 */ 
            new(0,GameSound.SOUND_WAITER_USE_INVITATION_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_USE_OLD_INV_0 */ 
            new(1,GameSound.SOUND_WAITER_USE_INVITATION_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_USE_OLD_INV_1 */ 
            new(0,GameSound.SOUND_WAITER_USE_INVITATION_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_USE_OLD_INV_2 */ 
            new(0,GameSound.SOUND_UNKNOWN_WOMEN_INTRO_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_UNKNOWN_GIRLS_INTRO_1_0 */ 
            new(1,GameSound.SOUND_UNKNOWN_WOMEN_INTRO_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_UNKNOWN_GIRLS_INTRO_1_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TWO,AnimationTrigger.ANIMATION_TRIGGER_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_UNKNOWN_GIRLS_INTRO_1_2 */ 
            new(0,GameSound.SOUND_TAKE_UNKNOWN_WOMEN, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TAKE_UNKNOWN_WOMEN */ 
            new(0,GameSound.SOUND_OBSERVE_EXTRAPERLO_ARTURO, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_NPC_ARTURO_EXTRAPERLO */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_0_0 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_0_1 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_0_2 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_0_3 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_0 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_1 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_1_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_2 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_1_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_3 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_1_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_1_4 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_2_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_0 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_2_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_1 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_2_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_2 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_2_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_3 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_2_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_4 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_2_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_5 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_2_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_6 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_OP_2_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_OPTION_2_7 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_EXTRAPERLO_INTRO */ 
            new(0,GameSound.SOUND_CARDS1_TAUNT_ARTURO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_ARTURO_TAUNT_1 */ 
            new(0,GameSound.SOUND_CARDS1_TAUNT_ARTURO_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_ARTURO_TAUNT_2 */ 
            new(0,GameSound.SOUND_CARDS1_TAUNT_ARTURO_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_ARTURO_TAUNT_3 */ 
            new(0,GameSound.SOUND_CARDS1_TAUNT_ARTURO_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_ARTURO_TAUNT_4 */ 
            new(0,GameSound.SOUND_CARDS1_TAUNT_ARTURO_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_ARTURO_TAUNT_5 */ 
            new(0,GameSound.SOUND_CARDS1_TAUNT_ARTURO_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_ARTURO_TAUNT_6 */ 
            new(0,GameSound.SOUND_CARDS1_TAUNT_ARTURO_WIN, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_ARTURO_TAUNT_WIN */ 
            new(0,GameSound.SOUND_CARDS1_MAINCHAR_TAUNT1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_MAINCHAR_TAUNT_1 */ 
            new(0,GameSound.SOUND_CARDS1_MAINCHAR_TAUNT2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_MAINCHAR_TAUNT_2 */ 
            new(0,GameSound.SOUND_CARDS1_MAINCHAR_TAUNT3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_MAINCHAR_TAUNT_3 */ 
            new(0,GameSound.SOUND_CARDS1_MAINCHAR_TAUNT4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_MAINCHAR_TAUNT_4 */ 
            new(0,GameSound.SOUND_CARDS1_MAINCHAR_TAUNT5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_MAINCHAR_TAUNT_5 */ 
            new(0,GameSound.SOUND_CARDS1_MAINCHAR_WIN, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS1_MAINCHAR_TAUNT_WIN */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_3 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_1_4 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_2_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_2_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_2_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_2_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_2 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_4 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_5 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_6 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_7 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_8, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_8 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_9, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_3_9 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_OPTION_4_3 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_CLOWN_EXTRAPERLO_INTRO, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_EXTRAPERLO_INTRO */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_0 */ 
            new(2,GameSound.SOUND_CLOWN_LAUGHING, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_TWO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_0_LAUGH */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_0_3 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_1_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_1_1 */ 
            new(0,GameSound.SOUND_FIK_1_OP_3_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_OPTION_2_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_EXTRAPERLO_INTRO_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_INTRO_0 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_EXTRAPERLO_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_EXTRAPERLO_INTRO_1 */ 
            new(0,GameSound.SOUND_OBSERVE_INVITATION_CORNER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_INVITATION_CORNER */ 
            new(0,GameSound.SOUND_MANIPULATE_INVITATION_CORNER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MANIPULATE_INVITATION_CORNER */ 
            new(0,GameSound.SOUND_WAITER_USE_NEW_INVITATION_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_USE_NEW_INV_0 */ 
            new(1,GameSound.SOUND_WAITER_USE_NEW_INVITATION_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_USE_NEW_INV_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_0_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_0_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_1_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_1_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_2_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_W_INVITATION_OPTION_2_0 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_WAITER_W_INVITATION_INTRO_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_W_INVITATION_INTRO_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_WAITER_W_INVITATION_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_W_INVITATION_INTRO_1 */ 
            new(0,GameSound.SOUND_OBSERVE_OLIVE_BOWL, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_OBJECT_OLIVE_BOWL */ 
            new(0,GameSound.SOUND_OBSERVE_BEER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_OBJECT_BEER_FULL */ 
            new(0,GameSound.SOUND_MAINCHAR_SECOND_BEER_COMMENT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_COMMENT_SECOND_BEER */ 
            new(0,GameSound.SOUND_MAINCHAR_AFTER_THIRD_BEER_COMMENT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_COMMENT_AFTER_THIRD_BEER */ 
            new(0,GameSound.SOUND_CLOWN_INTRO_DRUNK, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_DRUNK_INTRO_1 */ 
            new(1,GameSound.SOUND_CLOWN_INTRO_DRUNK_PART_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_CLOWN_DRUNK_INTRO_2 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_DRUNK_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_DRUNK_INTRO_1 */ 
            new(1,GameSound.SOUND_ARTURO_EXTRAPERLO_DRUNK_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_DRUNK_INTRO_2 */ 
            new(0,GameSound.SOUND_ARTURO_EXTRAPERLO_DRUNK_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ARTURO_DRUNK_OPTION_0_0 */ 
            new(0,GameSound.SOUND_MAINCHAR_GOOD_NIGHT_DRUNK, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_AUTO_STEADY,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_GOOD_NIGHT_DRUNK */ 
            new(0,GameSound.SOUND_CARDS2_MAINCHAR_TAUNT1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS2_MAINCHAR_TAUNT_1 */ 
            new(0,GameSound.SOUND_CARDS2_MAINCHAR_TAUNT2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS2_MAINCHAR_TAUNT_2 */ 
            new(0,GameSound.SOUND_CARDS2_MAINCHAR_TAUNT3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS2_MAINCHAR_TAUNT_3 */ 
            new(0,GameSound.SOUND_CARDS2_MAINCHAR_TAUNT4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS2_MAINCHAR_TAUNT_4 */ 
            new(0,GameSound.SOUND_CARDS2_MAINCHAR_TAUNT5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CARDS2_MAINCHAR_TAUNT_5 */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_OLIVE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_PICKABLE_OLIVE */ 
            new(0,GameSound.SOUND_MAINCHAR_DONT_WANT_MORE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_DONT_WANT_MORE */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_3 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_DRUNK_OPTION_0_4 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE}), /* PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_0 */ 
            new(2,GameSound.SOUND_PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE}), /* PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_1 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE}), /* PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE}), /* PHRASE_DIALOG_SILVANA_OLIVE_OPTION_0_3 */ 
            new(0,GameSound.SOUND_WAITER_1_OP_3_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_0 */ 
            new(1,GameSound.SOUND_WAITER_1_OP_3_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_1 */ 
            new(0,GameSound.SOUND_WAITER_1_OP_3_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_2 */ 
            new(1,GameSound.SOUND_WAITER_1_OP_3_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_3 */ 
            new(1,GameSound.SOUND_WAITER_1_OP_3_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_WAITER_TERRACE_OPTION_0_4 */ 
            new(0,GameSound.SOUND_MAINCHAR_NEED_ORINE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_NEED_ORINE */ 
            new(0,GameSound.SOUND_OBSERVE_INNOCENT_PLANT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_INNOCENT_PLANT */ 
            new(0,GameSound.SOUND_OBSERVE_BLADDER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_BLADDER */ 
            new(0,GameSound.SOUND_MAINCHAR_ABOUT_PEE_PLANT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_ABOUT_PEE_PLANT */ 
            new(0,GameSound.SOUND_PEE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_BLANK_PEE_SOUND */ 
            new(0,GameSound.SOUND_SILVANA_OBSERVED_PEE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SILVANA_OBSERVED_PEE */ 
            new(1,GameSound.SOUND_SILVANA_GARDEN_CONV1_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_0 */ 
            new(0,GameSound.SOUND_SILVANA_GARDEN_CONV1_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_1 */ 
            new(1,GameSound.SOUND_SILVANA_GARDEN_CONV1_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_2 */ 
            new(0,GameSound.SOUND_SILVANA_GARDEN_CONV1_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_3 */ 
            new(1,GameSound.SOUND_SILVANA_GARDEN_CONV1_0_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_1_OPTION_0_4 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_3 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_4 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_5 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_6 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_7 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_8, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_8 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_9, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_9 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_10, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_10 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_11, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_11 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_12, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_12 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_13, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_13 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_14, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_14 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_15, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_15 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_16, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_16 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_17, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_17 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_18, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_0_18 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_3 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_4 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_5 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_6 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_7 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_8, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_8 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_9, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_9 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_10, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_10 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_11, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_1_11 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_3 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_4 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_5 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_6 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_7 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_8, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_8 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_9, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_9 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_10, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_10 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_11, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_2_11 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_3_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_3_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_3_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_3_1 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_0 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_INTRO_2 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_3 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_4 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_5 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SILVANA_GARDEN_2_OPTION_4_6 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PAMFRY_1_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PAMFRY_1_OPTION_0_0 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PAMFRY_1_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PAMFRY_1_OPTION_0_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PAMFRY_1_OPTION_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PAMFRY_1_OPTION_0_2 */ 
            new(0,GameSound.SOUND_GUNSHOT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SHOOT_SOUND */ 
            new(0,GameSound.SOUND_PHRASE_SILVANA_ASKING_BILL, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SILVANA_ASKING_BILL */ 
            new(0,GameSound.SOUND_PHRASE_RECAP_EXTRAPERLO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_RECAP_EXTRAPERLO_1 */ 
            new(0,GameSound.SOUND_PHRASE_RECAP_EXTRAPERLO_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_RECAP_EXTRAPERLO_2 */ 
            new(0,GameSound.SOUND_OBSERVE_DREAM_RADIO, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_DREAM_RADIO */ 
            new(0,GameSound.SOUND_MAINCHAR_ENTRY_DIALOG_DREAM_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_ENTRY_DIALOG_DREAM_1 */ 
            new(0,GameSound.SOUND_OBSERVE_CLASSROOM_PORTRAIT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_CLASSROOM_PORTRAIT */ 
            new(0,GameSound.SOUND_OBSERVE_CLOCK, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_DREAM_CLOCK */ 
            new(0,GameSound.SOUND_MAINCHAR_ENTRY_DIALOG_DREAM_1_FRAMEWORK, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_ENTRY_DREAM_1_FRAMEWORK */ 
            new(0,GameSound.SOUND_OBSERVE_SULTAN, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_NPC_SULTAN */ 
            new(0,GameSound.SOUND_OBSERVE_PILAR, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_NPC_PILAR_DREAM_1 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_SULTAN_1_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SULTAN_1_0 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_SULTAN_1_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_SULTAN_1_1 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_0 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_1 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_2 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_3 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_4 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_DREAM_1_OPTION_0_5 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_0 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_1 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_2 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_3 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_3_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_3_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_4 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_4_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_4_2 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_5 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_PILAR_BED_DREAM_1_OPTION_0_6 */ 
            new(0,GameSound.SOUND_PHRASE_SULTAN_DID_NOT_EAT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SULTAN_DID_NOT_EAT */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_0, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_0 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_1 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_2 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_3 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_4 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_5 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_6 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_7 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_8, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_8 */ 
            new(0,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_9, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_9 */ 
            new(1,GameSound.SOUND_PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_10, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_ALTER_EGO_DREAM_1_OPTION_0_10 */ 
            new(0,GameSound.SOUND_OBSERVE_ALTER_EGO_DREAM_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ALTER_EGO_DREAM_1 */ 
            new(0,GameSound.SOUND_OBSERVE_FIG_PICKABLE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_FIG */ 
            new(0,GameSound.SOUND_MAINCHAR_FAREWELL_DREAM_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_FAREWELL_DREAM_1 */ 
            new(0,GameSound.SOUND_MAINCHAR_RECAP_DREAM_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_RECAP_DREAM_1 */ 
            new(1,GameSound.SOUND_DIALOG_REME_BLOCKING_PATH_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_BLOCKING_PATH_OPTION_0_0 */ 
            new(0,GameSound.SOUND_DIALOG_REME_BLOCKING_PATH_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_BLOCKING_PATH_OPTION_0_1 */ 
            new(0,GameSound.SOUND_DIALOG_REME_SOAP_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_SOAP_1 */ 
            new(0,GameSound.SOUND_DIALOG_REME_SOAP_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_SEVEN,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_SOAP_2 */ 
            new(0,GameSound.SOUND_OBSERVE_ROOM_KEY_NOT_TAKEN, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ROOM_KEY_UNTAKEN */ 
            new(0,GameSound.SOUND_OBSERVE_COIN25, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_PICKABLE_COIN25 */ 
            new(0,GameSound.SOUND_TAKE_COIN25, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TAKE_ITEM_PICKABLE_COIN25 */ 
            new(0,GameSound.SOUND_OBSERVE_SERVICE_DOOR, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_DOOR_SERVICE_HIVE */ 
            new(0,GameSound.SOUND_DIALOG_TRY_CROSS_SERVICE_DOOR, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TRY_CROSS_SERVICE_DOOR */ 
            new(0,GameSound.SOUND_MAINCHAR_AFTER_BREAKING_KEY, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_AFTER_BREAKING_KEY */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_ITEM_GUMBALL_MACHINE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_GUMBALL_MACHINE */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_MIX_JAR, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_MIX_JAR */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_TAR_CAN, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_PICKABLE_TAR_CAN */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_BROKEN_HIVE_ROOM_KEY, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_PICKABLE_HIVE_KEY_BROKEN */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_ITEM_SQUAT_WC_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_SQUAT_WC */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_ITEM_SQUAT_WC_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_SQUAT_WC_2 */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_GUMBALL, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_PICKABLE_GUMBALL */ 
            new(0,GameSound.SOUND_DIALOG_OBTAINED_GUMBALL, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBTAINED_GUMBALL */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_CLATTERING_COIN_ROLL, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVED_CLATTERING_COIN_ROLL */ 
            new(0,GameSound.SOUND_OBSERVE_COIN_IN_CRACK, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_COIN_IN_CRACK */ 
            new(0,GameSound.SOUND_DIALOG_TRY_TAKE_COIN_IN_CRACK, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TRY_TAKE_COIN_IN_CRACK */ 
            new(0,GameSound.SOUND_MAINCHAR_OBTAIN_TAR_CAN, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBTAIN_TAR_CAN */ 
            new(0,GameSound.SOUND_DIALOG_REME_ROACHES_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_ROACHES_1 */ 
            new(0,GameSound.SOUND_DIALOG_REME_ROACHES_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_ROACHES_2 */ 
            new(0,GameSound.SOUND_DIALOG_REME_ROACHES_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_ROACHES_3 */ 
            new(0,GameSound.SOUND_DIALOG_REME_ROACHES_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_REME_ROACHES_4 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_REME_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_PUSH_OBTAIN_MEMENTO */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_PUSH_COMPLETE_MEMENTO */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_PUSH_OBTAIN_ITEM */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_PUSH_LOSE_ITEM */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_ROACHES_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_REME_2 */ 
            new(0,GameSound.SOUND_COMBINE_IDEA_ROACHES_REME, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_COMBINE_IDEA_REME_ROACHES */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_ROACHES_2 */ 
            new(0,GameSound.SOUND_MAINCHAR_NONSENSE_COMBINE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_NONSENSE_COMBINE */ 
            new(0,GameSound.SOUND_MAINCHAR_NONSENSE_USE_IDEA, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_NONSENSE_USE_IDEA */ 
            new(0,GameSound.SOUND_OBSERVE_LAB_MAGAZINE_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_LAB_MAGAZINE_1 */ 
            new(0,GameSound.SOUND_OBSERVE_LAB_MAGAZINE_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_LAB_MAGAZINE_2 */ 
            new(0,GameSound.SOUND_OBSERVE_LAB_MAGAZINE_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_LAB_MAGAZINE_3 */ 
            new(0,GameSound.SOUND_OBSERVE_LAB_MAGAZINE_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_LAB_MAGAZINE_4 */ 
            new(0,GameSound.SOUND_OBSERVE_LAB_MAGAZINE_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_LAB_MAGAZINE_5 */ 
            new(0,GameSound.SOUND_OBSERVE_EXPERIMENT_TABLE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_EXPERIMENT_TABLE */ 
            new(0,GameSound.SOUND_TAKE_EXPERIMENT_TABLE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TAKE_EXPERIMENT_TABLE */ 
            new(0,GameSound.SOUND_MAINCHAR_LETS_EXPERIMENT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_LETS_EXPERIMENT */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_PICKABLE_LAB_FLOORWASHER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE}), /* PHRASE_OBSERVE_ITEM_PICKABLE_LAB_FLOORWASHER */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_PICKABLE_LAB_DETERGENT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE}), /* PHRASE_OBSERVE_ITEM_PICKABLE_LAB_DETERGENT */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_PICKABLE_LAB_INSECTICIDE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE}), /* PHRASE_OBSERVE_ITEM_PICKABLE_LAB_INSECTICIDE */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_PICKABLE_LAB_VARNISH, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE}), /* PHRASE_OBSERVE_ITEM_PICKABLE_LAB_VARNISH */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_RUSTY_SPRING, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_RUSTY_SPRING */ 
            new(0,GameSound.SOUND_OBSERVE_ITEM_RUST_POWDER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_ITEM_RUST_POWDER */ 
            new(0,GameSound.SOUND_MAINCHAR_COMMENT_PERFECT_MIX_LAB, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_COMMENT_PERFECT_MIX_LAB */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_HIVE_LAB_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_HIVE_LAB_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_HIVE_LAB_3 */ 
            new(0,GameSound.SOUND_MAINCHAR_NONSENSE_NOTYET, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_NONSENSE_NOTYET */ 
            new(0,GameSound.SOUND_TRY_USE_WITH_COMPLETE_JUG_MIX, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TRY_USE_WITH_COMPLETE_JUG_MIX */ 
            new(0,GameSound.SOUND_MAINCHAR_NONSENSE_TOO_MUCH, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_NONSENSE_TOO_MUCH */ 
            new(0,GameSound.SOUND_OBSERVE_IMPERFECT_MIX_JAR, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_IMPERFECT_MIX_JAR */ 
            new(0,GameSound.SOUND_OBSERVE_PERFECT_MIX_JAR, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_PERFECT_MIX_JAR */ 
            new(0,GameSound.SOUND_MAINCHAR_TRY_AGAIN_LAB, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_TRY_AGAIN_LAB */ 
            new(0,GameSound.SOUND_MAINCHAR_MUST_RETURN_JUG, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_MUST_RETURN_JUG */ 
            new(0,GameSound.SOUND_MAINCHAR_LETS_FLEE_FROM_SRV_ROOM, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_LETS_FLEE_FROM_SRV_ROOM */ 
            new(0,GameSound.SOUND_MAINCHAR_AFTERMATH_ROACH_SWARM, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_AFTERMATH_ROACH_SWARM */ 
            new(0,GameSound.SOUND_DIALOG_OBSERVE_ITEM_SQUAT_WC_AFTER_INCIDENT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_OBSERVE_ITEM_SQUAT_WC_AFTER_INCIDENT */ 
            new(0,GameSound.SOUND_MAINCHAR_NOT_NEED_SLEEP, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_NOT_NEED_SLEEP */ 
            new(0,GameSound.SOUND_OBSERVE_MANYO_OWNER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_MANYO_OWNER */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_RECIPE_MISSION_2 */ 
            new(1,GameSound.SOUND_MATRIARCH_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MATRIARCH_INTRO_1 */ 
            new(0,GameSound.SOUND_MATRIARCH_RECIPE_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MATRIARCH_RECIPE_1 */ 
            new(1,GameSound.SOUND_MATRIARCH_RECIPE_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MATRIARCH_RECIPE_2 */ 
            new(0,GameSound.SOUND_MATRIARCH_WHATSCOOKING_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MATRIARCH_WHATSCOOKING_1 */ 
            new(1,GameSound.SOUND_MATRIARCH_WHATSCOOKING_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MATRIARCH_WHATSCOOKING_2 */ 
            new(0,GameSound.SOUND_MATRIARCH_BYE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MATRIARCH_BYE */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_RECIPE_MISSION_3 */ 
            new(0,GameSound.SOUND_OBSERVE_MATRIARCH, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_MATRIARCH */ 
            new(0,GameSound.SOUND_OBSERVE_SLUM_KIDS, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_SLUM_KIDS */ 
            new(1,GameSound.SOUND_SLUM_KIDS_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_INTRO_1 */ 
            new(0,GameSound.SOUND_SLUM_KIDS_INTRO_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_INTRO_2 */ 
            new(0,GameSound.SOUND_SLUM_KIDS_LOOKING_FOR_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_LOOKING_FOR_1 */ 
            new(1,GameSound.SOUND_SLUM_KIDS_LOOKING_FOR_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_LOOKING_FOR_2 */ 
            new(0,GameSound.SOUND_SLUM_KIDS_LOOKING_FOR_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_LOOKING_FOR_3 */ 
            new(0,GameSound.SOUND_SLUM_KIDS_BYE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_BYE */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_SLUM_PEOPLE_1 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_SLUM_PEOPLE_2 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_SLUM_PEOPLE_3 */ 
            new(0,GameSound.SOUND_MAINCHAR_COMMENT_ROOSTER_GAME_START, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_COMMENT_ROOSTER_GAME_START */ 
            new(0,GameSound.SOUND_MAINCHAR_COMMENT_ROOSTER_GAME_LOST, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_COMMENT_ROOSTER_GAME_LOST */ 
            new(0,GameSound.SOUND_OBSERVE_PANCHO_IN_GAME, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_PANCHO_IN_GAME */ 
            new(0,GameSound.SOUND_OBSERVE_PANCHO_IN_INVENTORY, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_PANCHO_IN_INVENTORY */ 
            new(0,GameSound.SOUND_MAINCHAR_DELIVER_ROOSTER_TO_KIDS_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_DELIVER_ROOSTER_TO_KIDS_1 */ 
            new(1,GameSound.SOUND_MAINCHAR_DELIVER_ROOSTER_TO_KIDS_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_DELIVER_ROOSTER_TO_KIDS_2 */ 
            new(1,GameSound.SOUND_DIALOG_HUSTLER_INTRO_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_INTRO_1 */ 
            new(0,GameSound.SOUND_DIALOG_HUSTLER_INTRO_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_INTRO_2 */ 
            new(0,GameSound.SOUND_DIALOG_HUSTLER_SERVICE_OFFER_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_SERVICE_OFFER_1 */ 
            new(1,GameSound.SOUND_DIALOG_HUSTLER_SERVICE_OFFER_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_SERVICE_OFFER_2 */ 
            new(0,GameSound.SOUND_DIALOG_HUSTLER_SERVICE_OFFER_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_SERVICE_OFFER_3 */ 
            new(1,GameSound.SOUND_DIALOG_HUSTLER_SERVICE_OFFER_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_SERVICE_OFFER_4 */ 
            new(0,GameSound.SOUND_DIALOG_MANYO_BYE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_BYE */ 
            new(0,GameSound.SOUND_OBSERVE_HUSTLER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_HUSTLER */ 
            new(0,GameSound.SOUND_USE_SOAP_HUSTLER_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_SOAP_HUSTLER_1 */ 
            new(1,GameSound.SOUND_USE_SOAP_HUSTLER_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_SOAP_HUSTLER_2 */ 
            new(0,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_1 */ 
            new(1,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_2 */ 
            new(0,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_3 */ 
            new(1,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_4 */ 
            new(1,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_5 */ 
            new(0,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_6 */ 
            new(1,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_7 */ 
            new(0,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_8, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_8 */ 
            new(1,GameSound.SOUND_USE_BROKEN_KEY_HUSTLER_9, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_USE_BROKEN_KEY_HUSTLER_9 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_SLUM_PEOPLE_4 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_SLUM_PEOPLE_5 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MEMENTO_SLUM_PEOPLE_6 */ 
            new(0,GameSound.SOUND_OBSERVE_BAD_DOG, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_BAD_DOG */ 
            new(0,GameSound.SOUND_MAINCHAR_EVADE_BAD_DOG, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_EVADE_BAD_DOG */ 
            new(0,GameSound.SOUND_OBSERVE_CAR_FACTORY, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_CAR_FACTORY */ 
            new(0,GameSound.SOUND_NOT_INTERESTED_CONTENTS_CAR, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_NOT_INTERESTED_CONTENTS_CAR */ 
            new(0,GameSound.SOUND_OBSERVE_CAR_BOOT_LID_WIRES, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_CAR_BOOT_LID_WIRES */ 
            new(0,GameSound.SOUND_NOT_RETURNING_ROOSTER, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_NOT_RETURNING_ROOSTER */ 
            new(0,GameSound.SOUND_OBSERVE_DOG_BOWL, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_DOG_BOWL */ 
            new(0,GameSound.SOUND_MAINCHAR_COMMENT_ROOSTER_DOG_FIGHT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_MAINCHAR_COMMENT_ROOSTER_DOG_FIGHT */ 
            new(0,GameSound.SOUND_DOG_COMPLAIN_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DOG_COMPLAIN_1 */ 
            new(1,GameSound.SOUND_DOG_COMPLAIN_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DOG_COMPLAIN_2 */ 
            new(0,GameSound.SOUND_CLAMPS_COMPLAIN_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CLAMPS_COMPLAIN_1 */ 
            new(1,GameSound.SOUND_CLAMPS_COMPLAIN_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_CLAMPS_COMPLAIN_2 */ 
            new(0,GameSound.SOUND_TRIED_TAKE_BATTERY_CLAMPS, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TRIED_TAKE_BATTERY_CLAMPS */ 
            new(0,GameSound.SOUND_OBSERVE_CAR_BATTERY, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_CAR_BATTERY */ 
            new(0,GameSound.SOUND_COMMENT_BATTERY_TERMINALS_OUT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_COMMENT_BATTERY_TERMINALS_OUT */ 
            new(0,GameSound.SOUND_COMMENT_BATTERY_OUT, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_COMMENT_BATTERY_OUT */ 
            new(0,GameSound.SOUND_DIALOG_HUSTLER_GIVE_BATTERY_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_1 */ 
            new(1,GameSound.SOUND_DIALOG_HUSTLER_GIVE_BATTERY_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_2 */ 
            new(0,GameSound.SOUND_DIALOG_HUSTLER_GIVE_BATTERY_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_3 */ 
            new(1,GameSound.SOUND_DIALOG_HUSTLER_GIVE_BATTERY_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_4 */ 
            new(1,GameSound.SOUND_DIALOG_HUSTLER_GIVE_BATTERY_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_5 */ 
            new(0,GameSound.SOUND_DIALOG_HUSTLER_GIVE_BATTERY_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_HUSTLER_GIVE_BATTERY_6 */ 
            new(0,GameSound.SOUND_OBSERVE_LOCKPICK, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_OBSERVE_LOCKPICK */ 
            new(0,GameSound.SOUND_TAKE_DOG_BOWL, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_TAKE_DOG_BOWL */ 
            new(0,GameSound.SOUND_SLUM_KIDS_FATHER_ILLNESS_1, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_FATHER_ILLNESS_1 */ 
            new(1,GameSound.SOUND_SLUM_KIDS_FATHER_ILLNESS_2, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_FATHER_ILLNESS_2 */ 
            new(0,GameSound.SOUND_SLUM_KIDS_FATHER_ILLNESS_3, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_FATHER_ILLNESS_3 */ 
            new(1,GameSound.SOUND_SLUM_KIDS_FATHER_ILLNESS_4, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_FATHER_ILLNESS_4 */ 
            new(0,GameSound.SOUND_SLUM_KIDS_FATHER_ILLNESS_5, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_FATHER_ILLNESS_5 */ 
            new(1,GameSound.SOUND_SLUM_KIDS_FATHER_ILLNESS_6, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR,AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_FATHER_ILLNESS_6 */ 
            new(0,GameSound.SOUND_SLUM_KIDS_FATHER_ILLNESS_7, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE,AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_SLUM_KIDS_FATHER_ILLNESS_7 */ 
            new(0,GameSound.SOUND_NONE, new AnimationTrigger[3]{AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE,AnimationTrigger.ANIMATION_TRIGGER_ZERO,AnimationTrigger.ANIMATION_TRIGGER_ZERO}), /* PHRASE_DIALOG_LAST */ 
            /* > ATG 3 END < */
        };
    }
}