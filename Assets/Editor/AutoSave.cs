#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

[InitializeOnLoad]
public static class SceneAutoSaver
{
    static double nextSaveTime;

    static SceneAutoSaver()
    {
        EditorApplication.update += AutoSave;
        nextSaveTime = EditorApplication.timeSinceStartup + 300; // 5 mins
    }

    static void AutoSave()
    {
        if(!InternalEditorUtility.isApplicationActive || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        if (EditorApplication.timeSinceStartup >= nextSaveTime)
        {
            Debug.Log("Auto-saving scene...");
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            nextSaveTime = EditorApplication.timeSinceStartup + 300;
        }
    }
}
#endif