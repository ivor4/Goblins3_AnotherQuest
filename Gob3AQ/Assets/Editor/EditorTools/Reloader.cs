using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class Reloader
{
    private const string PendingSceneReloadKey = "ForceReloadUtility_PendingSceneReload";

    [MenuItem("Tools/Debug/Reload Scene and Domain")]
    public static void ReloadSceneAndDomain()
    {
        if (EditorApplication.isPlaying)
        {
            var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            UnityEngine.SceneManagement.SceneManager.LoadScene(active.buildIndex);
            return;
        }

        // 1. Guardar cambios pendientes si procede y recargar setup de escenas
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        var setup = EditorSceneManager.GetSceneManagerSetup();
        EditorSceneManager.RestoreSceneManagerSetup(setup);

        // 2. Marcar que tras el Domain Reload debemos re-aplicar algo si hiciera falta
        SessionState.SetBool(PendingSceneReloadKey, true);

        // 3. Forzar Domain Reload
        EditorUtility.RequestScriptReload();
    }

    [InitializeOnLoadMethod]
    private static void OnAfterDomainReload()
    {
        if (!SessionState.GetBool(PendingSceneReloadKey, false))
            return;

        SessionState.EraseBool(PendingSceneReloadKey);
        Debug.Log("Domain Reload completado.");
    }
}
