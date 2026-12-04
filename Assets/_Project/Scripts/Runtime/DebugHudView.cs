using Clearance.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Clearance.Runtime
{
    public sealed class DebugHudView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private bool showDebugStatus;

        private void OnEnable()
        {
            Subscribe();
        }

        private void Start()
        {
            Debug.Assert(session != null, "DebugHudView requires a GameSession reference.");
            Debug.Assert(statusText != null, "DebugHudView requires a statusText reference.");
            ApplyDebugVisibility();
            RefreshStatus();
            RefreshPrompt(interactor != null ? interactor.CurrentTarget : null);
            RefreshFeedback(interactor != null ? interactor.LastFeedback : string.Empty);
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (session == null || session.State == null || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.f12Key.wasPressedThisFrame || Keyboard.current.backquoteKey.wasPressedThisFrame)
            {
                showDebugStatus = !showDebugStatus;
                ApplyDebugVisibility();
                RefreshStatus();
            }

            if (!showDebugStatus)
            {
                return;
            }

            if (Keyboard.current.f1Key.wasPressedThisFrame)
            {
                session.State.AddAttention(1);
            }

            if (Keyboard.current.f2Key.wasPressedThisFrame)
            {
                session.State.AdvanceClock(ClockCost.Detour);
            }

            if (Keyboard.current.f3Key.wasPressedThisFrame)
            {
                session.State.EarnStamp();
            }
#endif
        }

        public void Configure(
            GameSession targetSession,
            PlayerInteractor targetInteractor,
            TMP_Text statusLabel,
            TMP_Text promptLabel,
            TMP_Text feedbackLabel)
        {
            Unsubscribe();
            session = targetSession;
            interactor = targetInteractor;
            statusText = statusLabel;
            promptText = promptLabel;
            feedbackText = feedbackLabel;
            Subscribe();
            ApplyDebugVisibility();
            RefreshStatus();
            RefreshPrompt(interactor != null ? interactor.CurrentTarget : null);
            RefreshFeedback(interactor != null ? interactor.LastFeedback : string.Empty);
        }

        private void ApplyDebugVisibility()
        {
            if (statusText != null)
            {
                statusText.gameObject.SetActive(showDebugStatus);
            }
        }

        private void Subscribe()
        {
            if (session != null)
            {
                session.ClockChanged += HandleClockChanged;
                session.AttentionChanged += HandleAttentionChanged;
                session.StampEarned += HandleStampEarned;
                session.FlagSet += HandleFlagSet;
                session.ChaseTriggered += HandleChaseOrLate;
                session.BecameLate += HandleChaseOrLate;
            }

            if (interactor != null)
            {
                interactor.TargetChanged += RefreshPrompt;
                interactor.FeedbackReported += RefreshFeedback;
            }
        }

        private void Unsubscribe()
        {
            if (session != null)
            {
                session.ClockChanged -= HandleClockChanged;
                session.AttentionChanged -= HandleAttentionChanged;
                session.StampEarned -= HandleStampEarned;
                session.FlagSet -= HandleFlagSet;
                session.ChaseTriggered -= HandleChaseOrLate;
                session.BecameLate -= HandleChaseOrLate;
            }

            if (interactor != null)
            {
                interactor.TargetChanged -= RefreshPrompt;
                interactor.FeedbackReported -= RefreshFeedback;
            }
        }

        private void HandleClockChanged(int _) => RefreshStatus();
        private void HandleAttentionChanged(int _) => RefreshStatus();
        private void HandleStampEarned(int _, QuestStage __) => RefreshStatus();
        private void HandleChaseOrLate() => RefreshStatus();

        private void HandleFlagSet(RunFlag _)
        {
            RefreshStatus();
            RefreshPrompt(interactor != null ? interactor.CurrentTarget : null);
        }

        private void RefreshStatus()
        {
            if (statusText == null || session == null || session.State == null)
            {
                return;
            }

            RunState state = session.State;
            string sprintState = state.IsSprintUnlocked ? "Unlocked" : "Locked";
            statusText.text =
                $"Clock: {RunState.FormatClock(state.ClockMinutes)}  |  Attention: {state.Attention}/6  |  Stamps: {state.Stamps}/5\n" +
                $"Stage: {state.Stage}  |  Watcher: {state.WatcherState}  |  Sprint: {sprintState}\n" +
                "[WASD] Move  [E] Interact  [Shift] Sprint  |  Editor: [F1] +1 Attn  [F2] +15m  [F3] Stamp";
        }

        private void RefreshPrompt(IInteractable target)
        {
            if (promptText == null)
            {
                return;
            }

            promptText.text = target != null ? $"[E] {target.Prompt}" : string.Empty;
        }

        private void RefreshFeedback(string message)
        {
            if (feedbackText == null)
            {
                return;
            }

            feedbackText.text = message ?? string.Empty;
        }
    }
}
