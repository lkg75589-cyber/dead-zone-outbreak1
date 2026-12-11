#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class PrototypeSceneBuilder
{
    private const string SceneFolder = "Assets/Scenes";
    private const string PrefabFolder = "Assets/Prefabs";
    private const string MainMenuPath = SceneFolder + "/MainMenu.unity";
    private const string OutbreakPath = SceneFolder + "/Outbreak.unity";
    private const string InfectedPrefabPath = PrefabFolder + "/Infected.prefab";

    [MenuItem("DEAD ZONE/Build Prototype Scenes")]
    public static void BuildPrototypeScenes()
    {
        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Editor");

        GameObject infectedPrefab = BuildInfectedPrefab();
        BuildMainMenuScene();
        BuildOutbreakScene(infectedPrefab);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuPath, true),
            new EditorBuildSettingsScene(OutbreakPath, true)
        };

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.deadzone.outbreak");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        if (!Application.isBatchMode)
        {
            EditorUtility.DisplayDialog(
                "DEAD ZONE: OUTBREAK",
                "Prototype scenes and infected prefab have been generated. Open the Outbreak scene and press Play to test in the Editor.",
                "OK");
        }
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, child);
    }

    private static GameObject BuildInfectedPrefab()
    {
        GameObject infected = new GameObject("Infected");
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(infected.transform, false);
        body.transform.localPosition = new Vector3(0f, 1f, 0f);
        body.transform.localScale = new Vector3(0.9f, 1f, 0.9f);

        Renderer renderer = body.GetComponent<Renderer>();
        renderer.material.color = new Color(0.28f, 0.38f, 0.30f);

        NavMeshAgent agent = infected.AddComponent<NavMeshAgent>();
        agent.speed = 2.2f;
        agent.angularSpeed = 240f;
        agent.acceleration = 8f;
        agent.radius = 0.45f;
        agent.height = 2f;
        agent.baseOffset = 0f;
        agent.stoppingDistance = 1.2f;
        infected.AddComponent<InfectedChaser>();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(infected, InfectedPrefabPath);
        Object.DestroyImmediate(infected);
        return saved;
    }

    private static void BuildMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "MainMenu";

        CreateCamera(new Vector3(0f, 2f, -8f), Quaternion.identity);
        CreateLight();

        Canvas canvas = CreateCanvas();
        GameObject menu = CreatePanel("MainMenuPanel", canvas.transform, new Color(0.035f, 0.055f, 0.07f, 0.97f));
        Stretch(menu.GetComponent<RectTransform>(), new Vector2(0.12f, 0.08f), new Vector2(0.88f, 0.92f));
        GameObject settings = CreatePanel("SettingsPanel", canvas.transform, new Color(0.035f, 0.055f, 0.07f, 0.98f));
        Stretch(settings.GetComponent<RectTransform>(), new Vector2(0.18f, 0.12f), new Vector2(0.82f, 0.88f));

        GameObject systems = new GameObject("GameFlow");
        GameFlowManager flow = systems.AddComponent<GameFlowManager>();
        SettingsController settingsController = systems.AddComponent<SettingsController>();

        CreateText("Title", menu.transform, "DEAD ZONE", 48, new Vector2(0f, -70f), new Vector2(700f, 90f), TextAnchor.MiddleCenter);
        CreateText("Subtitle", menu.transform, "OUTBREAK  |  SURVIVE THE DISTRICT", 18, new Vector2(0f, -145f), new Vector2(700f, 45f), TextAnchor.MiddleCenter);

        BuildButton(menu.transform, "ContinueButton", "CONTINUE", new Vector2(0f, -225f), new Vector2(330f, 58f), flow.StartGame);
        BuildButton(menu.transform, "NewRunButton", "NEW RUN", new Vector2(0f, -300f), new Vector2(330f, 58f), flow.StartNewGame);
        BuildButton(menu.transform, "SettingsButton", "SETTINGS", new Vector2(0f, -375f), new Vector2(330f, 58f), flow.ShowSettings);
        BuildButton(menu.transform, "ExitButton", "EXIT", new Vector2(0f, -450f), new Vector2(330f, 58f), flow.QuitGame);

        CreateText("SettingsTitle", settings.transform, "SETTINGS", 34, new Vector2(0f, -55f), new Vector2(600f, 65f), TextAnchor.MiddleCenter);
        Slider volume = BuildSlider(settings.transform, "MasterVolume", "MASTER VOLUME", new Vector2(0f, -175f), 0f, 1f, 0.8f);
        Slider sensitivity = BuildSlider(settings.transform, "LookSensitivity", "LOOK SENSITIVITY", new Vector2(0f, -285f), 0.2f, 3f, 1f);
        CreateText("QualityLabel", settings.transform, "GRAPHICS QUALITY", 16, new Vector2(0f, -350f), new Vector2(420f, 30f), TextAnchor.MiddleCenter);
        BuildButton(settings.transform, "LowQualityButton", "LOW", new Vector2(-145f, -380f), new Vector2(120f, 42f), settingsController.SetLowQuality);
        BuildButton(settings.transform, "MediumQualityButton", "MEDIUM", new Vector2(0f, -380f), new Vector2(120f, 42f), settingsController.SetMediumQuality);
        BuildButton(settings.transform, "HighQualityButton", "HIGH", new Vector2(145f, -380f), new Vector2(120f, 42f), settingsController.SetHighQuality);
        BuildButton(settings.transform, "SettingsBackButton", "BACK", new Vector2(0f, -450f), new Vector2(240f, 48f), flow.BackFromSettings);

        SetObject(flow, "mainMenuPanel", menu);
        SetObject(flow, "settingsPanel", settings);
        SetObject(settingsController, "masterVolumeSlider", volume);
        SetObject(settingsController, "lookSensitivitySlider", sensitivity);
        settings.SetActive(false);

        EditorSceneManager.SaveScene(scene, MainMenuPath);
    }

    private static void BuildOutbreakScene(GameObject infectedPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Outbreak";

        CreateLight();
        CreateSolid("Ground", new Vector3(0f, -0.5f, 0f), new Vector3(42f, 1f, 42f), new Color(0.23f, 0.25f, 0.22f));

        CreateSolid("DistrictProp_A", new Vector3(-18f, 1f, -5f), new Vector3(2f, 2f, 2f), new Color(0.30f, 0.32f, 0.31f));
        CreateSolid("DistrictProp_B", new Vector3(18f, 1f, 6f), new Vector3(2f, 2f, 2f), new Color(0.30f, 0.32f, 0.31f));

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 0f, -2f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        Object.DestroyImmediate(player.GetComponent<MeshRenderer>());
        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.38f;
        characterController.center = new Vector3(0f, 1f, 0f);

        GameObject cameraObject = new GameObject("PlayerCamera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 1.62f, 0f);
        Camera playerCamera = cameraObject.AddComponent<Camera>();
        playerCamera.fieldOfView = 76f;
        cameraObject.AddComponent<AudioListener>();

        PlayerMotor motor = player.AddComponent<PlayerMotor>();
        SetObject(motor, "cameraPivot", cameraObject.transform);
        PlayerHealth playerHealth = player.AddComponent<PlayerHealth>();
        ResourceInventory playerInventory = player.AddComponent<ResourceInventory>();
        RunSaveSystem saveSystem = player.AddComponent<RunSaveSystem>();
        SetObject(saveSystem, "playerRoot", player.transform);
        SetObject(saveSystem, "playerHealth", playerHealth);
        SetObject(saveSystem, "inventory", playerInventory);

        GameObject flowObject = new GameObject("GameFlow");
        GameFlowManager flow = flowObject.AddComponent<GameFlowManager>();

        Canvas canvas = CreateCanvas();
        GameObject hud = new GameObject("HudRoot", typeof(RectTransform));
        hud.transform.SetParent(canvas.transform, false);
        Stretch(hud.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);
        CreateTouchSurface(hud.transform, "MoveTouchSurface", MobileTouchSurface.SurfaceMode.MoveJoystick,
            new Vector2(0f, 0f), new Vector2(0.48f, 1f));
        CreateTouchSurface(hud.transform, "LookTouchSurface", MobileTouchSurface.SurfaceMode.LookDrag,
            new Vector2(0.52f, 0f), new Vector2(1f, 1f));

        Text objectiveText = CreateText("ObjectiveText", hud.transform,
            "OBJECTIVE: collect supplies and reach extraction.", 20,
            new Vector2(36f, -28f), new Vector2(850f, 62f), TextAnchor.UpperLeft);
        Text inventoryText = CreateText("InventoryText", hud.transform,
            "SCRAP 0   FOOD 0   MED 0", 18,
            new Vector2(36f, -92f), new Vector2(600f, 45f), TextAnchor.UpperLeft);
        Text healthText = CreateText("HealthText", hud.transform,
            "HEALTH 100 / 100", 18,
            new Vector2(700f, -28f), new Vector2(360f, 45f), TextAnchor.UpperRight);
        HealthReadout healthReadout = hud.AddComponent<HealthReadout>();
        SetObject(healthReadout, "playerHealth", player.GetComponent<PlayerHealth>());
        SetObject(healthReadout, "healthLabel", healthText);
        BuildButton(hud.transform, "PauseButton", "PAUSE",
            new Vector2(-105f, -58f), new Vector2(150f, 54f), flow.PauseGame, true);

        GameObject pausePanel = CreatePanel("PausePanel", canvas.transform, new Color(0.02f, 0.035f, 0.05f, 0.96f));
        Stretch(pausePanel.GetComponent<RectTransform>(), new Vector2(0.2f, 0.12f), new Vector2(0.8f, 0.88f));
        CreateText("PauseTitle", pausePanel.transform, "PAUSED", 36, new Vector2(0f, -55f), new Vector2(560f, 70f), TextAnchor.MiddleCenter);
        BuildButton(pausePanel.transform, "ResumeButton", "RESUME", new Vector2(0f, -155f), new Vector2(300f, 58f), flow.ResumeGame);
        BuildButton(pausePanel.transform, "PauseSettingsButton", "SETTINGS", new Vector2(0f, -230f), new Vector2(300f, 58f), flow.ShowSettings);
        BuildButton(pausePanel.transform, "RestartButton", "RESTART", new Vector2(0f, -305f), new Vector2(300f, 58f), flow.RestartLevel);
        BuildButton(pausePanel.transform, "MainMenuButton", "MAIN MENU", new Vector2(0f, -380f), new Vector2(300f, 58f), flow.ReturnToMainMenu);

        GameObject settingsPanel = CreatePanel("SettingsPanel", canvas.transform, new Color(0.02f, 0.035f, 0.05f, 0.98f));
        Stretch(settingsPanel.GetComponent<RectTransform>(), new Vector2(0.2f, 0.12f), new Vector2(0.8f, 0.88f));
        CreateText("GameplaySettingsTitle", settingsPanel.transform, "SETTINGS", 34, new Vector2(0f, -55f), new Vector2(560f, 65f), TextAnchor.MiddleCenter);
        Slider gameVolume = BuildSlider(settingsPanel.transform, "MasterVolume", "MASTER VOLUME", new Vector2(0f, -175f), 0f, 1f, 0.8f);
        Slider gameSensitivity = BuildSlider(settingsPanel.transform, "LookSensitivity", "LOOK SENSITIVITY", new Vector2(0f, -285f), 0.2f, 3f, 1f);
        SettingsController settingsController = flowObject.AddComponent<SettingsController>();
        CreateText("GameplayQualityLabel", settingsPanel.transform, "GRAPHICS QUALITY", 16, new Vector2(0f, -350f), new Vector2(420f, 30f), TextAnchor.MiddleCenter);
        BuildButton(settingsPanel.transform, "LowQualityButton", "LOW", new Vector2(-145f, -380f), new Vector2(120f, 42f), settingsController.SetLowQuality);
        BuildButton(settingsPanel.transform, "MediumQualityButton", "MEDIUM", new Vector2(0f, -380f), new Vector2(120f, 42f), settingsController.SetMediumQuality);
        BuildButton(settingsPanel.transform, "HighQualityButton", "HIGH", new Vector2(145f, -380f), new Vector2(120f, 42f), settingsController.SetHighQuality);
        BuildButton(settingsPanel.transform, "SettingsBackButton", "BACK", new Vector2(0f, -450f), new Vector2(240f, 48f), flow.BackFromSettings);
        SetObject(settingsController, "masterVolumeSlider", gameVolume);
        SetObject(settingsController, "lookSensitivitySlider", gameSensitivity);

        GameObject gameOverPanel = CreatePanel("GameOverPanel", canvas.transform, new Color(0.10f, 0.025f, 0.025f, 0.97f));
        Stretch(gameOverPanel.GetComponent<RectTransform>(), new Vector2(0.2f, 0.12f), new Vector2(0.8f, 0.88f));
        CreateText("GameOverTitle", gameOverPanel.transform, "RUN OVER", 42, new Vector2(0f, -85f), new Vector2(600f, 80f), TextAnchor.MiddleCenter);
        BuildButton(gameOverPanel.transform, "GameOverRestart", "TRY AGAIN", new Vector2(0f, -220f), new Vector2(300f, 60f), flow.RestartLevel);
        BuildButton(gameOverPanel.transform, "GameOverMenu", "MAIN MENU", new Vector2(0f, -305f), new Vector2(300f, 60f), flow.ReturnToMainMenu);

        GameObject victoryPanel = CreatePanel("VictoryPanel", canvas.transform, new Color(0.02f, 0.10f, 0.075f, 0.97f));
        Stretch(victoryPanel.GetComponent<RectTransform>(), new Vector2(0.2f, 0.12f), new Vector2(0.8f, 0.88f));
        CreateText("VictoryTitle", victoryPanel.transform, "EXTRACTION COMPLETE", 36, new Vector2(0f, -100f), new Vector2(650f, 80f), TextAnchor.MiddleCenter);
        BuildButton(victoryPanel.transform, "VictoryMenu", "MAIN MENU", new Vector2(0f, -250f), new Vector2(300f, 60f), flow.ReturnToMainMenu);

        SetObject(flow, "settingsPanel", settingsPanel);
        SetObject(flow, "pausePanel", pausePanel);
        SetObject(flow, "gameOverPanel", gameOverPanel);
        SetObject(flow, "victoryPanel", victoryPanel);
        SetObject(flow, "hudRoot", hud);

        GameObject extraction = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        extraction.name = "ExtractionZone";
        extraction.transform.position = new Vector3(0f, 0.2f, 17f);
        extraction.transform.localScale = new Vector3(3f, 0.2f, 3f);
        extraction.GetComponent<Collider>().isTrigger = true;
        extraction.GetComponent<Renderer>().material.color = new Color(0.2f, 0.65f, 0.48f);
        MissionController mission = extraction.AddComponent<MissionController>();
        SetObject(mission, "inventory", player.GetComponent<ResourceInventory>());
        SetObject(mission, "gameFlow", flow);
        SetObject(mission, "objectiveLabel", objectiveText);
        SetObject(mission, "inventoryLabel", inventoryText);
        SetInt(mission, "requiredScrap", 3);
        SetInt(mission, "requiredMedicine", 1);

        GameObject supplyLoader = new GameObject("SupplyManifestLoader");
        supplyLoader.AddComponent<SupplyManifestLoader>();

        Transform[] spawnPoints =
        {
            CreateSpawnPoint("Spawn_A", new Vector3(-16f, 0f, -14f)),
            CreateSpawnPoint("Spawn_B", new Vector3(16f, 0f, -12f)),
            CreateSpawnPoint("Spawn_C", new Vector3(-17f, 0f, 14f)),
            CreateSpawnPoint("Spawn_D", new Vector3(16f, 0f, 14f))
        };
        GameObject waveObject = new GameObject("InfectedWaveDirector");
        InfectedWaveDirector director = waveObject.AddComponent<InfectedWaveDirector>();
        SetObject(director, "infectedPrefab", infectedPrefab);
        SetObjectArray(director, "spawnPoints", spawnPoints);
        SetObject(director, "playerTarget", player.transform);
        SetInt(director, "totalToSpawn", 5);
        SetFloat(director, "spawnInterval", 5f);

        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);

        EditorSceneManager.SaveScene(scene, OutbreakPath);
    }

    private static Transform CreateSpawnPoint(string name, Vector3 position)
    {
        GameObject point = new GameObject(name);
        point.transform.position = position;
        return point.transform;
    }

    private static void CreateCamera(Vector3 position, Quaternion rotation)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = position;
        cameraObject.transform.rotation = rotation;
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
    }

    private static void CreateLight()
    {
        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        lightObject.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
    }

    private static GameObject CreateSolid(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject solid = GameObject.CreatePrimitive(PrimitiveType.Cube);
        solid.name = name;
        solid.transform.position = position;
        solid.transform.localScale = scale;
        solid.GetComponent<Renderer>().material.color = color;
        solid.isStatic = true;
        return solid;
    }

    private static Canvas CreateCanvas()
    {
        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        return canvas;
    }

    private static GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        Image image = panel.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return panel;
    }

    private static Text CreateText(string name, Transform parent, string value, int fontSize, Vector2 position, Vector2 size, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = new Color(0.91f, 0.94f, 0.91f);
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static Button BuildButton(Transform parent, string name, string label, Vector2 position, Vector2 size, UnityAction action, bool alignRight = false)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = alignRight ? new Vector2(1f, 1f) : new Vector2(0.5f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.16f, 0.27f, 0.29f, 0.98f);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        UnityEventTools.AddPersistentListener(button.onClick, action);

        Text buttonLabel = CreateText("Label", buttonObject.transform, label, 19, Vector2.zero, size, TextAnchor.MiddleCenter);
        buttonLabel.rectTransform.anchorMin = Vector2.zero;
        buttonLabel.rectTransform.anchorMax = Vector2.one;
        buttonLabel.rectTransform.offsetMin = Vector2.zero;
        buttonLabel.rectTransform.offsetMax = Vector2.zero;
        return button;
    }

    private static Slider BuildSlider(Transform parent, string name, string label, Vector2 position, float min, float max, float value)
    {
        CreateText(name + "Label", parent, label, 18, new Vector2(position.x, position.y), new Vector2(480f, 34f), TextAnchor.MiddleCenter);

        GameObject sliderObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Slider));
        sliderObject.transform.SetParent(parent, false);
        RectTransform rect = sliderObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(position.x, position.y - 42f);
        rect.sizeDelta = new Vector2(480f, 26f);

        Image background = sliderObject.GetComponent<Image>();
        background.color = new Color(0.12f, 0.16f, 0.18f, 1f);

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        handle.transform.SetParent(sliderObject.transform, false);
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(28f, 34f);
        Image handleImage = handle.GetComponent<Image>();
        handleImage.color = new Color(0.35f, 0.72f, 0.62f, 1f);

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = value;
        slider.targetGraphic = handleImage;
        slider.handleRect = handleRect;
        return slider;
    }

    private static void CreateTouchSurface(Transform parent, string name, MobileTouchSurface.SurfaceMode mode, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject surface = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(MobileTouchSurface));
        surface.transform.SetParent(parent, false);
        RectTransform rect = surface.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = surface.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.015f);
        image.raycastTarget = true;

        SerializedObject serialized = new SerializedObject(surface.GetComponent<MobileTouchSurface>());
        serialized.FindProperty("mode").enumValueIndex = (int)mode;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetObject(Object target, string propertyName, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property != null)
        {
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void SetInt(Object target, string propertyName, int value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property != null)
        {
            property.intValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void SetFloat(Object target, string propertyName, float value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property != null)
        {
            property.floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void SetObjectArray(Object target, string propertyName, Object[] values)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null || !property.isArray)
            return;

        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
