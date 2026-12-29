using System;
using Gob3AQ.VARMAP.Types;
using Gob3AQ.Waypoint.Network;
using System.Collections.Generic;
using UnityEngine;

namespace Gob3AQ.Waypoint
{

    [System.Serializable]
    public class WaypointClass : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Assign Manually or by Tool")]
        private int id_in_network;

        [SerializeField]
        private List<WaypointClass> connectedWaypoints;

        [SerializeField]
        [Tooltip("Assign Manually or by Tool")]
        private WaypointNetwork network;

        [SerializeField]
        private float characterSizeFactor;

        [SerializeField]
        private WaypointReachability reachability;

        [SerializeField]
        private SafeEnum<UnchainConditions>[] crossingConditionsSafe;

        [SerializeField]
        private SafeEnum<UnchainConditions>[] actionOnStepConditionsSafe;
        
        [SerializeField]
        private bool stopCharacterOnAction;

        [SerializeField]
        private bool flipXForAction;

        [SerializeField]
        private string wpTag;


        public int ID_in_Network => id_in_network;
        public float CharacterSizeFactor => characterSizeFactor;
        public IReadOnlyList<WaypointClass> ConnectedWaypoints => connectedWaypoints;


        private void Start()
        {
            gameObject.SetActive(false);
        }

        public WaypointInfo GetWaypointInfo(WaypointSolution solution)
        {
            return new WaypointInfo(
                transform.position,
                reachability,
                solution,
                characterSizeFactor,
                stopCharacterOnAction,
                ExtractConditions(crossingConditionsSafe),
                ExtractConditions(actionOnStepConditionsSafe),
                flipXForAction,
                wpTag);
        }

        /// <summary>
        /// Should be called only on Awake (generates alloc)
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        private static UnchainConditions[] ExtractConditions(SafeEnum<UnchainConditions>[] source)
        {
            if (source == null || source.Length == 0)
            {
                return Array.Empty<UnchainConditions>();
            }

            UnchainConditions[] result = new UnchainConditions[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                result[i] = source[i].Value;
            }
            return result;
        }


#if UNITY_EDITOR
        public void SetID(int id)
        {
            id_in_network = id;
        }

        public void SetNetwork(WaypointNetwork nw)
        {
            network = nw;
        }

        public void SetCharacterSizeFactor(float factor)
        {
            characterSizeFactor = factor;
        }

        public void ConnectWith(WaypointClass w)
        {
            if(!connectedWaypoints.Contains(w))
            {
                connectedWaypoints.Add(w);
            }
        }

        public void DisconnectWith(WaypointClass w)
        {
            connectedWaypoints.Remove(w);
        }

        private void OnDrawGizmos()
        {
            foreach (WaypointClass dest in ConnectedWaypoints)
            {
                Gizmos.DrawLine(transform.position, dest.transform.position);
            }
        }
#endif
    }
}