using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using HyperRunner3D.Camera;
using HyperRunner3D.Core;
using HyperRunner3D.Player;
using HyperRunner3D.UI;
using HyperRunner3D.World;

namespace HyperRunner3D.EditorTools
{
    /// <summary>
    /// One-click setup wizard to generate Tags, Layers, Materials, Prefabs,
    /// Scene hierarchy, and UI Canvas for HyperRunner3D.
    /// </summary>
    public static class HyperRunnerSetupWizard
    {
        [MenuItem("HyperRunner3D/Auto Setup Playable Scene")]
        public static void SetupPlayableScene()
        {
            EnsureFolders();
            EnsureTagsAndLayers();

            // Create Materials
            Material groundMat = CreateMaterial("GroundMat", new Color(0.18f, 0.2f, 0.25f));
            Material laneMat = CreateMaterial("LaneMat", new Color(0.9f, 0.9f, 0.9f));
            Material playerMat = CreateMaterial("PlayerMat", new Color(0.15f, 0.65f, 0.95f));
            Material obstacleLowMat = CreateMaterial("ObstacleLowMat", new Color(0.9f, 0.22f, 0.22f));
            Material obstacleHighMat = CreateMaterial("ObstacleHighMat", new Color(0.95f, 0.45f, 0.1f));
            Material coinMat = CreateMaterial("CoinMat", new Color(1f, 0.82f, 0.1f));
            Material magnetMat = CreateMaterial("MagnetMat", new Color(0.7f, 0.25f, 0.95f));
            Material shieldMat = CreateMaterial("ShieldMat", new Color(0.1f, 0.9f, 0.75f));

            // Create Prefabs
            GameObject tilePrefab = CreateGroundTilePrefab(groundMat, laneMat);
            GameObject obsLowPrefab = CreateObstaclePrefab("ObstacleLow", new Vector3(2.2f, 1.2f, 1.2f), obstacleLowMat);
            GameObject obsHighPrefab = CreateObstaclePrefab("ObstacleHigh", new Vector3(2.4f, 1.2f, 1.0f), obstacleHighMat);
            GameObject coinPrefab = CreateCollectiblePrefab("Coin", "Coin", PrimitiveType.Cylinder, new Vector3(0.75f, 0.1f, 0.75f), new Vector3(90f, 0f, 0f), coinMat, true);
            GameObject magnetPrefab = CreateCollectiblePrefab("MagnetPowerUp", "Magnet", PrimitiveType.Sphere, new Vector3(0.9f, 0.9f, 0.9f), Vector3.zero, magnetMat, false);
            GameObject shieldPrefab = CreateCollectiblePrefab("ShieldPowerUp", "Shield", PrimitiveType.Cube, new Vector3(0.85f, 0.85f, 0.85f), new Vector3(45f, 45f, 0f), shieldMat, false);

            // Create New Clean Scene or Clear Current Scene objects (except Light/Camera)
            var activeScene = EditorSceneManager.GetActiveScene();
            foreach (var root in activeScene.GetRootGameObjects())
            {
                if (root.GetComponent<Light>() == null && root.GetComponent<UnityEngine.Camera>() == null)
                {
                    Object.DestroyImmediate(root);
                }
            }

            // Ensure Directional Light
            if (Object.FindFirstObjectByType<Light>() == null)
            {
                var lightGo = new GameObject("Directional Light");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }

            // Setup Player
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Cube);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 0.6f, 2f);
            player.GetComponent<Renderer>().sharedMaterial = playerMat;
            var rb = player.AddComponent<Rigidbody>();
            rb.freezeRotation = true;
            var pc = player.AddComponent<PlayerController>();

            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(player.transform);
            groundCheck.transform.localPosition = new Vector3(0f, -0.52f, 0f);

            var pcSO = new SerializedObject(pc);
            pcSO.FindProperty("groundLayer").intValue = 1 << LayerMask.NameToLayer("Ground");
            pcSO.FindProperty("groundCheck").objectReferenceValue = groundCheck.transform;
            pcSO.ApplyModifiedPropertiesWithoutUndo();

            // Setup Main Camera
            UnityEngine.Camera mainCam = UnityEngine.Camera.main;
            if (mainCam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                mainCam = camGo.AddComponent<UnityEngine.Camera>();
                camGo.AddComponent<AudioListener>();
            }
            mainCam.transform.position = new Vector3(0f, 5.5f, -6f);
            mainCam.transform.rotation = Quaternion.Euler(18f, 0f, 0f);
            var camFollow = mainCam.GetComponent<CameraFollow>() ?? mainCam.gameObject.AddComponent<CameraFollow>();
            var camSO = new SerializedObject(camFollow);
            camSO.FindProperty("target").objectReferenceValue = player.transform;
            camSO.ApplyModifiedPropertiesWithoutUndo();

            // Setup GameManager & AudioManager
            var gmGo = new GameObject("GameManager");
            gmGo.AddComponent<GameManager>();
            gmGo.AddComponent<AudioManager>();

            // Setup Pools
            var poolsRoot = new GameObject("Pools");
            ObjectPool tilePool = CreatePool("TilePool", tilePrefab, 8, poolsRoot.transform);
            ObjectPool obsLowPool = CreatePool("ObstacleLowPool", obsLowPrefab, 10, poolsRoot.transform);
            ObjectPool obsHighPool = CreatePool("ObstacleHighPool", obsHighPrefab, 10, poolsRoot.transform);
            ObjectPool coinPool = CreatePool("CoinPool", coinPrefab, 24, poolsRoot.transform);
            ObjectPool magnetPool = CreatePool("MagnetPool", magnetPrefab, 4, poolsRoot.transform);
            ObjectPool shieldPool = CreatePool("ShieldPool", shieldPrefab, 4, poolsRoot.transform);

            // Setup TrackManager
            var tmGo = new GameObject("TrackManager");
            var tm = tmGo.AddComponent<TrackManager>();
            var tmSO = new SerializedObject(tm);
            tmSO.FindProperty("player").objectReferenceValue = player.transform;
            tmSO.FindProperty("tilePool").objectReferenceValue = tilePool;
            tmSO.FindProperty("obstacleLowPool").objectReferenceValue = obsLowPool;
            tmSO.FindProperty("obstacleHighPool").objectReferenceValue = obsHighPool;
            tmSO.FindProperty("coinPool").objectReferenceValue = coinPool;
            tmSO.FindProperty("magnetPool").objectReferenceValue = magnetPool;
            tmSO.FindProperty("shieldPool").objectReferenceValue = shieldPool;
            tmSO.ApplyModifiedPropertiesWithoutUndo();

            // Setup Canvas & EventSystem
            SetupUI();

            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorUtility.DisplayDialog("HyperRunner3D", "Setup complete! Press Play to test the game.\nControls: A/D or Left/Right (Move), W/Space (Jump), S/Down (Slide/Fast-Fall), Esc/P (Pause).", "Awesome!");
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        private static void EnsureTagsAndLayers()
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");
            string[] neededTags = { "Obstacle", "Coin", "Magnet", "Shield" };

            foreach (string t in neededTags)
            {
                bool found = false;
                for (int i = 0; i < tagsProp.arraySize; i++)
                {
                    if (tagsProp.GetArrayElementAtIndex(i).stringValue == t) { found = true; break; }
                }
                if (!found)
                {
                    tagsProp.InsertArrayElementAtIndex(0);
                    tagsProp.GetArrayElementAtIndex(0).stringValue = t;
                }
            }

            SerializedProperty layersProp = tagManager.FindProperty("layers");
            bool groundFound = false;
            for (int i = 0; i < layersProp.arraySize; i++)
            {
                if (layersProp.GetArrayElementAtIndex(i).stringValue == "Ground") { groundFound = true; break; }
            }
            if (!groundFound)
            {
                for (int i = 8; i < layersProp.arraySize; i++)
                {
                    if (string.IsNullOrEmpty(layersProp.GetArrayElementAtIndex(i).stringValue))
                    {
                        layersProp.GetArrayElementAtIndex(i).stringValue = "Ground";
                        break;
                    }
                }
            }

            tagManager.ApplyModifiedProperties();
        }

        private static Material CreateMaterial(string name, Color color)
        {
            string path = $"Assets/Materials/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject CreateGroundTilePrefab(Material groundMat, Material laneMat)
        {
            var root = new GameObject("GroundTile");
            int groundLayer = LayerMask.NameToLayer("Ground");
            root.layer = groundLayer;

            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.layer = groundLayer;
            road.transform.SetParent(root.transform);
            road.transform.localPosition = new Vector3(0f, -0.5f, 10f);
            road.transform.localScale = new Vector3(10f, 1f, 20f);
            road.GetComponent<Renderer>().sharedMaterial = groundMat;

            // 2 lane divider lines
            foreach (float x in new[] { -1.5f, 1.5f })
            {
                var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
                line.name = "LaneLine";
                line.transform.SetParent(root.transform);
                line.transform.localPosition = new Vector3(x, 0.01f, 10f);
                line.transform.localScale = new Vector3(0.12f, 0.02f, 20f);
                Object.DestroyImmediate(line.GetComponent<BoxCollider>());
                line.GetComponent<Renderer>().sharedMaterial = laneMat;
            }

            string path = "Assets/Prefabs/GroundTile.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateObstaclePrefab(string name, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.tag = "Obstacle";
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;

            string path = $"Assets/Prefabs/{name}.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateCollectiblePrefab(string name, string tag, PrimitiveType type, Vector3 scale, Vector3 rot, Material mat, bool affectedByMagnet)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.tag = tag;
            go.transform.localScale = scale;
            go.transform.rotation = Quaternion.Euler(rot);
            go.GetComponent<Collider>().isTrigger = true;
            go.GetComponent<Renderer>().sharedMaterial = mat;

            var rotator = go.AddComponent<CoinRotator>();
            var so = new SerializedObject(rotator);
            so.FindProperty("affectedByMagnet").boolValue = affectedByMagnet;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"Assets/Prefabs/{name}.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static ObjectPool CreatePool(string name, GameObject prefab, int size, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            var pool = go.AddComponent<ObjectPool>();
            var so = new SerializedObject(pool);
            so.FindProperty("prefab").objectReferenceValue = prefab;
            so.FindProperty("initialSize").intValue = size;
            so.ApplyModifiedPropertiesWithoutUndo();
            return pool;
        }

        private static void SetupUI()
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<InputSystemUIInputModule>();
            }

            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            canvasGo.AddComponent<GraphicRaycaster>();
            var uiManager = canvasGo.AddComponent<UIManager>();

            // Panels
            GameObject menuPanel = CreatePanel("MenuPanel", canvasGo.transform, new Color(0f, 0f, 0f, 0.45f));
            CreateText("TitleText", menuPanel.transform, "HYPER RUNNER 3D", 68, new Vector2(0, 220), Color.white);
            CreateText("ControlsHint", menuPanel.transform, "A/D: Move  |  W/Space: Jump  |  S: Slide", 32, new Vector2(0, 120), Color.yellow);
            Button playBtn = CreateButton("PlayButton", menuPanel.transform, "PLAY", new Vector2(0, -40), new Vector2(320, 100), new Color(0.15f, 0.7f, 0.3f));
            UnityEventTools.AddPersistentListener(playBtn.onClick, uiManager.OnPlayButtonClicked);

            GameObject hudPanel = CreatePanel("HudPanel", canvasGo.transform, new Color(0f, 0f, 0f, 0f));
            Text scoreText = CreateText("ScoreText", hudPanel.transform, "Score: 0", 42, new Vector2(-300, 860), Color.white);
            Text coinsText = CreateText("CoinsText", hudPanel.transform, "Coins: 0", 42, new Vector2(0, 860), Color.yellow);
            Text speedText = CreateText("SpeedText", hudPanel.transform, "Speed: 1.0x", 36, new Vector2(-300, 790), Color.cyan);
            Text powerUpText = CreateText("PowerUpText", hudPanel.transform, "", 38, new Vector2(0, 720), new Color(0.4f, 1f, 0.85f));
            Button pauseBtn = CreateButton("PauseButton", hudPanel.transform, "II", new Vector2(430, 860), new Vector2(100, 100), new Color(0.2f, 0.2f, 0.2f, 0.8f));
            UnityEventTools.AddPersistentListener(pauseBtn.onClick, uiManager.OnPauseButtonClicked);

            GameObject pausePanel = CreatePanel("PausePanel", canvasGo.transform, new Color(0f, 0f, 0f, 0.65f));
            CreateText("PauseTitle", pausePanel.transform, "PAUSED", 64, new Vector2(0, 160), Color.white);
            Button resumeBtn = CreateButton("ResumeButton", pausePanel.transform, "RESUME", new Vector2(0, 0), new Vector2(320, 90), new Color(0.15f, 0.6f, 0.9f));
            UnityEventTools.AddPersistentListener(resumeBtn.onClick, uiManager.OnPauseButtonClicked);
            Button restartFromPause = CreateButton("RestartBtn", pausePanel.transform, "RESTART", new Vector2(0, -130), new Vector2(320, 90), new Color(0.8f, 0.35f, 0.2f));
            UnityEventTools.AddPersistentListener(restartFromPause.onClick, uiManager.OnRestartButtonClicked);

            GameObject gameOverPanel = CreatePanel("GameOverPanel", canvasGo.transform, new Color(0f, 0f, 0f, 0.75f));
            CreateText("GameOverTitle", gameOverPanel.transform, "GAME OVER", 68, new Vector2(0, 220), new Color(1f, 0.3f, 0.3f));
            Text finalScoreText = CreateText("FinalScoreText", gameOverPanel.transform, "Score: 0", 48, new Vector2(0, 90), Color.white);
            Text highScoreText = CreateText("HighScoreText", gameOverPanel.transform, "Best: 0", 44, new Vector2(0, 10), Color.yellow);
            Button restartBtn = CreateButton("RestartButton", gameOverPanel.transform, "PLAY AGAIN", new Vector2(0, -140), new Vector2(360, 100), new Color(0.15f, 0.7f, 0.3f));
            UnityEventTools.AddPersistentListener(restartBtn.onClick, uiManager.OnRestartButtonClicked);

            var uiSO = new SerializedObject(uiManager);
            uiSO.FindProperty("menuPanel").objectReferenceValue = menuPanel;
            uiSO.FindProperty("hudPanel").objectReferenceValue = hudPanel;
            uiSO.FindProperty("pausePanel").objectReferenceValue = pausePanel;
            uiSO.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
            uiSO.FindProperty("scoreText").objectReferenceValue = scoreText;
            uiSO.FindProperty("coinsText").objectReferenceValue = coinsText;
            uiSO.FindProperty("speedText").objectReferenceValue = speedText;
            uiSO.FindProperty("powerUpText").objectReferenceValue = powerUpText;
            uiSO.FindProperty("finalScoreText").objectReferenceValue = finalScoreText;
            uiSO.FindProperty("highScoreText").objectReferenceValue = highScoreText;
            uiSO.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreatePanel(string name, Transform parent, Color bgColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = bgColor.a > 0.01f;
            return go;
        }

        private static Text CreateText(string name, Transform parent, string content, int fontSize, Vector2 pos, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(900, 120);
            var text = go.AddComponent<Text>();
            text.text = content;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.fontStyle = FontStyle.Bold;
            return text;
        }

        private static Button CreateButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, Color bgColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            var btn = go.AddComponent<Button>();

            CreateText("Text", go.transform, label, 38, Vector2.zero, Color.white);
            return btn;
        }
    }
}
