using System;
using System.Collections.Generic;
using Clearance.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Clearance.Runtime
{
    public sealed class ObjectiveNotepadView : MonoBehaviour
    {
        private const float RevealDurationSeconds = 0.28f;
        private const float PageTurnDurationSeconds = 0.26f;
        private const float StrikeDurationSeconds = 0.34f;
        private const float WriteCharsPerSecond = 44f;
        private const float RestTiltDegrees = -0.8f;

        private static readonly Color ActiveInkColor = new Color(0.102f, 0.161f, 0.302f, 1f);
        private static readonly Color CompletedInkColor = new Color(0.28f, 0.32f, 0.40f, 0.85f);
        private static readonly Color EmptyInkColor = new Color(0.32f, 0.34f, 0.40f, 0.72f);

        [SerializeField] private GameSession session;
        [SerializeField] private GameObject overlayRoot;
        [SerializeField] private RectTransform notepadRect;
        [SerializeField] private CanvasGroup notepadCanvasGroup;
        [SerializeField] private TMP_Text[] lineTexts;
        [SerializeField] private UnityEngine.UI.Image[] strikeLines;
        [SerializeField] private UnityEngine.UI.Button prevPageButton;
        [SerializeField] private UnityEngine.UI.Button nextPageButton;
        [SerializeField] private TMP_Text pageIndicatorText;
        [SerializeField] private UnityEngine.UI.Button closeButton;

        private readonly List<ObjectiveEntry> pageBuffer = new List<ObjectiveEntry>(ObjectiveNotepadState.MaxEntriesPerPage);
        private readonly HashSet<string> seenWrittenIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> seenCompletedIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly float[] strikeProgress = new float[ObjectiveNotepadState.MaxEntriesPerPage];
        private readonly bool[] strikeAnimating = new bool[ObjectiveNotepadState.MaxEntriesPerPage];
        private readonly float[] writeElapsed = new float[ObjectiveNotepadState.MaxEntriesPerPage];
        private readonly int[] writeTotalChars = new int[ObjectiveNotepadState.MaxEntriesPerPage];
        private readonly bool[] writeAnimating = new bool[ObjectiveNotepadState.MaxEntriesPerPage];

        private bool isModalOpen;
        private bool isRevealing;
        private float revealElapsed;
        private bool isTurningPage;
        private float pageTurnElapsed;
        private int pageTurnDirection;
        private bool pageTurnSwapped;
        private int displayedPageIndex;
        private bool isConfiguredRuntime;

        public event Action CloseRequested;

        public bool IsNotepadVisible => overlayRoot != null && overlayRoot.activeSelf;
        public int DisplayedPageIndex => displayedPageIndex;
        public bool IsAnimating => isRevealing || isTurningPage || AnyRowAnimating();

        private void OnEnable()
        {
            Subscribe();
        }

        private void Start()
        {
            if (overlayRoot != null)
            {
                overlayRoot.SetActive(false);
            }

            isModalOpen = false;
            isConfiguredRuntime = true;
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Update()
        {
            if (!isModalOpen || session == null || session.State == null)
            {
                return;
            }

            HandlePageHotkeys();
            UpdateAnimations(Time.unscaledDeltaTime);
        }

        public void Configure(
            GameSession targetSession,
            GameObject modalOverlayRoot,
            RectTransform rect,
            CanvasGroup canvasGroup,
            TMP_Text[] rowTexts,
            UnityEngine.UI.Image[] rowStrikes,
            UnityEngine.UI.Button previousButton,
            UnityEngine.UI.Button nextButton,
            TMP_Text pageLabel,
            UnityEngine.UI.Button closeBtn)
        {
            if (isConfiguredRuntime)
            {
                Unsubscribe();
            }

            session = targetSession;
            overlayRoot = modalOverlayRoot;
            notepadRect = rect;
            notepadCanvasGroup = canvasGroup;
            lineTexts = rowTexts;
            strikeLines = rowStrikes;
            prevPageButton = previousButton;
            nextPageButton = nextButton;
            pageIndicatorText = pageLabel;
            closeButton = closeBtn;

            if (Application.isPlaying && isActiveAndEnabled)
            {
                Subscribe();
                if (overlayRoot != null)
                {
                    overlayRoot.SetActive(false);
                }

                isModalOpen = false;
                isConfiguredRuntime = true;
            }
        }

        public void SetModalVisible(bool visible)
        {
            if (isModalOpen == visible && IsNotepadVisible == visible)
            {
                return;
            }

            isModalOpen = visible;
            if (overlayRoot != null)
            {
                overlayRoot.SetActive(visible);
            }

            if (!visible)
            {
                isRevealing = false;
                isTurningPage = false;
                return;
            }

            if (session != null && session.State != null)
            {
                displayedPageIndex = session.State.Objectives.CurrentPageIndex;
            }

            isRevealing = true;
            revealElapsed = 0f;
            if (notepadCanvasGroup != null)
            {
                notepadCanvasGroup.alpha = 0f;
            }

            if (notepadRect != null)
            {
                notepadRect.localScale = new Vector3(0.92f, 0.92f, 1f);
                notepadRect.localRotation = Quaternion.Euler(0f, 0f, -3.2f);
            }

            RenderPage(displayedPageIndex, true);
        }

        public void GoToNextPage()
        {
            if (session == null || session.State == null)
            {
                return;
            }

            session.State.Objectives.NextPage();
        }

        public void GoToPreviousPage()
        {
            if (session == null || session.State == null)
            {
                return;
            }

            session.State.Objectives.PreviousPage();
        }

        private void Subscribe()
        {
            if (session != null)
            {
                session.ObjectiveAdded += HandleObjectiveAdded;
                session.ObjectiveCompleted += HandleObjectiveCompleted;
                session.ObjectivePageChanged += HandleObjectivePageChanged;
            }

            if (prevPageButton != null)
            {
                prevPageButton.onClick.AddListener(GoToPreviousPage);
            }

            if (nextPageButton != null)
            {
                nextPageButton.onClick.AddListener(GoToNextPage);
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(OnCloseClicked);
            }
        }

        private void Unsubscribe()
        {
            if (session != null)
            {
                session.ObjectiveAdded -= HandleObjectiveAdded;
                session.ObjectiveCompleted -= HandleObjectiveCompleted;
                session.ObjectivePageChanged -= HandleObjectivePageChanged;
            }

            if (prevPageButton != null)
            {
                prevPageButton.onClick.RemoveListener(GoToPreviousPage);
            }

            if (nextPageButton != null)
            {
                nextPageButton.onClick.RemoveListener(GoToNextPage);
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(OnCloseClicked);
            }
        }

        private void OnCloseClicked()
        {
            CloseRequested?.Invoke();
        }

        private void HandlePageHotkeys()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.leftBracketKey.wasPressedThisFrame || keyboard.pageUpKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
            {
                GoToPreviousPage();
            }
            else if (keyboard.rightBracketKey.wasPressedThisFrame || keyboard.pageDownKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
            {
                GoToNextPage();
            }
        }

        private void HandleObjectiveAdded(ObjectiveEntry entry, int pageIndex)
        {
            displayedPageIndex = pageIndex;
            if (!isModalOpen)
            {
                return;
            }

            RenderPage(displayedPageIndex, true);
        }

        private void HandleObjectiveCompleted(ObjectiveEntry entry, int pageIndex)
        {
            if (!isModalOpen)
            {
                return;
            }

            if (pageIndex != displayedPageIndex)
            {
                displayedPageIndex = pageIndex;
                RenderPage(displayedPageIndex, true);
                return;
            }

            int slot = FindVisibleSlot(entry.Id);
            if (slot >= 0)
            {
                seenCompletedIds.Add(entry.Id);
                if (lineTexts != null && slot < lineTexts.Length && lineTexts[slot] != null)
                {
                    lineTexts[slot].color = CompletedInkColor;
                }

                strikeAnimating[slot] = true;
                strikeProgress[slot] = 0f;
                if (strikeLines != null && slot < strikeLines.Length && strikeLines[slot] != null)
                {
                    strikeLines[slot].gameObject.SetActive(true);
                    strikeLines[slot].fillAmount = 0f;
                }
            }
        }

        private void HandleObjectivePageChanged(int targetPageIndex, int direction)
        {
            displayedPageIndex = targetPageIndex;
            if (!isModalOpen)
            {
                return;
            }

            isTurningPage = true;
            pageTurnElapsed = 0f;
            pageTurnDirection = direction >= 0 ? 1 : -1;
            pageTurnSwapped = false;
        }

        private void RenderPage(int pageIndex, bool animateUnseen)
        {
            if (session == null || session.State == null)
            {
                return;
            }

            ObjectiveNotepadState objectives = session.State.Objectives;
            objectives.GetPageEntries(pageIndex, pageBuffer);

            if (pageBuffer.Count == 0)
            {
                for (int i = 0; i < ObjectiveNotepadState.MaxEntriesPerPage; i++)
                {
                    writeAnimating[i] = false;
                    strikeAnimating[i] = false;
                    if (strikeLines != null && i < strikeLines.Length && strikeLines[i] != null)
                    {
                        strikeLines[i].fillAmount = 0f;
                        strikeLines[i].gameObject.SetActive(false);
                    }

                    if (lineTexts != null && i < lineTexts.Length && lineTexts[i] != null)
                    {
                        if (i == 0)
                        {
                            lineTexts[i].gameObject.SetActive(true);
                            lineTexts[i].text = "(Nothing written down yet.)";
                            lineTexts[i].color = EmptyInkColor;
                            lineTexts[i].maxVisibleCharacters = int.MaxValue;
                        }
                        else
                        {
                            lineTexts[i].text = string.Empty;
                            lineTexts[i].gameObject.SetActive(false);
                        }
                    }
                }

                RefreshPaginationControls(objectives, pageIndex);
                return;
            }

            for (int i = 0; i < ObjectiveNotepadState.MaxEntriesPerPage; i++)
            {
                writeAnimating[i] = false;
                writeElapsed[i] = 0f;
                writeTotalChars[i] = 0;
                strikeAnimating[i] = false;
                strikeProgress[i] = 0f;

                bool hasEntry = i < pageBuffer.Count;
                TMP_Text label = lineTexts != null && i < lineTexts.Length ? lineTexts[i] : null;
                UnityEngine.UI.Image strike = strikeLines != null && i < strikeLines.Length ? strikeLines[i] : null;

                if (!hasEntry)
                {
                    if (label != null)
                    {
                        label.text = string.Empty;
                        label.gameObject.SetActive(false);
                    }

                    if (strike != null)
                    {
                        strike.fillAmount = 0f;
                        strike.gameObject.SetActive(false);
                    }

                    continue;
                }

                ObjectiveEntry entry = pageBuffer[i];
                bool isNewlyWritten = animateUnseen && seenWrittenIds.Add(entry.Id);
                bool isNewlyCompleted = entry.IsCompleted && animateUnseen && seenCompletedIds.Add(entry.Id);

                if (label != null)
                {
                    label.gameObject.SetActive(true);
                    label.text = $"- {entry.Text}";
                    label.color = entry.IsCompleted ? CompletedInkColor : ActiveInkColor;

                    if (isNewlyWritten)
                    {
                        label.ForceMeshUpdate();
                        writeTotalChars[i] = label.textInfo.characterCount;
                        label.maxVisibleCharacters = 0;
                        writeAnimating[i] = true;
                        writeElapsed[i] = 0f;
                    }
                    else
                    {
                        label.maxVisibleCharacters = int.MaxValue;
                    }
                }

                if (strike != null)
                {
                    if (isNewlyCompleted)
                    {
                        strike.gameObject.SetActive(true);
                        strike.fillAmount = 0f;
                        strikeAnimating[i] = true;
                        strikeProgress[i] = 0f;
                    }
                    else if (entry.IsCompleted)
                    {
                        seenCompletedIds.Add(entry.Id);
                        strike.gameObject.SetActive(true);
                        strike.fillAmount = 1f;
                        strikeProgress[i] = 1f;
                    }
                    else
                    {
                        strike.fillAmount = 0f;
                        strike.gameObject.SetActive(false);
                    }
                }
            }

            RefreshPaginationControls(objectives, pageIndex);
        }

        private void RefreshPaginationControls(ObjectiveNotepadState objectives, int pageIndex)
        {
            int pageCount = objectives.PageCount;
            bool multiPage = pageCount > 1;

            if (pageIndicatorText != null)
            {
                pageIndicatorText.text = $"{pageIndex + 1} / {pageCount}";
                pageIndicatorText.gameObject.SetActive(multiPage);
            }

            if (prevPageButton != null)
            {
                prevPageButton.gameObject.SetActive(multiPage);
                prevPageButton.interactable = pageIndex > 0;
            }

            if (nextPageButton != null)
            {
                nextPageButton.gameObject.SetActive(multiPage);
                nextPageButton.interactable = pageIndex < pageCount - 1;
            }
        }

        private void UpdateAnimations(float unscaledDt)
        {
            if (isRevealing)
            {
                revealElapsed += unscaledDt;
                float t = Mathf.Clamp01(revealElapsed / RevealDurationSeconds);
                float eased = 1f - Mathf.Pow(1f - t, 3f);

                if (notepadRect != null)
                {
                    float scale = Mathf.Lerp(0.92f, 1f, eased);
                    float angle = Mathf.Lerp(-3.2f, RestTiltDegrees, eased);
                    notepadRect.localScale = new Vector3(scale, scale, 1f);
                    notepadRect.localRotation = Quaternion.Euler(0f, 0f, angle);
                }

                if (notepadCanvasGroup != null)
                {
                    notepadCanvasGroup.alpha = eased;
                }

                if (t >= 1f)
                {
                    isRevealing = false;
                }
            }

            if (isTurningPage)
            {
                pageTurnElapsed += unscaledDt;
                float t = Mathf.Clamp01(pageTurnElapsed / PageTurnDurationSeconds);

                if (!pageTurnSwapped && t >= 0.5f)
                {
                    pageTurnSwapped = true;
                    RenderPage(displayedPageIndex, true);
                }

                if (notepadRect != null)
                {
                    float scaleX = t < 0.5f
                        ? Mathf.Lerp(1f, 0.08f, t * 2f)
                        : Mathf.Lerp(0.08f, 1f, (t - 0.5f) * 2f);
                    float tilt = RestTiltDegrees + Mathf.Sin(t * Mathf.PI) * (3.2f * pageTurnDirection);
                    notepadRect.localScale = new Vector3(scaleX, 1f, 1f);
                    notepadRect.localRotation = Quaternion.Euler(0f, 0f, tilt);
                }

                if (t >= 1f)
                {
                    isTurningPage = false;
                    if (notepadRect != null)
                    {
                        notepadRect.localScale = Vector3.one;
                        notepadRect.localRotation = Quaternion.Euler(0f, 0f, RestTiltDegrees);
                    }
                }
            }

            for (int i = 0; i < ObjectiveNotepadState.MaxEntriesPerPage; i++)
            {
                if (writeAnimating[i] && lineTexts != null && i < lineTexts.Length && lineTexts[i] != null)
                {
                    writeElapsed[i] += unscaledDt;
                    int visible = Mathf.Min(writeTotalChars[i], Mathf.FloorToInt(writeElapsed[i] * WriteCharsPerSecond));
                    lineTexts[i].maxVisibleCharacters = visible;
                    if (visible >= writeTotalChars[i])
                    {
                        writeAnimating[i] = false;
                        lineTexts[i].maxVisibleCharacters = int.MaxValue;
                    }
                }

                if (strikeAnimating[i] && strikeLines != null && i < strikeLines.Length && strikeLines[i] != null)
                {
                    strikeProgress[i] += unscaledDt / StrikeDurationSeconds;
                    float fill = Mathf.Clamp01(strikeProgress[i]);
                    strikeLines[i].fillAmount = fill;
                    if (fill >= 1f)
                    {
                        strikeAnimating[i] = false;
                    }
                }
            }
        }

        private int FindVisibleSlot(string objectiveId)
        {
            for (int i = 0; i < pageBuffer.Count; i++)
            {
                if (string.Equals(pageBuffer[i].Id, objectiveId, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        private bool AnyRowAnimating()
        {
            for (int i = 0; i < ObjectiveNotepadState.MaxEntriesPerPage; i++)
            {
                if (writeAnimating[i] || strikeAnimating[i])
                {
                    return true;
                }
            }

            return false;
        }
    }
}
