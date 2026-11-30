using System.IO;
using Clearance.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BuildFoundations
{
    private const string ArtDirectory = "Assets/_Project/Art";
    private const string ScenesDirectory = "Assets/_Project/Scenes";
    private const string SquareSpritePath = "Assets/_Project/Art/GreyboxSquare.png";
    private const string InputActionsPath = "Assets/_Project/Data/ClearanceInputActions.inputactions";
    private const string TitleScenePath = "Assets/_Project/Scenes/Title.unity";
    private const string CampusScenePath = "Assets/_Project/Scenes/Campus.unity";
    private const string EndingScenePath = "Assets/_Project/Scenes/Ending.unity";
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    private const string TmpPackagePath = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";

    public static int BuildAll()
    {
        EnsureDirectories();
        EnsureTmpEssentials();
        Sprite squareSprite = EnsureGreyboxSprite();
        InputActionAsset inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);

        BuildPlaceholderScene(TitleScenePath, "LAST DAY CLEARANCE\n(Title Scene Placeholder)");
        BuildPlaceholderScene(EndingScenePath, "ENDING\n(Ending Scene Placeholder)");
        BuildCampusScene(squareSprite, inputActions);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(TitleScenePath, true),
            new EditorBuildSettingsScene(CampusScenePath, true),
            new EditorBuildSettingsScene(EndingScenePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return 0;
    }

    private static void EnsureDirectories()
    {
        Directory.CreateDirectory(ArtDirectory);
        Directory.CreateDirectory(ScenesDirectory);
    }

    private static void EnsureTmpEssentials()
    {
        if (File.Exists(TmpSettingsPath))
        {
            return;
        }

        string fullPackagePath = Path.GetFullPath(TmpPackagePath);
        if (File.Exists(fullPackagePath))
        {
            AssetDatabase.ImportPackage(fullPackagePath, false);
            AssetDatabase.Refresh();
        }
    }

    private static Sprite EnsureGreyboxSprite()
    {
        if (!File.Exists(SquareSpritePath))
        {
            var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            var pixels = new Color32[32 * 32];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = new Color32(255, 255, 255, 255);
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(SquareSpritePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(SquareSpritePath, ImportAssetOptions.ForceUpdate);
        }

        var importer = AssetImporter.GetAtPath(SquareSpritePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(SquareSpritePath);
    }

    private static void BuildPlaceholderScene(string scenePath, string titleText)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.625f;
        camera.backgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();

        CreateEventSystem();

        Canvas canvas = CreateOverlayCanvas("PlaceholderCanvas");
        TMP_Text label = CreateTmpText(
            canvas.transform,
            "TitleLabel",
            titleText,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(500f, 120f),
            20f,
            TextAlignmentOptions.Center);
        label.color = Color.white;

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    private static void BuildCampusScene(Sprite squareSprite, InputActionAsset inputActions)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var sessionObject = new GameObject("GameSession");
        var session = sessionObject.AddComponent<GameSession>();

        CreateEventSystem();

        var geometryRoot = new GameObject("RoomGeometry");
        CreateBox("Floor", geometryRoot.transform, squareSprite, new Vector2(0f, 0f), new Vector2(16f, 10f), new Color(0.17f, 0.19f, 0.23f, 1f), -10, false);
        CreateBox("Room2Floor", geometryRoot.transform, squareSprite, new Vector2(10f, 0f), new Vector2(6f, 10f), new Color(0.20f, 0.22f, 0.27f, 1f), -10, false);
        CreateBox("WallTop", geometryRoot.transform, squareSprite, new Vector2(2f, 5f), new Vector2(22f, 1f), new Color(0.32f, 0.36f, 0.42f, 1f), 0, true);
        CreateBox("WallBottom", geometryRoot.transform, squareSprite, new Vector2(2f, -5f), new Vector2(22f, 1f), new Color(0.32f, 0.36f, 0.42f, 1f), 0, true);
        CreateBox("WallLeft", geometryRoot.transform, squareSprite, new Vector2(-8.5f, 0f), new Vector2(1f, 11f), new Color(0.32f, 0.36f, 0.42f, 1f), 0, true);
        CreateBox("WallRight", geometryRoot.transform, squareSprite, new Vector2(12.5f, 0f), new Vector2(1f, 11f), new Color(0.32f, 0.36f, 0.42f, 1f), 0, true);
        CreateBox("DividerUpper", geometryRoot.transform, squareSprite, new Vector2(2.5f, 3f), new Vector2(1f, 4f), new Color(0.32f, 0.36f, 0.42f, 1f), 0, true);
        CreateBox("DividerLower", geometryRoot.transform, squareSprite, new Vector2(2.5f, -3f), new Vector2(1f, 4f), new Color(0.32f, 0.36f, 0.42f, 1f), 0, true);

        GameObject doorObject = CreateBox("Stamp1Door", geometryRoot.transform, squareSprite, new Vector2(2.5f, 0f), new Vector2(0.9f, 2f), new Color(0.68f, 0.24f, 0.22f, 1f), 2, true);
        var doorCollider = doorObject.GetComponent<BoxCollider2D>();
        var doorRenderer = doorObject.GetComponent<SpriteRenderer>();
        var door = doorObject.AddComponent<DoorInteractable>();
        door.Configure(session, 1, doorCollider, doorRenderer);

        GameObject npcObject = CreateBox("RegistrarNpc", null, squareSprite, new Vector2(-3.5f, 2f), new Vector2(0.9f, 0.9f), new Color(0.92f, 0.70f, 0.03f, 1f), 4, true);
        var npc = npcObject.AddComponent<NpcInteractable>();
        npc.Configure(
            "Ma'am Luz (Placeholder)",
            "Clearance form validated. Here is Stamp 1.",
            "You already have Stamp 1. Head through the door.",
            true,
            0);

        var playerObject = new GameObject("Player");
        playerObject.transform.position = new Vector3(-3.5f, -1.5f, 0f);
        var playerCollider = playerObject.AddComponent<BoxCollider2D>();
        playerCollider.size = new Vector2(0.8f, 0.8f);
        var playerMotor = playerObject.AddComponent<PlayerMotor>();
        playerMotor.Configure(session, inputActions);

        var playerVisual = new GameObject("Visual");
        playerVisual.transform.SetParent(playerObject.transform);
        playerVisual.transform.localPosition = Vector3.zero;
        playerVisual.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
        var playerRenderer = playerVisual.AddComponent<SpriteRenderer>();
        playerRenderer.sprite = squareSprite;
        playerRenderer.color = new Color(0.22f, 0.74f, 0.97f, 1f);
        playerRenderer.sortingOrder = 5;

        var sensorObject = new GameObject("InteractionSensor");
        sensorObject.transform.SetParent(playerObject.transform);
        sensorObject.transform.localPosition = new Vector3(0f, -0.65f, 0f);
        var sensorCollider = sensorObject.AddComponent<CircleCollider2D>();
        sensorCollider.isTrigger = true;
        sensorCollider.radius = 0.55f;
        var playerInteractor = sensorObject.AddComponent<PlayerInteractor>();
        playerInteractor.Configure(session, playerMotor, inputActions);

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(-3.5f, -1.5f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.625f;
        camera.backgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<UniversalAdditionalCameraData>();
        var pixelPerfect = cameraObject.AddComponent<PixelPerfectCamera>();
        pixelPerfect.assetsPPU = 32;
        pixelPerfect.refResolutionX = 640;
        pixelPerfect.refResolutionY = 360;
        pixelPerfect.upscaleRT = true;
        var cameraFollow = cameraObject.AddComponent<CameraFollow2D>();
        cameraFollow.Configure(playerObject.transform);

        Canvas hudCanvas = CreateOverlayCanvas("DebugHudCanvas");
        TMP_Text statusText = CreateTmpText(
            hudCanvas.transform,
            "StatusText",
            string.Empty,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(12f, -10f),
            new Vector2(616f, 64f),
            12f,
            TextAlignmentOptions.TopLeft);
        statusText.color = Color.white;

        TMP_Text feedbackText = CreateTmpText(
            hudCanvas.transform,
            "FeedbackText",
            string.Empty,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 40f),
            new Vector2(600f, 36f),
            13f,
            TextAlignmentOptions.Bottom);
        feedbackText.color = new Color(0.99f, 0.92f, 0.54f, 1f);

        TMP_Text promptText = CreateTmpText(
            hudCanvas.transform,
            "PromptText",
            string.Empty,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 14f),
            new Vector2(600f, 24f),
            13f,
            TextAlignmentOptions.Bottom);
        promptText.color = new Color(0.56f, 0.93f, 0.67f, 1f);

        var hudView = hudCanvas.gameObject.AddComponent<DebugHudView>();
        hudView.Configure(session, playerInteractor, statusText, promptText, feedbackText);

        EditorSceneManager.SaveScene(scene, CampusScenePath);
    }

    private static GameObject CreateBox(
        string objectName,
        Transform parent,
        Sprite sprite,
        Vector2 position,
        Vector2 size,
        Color color,
        int sortingOrder,
        bool addCollider)
    {
        var box = new GameObject(objectName);
        if (parent != null)
        {
            box.transform.SetParent(parent);
        }

        box.transform.position = new Vector3(position.x, position.y, 0f);
        box.transform.localScale = new Vector3(size.x, size.y, 1f);

        var renderer = box.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;

        if (addCollider)
        {
            box.AddComponent<BoxCollider2D>();
        }

        return box;
    }

    private static void CreateEventSystem()
    {
        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }

    private static Canvas CreateOverlayCanvas(string canvasName)
    {
        var canvasObject = new GameObject(canvasName);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(640f, 360f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static TMP_Text CreateTmpText(
        Transform parent,
        string objectName,
        string initialText,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPosition,
        Vector2 sizeDelta,
        float fontSize,
        TextAlignmentOptions alignment)
    {
        var textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);
        var rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;

        var label = textObject.AddComponent<TextMeshProUGUI>();
        label.text = initialText;
        label.fontSize = fontSize;
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.Normal;
        return label;
    }
}
