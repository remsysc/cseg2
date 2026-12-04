using System.IO;
using Clearance.Core;
using Clearance.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Clearance.Editor
{
    public static class FilipinoUiBuilder
    {
        private const string UiPrefabsDirectory = "Assets/_Project/Prefabs/UI";
        private const string HudPrefabPath = "Assets/_Project/Prefabs/UI/ClearanceHudCanvas.prefab";
        private const string TitleScenePath = "Assets/_Project/Scenes/Title.unity";
        private const string HouseScenePath = "Assets/_Project/Scenes/House.unity";
        private const int InventorySlotCount = 12;

        private static readonly Color AshSilverText = new Color(0.816f, 0.835f, 0.886f, 1f);
        private static readonly Color PaleSlateText = new Color(0.56f, 0.59f, 0.68f, 1f);
        private static readonly Color DimSlateText = new Color(0.41f, 0.43f, 0.52f, 1f);
        private static readonly Color FogMistText = new Color(0.68f, 0.78f, 0.76f, 1f);
        private static readonly Color BloodCrimsonText = new Color(0.753f, 0.216f, 0.282f, 1f);
        private static readonly Color BallpenInkText = new Color(0.102f, 0.161f, 0.302f, 1f);
        private static readonly Color NotepadButtonFill = new Color(0.66f, 0.59f, 0.43f, 0.48f);
        private static readonly Color NotepadButtonOutline = new Color(0.32f, 0.25f, 0.18f, 0.75f);
        private static readonly Color ModalScrim = new Color(0.02f, 0.02f, 0.04f, 0.82f);
        private static readonly Color ButtonFill = new Color(0.065f, 0.065f, 0.105f, 0.96f);
        private static readonly Color ButtonOutline = new Color(0.36f, 0.39f, 0.48f, 0.65f);

        [MenuItem("Tools/Clearance/Rebuild Filipino UI")]
        public static void RebuildAllUiMenu()
        {
            BuildAllUi();
            Debug.Log("Rebuilt minimal horror UI sprites, traditional grid inventory, bottom-left objective notepad, House HUD, and Title screen.");
        }

        public static void BuildAllUi()
        {
            Directory.CreateDirectory(UiPrefabsDirectory);
            FilipinoUiSpriteSet sprites = FilipinoUiSpriteGenerator.GenerateAll();
            BuildTitleScene(sprites);
            ApplyHudToHouseScene(sprites);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static ClearanceHudController AttachGameHudToCurrentScene(
            GameSession session,
            PlayerInteractor interactor,
            PlayerMotor motor,
            FilipinoUiSpriteSet? preloadedSprites = null)
        {
            Directory.CreateDirectory(UiPrefabsDirectory);
            FilipinoUiSpriteSet sprites = preloadedSprites ?? FilipinoUiSpriteGenerator.GenerateAll();

            GameObject existingHud = GameObject.Find("ClearanceHudCanvas");
            if (existingHud != null)
            {
                Object.DestroyImmediate(existingHud);
            }

            GameObject legacyDebugHud = GameObject.Find("DebugHudCanvas");
            if (legacyDebugHud != null)
            {
                Object.DestroyImmediate(legacyDebugHud);
            }

            EnsureEventSystem();

            Canvas canvas = CreateOverlayCanvas("ClearanceHudCanvas");
            Transform root = canvas.transform;

            UnityEngine.UI.Image vignette = CreateImage(root, "AttentionVignette", sprites.AttentionVignette, new Color(1f, 1f, 1f, 0f), false);
            StretchFull(vignette.rectTransform);

            UnityEngine.UI.Image clockBeatPanel = CreateSlicedPanel(root, "ClockBeatToast", sprites.PanelFrame, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(126f, 38f));
            CanvasGroup clockBeatGroup = clockBeatPanel.gameObject.AddComponent<CanvasGroup>();
            clockBeatGroup.alpha = 0f;
            clockBeatGroup.blocksRaycasts = false;
            CreateIcon(clockBeatPanel.transform, "BaybayinOrasBeat", sprites.BaybayinOras, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(30f, 13f));
            TMP_Text clockBeatText = CreateText(clockBeatPanel.transform, "ClockBeatText", "7:00 AM", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(16f, 0f), new Vector2(-42f, -4f), 11f, TextAlignmentOptions.Center, AshSilverText, FontStyles.Bold);
            clockBeatPanel.gameObject.SetActive(false);

            ObjectiveNotepadView objectiveNotepadView = BuildObjectiveNotepad(root, canvas.gameObject, session, sprites);

            UnityEngine.UI.Image promptPanel = CreateSlicedPanel(root, "PromptPill", sprites.PromptPill, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(236f, 25f));
            TMP_Text promptText = CreateText(promptPanel.transform, "PromptText", string.Empty, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-16f, -4f), 8.5f, TextAlignmentOptions.Center, FogMistText, FontStyles.Bold);
            promptPanel.gameObject.SetActive(false);

            GameObject dialogueRoot = new GameObject("DialogueOverlay");
            dialogueRoot.transform.SetParent(root, false);
            RectTransform dialogueRootRect = dialogueRoot.AddComponent<RectTransform>();
            dialogueRootRect.anchorMin = new Vector2(0.5f, 0f);
            dialogueRootRect.anchorMax = new Vector2(0.5f, 0f);
            dialogueRootRect.pivot = new Vector2(0.5f, 0f);
            dialogueRootRect.anchoredPosition = new Vector2(0f, 12f);
            dialogueRootRect.sizeDelta = new Vector2(442f, 88f);

            UnityEngine.UI.Image dialogueFrame = CreateSlicedPanel(dialogueRoot.transform, "DialogueFrame", sprites.PanelFrame, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 70f));
            UnityEngine.UI.Button dialogueAdvanceBtn = dialogueFrame.gameObject.AddComponent<UnityEngine.UI.Button>();
            dialogueAdvanceBtn.targetGraphic = dialogueFrame;
            dialogueFrame.raycastTarget = true;

            UnityEngine.UI.Image speakerTab = CreateSlicedPanel(dialogueRoot.transform, "SpeakerNameplate", sprites.PaperSlipFrame, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, 0f), new Vector2(148f, 22f));
            TMP_Text speakerText = CreateText(speakerTab.transform, "SpeakerText", "Luna", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-14f, -2f), 9f, TextAlignmentOptions.MidlineLeft, BloodCrimsonText, FontStyles.Bold);

            TMP_Text dialogueBody = CreateText(dialogueFrame.transform, "DialogueBody", string.Empty, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -2f), new Vector2(-30f, -22f), 9.5f, TextAlignmentOptions.TopLeft, AshSilverText, FontStyles.Normal);
            UnityEngine.UI.Image continuePointer = CreateIcon(dialogueFrame.transform, "ContinuePointer", sprites.BaybayinPointer, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-12f, 10f), new Vector2(10f, 10f));
            CreateText(dialogueFrame.transform, "DialogueHint", "[Space / Click]", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-26f, 8f), new Vector2(84f, 12f), 6.5f, TextAlignmentOptions.MidlineRight, DimSlateText, FontStyles.Normal);
            dialogueRoot.SetActive(false);

            GameObject inventoryRoot = CreateModalBackdrop(root, "InventoryOverlay");
            UnityEngine.UI.Image inventoryFrame = CreateSlicedPanel(inventoryRoot.transform, "InventoryPanel", sprites.PanelFrame, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(516f, 276f));

            CreateIcon(inventoryFrame.transform, "InventoryBaybayinLuna", sprites.BaybayinLuna, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -12f), new Vector2(28f, 13f));
            CreateText(inventoryFrame.transform, "InventoryTitle", "INVENTORY", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(50f, -12f), new Vector2(160f, 14f), 10f, TextAlignmentOptions.MidlineLeft, AshSilverText, FontStyles.Bold);
            UnityEngine.UI.Button inventoryCloseBtn = CreateFlatButton(inventoryFrame.transform, "CloseInventoryButton", "[Esc] Close", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14f, -11f), new Vector2(66f, 18f), 7.5f, AshSilverText);
            CreateIcon(inventoryFrame.transform, "InventoryDivider", sprites.InabelDivider, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(476f, 9f));

            var gridContainer = new GameObject("InventoryGrid");
            gridContainer.transform.SetParent(inventoryFrame.transform, false);
            var gridRect = gridContainer.AddComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0f, 0f);
            gridRect.anchorMax = new Vector2(0f, 1f);
            gridRect.pivot = new Vector2(0f, 1f);
            gridRect.anchoredPosition = new Vector2(18f, -52f);
            gridRect.sizeDelta = new Vector2(214f, -68f);

            var gridLayout = gridContainer.AddComponent<UnityEngine.UI.GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(48f, 48f);
            gridLayout.spacing = new Vector2(6f, 6f);
            gridLayout.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = ClearanceHudController.InventoryGridColumns;
            gridLayout.childAlignment = TextAnchor.UpperLeft;

            var slotButtons = new UnityEngine.UI.Button[InventorySlotCount];
            var slotBackgrounds = new UnityEngine.UI.Image[InventorySlotCount];
            var slotIcons = new UnityEngine.UI.Image[InventorySlotCount];

            for (int i = 0; i < InventorySlotCount; i++)
            {
                var slotObj = new GameObject($"InventorySlot_{i}");
                slotObj.transform.SetParent(gridContainer.transform, false);
                slotObj.AddComponent<RectTransform>();

                var slotBg = slotObj.AddComponent<UnityEngine.UI.Image>();
                slotBg.sprite = sprites.InventorySlotNormal;
                slotBg.type = UnityEngine.UI.Image.Type.Sliced;
                slotBg.raycastTarget = true;

                var slotBtn = slotObj.AddComponent<UnityEngine.UI.Button>();
                slotBtn.targetGraphic = slotBg;
                slotBtn.interactable = false;

                var iconObj = new GameObject("Icon");
                iconObj.transform.SetParent(slotObj.transform, false);
                var iconRect = iconObj.AddComponent<RectTransform>();
                iconRect.anchorMin = new Vector2(0.5f, 0.5f);
                iconRect.anchorMax = new Vector2(0.5f, 0.5f);
                iconRect.pivot = new Vector2(0.5f, 0.5f);
                iconRect.anchoredPosition = Vector2.zero;
                iconRect.sizeDelta = new Vector2(30f, 30f);

                var iconImg = iconObj.AddComponent<UnityEngine.UI.Image>();
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;
                iconObj.SetActive(false);

                slotButtons[i] = slotBtn;
                slotBackgrounds[i] = slotBg;
                slotIcons[i] = iconImg;
            }

            UnityEngine.UI.Image detailCard = CreateSlicedPanel(inventoryFrame.transform, "DetailCard", sprites.PanelFrame, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-16f, -52f), new Vector2(256f, -68f));
            TMP_Text detailTitle = CreateText(detailCard.transform, "DetailTitle", "Empty", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(14f, -14f), new Vector2(-28f, 18f), 10f, TextAlignmentOptions.TopLeft, AshSilverText, FontStyles.Bold);
            TMP_Text detailSubtitle = CreateText(detailCard.transform, "DetailSubtitle", string.Empty, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(14f, -34f), new Vector2(-28f, 14f), 8f, TextAlignmentOptions.TopLeft, BloodCrimsonText, FontStyles.Italic);
            CreateIcon(detailCard.transform, "DetailDivider", sprites.InabelDivider, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(220f, 9f));
            TMP_Text detailBody = CreateText(detailCard.transform, "DetailBody", "Picked-up items and notes will appear here.", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -26f), new Vector2(-28f, -76f), 8.5f, TextAlignmentOptions.TopLeft, PaleSlateText, FontStyles.Normal);

            inventoryRoot.SetActive(false);

            GameObject pauseRoot = CreateModalBackdrop(root, "PauseOverlay");
            UnityEngine.UI.Image pausePanel = CreateSlicedPanel(pauseRoot.transform, "PausePanel", sprites.PanelFrame, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(316f, 276f));
            CreateIcon(pausePanel.transform, "BaybayinPause", sprites.BaybayinPahinga, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(44f, 16f));
            CreateText(pausePanel.transform, "PauseTitle", "PAUSED", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(260f, 16f), 11f, TextAlignmentOptions.Center, AshSilverText, FontStyles.Bold);
            CreateIcon(pausePanel.transform, "PauseDivider", sprites.InabelDivider, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -49f), new Vector2(268f, 9f));

            UnityEngine.UI.Button resumeBtn = CreateFlatButton(pausePanel.transform, "ResumeButton", "Resume", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Vector2(236f, 22f), 9.5f, AshSilverText);
            UnityEngine.UI.Button pauseInventoryBtn = CreateFlatButton(pausePanel.transform, "PauseInventoryButton", "Inventory [Tab]", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(236f, 22f), 9.5f, AshSilverText);
            UnityEngine.UI.Button pauseObjectivesBtn = CreateFlatButton(pausePanel.transform, "PauseObjectivesButton", "Objectives [O]", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -116f), new Vector2(236f, 22f), 9.5f, AshSilverText);

            CreateVolumeRow(pausePanel.transform, "Master", -148f, out UnityEngine.UI.Slider masterSlider, out TMP_Text masterVal);
            CreateVolumeRow(pausePanel.transform, "Music", -172f, out UnityEngine.UI.Slider musicSlider, out TMP_Text musicVal);
            CreateVolumeRow(pausePanel.transform, "SFX", -196f, out UnityEngine.UI.Slider sfxSlider, out TMP_Text sfxVal);

            UnityEngine.UI.Button quitTitleBtn = CreateFlatButton(pausePanel.transform, "QuitTitleButton", "Quit to Title", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(236f, 22f), 9f, BloodCrimsonText);
            pauseRoot.SetActive(false);

            var controller = canvas.gameObject.AddComponent<ClearanceHudController>();
            controller.ConfigureReferences(
                session,
                interactor,
                motor,
                objectiveNotepadView,
                vignette,
                clockBeatPanel.gameObject,
                clockBeatPanel.rectTransform,
                clockBeatGroup,
                clockBeatText,
                promptPanel.gameObject,
                promptText,
                dialogueRoot,
                speakerText,
                dialogueBody,
                continuePointer.rectTransform,
                dialogueAdvanceBtn,
                inventoryRoot,
                inventoryCloseBtn,
                slotButtons,
                slotBackgrounds,
                slotIcons,
                sprites.InventorySlotNormal,
                sprites.InventorySlotSelected,
                sprites.InventoryIcons,
                detailTitle,
                detailSubtitle,
                detailBody,
                pauseRoot,
                resumeBtn,
                pauseInventoryBtn,
                pauseObjectivesBtn,
                quitTitleBtn,
                masterSlider,
                musicSlider,
                sfxSlider,
                masterVal,
                musicVal,
                sfxVal);

            PrefabUtility.SaveAsPrefabAsset(canvas.gameObject, HudPrefabPath);
            return controller;
        }

        private static ObjectiveNotepadView BuildObjectiveNotepad(
            Transform root,
            GameObject hostObject,
            GameSession session,
            FilipinoUiSpriteSet sprites)
        {
            GameObject overlayRoot = CreateModalBackdrop(root, "ObjectivesOverlay");

            var notepadObj = new GameObject("ObjectiveNotepad");
            notepadObj.transform.SetParent(overlayRoot.transform, false);
            var notepadRect = notepadObj.AddComponent<RectTransform>();
            notepadRect.anchorMin = new Vector2(0.5f, 0.5f);
            notepadRect.anchorMax = new Vector2(0.5f, 0.5f);
            notepadRect.pivot = new Vector2(0.5f, 0.5f);
            notepadRect.anchoredPosition = Vector2.zero;
            notepadRect.sizeDelta = new Vector2(292f, 218f);
            notepadRect.localRotation = Quaternion.Euler(0f, 0f, -0.8f);

            var notepadBg = notepadObj.AddComponent<UnityEngine.UI.Image>();
            notepadBg.sprite = sprites.ObjectiveNotepad;
            notepadBg.preserveAspect = false;
            notepadBg.raycastTarget = false;

            var notepadCanvasGroup = notepadObj.AddComponent<CanvasGroup>();
            notepadCanvasGroup.alpha = 0f;

            CreateText(
                notepadObj.transform,
                "NotepadHeader",
                "OBJECTIVES",
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0f, 1f),
                new Vector2(32f, -30f),
                new Vector2(-116f, 18f),
                10.5f,
                TextAlignmentOptions.MidlineLeft,
                BallpenInkText,
                FontStyles.Bold | FontStyles.Italic);

            UnityEngine.UI.Button closeBtn = CreateNotepadButton(
                notepadObj.transform,
                "CloseObjectivesButton",
                "[Esc] Close",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-12f, -30f),
                new Vector2(58f, 18f));

            int maxLines = ObjectiveNotepadState.MaxEntriesPerPage;
            var lineTexts = new TMP_Text[maxLines];
            var strikeImages = new UnityEngine.UI.Image[maxLines];

            for (int i = 0; i < maxLines; i++)
            {
                float y = -56f - (i * 31f);
                TMP_Text line = CreateText(
                    notepadObj.transform,
                    $"ObjectiveLine_{i}",
                    string.Empty,
                    new Vector2(0f, 1f),
                    new Vector2(1f, 1f),
                    new Vector2(0f, 1f),
                    new Vector2(32f, y),
                    new Vector2(-46f, 24f),
                    10f,
                    TextAlignmentOptions.MidlineLeft,
                    BallpenInkText,
                    FontStyles.Italic);
                line.overflowMode = TextOverflowModes.Ellipsis;
                line.gameObject.SetActive(false);
                lineTexts[i] = line;

                var strikeObj = new GameObject($"ObjectiveStrike_{i}");
                strikeObj.transform.SetParent(notepadObj.transform, false);
                var strikeRect = strikeObj.AddComponent<RectTransform>();
                strikeRect.anchorMin = new Vector2(0f, 1f);
                strikeRect.anchorMax = new Vector2(1f, 1f);
                strikeRect.pivot = new Vector2(0f, 0.5f);
                strikeRect.anchoredPosition = new Vector2(28f, y - 12f);
                strikeRect.sizeDelta = new Vector2(-44f, 8f);

                var strikeImg = strikeObj.AddComponent<UnityEngine.UI.Image>();
                strikeImg.sprite = sprites.BallpenStrike;
                strikeImg.type = UnityEngine.UI.Image.Type.Filled;
                strikeImg.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
                strikeImg.fillOrigin = 0;
                strikeImg.fillAmount = 0f;
                strikeImg.raycastTarget = false;
                strikeObj.SetActive(false);
                strikeImages[i] = strikeImg;
            }

            UnityEngine.UI.Button prevBtn = CreateNotepadButton(
                notepadObj.transform,
                "PrevPageButton",
                "< Prev",
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(30f, 12f),
                new Vector2(58f, 18f));

            TMP_Text pageIndicator = CreateText(
                notepadObj.transform,
                "PageIndicatorText",
                "1 / 1",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(8f, 12f),
                new Vector2(52f, 18f),
                9f,
                TextAlignmentOptions.Center,
                BallpenInkText,
                FontStyles.Bold | FontStyles.Italic);

            UnityEngine.UI.Button nextBtn = CreateNotepadButton(
                notepadObj.transform,
                "NextPageButton",
                "Next >",
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                new Vector2(-14f, 12f),
                new Vector2(58f, 18f));

            prevBtn.gameObject.SetActive(false);
            nextBtn.gameObject.SetActive(false);
            pageIndicator.gameObject.SetActive(false);
            overlayRoot.SetActive(false);

            var notepadView = hostObject.AddComponent<ObjectiveNotepadView>();
            notepadView.Configure(
                session,
                overlayRoot,
                notepadRect,
                notepadCanvasGroup,
                lineTexts,
                strikeImages,
                prevBtn,
                nextBtn,
                pageIndicator,
                closeBtn);

            return notepadView;
        }

        public static void BuildTitleScene(FilipinoUiSpriteSet? preloadedSprites = null)
        {
            FilipinoUiSpriteSet sprites = preloadedSprites ?? FilipinoUiSpriteGenerator.GenerateAll();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObj = new GameObject("Main Camera");
            cameraObj.tag = "MainCamera";
            var cam = cameraObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = new Color(0.031f, 0.031f, 0.051f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cameraObj.AddComponent<AudioListener>();
            cameraObj.AddComponent<UniversalAdditionalCameraData>();

            EnsureEventSystem();

            Canvas canvas = CreateOverlayCanvas("TitleCanvas");
            Transform root = canvas.transform;

            UnityEngine.UI.Image outerFrame = CreateSlicedPanel(root, "TitleOuterFrame", sprites.PanelFrame, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(592f, 322f));

            CreateIcon(outerFrame.transform, "SunCrest", sprites.SunCrest, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(44f, 44f));
            CreateIcon(outerFrame.transform, "BaybayinLunaTitle", sprites.BaybayinLuna, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -66f), new Vector2(36f, 16f));

            CreateText(outerFrame.transform, "GameTitle", "LAST DAY CLEARANCE", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(460f, 30f), 22f, TextAlignmentOptions.Center, AshSilverText, FontStyles.Bold);
            CreateText(outerFrame.transform, "GameSubtitle", "SAN ISIDRO NATIONAL HIGH SCHOOL  ·  S.Y. 1987 / PRESENT", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -116f), new Vector2(460f, 14f), 8.5f, TextAlignmentOptions.Center, BloodCrimsonText, FontStyles.Normal);
            CreateIcon(outerFrame.transform, "TitleDivider", sprites.InabelDivider, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -138f), new Vector2(320f, 9f));

            UnityEngine.UI.Button newRunBtn = CreateFlatButton(outerFrame.transform, "NewRunButton", "New Run", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -12f), new Vector2(210f, 24f), 10f, AshSilverText);
            UnityEngine.UI.Button continueBtn = CreateFlatButton(outerFrame.transform, "ContinueButton", "Continue", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -44f), new Vector2(210f, 24f), 10f, AshSilverText);
            UnityEngine.UI.Button quitBtn = CreateFlatButton(outerFrame.transform, "QuitButton", "Quit", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -76f), new Vector2(210f, 24f), 10f, DimSlateText);

            UnityEngine.UI.Image pointer = CreateIcon(outerFrame.transform, "BaybayinPointer", sprites.BaybayinPointer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-118f, -12f), new Vector2(12f, 12f));

            TMP_Text statusNote = CreateText(outerFrame.transform, "StatusNote", string.Empty, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(520f, 16f), 8f, TextAlignmentOptions.Center, DimSlateText, FontStyles.Normal);

            var titleController = canvas.gameObject.AddComponent<TitleScreenController>();
            titleController.Configure(newRunBtn, continueBtn, quitBtn, pointer.rectTransform, statusNote);

            EditorSceneManager.SaveScene(scene, TitleScenePath);
        }

        private static void ApplyHudToHouseScene(FilipinoUiSpriteSet sprites)
        {
            if (!File.Exists(HouseScenePath))
            {
                return;
            }

            Scene houseScene = EditorSceneManager.OpenScene(HouseScenePath, OpenSceneMode.Single);
            GameSession session = Object.FindFirstObjectByType<GameSession>();
            PlayerInteractor interactor = Object.FindFirstObjectByType<PlayerInteractor>();
            PlayerMotor motor = Object.FindFirstObjectByType<PlayerMotor>();

            if (session != null)
            {
                AttachGameHudToCurrentScene(session, interactor, motor, sprites);
                EditorSceneManager.SaveScene(houseScene, HouseScenePath);
            }
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        private static Canvas CreateOverlayCanvas(string canvasName)
        {
            var obj = new GameObject(canvasName);
            var canvas = obj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = obj.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(640f, 360f);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            obj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            return canvas;
        }

        private static GameObject CreateModalBackdrop(Transform parent, string objectName)
        {
            var backdrop = new GameObject(objectName);
            backdrop.transform.SetParent(parent, false);
            var rect = backdrop.AddComponent<RectTransform>();
            StretchFull(rect);
            var img = backdrop.AddComponent<UnityEngine.UI.Image>();
            img.color = ModalScrim;
            img.raycastTarget = true;
            return backdrop;
        }

        private static UnityEngine.UI.Image CreateSlicedPanel(
            Transform parent,
            string objectName,
            Sprite sprite,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta)
        {
            var obj = new GameObject(objectName);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            var img = obj.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f;
            img.raycastTarget = false;
            return img;
        }

        private static UnityEngine.UI.Image CreateIcon(
            Transform parent,
            string objectName,
            Sprite sprite,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta)
        {
            var obj = new GameObject(objectName);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            var img = obj.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        private static UnityEngine.UI.Image CreateImage(Transform parent, string objectName, Sprite sprite, Color color, bool raycastTarget)
        {
            var obj = new GameObject(objectName);
            obj.transform.SetParent(parent, false);
            obj.AddComponent<RectTransform>();
            var img = obj.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = raycastTarget;
            return img;
        }

        private static TMP_Text CreateText(
            Transform parent,
            string objectName,
            string content,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            float fontSize,
            TextAlignmentOptions alignment,
            Color color,
            FontStyles style)
        {
            var obj = new GameObject(objectName);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            var text = obj.AddComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.fontStyle = style;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.raycastTarget = false;
            return text;
        }

        private static UnityEngine.UI.Button CreateFlatButton(
            Transform parent,
            string objectName,
            string label,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            float fontSize,
            Color textColor,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var obj = new GameObject(objectName);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            var bg = obj.AddComponent<UnityEngine.UI.Image>();
            bg.color = ButtonFill;
            bg.raycastTarget = true;

            var outline = obj.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = ButtonOutline;
            outline.effectDistance = new Vector2(1f, -1f);

            var button = obj.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = bg;
            UnityEngine.UI.ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.30f, 1.15f, 1.22f, 1f);
            colors.pressedColor = new Color(0.85f, 0.55f, 0.62f, 1f);
            colors.selectedColor = new Color(1.25f, 1.08f, 1.16f, 1f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.52f, 0.45f);
            button.colors = colors;

            TMP_Text txt = CreateText(obj.transform, "Label", label, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-12f, -2f), fontSize, alignment, textColor, FontStyles.Bold);
            txt.raycastTarget = false;
            return button;
        }

        private static UnityEngine.UI.Button CreateNotepadButton(
            Transform parent,
            string objectName,
            string label,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta)
        {
            var obj = new GameObject(objectName);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            var bg = obj.AddComponent<UnityEngine.UI.Image>();
            bg.color = NotepadButtonFill;
            bg.raycastTarget = true;

            var outline = obj.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = NotepadButtonOutline;
            outline.effectDistance = new Vector2(0.8f, -0.8f);

            var button = obj.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = bg;
            UnityEngine.UI.ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.08f, 0.96f, 1f);
            colors.pressedColor = new Color(0.84f, 0.78f, 0.65f, 1f);
            colors.selectedColor = new Color(1.08f, 1.04f, 0.94f, 1f);
            colors.disabledColor = new Color(0.65f, 0.62f, 0.55f, 0.35f);
            button.colors = colors;

            TMP_Text txt = CreateText(obj.transform, "Label", label, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-4f, -2f), 6.5f, TextAlignmentOptions.Center, BallpenInkText, FontStyles.Bold | FontStyles.Italic);
            txt.raycastTarget = false;
            return button;
        }

        private static void CreateVolumeRow(Transform parent, string label, float yOffset, out UnityEngine.UI.Slider slider, out TMP_Text valueText)
        {
            CreateText(parent, $"{label}Label", label.ToUpperInvariant(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, yOffset), new Vector2(56f, 16f), 8f, TextAlignmentOptions.MidlineLeft, PaleSlateText, FontStyles.Bold);

            var sliderObj = new GameObject($"{label}Slider");
            sliderObj.transform.SetParent(parent, false);
            var sliderRect = sliderObj.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0f, 1f);
            sliderRect.anchorMax = new Vector2(0f, 1f);
            sliderRect.pivot = new Vector2(0f, 1f);
            sliderRect.anchoredPosition = new Vector2(100f, yOffset - 3f);
            sliderRect.sizeDelta = new Vector2(132f, 10f);

            var trackBg = CreateImage(sliderObj.transform, "Background", null, new Color(0.12f, 0.12f, 0.18f, 1f), false);
            StretchFull(trackBg.rectTransform);

            var fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            var fillAreaRect = fillArea.AddComponent<RectTransform>();
            StretchFull(fillAreaRect);

            var fill = CreateImage(fillArea.transform, "Fill", null, BloodCrimsonText, false);
            StretchFull(fill.rectTransform);

            var handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(sliderObj.transform, false);
            var handleAreaRect = handleArea.AddComponent<RectTransform>();
            StretchFull(handleAreaRect);

            var handle = CreateImage(handleArea.transform, "Handle", null, AshSilverText, true);
            handle.rectTransform.sizeDelta = new Vector2(8f, 14f);

            slider = sliderObj.AddComponent<UnityEngine.UI.Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.85f;
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;

            valueText = CreateText(parent, $"{label}Value", "85%", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, yOffset), new Vector2(36f, 16f), 8f, TextAlignmentOptions.MidlineRight, AshSilverText, FontStyles.Normal);
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
