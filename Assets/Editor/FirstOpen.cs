using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public static class FirstOpen
{
    const string Path = "Assets/Airfield.unity";
    [InitializeOnLoadMethod]
    static void Schedule() => EditorApplication.delayCall += Open;

    static void Open()
    {
        if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += Open;
            return;
        }
        if (string.IsNullOrEmpty(SceneManager.GetActiveScene().path))
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Path);
        var scene = SceneManager.GetActiveScene();
        if (scene.isDirty || SceneManager.sceneCount != 1) return;
        if (scene.path != Path)
        {
            if (!string.IsNullOrEmpty(scene.path)) return;
            scene = EditorSceneManager.OpenScene(Path);
        }
        var seed = Object.FindFirstObjectByType<FlightScene>();
        if (!seed || !AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Resources/Controls.inputactions")) return;
        if (!AssetDatabase.IsValidFolder("Assets/Finish"))
            AssetDatabase.CreateFolder("Assets","Finish");
        seed.Assemble();
        var plane = Object.FindFirstObjectByType<PlaneController>();
        if (!plane) return;
        Object.DestroyImmediate(seed.gameObject);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene,Path);
        Selection.activeGameObject = plane.gameObject;
        if (SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.FrameSelected();
    }
}
