using UnityEngine;
using System;
using Gob3AQ.VARMAP.Types;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Gob3AQ.GameElement.SpritePolygonSwitcher
{
    [RequireComponent(typeof(PolygonCollider2D))]
    public class SpritePolygonSwitcherClass : MonoBehaviour
    {
        [Serializable]
        public struct PolygonSavedState
        {
            public AnimationTrigger trigger;
            public SafeEnum<AnimationTrigger> triggerSafe;
            public List<Vector2> points;
        }

        [SerializeField] private List<PolygonSavedState> states;

        private PolygonCollider2D _polyCollider;
        private Dictionary<AnimationTrigger, PolygonSavedState> _stateDict;

        private void Awake()
        {
            _polyCollider = GetComponent<PolygonCollider2D>();
            _stateDict = new Dictionary<AnimationTrigger, PolygonSavedState>();

            BakeDict();
        }

        private void BakeDict()
        {
            _stateDict.Clear();
            foreach (var state in states)
            {
                _stateDict[state.trigger] = state;
            }
        }

#if UNITY_EDITOR
        [ContextMenu("Capture actual polygon state")]
        private void CaptureCurrentPolygon()
        {
            PolygonCollider2D polyCollider = GetComponent<PolygonCollider2D>();

            PolygonSavedState newState = new PolygonSavedState
            {
                trigger = AnimationTrigger.ANIMATION_TRIGGER_ZERO,
                triggerSafe = new SafeEnum<AnimationTrigger>(AnimationTrigger.ANIMATION_TRIGGER_ZERO),
                points = new(polyCollider.GetPath(0))
            };

            if(states == null)
            {
                states = new List<PolygonSavedState>();
            }

            states.Add(newState);

            EditorUtility.SetDirty(this);
            EditorUtility.SetDirty(gameObject);
        }
#endif

        public void ApplyState(AnimationTrigger trigger)
        {
            if (_stateDict.TryGetValue(trigger, out PolygonSavedState state))
            {
                _polyCollider.pathCount = 1;
                _polyCollider.SetPath(0, state.points);
            }
        }
    }
}