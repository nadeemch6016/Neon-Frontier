#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NeonFrontier.EditorTools
{
    public static class NeonFrontierSceneBuilder
    {
        private const string SceneFolder = "Assets/NeonFrontier/Scenes";
        private const string ScenePath = SceneFolder + "/NeonFrontier_3D_Prototype.unity";

        [MenuItem("Neon Frontier/Build 3D Prototype Scene")]
        public static void BuildScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/NeonFrontier"))
            {
                Debug.LogError("Copy the repository's Game/Assets/NeonFrontier folder into your Unity project's Assets folder first.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(SceneFolder))
                AssetDatabase.CreateFolder("Assets/NeonFrontier", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("NEON FRONTIER - 3D Prototype Bootstrap");
            root.AddComponent<PrototypeSceneBootstrap>();

            // Add an editor-visible environment shell; runtime bootstrap builds the drivable test course.
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.055f, 0.075f, 0.11f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.006f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.28f, 0.32f, 0.4f);

            var key = new GameObject("Scene Key Light");
            var light = key.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            key.transform.rotation = Quaternion.Euler(42f, -28f, 0f);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("NEON FRONTIER 3D prototype scene created at " + ScenePath +
                      ". Press Play to spawn the vehicle, road, chase camera and touch controls.");
            EditorUtility.DisplayDialog("NEON FRONTIER", "3D prototype scene created. Open the saved scene and press Play.", "OK");
        }
    }
}
#endif
