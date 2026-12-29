using Gob3AQ.Brain.ItemsInteraction;
using Gob3AQ.GameElement.Animation;
using Gob3AQ.GameElement.SpritePolygonSwitcher;
using Gob3AQ.ItemMaster;
using Gob3AQ.Libs.Random;
using Gob3AQ.ResourceAtlas;
using Gob3AQ.ResourceSprites;
using Gob3AQ.VARMAP.ItemMaster;
using Gob3AQ.VARMAP.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Gob3AQ.GameElement.Item
{
    [System.Serializable]
    public struct ItemProgrammedAnimation
    {
        public ulong everyMs;
        public AnimationTrigger conditionActualTrigger;
        public SafeEnum<AnimationTrigger> conditionActualTriggerSafe;
        public AnimationTrigger destTrigger;
        public SafeEnum<AnimationTrigger> destTriggerSafe;
    }

    public struct ItemProgrammedAnimationRuntime
    {
        public ItemProgrammedAnimation progAnim;
        public ulong lastTimestampMs;

        public ItemProgrammedAnimationRuntime(ItemProgrammedAnimation p, ulong actualTimestamp)
        {
            progAnim = p;
            lastTimestampMs = actualTimestamp;
        }
    }
    [System.Serializable]
    public class ItemClass : GameElementClass
    {
        [SerializeField]
        private bool needsZoom;

        [SerializeField]
        private float maxZoomLevel;

        [SerializeField]
        private Color nightColor;

        [SerializeField]
        private List<ItemProgrammedAnimation> programmedAnimations;

        [SerializeField]
        private AnimationTrigger startingTrigger;

        [SerializeField]
        private SafeEnum<AnimationTrigger> startingTriggerSafe;

        private float actualZoomLevel;

        private Color transparent_color;
        private Color original_color;

        private ItemProgrammedAnimationRuntime[] programmedAnimationsRt;
        private ulong prevTimestamp;

        protected override void Awake()
        {
            base.Awake();

            topParent = transform.parent.gameObject;
            topParentTransform = topParent.transform;

            mySpriteRenderer = topParent.GetComponent<SpriteRenderer>();
            myCollider = topParent.GetComponent<Collider2D>();
            myRigidbody = topParent.GetComponent<Rigidbody2D>();
            myAnimator = topParent.GetComponent<Animator>();
            spritePolygonSwitcher = topParent.GetComponent<SpritePolygonSwitcherClass>();
            spriteMask = topParent.GetComponent<SpriteMask>();

            if (myAnimator.runtimeAnimatorController)
            {
                ulong actualTimestamp = VARMAP_ItemMaster.GET_ELAPSED_TIME_MS();
                programmedAnimationsRt = new ItemProgrammedAnimationRuntime[programmedAnimations.Count];
                for (int i = 0; i < programmedAnimations.Count; i++) {
                    ulong randomOffset = (ulong)GameRandom.Animations.NextInt(0, (int)programmedAnimations[i].everyMs);
                    ulong initialTimestamp = actualTimestamp >= randomOffset ? actualTimestamp - randomOffset : 0UL;
                    programmedAnimationsRt[i] = new ItemProgrammedAnimationRuntime(programmedAnimations[i], initialTimestamp);
                }
            }

            if (VARMAP_ItemMaster.GET_DAY_MOMENT() == MomentType.MOMENT_MORNING)
            {
                original_color = mySpriteRenderer.color;
            }
            else
            {
                original_color = mySpriteRenderer.color * nightColor;
            }

            transparent_color = original_color;
            transparent_color.a *= 0.2f;

            SetVisible_Internal(false);
            SetClickable_Internal(false);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Start()
        {
            base.Start();

            if(needsZoom)
            {
                VARMAP_ItemMaster.ZOOM_SUBSCRIPTION(true, _OnZoomChanged);
                actualZoomLevel = 100f;
            }

            ItemMasterClass.AddOneItemToLoad();

            /* Execute on next Update */
            _ = StartCoroutine(Execute_Loading());
        }

        protected override void Update()
        {
            base.Update();

            Game_Status gstatus = VARMAP_ItemMaster.GET_GAMESTATUS();

            switch (gstatus)
            {
                case Game_Status.GAME_STATUS_PLAY_DIALOG:
                    AutomaticAnimationRefresh();
                break;
                case Game_Status.GAME_STATUS_PLAY:
                case Game_Status.GAME_STATUS_PLAY_ANIMATION:
                    AutomaticAnimationRefresh();
                    SetAvailable(physicalstate == GameElementPhysicalState.PHYSICAL_STATE_STANDING);
                    UpdateSortingOrder();
                break;
            }
        }


        protected virtual IEnumerator Execute_Loading()
        {
            bool _loaded = false;

            while (!_loaded)
            {
                yield return ResourceAtlasClass.WaitForNextFrame;
                VARMAP_ItemMaster.IS_MODULE_LOADED(GameModules.MODULE_GameMaster, out _loaded);
            }

            Loading_Task();
        }

        protected virtual void Loading_Task()
        {
            if (startingWaypoint && startingExposedWaypoint)
            {
                actualWaypoint = startingWaypoint.ID_in_Network;
                exposedWaypoint = startingExposedWaypoint.ID_in_Network;
            }
            else if (!startingWaypoint && !startingExposedWaypoint)
            {
                actualWaypoint = 0;
                exposedWaypoint = actualWaypoint;
            }
            else if (startingWaypoint)
            {
                actualWaypoint = startingWaypoint.ID_in_Network;
                exposedWaypoint = actualWaypoint;
            }
            else
            {
                exposedWaypoint = startingExposedWaypoint.ID_in_Network;
                actualWaypoint = exposedWaypoint;
            }

            PresetProgrammedPathStruct(actualWaypoint);

            /* Items will only react to Waypoint size if both kind of waypoints are defined */
            if(startingExposedWaypoint && startingWaypoint)
            {
                SetSize(waypoints_infos[actualWaypoint].CharacterSizeFactor);
                mySpriteRenderer.flipX = waypoints_infos[actualWaypoint].FlipXForAction ^ reverseFlipX;
            }

            ref readonly ItemInfo itemInfo = ref ItemsInteractionsClass.GetItemInfo(itemID);

            loaded = true;

            /* Set to default sprite if no animator */
            if (!myAnimator.runtimeAnimatorController)
            {
                SetSprite(itemInfo.defaultSprite);
            }
            else
            {
                if (startingTrigger != AnimationTrigger.ANIMATION_TRIGGER_ZERO)
                {
                    PerformAnimation(startingTrigger, null, null, false, null, false);
                    ExecuteQueuedTrigger();
                }
            }

            SetVisible_Internal(true);
            SetAvailable(true);

            if ((!needsZoom) || (actualZoomLevel <= maxZoomLevel))
            {
                mySpriteRenderer.color = original_color;
                SetClickable_Internal(true);
            }
            else
            {
                mySpriteRenderer.color = transparent_color;
                SetClickable_Internal(false);
            }

            UpdateSortingOrder();

            ItemMasterClass.AddOneItemLoaded();


            if(startUnspawned)
            {
                SetUnspawned(true);
                SetMotion(false);
                SetActive(false);
                SetClickable(false);
                SetVisible(false);
            }

            
        }

        public override void VirtualDestroy()
        {
            base.VirtualDestroy();

            if (needsZoom)
            {
                VARMAP_ItemMaster.ZOOM_SUBSCRIPTION(false, _OnZoomChanged);
            }
        }

        private void AutomaticAnimationRefresh()
        {
            if ((!myAnimator.runtimeAnimatorController) || (programmedAnimationsRt.Length <= 0) || (queuedTrigger != AnimationTrigger.ANIMATION_TRIGGER_ZERO) || (pendingStateCrossings != 0)) return;

            ulong actualTimestamp = VARMAP_ItemMaster.GET_ELAPSED_TIME_MS();
            ulong delta = actualTimestamp - prevTimestamp;
            bool chosenOne = false;

            for (int i = 0; i < programmedAnimationsRt.Length; i++)
            {
                ref ItemProgrammedAnimationRuntime rt = ref programmedAnimationsRt[i];

                if (rt.progAnim.conditionActualTrigger != actualAnimationTrigger)
                {
                    /* Add delay */
                    rt.lastTimestampMs += delta;
                    continue;
                }

                if (((actualTimestamp - rt.lastTimestampMs) < rt.progAnim.everyMs)||chosenOne) continue;

                rt.lastTimestampMs = actualTimestamp;

                PerformAnimation(rt.progAnim.destTrigger, null, null, false, null, false);
                chosenOne = true;
            }

            prevTimestamp = actualTimestamp;
        }

        private void _OnZoomChanged(float newZoonLevel)
        {
            actualZoomLevel = newZoonLevel;

            if (newZoonLevel > maxZoomLevel)
            {
                mySpriteRenderer.color = transparent_color;
                SetClickable_Internal(false);
            }
            else
            {
                mySpriteRenderer.color = original_color;
                SetClickable_Internal(true);
            }
        }
    }
}
