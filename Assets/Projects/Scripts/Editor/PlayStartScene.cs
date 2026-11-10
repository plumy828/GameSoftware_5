#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class PlayFromStartScene
{
    private const string StartScenePath =
        "Assets/Projects/Scenes/Start.unity";

    static PlayFromStartScene()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            if (SceneManager.GetActiveScene().path != StartScenePath)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

                EditorSceneManager.OpenScene(StartScenePath);
            }
        }
    }
}
#endif