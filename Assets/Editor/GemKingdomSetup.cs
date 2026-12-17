using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace GemKingdom.EditorTools
{
    /// <summary>
    /// Editor-only helper (anything in a folder called "Editor" is never included in the game).
    ///
    /// - Menu "Gem Kingdom > Rebuild Game Scene" recreates Assets/Scenes/Game.unity.
    /// - When the project is opened, it automatically opens the Game scene.
    /// </summary>
    [InitializeOnLoad]
    public static class GemKingdomSetup
    {
        const string ScenePath = "Assets/Scenes/Game.unity";
        const string PipelineAssetPath = "Assets/Settings/UniversalRP.asset";
        const string OpenedKey = "GemKingdom.SceneOpenedThisSession";

        static GemKingdomSetup()
        {
            EditorApplication.delayCall += OpenGameSceneOnStartup;
        }

        static void OpenGameSceneOnStartup()
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            if (SessionState.GetBool(OpenedKey, false))
                return;
            SessionState.SetBool(OpenedKey, true);

            Scene active = SceneManager.GetActiveScene();
            bool isEmptyUntitledScene = string.IsNullOrEmpty(active.path) && !active.isDirty;
            if (isEmptyUntitledScene && File.Exists(ScenePath))
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Gem Kingdom/Open Game Scene")]
        public static void OpenGameScene()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Gem Kingdom/Rebuild Game Scene")]
        public static void CreateGameScene()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            UseUniversalRenderPipeline();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0, 0, -10);
            var camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 7;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.13f, 0.09f, 0.28f);
            cameraGo.AddComponent<AudioListener>();
            var cameraFitter = cameraGo.AddComponent<CameraFitter>();
            var cameraShake = cameraGo.AddComponent<CameraShake>();

            // URP's 2D renderer lights sprites with 2D lights. One global light at full
            // brightness shows every sprite in its true colours.
            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
            light.color = Color.white;

            // Game objects, one per "system"
            var gameManager = new GameObject("GameManager").AddComponent<GameManager>();

            var boardGo = new GameObject("Board");
            var board = boardGo.AddComponent<BoardManager>();
            var input = boardGo.AddComponent<InputHandler>();

            var ui = new GameObject("GameUI").AddComponent<GameUI>();
            var sound = new GameObject("SoundManager").AddComponent<SoundManager>();
            new GameObject("HitStop").AddComponent<HitStop>(); // finds the board by itself

            // Connect the references (the same as dragging objects into Inspector fields).
            SetReference(gameManager, "board", board);
            SetReference(board, "gameManager", gameManager);
            SetReference(input, "board", board);
            SetReference(ui, "gameManager", gameManager);
            SetReference(ui, "board", board);
            SetReference(cameraFitter, "board", board);
            SetReference(cameraShake, "board", board);
            SetReference(sound, "board", board);
            SetReference(sound, "gameManager", gameManager);

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();

            Debug.Log($"Gem Kingdom: created {ScenePath}. Press Play to start!");
        }

        /// <summary>
        /// Makes the project render with URP (Universal Render Pipeline), Unity's modern
        /// renderer for 2D and mobile, instead of the deprecated Built-In Render Pipeline.
        /// The settings live in Assets/Settings (UniversalRP.asset + Renderer2D.asset).
        /// </summary>
        [MenuItem("Gem Kingdom/Use URP Render Pipeline")]
        public static void UseUniversalRenderPipeline()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(PipelineAssetPath);
            if (pipeline == null)
            {
                Debug.LogError($"Gem Kingdom setup: {PipelineAssetPath} not found.");
                return;
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;

            // Every quality level (Low, Medium, High...) can have its own pipeline; use ours for all.
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }
            QualitySettings.SetQualityLevel(current, false);

            AssetDatabase.SaveAssets();
            Debug.Log("Gem Kingdom: project now uses the Universal Render Pipeline (URP).");
        }

        static void SetReference(Object target, string fieldName, Object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError($"Gem Kingdom setup: field '{fieldName}' not found on {target.GetType().Name}");
                return;
            }
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
