using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Gob3AQ.EditorTools
{
    public class GizmouseTool : MonoBehaviour
    {
        [SerializeField] private bool featureEnabled = true;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (featureEnabled)
            {
                Event e = Event.current;
                if (e == null) return;

                // Rayo desde la posición del ratón en la ventana Scene hacia la escena
                Ray rayo = HandleUtility.GUIPointToWorldRay(e.mousePosition);
                Vector3 puntoCercano = rayo.origin + rayo.direction * Vector3.Distance(rayo.origin, transform.position);

                GUIStyle newStyle = new GUIStyle();
                newStyle.normal.textColor = Color.white;

                Handles.Label(rayo.origin, $"SortOrder: {-(int)(rayo.origin.y * 1000)}", EditorStyles.textArea);

                // Fuerza repintado al mover el ratón en el editor
                if (e.type == EventType.MouseMove)
                {
                    SceneView.RepaintAll();
                }
            }
        }
#endif
    }
}