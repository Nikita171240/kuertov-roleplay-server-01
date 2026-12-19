#if UNITY_EDITOR
using KuertovRoleplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KuertovRoleplay.Editor
{
    public static class BuildPrototypeScene
    {
        private const string SceneFolder = "Assets/Scenes";
        private const string ScenePath = SceneFolder + "/MainScene.unity";

        [MenuItem("KUERTOV ROLEPLAY/Build Prototype Scene")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(SceneFolder))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "PrototypeGround";
            ground.transform.localScale = new Vector3(8f, 1f, 8f);
            ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.30f, 0.32f, 0.34f));

            GameObject player = new GameObject("Player");
            player.transform.position = Vector3.zero;
            CharacterController characterController = player.AddComponent<CharacterController>();
            characterController.height = 2f;
            characterController.radius = 0.4f;
            characterController.center = new Vector3(0f, 1f, 0f);

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "TemporaryCharacterVisual";
            visual.transform.SetParent(player.transform, false);
            visual.transform.localPosition = new Vector3(0f, 1f, 0f);
            Object.DestroyImmediate(visual.GetComponent<CapsuleCollider>());
            visual.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.22f, 0.42f, 0.68f));

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 500f;
            cameraObject.AddComponent<AudioListener>();
            ThirdPersonCameraFollow follow = cameraObject.AddComponent<ThirdPersonCameraFollow>();
            SerializedObject followData = new SerializedObject(follow);
            followData.FindProperty("target").objectReferenceValue = player.transform;
            followData.ApplyModifiedPropertiesWithoutUndo();
            cameraObject.transform.position = new Vector3(0f, 3f, -5f);
            cameraObject.transform.LookAt(player.transform.position + Vector3.up * 1.4f);

            ThirdPersonController controller = player.AddComponent<ThirdPersonController>();
            SerializedObject controllerData = new SerializedObject(controller);
            controllerData.FindProperty("cameraTransform").objectReferenceValue = cameraObject.transform;
            controllerData.ApplyModifiedPropertiesWithoutUndo();

            CreateMobileUI(player, controller);

            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("KUERTOV ROLEPLAY", "Prototype scene created at " + ScenePath, "OK");
        }

        private static void CreateMobileUI(GameObject player, ThirdPersonController controller)
        {
            GameObject canvasObject = new GameObject("MobileControlsCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject joystickRoot = MakePanel(canvas.transform, "JoystickBackground",
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(190f, 190f), new Vector2(150f, 150f),
                new Color(0f, 0f, 0f, 0.35f));

            GameObject handle = MakePanel(joystickRoot.transform, "JoystickHandle",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(105f, 105f), Vector2.zero,
                new Color(1f, 1f, 1f, 0.75f));

            VirtualJoystick joystick = joystickRoot.AddComponent<VirtualJoystick>();
            SerializedObject joystickData = new SerializedObject(joystick);
            joystickData.FindProperty("background").objectReferenceValue = joystickRoot.GetComponent<RectTransform>();
            joystickData.FindProperty("handle").objectReferenceValue = handle.GetComponent<RectTransform>();
            joystickData.ApplyModifiedPropertiesWithoutUndo();

            GameObject sprintRoot = MakePanel(canvas.transform, "SprintButton",
                new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(160f, 160f), new Vector2(-160f, 155f),
                new Color(0.12f, 0.48f, 0.22f, 0.88f));

            Text label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.transform.SetParent(sprintRoot.transform, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = Vector2.zero;
            label.rectTransform.offsetMax = Vector2.zero;
            label.text = "БЕГ";
            label.alignment = TextAnchor.MiddleCenter;
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 34;
            label.color = Color.white;
            label.raycastTarget = false;

            SprintHoldButton sprint = sprintRoot.AddComponent<SprintHoldButton>();
            SerializedObject sprintData = new SerializedObject(sprint);
            sprintData.FindProperty("player").objectReferenceValue = controller;
            sprintData.ApplyModifiedPropertiesWithoutUndo();

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem",
                    typeof(EventSystem), typeof(StandaloneInputModule));
            }

            SerializedObject controllerData = new SerializedObject(controller);
            controllerData.FindProperty("mobileJoystick").objectReferenceValue = joystick;
            controllerData.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject MakePanel(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Vector2 anchoredPosition, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;
            Image image = panel.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = true;
            return panel;
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Lit");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (EditorBuildSettingsScene entry in scenes)
                if (entry.path == scenePath)
                    return;
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
#endif
