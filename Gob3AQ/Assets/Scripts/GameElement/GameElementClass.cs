using Gob3AQ.Brain.ItemsInteraction;
using Gob3AQ.FixedConfig;
using Gob3AQ.GameElement.Clickable;
using Gob3AQ.GameElement.Extension;
using Gob3AQ.GameElement.Notification;
using Gob3AQ.GameElement.SpritePolygonSwitcher;
using Gob3AQ.ResourceAnimationsAtlas;
using Gob3AQ.ResourceDialogs;
using Gob3AQ.ResourceSprites;
using Gob3AQ.VARMAP.ItemMaster;
using Gob3AQ.VARMAP.Types;
using Gob3AQ.Waypoint;
using Gob3AQ.Waypoint.Network;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Gob3AQ.GameElement
{
    public interface IAnimatorListener
    {
        public void OnAnimationStart(AnimatorStateInfo stateInfo);
        public void OnAnimationUpdate(AnimatorStateInfo stateInfo);
        public void OnAnimationEnd(AnimatorStateInfo stateInfo);
    }
    
    [System.Serializable]
    public class GameElementClass : MonoBehaviour, IGameObjectHoverable, IAnimatorListener, INotificationReceiver
    {
        private struct WaypointProgrammedPath
        {
            public int target_index;
            public int final_index;
            public float wp_distance;
            public float wp_distance3D;
            public float initial_size;
            public float delta_size;
        }

        


        [SerializeField]
        protected GameItem itemID;

        [SerializeField]
        protected SafeEnum<GameItem> itemIDSafe;

        [SerializeField]
        [Tooltip("Real waypoint (for movements")]
        protected WaypointClass startingWaypoint;

        [SerializeField]
        [Tooltip("Used Waypoint for character positioning when interacting with this element")]
        protected WaypointClass startingExposedWaypoint;

        [SerializeField]
        protected int hoverPriority;

        [SerializeField]
        protected bool reverseFlipX;
        [SerializeField]
        protected bool startUnspawned;
        [SerializeField]
        private int sortingOrderOffset;


        public GameItem ItemID => itemID;

        public Collider2D My2DCollider => myCollider;
        public Rigidbody2D MyRigidbody2D => myRigidbody;
        public Bounds Bounds => mySpriteRenderer.bounds;
        public int Waypoint => actualWaypoint;
        public int ExposedWaypoint => exposedWaypoint;
        public GameElementPhysicalState CurrentPhysicalState => physicalstate;

        public bool IsAvailable => isAvailable;

        protected IReadOnlyList<WaypointInfo> waypoints_infos;

        protected GameItemFamily gameElementFamily;
        protected int actualWaypoint;
        protected int exposedWaypoint; /* For character positioning when interacting */
        protected LevelElemInfo hoverInfo;
        protected GameObject topParent;
        protected Transform topParentTransform;
        protected Collider2D myCollider;
        protected SpriteRenderer mySpriteRenderer;
        protected Rigidbody2D myRigidbody;
        protected Animator myAnimator;
        protected SpriteMask spriteMask;
        protected Action animationStartCallback;
        protected Action animationEndCallback;
        protected bool? storedPendingFlipX;
        protected int? storedPendingSteadyTrigger;
        protected int pendingStateCrossings;
        protected bool pendingZeroStateCross;
        protected AnimationTrigger actualAnimationTrigger;
        protected AnimationTrigger autoSteadyTrigger;
        protected AnimationTrigger queuedTrigger;
        protected AnimationTrigger transitioningToTrigger;  /* System is travelling to this animation (after activating queued) */
        protected string labelName;
        protected float prevAnimationNormalizedTime;
        protected bool registered;
        protected bool loaded;
        private IGameElementExtension geExtension;
        protected SpritePolygonSwitcherClass spritePolygonSwitcher;
        private ulong finalWalkCooldownTimestamp;
        private bool isAvailable;
        private bool isActive_int;
        private bool isActive_ext;
        private bool isVisible_int;
        private bool isVisible_ext;
        private bool isClickable_int;
        private bool isClickable_ext;
        private bool isMotion_int;
        private bool isMotion_ext;

        protected GameElementPhysicalState physicalstate;
        protected float actualWaypointSizeFactor;
        private WaypointProgrammedPath actualProgrammedPath;
        private float baseSize;

        private bool isUnspawned;
        private bool isUnclickable;

        protected virtual void Awake()
        {
            isActive_int = true;
            isActive_ext = true;
            isVisible_int = true;
            isVisible_ext = true;
            isClickable_int = true;
            isClickable_ext = true;
            isMotion_int = true;
            isMotion_ext = true;
            isUnspawned = false;
            isUnclickable = false;

            ref readonly ItemInfo itemInfo = ref ItemsInteractionsClass.GetItemInfo(itemID);
            labelName = ResourceDialogsClass.GetName(itemInfo.name);
            gameElementFamily = itemInfo.family;

            geExtension = GetComponent<IGameElementExtension>();

            hoverInfo = new(itemID, gameElementFamily, labelName, exposedWaypoint, hoverPriority, false);
        }

        protected virtual void Start()
        {
            loaded = false;


            actualAnimationTrigger = AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE;
            autoSteadyTrigger = AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE;
            queuedTrigger = AnimationTrigger.ANIMATION_TRIGGER_ZERO;
            prevAnimationNormalizedTime = 0f;

            /* Register item as Level element (to be clicked and able to interact) */
            VARMAP_ItemMaster.ITEM_REGISTER(true, this);

            registered = true;
            baseSize = topParentTransform.localScale.x;

            VARMAP_ItemMaster.REG_GAMESTATUS(ChangedGameStatus);
            VARMAP_ItemMaster.GET_WP_LIST(out waypoints_infos);

            /* Children actions (Clickable, Hoverable) will be executed afterward */
        }

        protected virtual void Update()
        {
            Game_Status gstatus = VARMAP_ItemMaster.GET_GAMESTATUS();
            if (gstatus is Game_Status.GAME_STATUS_PLAY or Game_Status.GAME_STATUS_PLAY_ANIMATION)
            {
                switch (physicalstate)
                {
                    case GameElementPhysicalState.PHYSICAL_STATE_WALKING:
                        Execute_Walk();
                        break;

                    case GameElementPhysicalState.PHYSICAL_STATE_WALKING_FINAL_COOLDOWN:
                        ulong elapsed = VARMAP_ItemMaster.GET_ELAPSED_TIME_MS() - finalWalkCooldownTimestamp;

                        if(elapsed >= GameFixedConfig.MAP_POINT_FINAL_MOVEMENT_COOLDOWN_MS)
                        {
                            StartBufferedInteraction();
                            physicalstate = GameElementPhysicalState.PHYSICAL_STATE_STANDING;
                        }
                        break;
                }
            }
        }


        protected virtual void OnDestroy()
        {
            VirtualDestroy();
        }

        public void PerformAnimation(AnimationTrigger trigger, Action startCallback, Action endCallback, bool storeSteadyOnly, bool? doFlipX, bool immediate)
        {
            if ((!myAnimator.runtimeAnimatorController) || (trigger == AnimationTrigger.ANIMATION_TRIGGER_ZERO)) return;

            if(storeSteadyOnly)
            {
                if (ResourceAnimationsAtlasClass.IsTriggerSteady(trigger))
                {
                    autoSteadyTrigger = trigger;
                    storedPendingSteadyTrigger = (int)trigger;
                }
                return;
            }


            if ((queuedTrigger != AnimationTrigger.ANIMATION_TRIGGER_ZERO) && ((animationStartCallback != null) || (animationEndCallback != null)))
            {
                Debug.LogError($"Trying to queue an animation when animator has already one enqueued ({queuedTrigger}) and new {trigger}");
            }
            else if ((animationStartCallback != null) || (animationEndCallback != null))
            {
                Debug.LogError($"Calling animationEndCallback before it has ended {actualAnimationTrigger}");
            }

            /* Emergency call to avoid stuck actions - However, this shall never happen ;-) */
            animationStartCallback?.Invoke();
            animationEndCallback?.Invoke();
            
            AnimationTrigger usedTrigger = trigger;

            if (ResourceAnimationsAtlasClass.IsTriggerSteady(trigger))
            {
                autoSteadyTrigger = usedTrigger;
                myAnimator.SetInteger(ResourceAnimationsAtlasClass.STEADY_INDEX_HASH, (int)trigger);
            }
            else if (trigger == AnimationTrigger.ANIMATION_TRIGGER_AUTO_STEADY)
            {
                usedTrigger = autoSteadyTrigger;
            }

            /* If animation is yet present, for example Talking -> Talking */
            /* Added additional condition to avoid interpreting actualAnimation = usedTrigger as exiting from this animation when another was prepared and triggered */
            if ((actualAnimationTrigger == usedTrigger)&&(transitioningToTrigger == usedTrigger))
            {
                queuedTrigger = AnimationTrigger.ANIMATION_TRIGGER_ZERO;
                startCallback?.Invoke();
                animationStartCallback = null;
                animationEndCallback = endCallback;
                pendingStateCrossings = 1;
                if(doFlipX != null)
                {
                    mySpriteRenderer.flipX = doFlipX.Value;
                }
            }
            else
            {
                queuedTrigger = usedTrigger;
                storedPendingFlipX = doFlipX;
                pendingStateCrossings = 0;
                pendingZeroStateCross = false;
                animationStartCallback = startCallback;
                animationEndCallback = endCallback;

                /* This does not cancel queued trigger. It only gets process faster by activating trigger if actual animation was walking or steady or immediate command */
                /* Animation won't be entered twice because all blocks have a Not Equal (actual animation) as stacked transition exit condition */
                if (immediate || ResourceAnimationsAtlasClass.IsTriggerWalking(actualAnimationTrigger) || ResourceAnimationsAtlasClass.IsTriggerSteady(actualAnimationTrigger))
                {
                    ActivateTrigger(queuedTrigger);
                }
            }
        }

        public bool ActionRequest(int destWp_index)
        {
            bool requestAccepted;

            /* Interact only if not talking or doing an action */
            if (IsAvailable && (physicalstate is (not GameElementPhysicalState.PHYSICAL_STATE_LOCKED) and (not GameElementPhysicalState.PHYSICAL_STATE_WALKING_FINAL_COOLDOWN)))
            {
                int target_index = waypoints_infos[actualWaypoint].Solution.TravelTo[destWp_index];


                if (target_index != -1)
                {
                    actualProgrammedPath.final_index = destWp_index;

                    /* If already walking, complete its actual segment. If stopped, start with first inteded segment of new path from actual waypoint */
                    if ((physicalstate != GameElementPhysicalState.PHYSICAL_STATE_WALKING) && (actualWaypoint != destWp_index))
                    {
                        Walk_StartNextSegment();
                    }
                    physicalstate = GameElementPhysicalState.PHYSICAL_STATE_WALKING;

                    requestAccepted = true;
                }
                else
                {
                    requestAccepted = false;
                }
            }
            else
            {
                requestAccepted = false;
            }

            

            return requestAccepted;
        }

        public void SetUnspawned(bool unspawned)
        {
            bool prevValue = isUnspawned;
            isUnspawned = unspawned;

            if(unspawned != prevValue)
            {
                if (geExtension != null)
                {
                    if (unspawned)
                    {
                        geExtension.OnDespawn();
                    }
                    else
                    { 
                        geExtension.OnSpawn();
                    }
                }
            }
        }


        public void SetSprite(GameSprite newSprite)
        {
            if (!loaded) return;
            
            mySpriteRenderer.sprite = ResourceSpritesClass.GetSprite(newSprite);

            if(spriteMask)
            {
                spriteMask.sprite = mySpriteRenderer.sprite;
            }
        }


        protected void SetAvailable(bool available)
        {
            isAvailable = available;
            _Hover_Refresh();
        }

        /// <summary>
        /// Sets active externally
        /// </summary>
        /// <param name="active">true or false</param>
        public void SetActive(bool active)
        {
            isActive_ext = active;
            _SetActive_Refresh();
        }

        protected void SetActive_Internal(bool active)
        {
            isActive_int = active;
            _SetActive_Refresh();
        }

        private void _SetActive_Refresh()
        {
            bool enable = isActive_int & isActive_ext;

            gameObject.SetActive(enable);
        }

        /// <summary>
        /// Sets visible externally
        /// </summary>
        /// <param name="active">true or false</param>
        public void SetVisible(bool active)
        {
            isVisible_ext = active;
            _SetVisible_Refresh();
        }

        protected void SetVisible_Internal(bool active)
        {
            isVisible_int = active;
            _SetVisible_Refresh();
        }

        private void _SetVisible_Refresh()
        {
            bool enable = isVisible_int & isVisible_ext;
            mySpriteRenderer.enabled = enable;

            if(spriteMask)
            {
                spriteMask.enabled = enable;
            }
        }

        /// <summary>
        /// Sets motion externally
        /// </summary>
        /// <param name="active">true or false</param>
        public void SetMotion(bool active)
        {
            isMotion_ext = active;
            _SetMotion_Refresh();
        }

        protected void SetMotion_Internal(bool active)
        {
            isMotion_int = active;
            _SetMotion_Refresh();
        }

        private void _SetMotion_Refresh()
        {
            bool enable = isMotion_int & isMotion_ext;
            myRigidbody.simulated = enable;
        }

        public void SetUnclickable(bool unclickable)
        {
            isUnclickable = unclickable;
            SetClickable(!isUnclickable);
        }

        /// <summary>
        /// Sets clickable externally
        /// </summary>
        /// <param name="active">true or false</param>
        public void SetClickable(bool active)
        {
            isClickable_ext = active;
            _SetClickable_Refresh();
        }

        protected void SetClickable_Internal(bool active)
        {
            isClickable_int = active;
            _SetClickable_Refresh();
        }

        private void _SetClickable_Refresh()
        {
            bool enable = isClickable_ext & isClickable_int;
            myCollider.enabled = enable;
            _Hover_Refresh();
        }

        private void _Hover_Refresh()
        {
            var compound = isAvailable;
            compound &= isClickable_ext & isClickable_int;

            hoverInfo = new(itemID, gameElementFamily, labelName, exposedWaypoint, hoverPriority, compound);           
        }

        protected virtual void UpdateSortingOrder()
        {
            /* Set sorting order based on its actual Y */
            mySpriteRenderer.sortingOrder = (- (int)(mySpriteRenderer.bounds.min.y * 1000)) + sortingOrderOffset;
        }



        public virtual void VirtualDestroy()
        {
            if (registered)
            {
                SetAvailable(false);
                SetClickable(false);
                SetMotion(false);
                SetVisible(false);

                topParent.SetActive(false);

                VARMAP_ItemMaster.UNREG_GAMESTATUS(ChangedGameStatus);

            
                VARMAP_ItemMaster.ITEM_REGISTER(false, this);

                geExtension?.OnExtensionDestroy();
            }

            registered = false;
        }

        public virtual void OnAnimationStart(AnimatorStateInfo stateInfo)
        {
            AnimationTrigger prevAnimationTrigger = actualAnimationTrigger;
            
            actualAnimationTrigger = ResourceAnimationsAtlasClass.STATE_HASH_TO_TRIGGER.GetValueOrDefault(stateInfo.tagHash, AnimationTrigger.ANIMATION_TRIGGER_ZERO);

            /* Change polygon collider shape (in case) */
            if(spritePolygonSwitcher)
            {
                spritePolygonSwitcher.ApplyState(actualAnimationTrigger);
            }

            prevAnimationNormalizedTime = 0f;

            bool decremented;

            if ((prevAnimationTrigger == AnimationTrigger.ANIMATION_TRIGGER_ZERO) && pendingZeroStateCross)
            {
                pendingZeroStateCross = false;
                --pendingStateCrossings;

                decremented = true;
            }
            else if ((pendingStateCrossings > 1) && !pendingZeroStateCross)
            {
                --pendingStateCrossings;
                decremented = true;
            }
            else
            {
                decremented = false;
            }

            if (decremented && (pendingStateCrossings == 1))
            {
                if (storedPendingFlipX.HasValue)
                {
                    mySpriteRenderer.flipX = storedPendingFlipX.Value;
                    storedPendingFlipX = null;
                }

                animationStartCallback?.Invoke();
                animationStartCallback = null;
            }
            
            /* Start animation also triggers queued animation */
            if (queuedTrigger != AnimationTrigger.ANIMATION_TRIGGER_ZERO)
            {
                ExecuteQueuedTrigger();
            }
        }

        public virtual void OnAnimationUpdate(AnimatorStateInfo stateInfo)
        {
            float normTime = stateInfo.normalizedTime % 1f;

            if (normTime < prevAnimationNormalizedTime)
            {
                if (pendingStateCrossings == 1)
                {
                    animationEndCallback?.Invoke();
                    animationEndCallback = null;
                
                    --pendingStateCrossings;
                }
                
                if (queuedTrigger != AnimationTrigger.ANIMATION_TRIGGER_ZERO)
                {
                    ExecuteQueuedTrigger();
                }
            }
            else
            {
                prevAnimationNormalizedTime = normTime;
            }
        }

        public virtual void OnAnimationEnd(AnimatorStateInfo stateInfo)
        {
            if ((actualAnimationTrigger != AnimationTrigger.ANIMATION_TRIGGER_ZERO) && (pendingStateCrossings == 1))
            {                
                animationEndCallback?.Invoke();
                animationEndCallback = null;
                
                --pendingStateCrossings;
            }
        }

        public void OnNotify(Playable origin, INotification notification, object context)
        {
            _ = origin;
            _ = context;

            if(notification is ChangeSortingEmiter sortingEmiter)
            {
                mySpriteRenderer.sortingLayerID = ResourceSpritesClass.SpriteSortingLayerArray[(int)sortingEmiter.sortingLayer].id;
            }
        }

        private void ActivateTrigger(AnimationTrigger trigger)
        {
            if (storedPendingSteadyTrigger.HasValue)
            {
                myAnimator.SetInteger(ResourceAnimationsAtlasClass.STEADY_INDEX_HASH, storedPendingSteadyTrigger.Value);
                storedPendingSteadyTrigger = null;
            }

            myAnimator.ResetTrigger(ResourceAnimationsAtlasClass.TRANSITION_TRIGGER_HASH);
            myAnimator.ResetTrigger(ResourceAnimationsAtlasClass.TRANSITION_TRIGGER_EXT_HASH);
            myAnimator.SetInteger(ResourceAnimationsAtlasClass.ANIMATION_INDEX_HASH, (int)trigger);
            myAnimator.SetTrigger(ResourceAnimationsAtlasClass.TRANSITION_TRIGGER_HASH);
            myAnimator.SetTrigger(ResourceAnimationsAtlasClass.TRANSITION_TRIGGER_EXT_HASH);

            transitioningToTrigger = trigger;
        }

        protected void ExecuteQueuedTrigger()
        {
            ActivateTrigger(queuedTrigger);

            bool isCycled = ResourceAnimationsAtlasClass.IsTriggerCycled(queuedTrigger);
            
            queuedTrigger = AnimationTrigger.ANIMATION_TRIGGER_ZERO;

            pendingStateCrossings = isCycled ? 3 : 2;
            pendingZeroStateCross = true;
        }

        private void Execute_Walk()
        {
            Vector3 target_pos = waypoints_infos[actualProgrammedPath.target_index].Position;
            Vector3 orig_pos = waypoints_infos[actualWaypoint].Position;
            Vector2 deltaPos = topParentTransform.position - orig_pos;
            float crossed_distance = deltaPos.magnitude;
            float distance_clamped = Mathf.Min(crossed_distance, actualProgrammedPath.wp_distance);
            float interp_size;

            if (actualProgrammedPath.wp_distance == 0f)
            {
                interp_size = actualProgrammedPath.initial_size;
            }
            else
            {
                interp_size = actualProgrammedPath.initial_size + (actualProgrammedPath.delta_size * (distance_clamped / actualProgrammedPath.wp_distance));
            }

            SetSize(interp_size);

            if (crossed_distance >= actualProgrammedPath.wp_distance)
            {
                /* Store WP Index */
                ReachedWaypointFunction(actualProgrammedPath.target_index, actualProgrammedPath.target_index == actualProgrammedPath.final_index);

                /* If last segment or action triggered or next waypoint or really unreachable */
                if (actualProgrammedPath.target_index == actualProgrammedPath.final_index)
                {
                    actualWaypoint = actualProgrammedPath.target_index;
                    PresetProgrammedPathStruct(actualWaypoint);
                    topParentTransform.position = target_pos;
                    
                    myRigidbody.linearVelocity = Vector2.zero;
                    SetSize(waypoints_infos[actualWaypoint].CharacterSizeFactor);

                    PerformAnimation(AnimationTrigger.ANIMATION_TRIGGER_STEADY_ONE, null, null, false, null, true);
                    ExecuteQueuedTrigger();
                    mySpriteRenderer.flipX = waypoints_infos[actualWaypoint].FlipXForAction ^ reverseFlipX;

                    if (itemID == GameItem.ITEM_PINPOINT_MAP)
                    {
                        physicalstate = GameElementPhysicalState.PHYSICAL_STATE_WALKING_FINAL_COOLDOWN;
                        finalWalkCooldownTimestamp = VARMAP_ItemMaster.GET_ELAPSED_TIME_MS();
                    }
                    else
                    {
                        StartBufferedInteraction();
                        physicalstate = GameElementPhysicalState.PHYSICAL_STATE_STANDING;
                    }
                }
                else
                {
                    Walk_StartNextSegment();
                }
            }
        }

        protected virtual void ReachedWaypointFunction(int wp_index, bool isFinal)
        {
            /* Fill in children */
        }

        protected virtual void StartingNewSegment(ulong walkTime_ms, Bounds finalBounds)
        {
            /* Fill in children */
        }

        private void Walk_StartNextSegment()
        {
            Vector2 delta;
            float speed_reduction_factor = 1f;


            actualWaypoint = actualProgrammedPath.target_index;
            topParentTransform.position = waypoints_infos[actualWaypoint].Position;
            actualProgrammedPath.target_index = waypoints_infos[actualWaypoint].Solution.TravelTo[actualProgrammedPath.final_index];

            actualProgrammedPath.wp_distance = ((Vector2)waypoints_infos[actualProgrammedPath.target_index].Position - (Vector2)waypoints_infos[actualWaypoint].Position).magnitude;
            actualProgrammedPath.wp_distance3D = (waypoints_infos[actualProgrammedPath.target_index].Position - waypoints_infos[actualWaypoint].Position).magnitude;
            actualProgrammedPath.initial_size = waypoints_infos[actualWaypoint].CharacterSizeFactor;
            actualProgrammedPath.delta_size = waypoints_infos[actualProgrammedPath.target_index].CharacterSizeFactor - waypoints_infos[actualWaypoint].CharacterSizeFactor;
            SetSize(waypoints_infos[actualWaypoint].CharacterSizeFactor);

            delta = ((Vector2)waypoints_infos[actualProgrammedPath.target_index].Position - (Vector2)waypoints_infos[actualWaypoint].Position).normalized;

            if (actualProgrammedPath.wp_distance3D != 0f)
            {
                speed_reduction_factor = actualProgrammedPath.wp_distance / actualProgrammedPath.wp_distance3D;
            }

            AnimationTrigger walkdirTrigger;

            if (itemID != GameItem.ITEM_PINPOINT_MAP)
            {
                float absDeltaX = Mathf.Abs(delta.x);               

                if (absDeltaX >= 0.985f)
                {
                    walkdirTrigger = AnimationTrigger.ANIMATION_TRIGGER_WALK_SIDE;

                    mySpriteRenderer.flipX = (delta.x > 0) ^ reverseFlipX;
                }
                else if (absDeltaX >= 0.173f)
                {
                    walkdirTrigger = delta.y >= 0f ? AnimationTrigger.ANIMATION_TRIGGER_WALK_CORNERBACK : AnimationTrigger.ANIMATION_TRIGGER_WALK_CORNERFRONT;

                    mySpriteRenderer.flipX = (delta.x > 0) ^ reverseFlipX;
                }
                else
                {
                    walkdirTrigger = delta.y >= 0f ? AnimationTrigger.ANIMATION_TRIGGER_WALK_BACK : AnimationTrigger.ANIMATION_TRIGGER_WALK_FRONT;

                    mySpriteRenderer.flipX = reverseFlipX;
                }
            }
            else
            {
                /* Exception for pinpoint, which should not restart animation while crossing intermediate Waypoints */
                walkdirTrigger = AnimationTrigger.ANIMATION_TRIGGER_WALK_SIDE;
            }

            PerformAnimation(walkdirTrigger, null, null, false, null, true);
            ExecuteQueuedTrigger();

            /* Remove after debugging */
            //speed_reduction_factor = 1f;

            myRigidbody.linearVelocity = GameFixedConfig.CHARACTER_NORMAL_SPEED * speed_reduction_factor * delta;

            Bounds finalBounds = mySpriteRenderer.bounds;
            finalBounds.extents *= waypoints_infos[actualProgrammedPath.target_index].CharacterSizeFactor / waypoints_infos[actualWaypoint].CharacterSizeFactor;
            finalBounds.center = (Vector2)waypoints_infos[actualProgrammedPath.target_index].Position;
            finalBounds.center += new Vector3(0f, finalBounds.extents.y, 0f);

            StartingNewSegment((ulong)(1000f*actualProgrammedPath.wp_distance / myRigidbody.linearVelocity.magnitude), finalBounds);
        }

        protected void PresetProgrammedPathStruct(int waypoint_index)
        {
            actualProgrammedPath.target_index = waypoint_index;
            actualProgrammedPath.final_index = waypoint_index;
            actualProgrammedPath.wp_distance = 0f;
            actualProgrammedPath.wp_distance3D = 0f;
            actualProgrammedPath.initial_size = waypoints_infos[waypoint_index].CharacterSizeFactor;
            actualProgrammedPath.delta_size = 0f;
        }

        private void StartBufferedInteraction()
        {
            VARMAP_ItemMaster.ITEM_REACHED_WAYPOINT(itemID);
        }

        protected void SetSize(float size)
        {
            Vector3 scale = size * baseSize * Vector3.one;
            topParentTransform.localScale = scale;

            actualWaypointSizeFactor = size;
        }

        private void ChangedGameStatus(ChangedEventType eventType, in Game_Status oldval, in Game_Status newval)
        {
            _ = eventType;

            if (oldval == newval) return;
            
            switch (newval)
            {
                case Game_Status.GAME_STATUS_PLAY:
                    SetActive(!isUnspawned);
                    SetClickable(!isUnspawned && !isUnclickable);
                    SetMotion(!isUnspawned);
                    if (myAnimator)
                    {
                        myAnimator.enabled = true;
                    }
                    break;
            }

            switch (oldval)
            {
                case Game_Status.GAME_STATUS_PLAY:
                    if (((newval != Game_Status.GAME_STATUS_PLAY_DIALOG) && (newval != Game_Status.GAME_STATUS_PLAY_ANIMATION)) || !myAnimator)
                    {
                        SetActive(false);
                    }

                    SetClickable(false);
                    SetMotion((newval == Game_Status.GAME_STATUS_PLAY_ANIMATION) && !isUnspawned);

                    if (((newval == Game_Status.GAME_STATUS_PLAY_MEMENTO) || (newval == Game_Status.GAME_STATUS_PLAY_ITEM_MENU) || (newval == Game_Status.GAME_STATUS_PLAY_DECISION)) && myAnimator)
                    {
                        myAnimator.enabled = false;
                    }
                    break;
            }
        }

        public ref readonly LevelElemInfo GetHoverableLevelElemInfo()
        {
            return ref hoverInfo;
        }

        
    }
}