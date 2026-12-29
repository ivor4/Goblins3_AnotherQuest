using Gob3AQ.Brain.ItemsInteraction;
using Gob3AQ.GameElement.SpritePolygonSwitcher;
using Gob3AQ.ResourceAtlas;
using Gob3AQ.VARMAP.ItemMaster;
using Gob3AQ.VARMAP.Types;
using System.Collections;
using UnityEngine;

namespace Gob3AQ.GameElement.Item.Door
{
    

    [System.Serializable]
    public class DoorClass : GameElementClass
    {
        [SerializeField]
        private Room _roomLeadTo;

        [SerializeField]
        private SafeEnum<Room> _roomLeadToSafe;

        [SerializeField]
        private string _waypointLeadTo;

        private DoorInfo _doorInfo;

        protected override void Awake()
        {
            base.Awake();

            topParent = transform.parent.gameObject;
            topParentTransform = topParent.transform;

            mySpriteRenderer = topParent.GetComponent<SpriteRenderer>();
            myCollider = topParent.GetComponent<Collider2D>();
            myRigidbody = topParent.GetComponent<Rigidbody2D>();
            spritePolygonSwitcher = topParent.GetComponent<SpritePolygonSwitcherClass>();

            _doorInfo = new DoorInfo(_roomLeadTo, _waypointLeadTo);

            SetVisible_Internal(false);
            SetClickable_Internal(false);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Start()
        {
            base.Start();

            VARMAP_ItemMaster.DOOR_REGISTER(itemID, true, in _doorInfo);

            /* Execute on next Update */
            _ = StartCoroutine(Execute_Loading());
        }

        public override void VirtualDestroy()
        {
            base.VirtualDestroy();

            VARMAP_ItemMaster.DOOR_REGISTER(itemID, false, in _doorInfo);
        }


        protected virtual IEnumerator Execute_Loading()
        {
            bool loaded = false;

            while (!loaded)
            {
                yield return ResourceAtlasClass.WaitForNextFrame;
                VARMAP_ItemMaster.IS_MODULE_LOADED(GameModules.MODULE_GameMaster, out loaded);
            }

            Loading_Task();
        }

        protected virtual void Loading_Task()
        {
            if(startingWaypoint && startingExposedWaypoint)
            {
                actualWaypoint = startingWaypoint.ID_in_Network;
                exposedWaypoint = startingExposedWaypoint.ID_in_Network;
            }
            else if(!startingWaypoint && !startingExposedWaypoint)
            {
                actualWaypoint = -1;
                exposedWaypoint = actualWaypoint;
            }
            else if(startingWaypoint)
            {
                actualWaypoint = startingWaypoint.ID_in_Network;
                exposedWaypoint = actualWaypoint;
            }
            else
            {
                exposedWaypoint = startingExposedWaypoint.ID_in_Network;
                actualWaypoint = exposedWaypoint;
            }

            loaded = true;
            ref readonly ItemInfo itemInfo = ref ItemsInteractionsClass.GetItemInfo(itemID);

            /* Set to default sprite if no animator */
            if (itemInfo.defaultSprite != GameSprite.SPRITE_NONE)
            {
                SetSprite(itemInfo.defaultSprite);
            }
            else
            {
                /* Set to default sprite */
                mySpriteRenderer.sprite = null;
            }

            SetVisible_Internal(true);
            SetClickable_Internal(true);
            SetAvailable(true);

            
        }

    }
}
