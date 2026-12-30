using Gob3AQ.VARMAP.Types;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gob3AQ.ResourceAnimationsAtlas
{
    public static class ResourceAnimationsAtlasClass
    {
        public static readonly IReadOnlyDictionary<int, AnimationTrigger> STATE_HASH_TO_TRIGGER =
            new Dictionary<int, AnimationTrigger>()
            {
                { Animator.StringToHash("Action1"), AnimationTrigger.ANIMATION_TRIGGER_ONE },
                { Animator.StringToHash("Action2"), AnimationTrigger.ANIMATION_TRIGGER_TWO },
                { Animator.StringToHash("Action3"), AnimationTrigger.ANIMATION_TRIGGER_THREE },
                { Animator.StringToHash("Action4"), AnimationTrigger.ANIMATION_TRIGGER_FOUR },
                { Animator.StringToHash("Action5"), AnimationTrigger.ANIMATION_TRIGGER_FIVE },
                { Animator.StringToHash("Action6"), AnimationTrigger.ANIMATION_TRIGGER_SIX },
                { Animator.StringToHash("Action7"), AnimationTrigger.ANIMATION_TRIGGER_SEVEN },
                { Animator.StringToHash("Action8"), AnimationTrigger.ANIMATION_TRIGGER_EIGHT },
                { Animator.StringToHash("Action9"), AnimationTrigger.ANIMATION_TRIGGER_NINE },
                { Animator.StringToHash("Action10"), AnimationTrigger.ANIMATION_TRIGGER_TEN },
                { Animator.StringToHash("Action11"), AnimationTrigger.ANIMATION_TRIGGER_ELEVEN },
                { Animator.StringToHash("Action12"), AnimationTrigger.ANIMATION_TRIGGER_TWELVE },
                { Animator.StringToHash("Action13"), AnimationTrigger.ANIMATION_TRIGGER_THIRTEEN },
                { Animator.StringToHash("Action14"), AnimationTrigger.ANIMATION_TRIGGER_FOURTEEN },
                { Animator.StringToHash("Action15"), AnimationTrigger.ANIMATION_TRIGGER_FIFTEEN },
                { Animator.StringToHash("Action16"), AnimationTrigger.ANIMATION_TRIGGER_SIXTEEN },
                { Animator.StringToHash("Action17"), AnimationTrigger.ANIMATION_TRIGGER_SEVENTEEN },
                { Animator.StringToHash("Action18"), AnimationTrigger.ANIMATION_TRIGGER_EIGHTEEN },
                { Animator.StringToHash("Action19"), AnimationTrigger.ANIMATION_TRIGGER_NINETEEN },
                { Animator.StringToHash("Action20"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY },
                { Animator.StringToHash("Action21"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_ONE },
                { Animator.StringToHash("Action22"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_TWO },
                { Animator.StringToHash("Action23"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_THREE },
                { Animator.StringToHash("Action24"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_FOUR },
                { Animator.StringToHash("Action25"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_FIVE },
                { Animator.StringToHash("Action26"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_SIX },
                { Animator.StringToHash("Action27"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_SEVEN },
                { Animator.StringToHash("Action28"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_EIGHT },
                { Animator.StringToHash("Action29"), AnimationTrigger.ANIMATION_TRIGGER_TWENTY_NINE },
                { Animator.StringToHash("Action30"), AnimationTrigger.ANIMATION_TRIGGER_THIRTY },
                { Animator.StringToHash("Action31"), AnimationTrigger.ANIMATION_TRIGGER_THIRTY_ONE },
                { Animator.StringToHash("Action32"), AnimationTrigger.ANIMATION_TRIGGER_THIRTY_TWO },
                { Animator.StringToHash("Group_Cycle1"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE },
                { Animator.StringToHash("Group_Cycle2"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWO },
                { Animator.StringToHash("Group_Cycle3"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_THREE },
                { Animator.StringToHash("Group_Cycle4"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FOUR },
                { Animator.StringToHash("Group_Cycle5"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_FIVE },
                { Animator.StringToHash("Group_Cycle6"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_SIX },
                { Animator.StringToHash("Group_Cycle7"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_SEVEN },
                { Animator.StringToHash("Group_Cycle8"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_EIGHT },
                { Animator.StringToHash("Group_Cycle9"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_NINE },
                { Animator.StringToHash("Group_Cycle10"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TEN },
                { Animator.StringToHash("Group_Cycle11"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ELEVEN },
                { Animator.StringToHash("Group_Cycle12"), AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWELVE },
                { Animator.StringToHash("Steady1"), AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE },
                { Animator.StringToHash("Steady2"), AnimationTrigger.ANIMATION_TRIGGER_STEADY_TWO },
                { Animator.StringToHash("Steady3"), AnimationTrigger.ANIMATION_TRIGGER_STEADY_THREE },
                { Animator.StringToHash("Steady4"), AnimationTrigger.ANIMATION_TRIGGER_STEADY_FOUR },
                { Animator.StringToHash("Steady5"), AnimationTrigger.ANIMATION_TRIGGER_STEADY_FIVE },
                { Animator.StringToHash("Steady6"), AnimationTrigger.ANIMATION_TRIGGER_STEADY_SIX },
                { Animator.StringToHash("Steady7"), AnimationTrigger.ANIMATION_TRIGGER_STEADY_SEVEN },
                { Animator.StringToHash("Steady8"), AnimationTrigger.ANIMATION_TRIGGER_STEADY_EIGHT },
                { Animator.StringToHash("Group_Talk"), AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE },
                { Animator.StringToHash("Group_Talk2"), AnimationTrigger.ANIMATION_TRIGGER_TALK_TWO },
                { Animator.StringToHash("Group_Talk3"), AnimationTrigger.ANIMATION_TRIGGER_TALK_THREE },
                { Animator.StringToHash("Group_Talk4"), AnimationTrigger.ANIMATION_TRIGGER_TALK_FOUR },
                { Animator.StringToHash("Group_Talk5"), AnimationTrigger.ANIMATION_TRIGGER_TALK_FIVE },
                { Animator.StringToHash("Group_Talk6"), AnimationTrigger.ANIMATION_TRIGGER_TALK_SIX },
                { Animator.StringToHash("Group_Talk7"), AnimationTrigger.ANIMATION_TRIGGER_TALK_SEVEN },
                { Animator.StringToHash("Group_Talk8"), AnimationTrigger.ANIMATION_TRIGGER_TALK_EIGHT },
                
                { Animator.StringToHash("Group_WalkFront"), AnimationTrigger.ANIMATION_TRIGGER_WALK_FRONT },
                { Animator.StringToHash("Group_WalkBack"), AnimationTrigger.ANIMATION_TRIGGER_WALK_BACK },
                { Animator.StringToHash("Group_WalkCornerBack"), AnimationTrigger.ANIMATION_TRIGGER_WALK_CORNERBACK },
                { Animator.StringToHash("Group_WalkCornerFront"), AnimationTrigger.ANIMATION_TRIGGER_WALK_CORNERFRONT },
                { Animator.StringToHash("Group_WalkSide"), AnimationTrigger.ANIMATION_TRIGGER_WALK_SIDE }
            };
        public static readonly int TRANSITION_TRIGGER_HASH = Animator.StringToHash("TransitionTrigger");
        public static readonly int TRANSITION_TRIGGER_EXT_HASH = Animator.StringToHash("TransitionTriggerOutside");
        public static readonly int ANIMATION_INDEX_HASH = Animator.StringToHash("AnimationIndex");
        public static readonly int STEADY_INDEX_HASH = Animator.StringToHash("SteadyIndex");

        public static ReadOnlySpan<AnimationConfig> ANIMATION_CONFIGS => _ANIMATION_CONFIGS;

        private static readonly AnimationConfig[] _ANIMATION_CONFIGS = new AnimationConfig[(int)GameAnimation.ANIMATION_TOTAL]
        {
            /* > ATG 1 START < */
            new AnimationConfig(true), /* ANIMATION_FLOORWASHER_JUG */ 
            new AnimationConfig(true), /* ANIMATION_DETERGENT_JUG */ 
            new AnimationConfig(true), /* ANIMATION_INSECTICIDE_JUG */ 
            new AnimationConfig(true), /* ANIMATION_VARNISH_JUG */ 
            new AnimationConfig(true), /* ANIMATION_RUST_JUG */ 
            new AnimationConfig(true), /* ANIMATION_PLAYER_POUR_GREEN_MIX */ 
            new AnimationConfig(true), /* ANIMATION_PLAYER_POUR_RED_MIX */ 
            new AnimationConfig(true), /* ANIMATION_PLAYER_GRAB_FRONT */ 
            new AnimationConfig(true), /* ANIMATION_ROACH_MOB */ 
            new AnimationConfig(true), /* ANIMATION_GRAB_ROOSTER */ 
            new AnimationConfig(true), /* ANIMATION_DELIVER_ROOSTER */ 
            new AnimationConfig(true), /* ANIMATION_PLACE_ROOSTER_DOG_BOWL */ 
            new AnimationConfig(false), /* ANIMATION_DOG_FIGHT_ROOSTER */ 
            new AnimationConfig(false), /* ANIMATION_LAST */ 
            /* > ATG 1 END < */
        };

        public static bool IsTriggerSteady(AnimationTrigger trigger)
        {
            return trigger
                is >= AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE 
                and <= AnimationTrigger.ANIMATION_TRIGGER_STEADY_EIGHT; 
        }
        
        public static bool IsTriggerWalking(AnimationTrigger trigger)
        {
            return trigger is 
                >= AnimationTrigger.ANIMATION_TRIGGER_WALK_BACK
                and <= AnimationTrigger.ANIMATION_TRIGGER_WALK_SIDE;
        }

        public static bool IsTriggerCycled(AnimationTrigger trigger)
        {
            return trigger is 
                (
                >= AnimationTrigger.ANIMATION_TRIGGER_CYCLE_ONE
                and <= AnimationTrigger.ANIMATION_TRIGGER_CYCLE_TWELVE
                )
                or
                (
                >= AnimationTrigger.ANIMATION_TRIGGER_TALK_ONE
                and <= AnimationTrigger.ANIMATION_TRIGGER_TALK_EIGHT
                )
                or
                (
                >= AnimationTrigger.ANIMATION_TRIGGER_WALK_BACK
                and <= AnimationTrigger.ANIMATION_TRIGGER_WALK_SIDE
                );
        }
            
        


    }
}