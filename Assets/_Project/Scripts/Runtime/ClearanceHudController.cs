using System.Collections.Generic;
using Clearance.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Clearance.Runtime
{
    public sealed class ClearanceHudController : MonoBehaviour
    {
        public const int InventoryGridColumns = 4;

        private const string MasterVolumeKey = "Clearance.Volume.Master";
        private const string MusicVolumeKey = "Clearance.Volume.Music";
        private const string SfxVolumeKey = "Clearance.Volume.Sfx";
        private const float TypewriterCharsPerSecond = 48f;
        private const float ClockBeatHoldSeconds = 1.9f;
        private const float ClockBeatFadeSeconds = 0.8f;

        private static readonly Color ClockNormalColor = new Color(0.82f, 0.84f, 0.89f, 1f);
        private static readonly Color ClockAlertColor = new Color(0.78f, 0.22f, 0.29f, 1f);
        private static readonly Color OccupiedIconColor = Color.white;
        private static readonly Color EmptySlotTint = new Color(1f, 1f, 1f, 0.55f);

        [SerializeField] private GameSession session;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private ObjectiveNotepadView objectiveNotepad;

        [SerializeField] private UnityEngine.UI.Image attentionVignetteImage;

        [SerializeField] private GameObject clockBeatRoot;
        [SerializeField] private RectTransform clockBeatRect;
        [SerializeField] private CanvasGroup clockBeatCanvasGroup;
        [SerializeField] private TMP_Text clockBeatText;

        [SerializeField] private GameObject promptRoot;
        [SerializeField] private TMP_Text promptText;

        [SerializeField] private GameObject dialogueRoot;
        [SerializeField] private TMP_Text dialogueSpeakerText;
        [SerializeField] private TMP_Text dialogueBodyText;
        [SerializeField] private RectTransform dialogueContinuePointer;
        [SerializeField] private UnityEngine.UI.Button dialogueAdvanceButton;

        [SerializeField] private GameObject inventoryRoot;
        [SerializeField] private UnityEngine.UI.Button inventoryCloseButton;
        [SerializeField] private UnityEngine.UI.Button[] inventorySlotButtons;
        [SerializeField] private UnityEngine.UI.Image[] inventorySlotBackgrounds;
        [SerializeField] private UnityEngine.UI.Image[] inventorySlotIcons;
        [SerializeField] private Sprite slotNormalSprite;
        [SerializeField] private Sprite slotSelectedSprite;
        [SerializeField] private Sprite[] inventoryIconSprites;
        [SerializeField] private TMP_Text detailTitleText;
        [SerializeField] private TMP_Text detailSubtitleText;
        [SerializeField] private TMP_Text detailBodyText;

        [SerializeField] private GameObject pauseRoot;
        [SerializeField] private UnityEngine.UI.Button resumeButton;
        [SerializeField] private UnityEngine.UI.Button openInventoryFromPauseButton;
        [SerializeField] private UnityEngine.UI.Button openObjectivesFromPauseButton;
        [SerializeField] private UnityEngine.UI.Button quitToTitleButton;
        [SerializeField] private UnityEngine.UI.Slider masterVolumeSlider;
        [SerializeField] private UnityEngine.UI.Slider musicVolumeSlider;
        [SerializeField] private UnityEngine.UI.Slider sfxVolumeSlider;
        [SerializeField] private TMP_Text masterVolumeValueText;
        [SerializeField] private TMP_Text musicVolumeValueText;
        [SerializeField] private TMP_Text sfxVolumeValueText;

        private readonly UiNavigationState navigation = new UiNavigationState();
        private readonly List<InventoryEntry> inventoryBuffer = new List<InventoryEntry>(12);
        private readonly List<DialogueBeat> dialogueBeatBuffer = new List<DialogueBeat>(4);

        private Vector2 clockBeatRestPosition;
        private bool clockBeatRestCaptured;
        private Vector2 pointerRestPosition;
        private bool pointerRestCaptured;
        private float typewriterElapsed;
        private int totalDialogueChars;
        private float clockBeatRemainingSeconds;
        private bool isWatcherClockTrembleActive;
        private int currentAttentionLevel;
        private bool suppressSliderEvents;
        private bool isPauseTimeApplied;
        private bool isConfiguredRuntime;

        public UiNavigationState Navigation => navigation;
        public ObjectiveNotepadView ObjectiveNotepad => objectiveNotepad;
        public bool IsClockBeatVisible => clockBeatRoot != null && clockBeatRoot.activeSelf;
        public int CurrentInventoryCount => inventoryBuffer.Count;

        private void Awake()
        {
            CaptureRestPositions();
            LoadPersistedVolumes();
        }

        private void OnEnable()
        {
            SubscribeAll();
        }

        private void Start()
        {
            Debug.Assert(session != null, "ClearanceHudController requires a GameSession reference.");
            CaptureRestPositions();
            HideClockBeatImmediate();
            RefreshAll();
            isConfiguredRuntime = true;
        }

        private void OnDisable()
        {
            UnsubscribeAll();
            RestoreTimeAndAudio();
            if (motor != null)
            {
                motor.SetMovementBlocked(false);
            }
        }

        private void OnDestroy()
        {
            UnsubscribeAll();
            RestoreTimeAndAudio();
        }

        private void Update()
        {
            if (session == null || session.State == null)
            {
                return;
            }

            HandleKeyboardInput();
            UpdateTypewriter(Time.unscaledDeltaTime);
            UpdateClockBeat(Time.unscaledDeltaTime, Time.unscaledTime);
            UpdateAmbientAnimations(Time.unscaledTime);
        }

        public void ConfigureReferences(
            GameSession targetSession,
            PlayerInteractor targetInteractor,
            PlayerMotor targetMotor,
            ObjectiveNotepadView targetObjectiveNotepad,
            UnityEngine.UI.Image vignetteImage,
            GameObject clockToastContainer,
            RectTransform clockToastRect,
            CanvasGroup clockToastGroup,
            TMP_Text clockToastLabel,
            GameObject promptContainer,
            TMP_Text promptLabel,
            GameObject dialogueContainer,
            TMP_Text speakerLabel,
            TMP_Text bodyLabel,
            RectTransform continuePointer,
            UnityEngine.UI.Button advanceBtn,
            GameObject inventoryContainer,
            UnityEngine.UI.Button closeInventoryBtn,
            UnityEngine.UI.Button[] slotButtons,
            UnityEngine.UI.Image[] slotBackgrounds,
            UnityEngine.UI.Image[] slotIcons,
            Sprite normalSlot,
            Sprite selectedSlot,
            Sprite[] iconSprites,
            TMP_Text detailTitle,
            TMP_Text detailSubtitle,
            TMP_Text detailBody,
            GameObject pauseContainer,
            UnityEngine.UI.Button resumeBtn,
            UnityEngine.UI.Button pauseInventoryBtn,
            UnityEngine.UI.Button pauseObjectivesBtn,
            UnityEngine.UI.Button quitTitleBtn,
            UnityEngine.UI.Slider masterSlider,
            UnityEngine.UI.Slider musicSlider,
            UnityEngine.UI.Slider sfxSlider,
            TMP_Text masterValText,
            TMP_Text musicValText,
            TMP_Text sfxValText)
        {
            if (isConfiguredRuntime)
            {
                UnsubscribeAll();
            }

            session = targetSession;
            interactor = targetInteractor;
            motor = targetMotor;
            objectiveNotepad = targetObjectiveNotepad;
            attentionVignetteImage = vignetteImage;
            clockBeatRoot = clockToastContainer;
            clockBeatRect = clockToastRect;
            clockBeatCanvasGroup = clockToastGroup;
            clockBeatText = clockToastLabel;
            promptRoot = promptContainer;
            promptText = promptLabel;
            dialogueRoot = dialogueContainer;
            dialogueSpeakerText = speakerLabel;
            dialogueBodyText = bodyLabel;
            dialogueContinuePointer = continuePointer;
            dialogueAdvanceButton = advanceBtn;
            inventoryRoot = inventoryContainer;
            inventoryCloseButton = closeInventoryBtn;
            inventorySlotButtons = slotButtons;
            inventorySlotBackgrounds = slotBackgrounds;
            inventorySlotIcons = slotIcons;
            slotNormalSprite = normalSlot;
            slotSelectedSprite = selectedSlot;
            inventoryIconSprites = iconSprites;
            detailTitleText = detailTitle;
            detailSubtitleText = detailSubtitle;
            detailBodyText = detailBody;
            pauseRoot = pauseContainer;
            resumeButton = resumeBtn;
            openInventoryFromPauseButton = pauseInventoryBtn;
            openObjectivesFromPauseButton = pauseObjectivesBtn;
            quitToTitleButton = quitTitleBtn;
            masterVolumeSlider = masterSlider;
            musicVolumeSlider = musicSlider;
            sfxVolumeSlider = sfxSlider;
            masterVolumeValueText = masterValText;
            musicVolumeValueText = musicValText;
            sfxVolumeValueText = sfxValText;

            if (Application.isPlaying && isActiveAndEnabled)
            {
                CaptureRestPositions();
                HideClockBeatImmediate();
                SubscribeAll();
                RefreshAll();
                isConfiguredRuntime = true;
            }
        }

        public void OpenDialogue(string speaker, string body)
        {
            navigation.OpenDialogue(speaker, body);
            StartDialogueTypewriter();
        }

        public void OpenDialogueSequence(IReadOnlyList<DialogueBeat> beats)
        {
            navigation.OpenDialogueSequence(beats);
            if (navigation.Mode == UiOverlayMode.Dialogue)
            {
                StartDialogueTypewriter();
            }
        }

        public void AdvanceDialogue()
        {
            if (navigation.Mode != UiOverlayMode.Dialogue)
            {
                return;
            }

            if (dialogueBodyText != null && dialogueBodyText.maxVisibleCharacters < totalDialogueChars)
            {
                dialogueBodyText.maxVisibleCharacters = totalDialogueChars;
                return;
            }

            navigation.DismissDialogue();
            if (navigation.Mode == UiOverlayMode.Dialogue)
            {
                StartDialogueTypewriter();
            }
        }

        public void ToggleInventory()
        {
            navigation.ToggleInventory();
        }

        public void ToggleObjectives()
        {
            navigation.ToggleObjectives();
        }

        public void TogglePause()
        {
            navigation.TogglePause();
        }

        public void SelectInventorySlot(int index)
        {
            if (index >= 0 && index < inventoryBuffer.Count)
            {
                navigation.SetSelection(index, inventoryBuffer.Count);
            }
        }

        private void CaptureRestPositions()
        {
            if (clockBeatRect != null && !clockBeatRestCaptured)
            {
                clockBeatRestPosition = clockBeatRect.anchoredPosition;
                clockBeatRestCaptured = true;
            }

            if (dialogueContinuePointer != null && !pointerRestCaptured)
            {
                pointerRestPosition = dialogueContinuePointer.anchoredPosition;
                pointerRestCaptured = true;
            }
        }

        private void LoadPersistedVolumes()
        {
            float master = PlayerPrefs.GetFloat(MasterVolumeKey, 0.85f);
            float music = PlayerPrefs.GetFloat(MusicVolumeKey, 0.75f);
            float sfx = PlayerPrefs.GetFloat(SfxVolumeKey, 0.85f);
            navigation.SetVolumes(master, music, sfx);
            AudioListener.volume = navigation.MasterVolume;
        }

        private void SubscribeAll()
        {
            navigation.StateChanged += HandleNavigationStateChanged;

            if (session != null)
            {
                session.ClockChanged += HandleClockChanged;
                session.AttentionChanged += HandleAttentionChanged;
                session.StampEarned += HandleStampEarned;
                session.FlagSet += HandleFlagSet;
                session.NoteCollected += HandleNoteCollected;
                session.NotebookPageCollected += HandleNotebookPageCollected;
                session.KeepsakeAdded += HandleKeepsakeAdded;
                session.ChaseTriggered += HandleChaseOrLate;
                session.BecameLate += HandleChaseOrLate;
            }

            if (interactor != null)
            {
                interactor.TargetChanged += HandleTargetChanged;
                interactor.FeedbackReported += HandleFeedbackReported;
            }

            if (objectiveNotepad != null)
            {
                objectiveNotepad.CloseRequested += OnCloseOverlayClicked;
            }

            BindButton(dialogueAdvanceButton, AdvanceDialogue);
            BindButton(inventoryCloseButton, OnCloseOverlayClicked);
            BindButton(resumeButton, OnCloseOverlayClicked);
            BindButton(openInventoryFromPauseButton, OnOpenInventoryFromPauseClicked);
            BindButton(openObjectivesFromPauseButton, OnOpenObjectivesFromPauseClicked);
            BindButton(quitToTitleButton, OnQuitToTitleClicked);

            if (inventorySlotButtons != null)
            {
                for (int i = 0; i < inventorySlotButtons.Length; i++)
                {
                    if (inventorySlotButtons[i] != null)
                    {
                        int capturedIndex = i;
                        inventorySlotButtons[i].onClick.AddListener(() => SelectInventorySlot(capturedIndex));
                    }
                }
            }

            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
            }
        }

        private void UnsubscribeAll()
        {
            navigation.StateChanged -= HandleNavigationStateChanged;

            if (session != null)
            {
                session.ClockChanged -= HandleClockChanged;
                session.AttentionChanged -= HandleAttentionChanged;
                session.StampEarned -= HandleStampEarned;
                session.FlagSet -= HandleFlagSet;
                session.NoteCollected -= HandleNoteCollected;
                session.NotebookPageCollected -= HandleNotebookPageCollected;
                session.KeepsakeAdded -= HandleKeepsakeAdded;
                session.ChaseTriggered -= HandleChaseOrLate;
                session.BecameLate -= HandleChaseOrLate;
            }

            if (interactor != null)
            {
                interactor.TargetChanged -= HandleTargetChanged;
                interactor.FeedbackReported -= HandleFeedbackReported;
            }

            if (objectiveNotepad != null)
            {
                objectiveNotepad.CloseRequested -= OnCloseOverlayClicked;
            }

            UnbindButton(dialogueAdvanceButton, AdvanceDialogue);
            UnbindButton(inventoryCloseButton, OnCloseOverlayClicked);
            UnbindButton(resumeButton, OnCloseOverlayClicked);
            UnbindButton(openInventoryFromPauseButton, OnOpenInventoryFromPauseClicked);
            UnbindButton(openObjectivesFromPauseButton, OnOpenObjectivesFromPauseClicked);
            UnbindButton(quitToTitleButton, OnQuitToTitleClicked);

            if (inventorySlotButtons != null)
            {
                for (int i = 0; i < inventorySlotButtons.Length; i++)
                {
                    if (inventorySlotButtons[i] != null)
                    {
                        inventorySlotButtons[i].onClick.RemoveAllListeners();
                    }
                }
            }

            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
            }
        }

        private static void BindButton(UnityEngine.UI.Button button, UnityEngine.Events.UnityAction callback)
        {
            if (button != null)
            {
                button.onClick.AddListener(callback);
            }
        }

        private static void UnbindButton(UnityEngine.UI.Button button, UnityEngine.Events.UnityAction callback)
        {
            if (button != null)
            {
                button.onClick.RemoveListener(callback);
            }
        }

        private void HandleKeyboardInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                navigation.TogglePause();
                return;
            }

            if (keyboard.tabKey.wasPressedThisFrame || keyboard.iKey.wasPressedThisFrame)
            {
                if (navigation.Mode != UiOverlayMode.Dialogue)
                {
                    navigation.ToggleInventory();
                    return;
                }
            }

            if (keyboard.oKey.wasPressedThisFrame)
            {
                if (navigation.Mode != UiOverlayMode.Dialogue)
                {
                    navigation.ToggleObjectives();
                    return;
                }
            }

            if (navigation.Mode == UiOverlayMode.Dialogue)
            {
                if (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame)
                {
                    AdvanceDialogue();
                }

                return;
            }

            if (navigation.Mode == UiOverlayMode.Inventory)
            {
                if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
                {
                    navigation.MoveGridSelection(-1, 0, InventoryGridColumns, inventoryBuffer.Count);
                }
                else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
                {
                    navigation.MoveGridSelection(1, 0, InventoryGridColumns, inventoryBuffer.Count);
                }
                else if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
                {
                    navigation.MoveGridSelection(0, -1, InventoryGridColumns, inventoryBuffer.Count);
                }
                else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
                {
                    navigation.MoveGridSelection(0, 1, InventoryGridColumns, inventoryBuffer.Count);
                }

                return;
            }

#if UNITY_EDITOR
            if (navigation.Mode == UiOverlayMode.GameplayHud)
            {
                if (keyboard.f1Key.wasPressedThisFrame)
                {
                    session.State.AddAttention(1);
                }
                else if (keyboard.f2Key.wasPressedThisFrame)
                {
                    session.State.AdvanceClock(ClockCost.Detour);
                }
                else if (keyboard.f3Key.wasPressedThisFrame)
                {
                    session.State.EarnStamp();
                }
            }
#endif
        }

        private void UpdateTypewriter(float unscaledDt)
        {
            if (navigation.Mode != UiOverlayMode.Dialogue || dialogueBodyText == null)
            {
                return;
            }

            if (dialogueBodyText.maxVisibleCharacters >= totalDialogueChars)
            {
                return;
            }

            typewriterElapsed += unscaledDt;
            int visible = Mathf.Min(totalDialogueChars, Mathf.FloorToInt(typewriterElapsed * TypewriterCharsPerSecond));
            dialogueBodyText.maxVisibleCharacters = visible;
        }

        private void UpdateClockBeat(float unscaledDt, float unscaledTime)
        {
            if (clockBeatRoot == null || !clockBeatRoot.activeSelf)
            {
                return;
            }

            clockBeatRemainingSeconds -= unscaledDt;
            if (clockBeatRemainingSeconds <= 0f)
            {
                HideClockBeatImmediate();
                return;
            }

            if (clockBeatCanvasGroup != null)
            {
                clockBeatCanvasGroup.alpha = clockBeatRemainingSeconds < ClockBeatFadeSeconds
                    ? Mathf.Clamp01(clockBeatRemainingSeconds / ClockBeatFadeSeconds)
                    : 1f;
            }

            if (clockBeatRect != null && clockBeatRestCaptured)
            {
                if (isWatcherClockTrembleActive)
                {
                    float offsetX = Mathf.Sin(unscaledTime * 38f) * 1.4f;
                    float offsetY = Mathf.Cos(unscaledTime * 29f) * 0.8f;
                    clockBeatRect.anchoredPosition = clockBeatRestPosition + new Vector2(offsetX, offsetY);
                }
                else if (clockBeatRect.anchoredPosition != clockBeatRestPosition)
                {
                    clockBeatRect.anchoredPosition = clockBeatRestPosition;
                }
            }
        }

        private void UpdateAmbientAnimations(float unscaledTime)
        {
            if (dialogueContinuePointer != null && pointerRestCaptured && navigation.Mode == UiOverlayMode.Dialogue)
            {
                float bob = Mathf.Sin(unscaledTime * 6f) * 2.2f;
                dialogueContinuePointer.anchoredPosition = pointerRestPosition + new Vector2(0f, bob);
            }

            if (attentionVignetteImage != null)
            {
                float targetAlpha = 0f;
                if (currentAttentionLevel >= 5)
                {
                    targetAlpha = 0.50f + Mathf.Sin(unscaledTime * 5.2f) * 0.16f;
                }
                else if (currentAttentionLevel == 4)
                {
                    targetAlpha = 0.26f;
                }

                Color c = attentionVignetteImage.color;
                if (Mathf.Abs(c.a - targetAlpha) > 0.005f)
                {
                    c.a = targetAlpha;
                    attentionVignetteImage.color = c;
                }
            }
        }

        private void TriggerClockBeatToast(HudStatusSnapshot snapshot)
        {
            if (clockBeatRoot == null)
            {
                return;
            }

            if (clockBeatText != null)
            {
                clockBeatText.text = snapshot.ClockText;
                clockBeatText.color = (snapshot.IsLate || snapshot.IsWatcherActive) ? ClockAlertColor : ClockNormalColor;
            }

            clockBeatRemainingSeconds = ClockBeatHoldSeconds + ClockBeatFadeSeconds;
            if (clockBeatCanvasGroup != null)
            {
                clockBeatCanvasGroup.alpha = 1f;
            }

            clockBeatRoot.SetActive(true);
        }

        private void HideClockBeatImmediate()
        {
            clockBeatRemainingSeconds = 0f;
            if (clockBeatCanvasGroup != null)
            {
                clockBeatCanvasGroup.alpha = 0f;
            }

            if (clockBeatRoot != null)
            {
                clockBeatRoot.SetActive(false);
            }
        }

        private void StartDialogueTypewriter()
        {
            typewriterElapsed = 0f;
            if (dialogueBodyText != null)
            {
                dialogueBodyText.text = navigation.DialogueBody;
                dialogueBodyText.ForceMeshUpdate();
                totalDialogueChars = dialogueBodyText.textInfo.characterCount;
                dialogueBodyText.maxVisibleCharacters = 0;
            }
            else
            {
                totalDialogueChars = 0;
            }
        }

        private void HandleNavigationStateChanged()
        {
            RefreshOverlayPanels();
            ApplyTimeAndInputGates();
        }

        private void HandleClockChanged(int _)
        {
            RefreshStateMetrics();
            if (session != null && session.State != null)
            {
                TriggerClockBeatToast(ClearanceUiPresenter.BuildStatus(session.State));
            }
        }

        private void HandleAttentionChanged(int _) => RefreshStateMetrics();

        private void HandleStampEarned(int _, QuestStage __)
        {
            RefreshStateMetrics();
            if (navigation.Mode == UiOverlayMode.Inventory)
            {
                RefreshInventoryGrid();
            }
        }

        private void HandleFlagSet(RunFlag _)
        {
            RefreshStateMetrics();
            RefreshPrompt(interactor != null ? interactor.CurrentTarget : null);
            if (navigation.Mode == UiOverlayMode.Inventory)
            {
                RefreshInventoryGrid();
            }
        }

        private void HandleNoteCollected(InventoryNoteId _)
        {
            RefreshPrompt(interactor != null ? interactor.CurrentTarget : null);
            if (navigation.Mode == UiOverlayMode.Inventory)
            {
                RefreshInventoryGrid();
            }
        }

        private void HandleNotebookPageCollected(NotebookPageId _)
        {
            if (navigation.Mode == UiOverlayMode.Inventory)
            {
                RefreshInventoryGrid();
            }
        }

        private void HandleKeepsakeAdded(KeepsakeId _)
        {
            if (navigation.Mode == UiOverlayMode.Inventory)
            {
                RefreshInventoryGrid();
            }
        }

        private void HandleChaseOrLate() => RefreshStateMetrics();

        private void HandleTargetChanged(IInteractable target) => RefreshPrompt(target);

        private void HandleFeedbackReported(string rawFeedback)
        {
            if (string.IsNullOrWhiteSpace(rawFeedback))
            {
                return;
            }

            ClearanceUiPresenter.ParseDialogueBeats(rawFeedback, dialogueBeatBuffer);
            OpenDialogueSequence(dialogueBeatBuffer);
        }

        private void OnCloseOverlayClicked() => navigation.CloseOverlay();
        private void OnOpenInventoryFromPauseClicked() => navigation.OpenInventory();
        private void OnOpenObjectivesFromPauseClicked() => navigation.OpenObjectives();

        private void OnQuitToTitleClicked()
        {
            RestoreTimeAndAudio();
            if (Application.CanStreamedLevelBeLoaded("Title"))
            {
                SceneManager.LoadScene("Title");
            }
        }

        private void OnMasterVolumeChanged(float value)
        {
            if (suppressSliderEvents)
            {
                return;
            }

            navigation.SetVolumes(value, navigation.MusicVolume, navigation.SfxVolume);
            SaveVolumesAndApply();
        }

        private void OnMusicVolumeChanged(float value)
        {
            if (suppressSliderEvents)
            {
                return;
            }

            navigation.SetVolumes(navigation.MasterVolume, value, navigation.SfxVolume);
            SaveVolumesAndApply();
        }

        private void OnSfxVolumeChanged(float value)
        {
            if (suppressSliderEvents)
            {
                return;
            }

            navigation.SetVolumes(navigation.MasterVolume, navigation.MusicVolume, value);
            SaveVolumesAndApply();
        }

        private void SaveVolumesAndApply()
        {
            PlayerPrefs.SetFloat(MasterVolumeKey, navigation.MasterVolume);
            PlayerPrefs.SetFloat(MusicVolumeKey, navigation.MusicVolume);
            PlayerPrefs.SetFloat(SfxVolumeKey, navigation.SfxVolume);
            PlayerPrefs.Save();
            AudioListener.volume = navigation.MasterVolume;
            RefreshVolumeLabels();
        }

        private void RefreshAll()
        {
            RefreshStateMetrics();
            RefreshPrompt(interactor != null ? interactor.CurrentTarget : null);
            RefreshOverlayPanels();
            RefreshVolumeLabels();
            ApplyTimeAndInputGates();
        }

        private void RefreshStateMetrics()
        {
            if (session == null || session.State == null)
            {
                return;
            }

            HudStatusSnapshot snapshot = ClearanceUiPresenter.BuildStatus(session.State);
            isWatcherClockTrembleActive = snapshot.IsWatcherActive || snapshot.IsLate;
            currentAttentionLevel = snapshot.AttentionLevel;
        }

        private void RefreshPrompt(IInteractable target)
        {
            bool visible = target != null && navigation.Mode == UiOverlayMode.GameplayHud;
            if (promptRoot != null)
            {
                promptRoot.SetActive(visible);
            }

            if (visible && promptText != null)
            {
                promptText.text = $"[E]  {target.Prompt}";
            }
        }

        private void RefreshOverlayPanels()
        {
            bool showDialogue = navigation.Mode == UiOverlayMode.Dialogue;
            bool showInventory = navigation.Mode == UiOverlayMode.Inventory;
            bool showPause = navigation.Mode == UiOverlayMode.PauseMenu;

            if (dialogueRoot != null)
            {
                dialogueRoot.SetActive(showDialogue);
            }

            if (showDialogue && dialogueSpeakerText != null)
            {
                dialogueSpeakerText.text = navigation.DialogueSpeaker;
            }

            if (inventoryRoot != null)
            {
                inventoryRoot.SetActive(showInventory);
            }

            if (pauseRoot != null)
            {
                pauseRoot.SetActive(showPause);
            }

            if (objectiveNotepad != null)
            {
                objectiveNotepad.SetModalVisible(navigation.Mode == UiOverlayMode.Objectives);
            }

            RefreshPrompt(interactor != null ? interactor.CurrentTarget : null);

            if (showInventory)
            {
                RefreshInventoryGrid();
            }

            if (showPause)
            {
                RefreshVolumeLabels();
            }
        }

        private void RefreshInventoryGrid()
        {
            if (session == null || session.State == null)
            {
                return;
            }

            ClearanceUiPresenter.BuildInventory(session.State, inventoryBuffer);

            int slotCount = inventorySlotButtons != null ? inventorySlotButtons.Length : 0;
            int selected = inventoryBuffer.Count > 0
                ? Mathf.Clamp(navigation.SelectedItemIndex, 0, inventoryBuffer.Count - 1)
                : -1;

            for (int i = 0; i < slotCount; i++)
            {
                bool hasItem = i < inventoryBuffer.Count;
                bool isSelected = hasItem && i == selected;

                if (inventorySlotButtons[i] != null)
                {
                    inventorySlotButtons[i].interactable = hasItem;
                }

                if (inventorySlotBackgrounds != null && i < inventorySlotBackgrounds.Length && inventorySlotBackgrounds[i] != null)
                {
                    if (slotNormalSprite != null && slotSelectedSprite != null)
                    {
                        inventorySlotBackgrounds[i].sprite = isSelected ? slotSelectedSprite : slotNormalSprite;
                    }

                    inventorySlotBackgrounds[i].color = hasItem ? Color.white : EmptySlotTint;
                }

                if (inventorySlotIcons != null && i < inventorySlotIcons.Length && inventorySlotIcons[i] != null)
                {
                    if (hasItem)
                    {
                        inventorySlotIcons[i].gameObject.SetActive(true);
                        inventorySlotIcons[i].sprite = ResolveIconSprite(inventoryBuffer[i].IconKind);
                        inventorySlotIcons[i].color = OccupiedIconColor;
                    }
                    else
                    {
                        inventorySlotIcons[i].sprite = null;
                        inventorySlotIcons[i].gameObject.SetActive(false);
                    }
                }
            }

            if (selected >= 0 && selected < inventoryBuffer.Count)
            {
                InventoryEntry current = inventoryBuffer[selected];
                SetDetail(current.DisplayName, current.CategoryLabel, current.Description);
            }
            else
            {
                SetDetail("Empty", string.Empty, "Picked-up items and notes will appear here.");
            }
        }

        private Sprite ResolveIconSprite(InventoryIconKind kind)
        {
            if (inventoryIconSprites == null || inventoryIconSprites.Length == 0)
            {
                return null;
            }

            int index = (int)kind;
            if (index < 0 || index >= inventoryIconSprites.Length)
            {
                return inventoryIconSprites[0];
            }

            return inventoryIconSprites[index];
        }

        private void SetDetail(string title, string subtitle, string body)
        {
            if (detailTitleText != null)
            {
                detailTitleText.text = title;
            }

            if (detailSubtitleText != null)
            {
                detailSubtitleText.text = subtitle;
            }

            if (detailBodyText != null)
            {
                detailBodyText.text = body;
            }
        }

        private void RefreshVolumeLabels()
        {
            suppressSliderEvents = true;
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.value = navigation.MasterVolume;
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.value = navigation.MusicVolume;
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = navigation.SfxVolume;
            }

            if (masterVolumeValueText != null)
            {
                masterVolumeValueText.text = $"{Mathf.RoundToInt(navigation.MasterVolume * 100f)}%";
            }

            if (musicVolumeValueText != null)
            {
                musicVolumeValueText.text = $"{Mathf.RoundToInt(navigation.MusicVolume * 100f)}%";
            }

            if (sfxVolumeValueText != null)
            {
                sfxVolumeValueText.text = $"{Mathf.RoundToInt(navigation.SfxVolume * 100f)}%";
            }

            suppressSliderEvents = false;
        }

        private void ApplyTimeAndInputGates()
        {
            if (motor != null)
            {
                motor.SetMovementBlocked(navigation.IsGameplayInputBlocked);
            }

            if (navigation.ShouldPauseTime)
            {
                Time.timeScale = 0f;
                AudioListener.pause = true;
                isPauseTimeApplied = true;
            }
            else if (isPauseTimeApplied)
            {
                RestoreTimeAndAudio();
            }
        }

        private void RestoreTimeAndAudio()
        {
            if (isPauseTimeApplied)
            {
                Time.timeScale = 1f;
                AudioListener.pause = false;
                isPauseTimeApplied = false;
            }
        }
    }
}
