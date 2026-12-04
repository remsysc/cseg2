using Clearance.Core;
using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class DoorInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameSession session;
        [SerializeField] private int requiredStamps = 1;
        [SerializeField] private string lockedMessage = "Locked. Stamp 1 required.";
        [SerializeField] private string unlockedMessage = "Door unlocked.";
        [SerializeField] private Collider2D blockingCollider;
        [SerializeField] private SpriteRenderer doorRenderer;
        [SerializeField] private Color lockedColor = new Color(0.68f, 0.24f, 0.22f, 1f);
        [SerializeField] private Color unlockedColor = new Color(0.24f, 0.62f, 0.36f, 0.35f);

        public bool IsOpen { get; private set; }
        public string Prompt => IsOpen ? "Open Door" : $"Door (Requires {requiredStamps} Stamp)";

        private void Awake()
        {
            if (blockingCollider == null)
            {
                blockingCollider = GetComponent<Collider2D>();
            }

            if (doorRenderer == null)
            {
                doorRenderer = GetComponent<SpriteRenderer>();
            }
        }

        private void OnEnable()
        {
            if (session != null)
            {
                session.StampEarned += HandleStampEarned;
            }
        }

        private void Start()
        {
            Debug.Assert(session != null, "DoorInteractable requires a GameSession reference.");
            SyncLockState();
        }

        private void OnDisable()
        {
            if (session != null)
            {
                session.StampEarned -= HandleStampEarned;
            }
        }

        public void Configure(
            GameSession targetSession,
            int stampsRequired,
            Collider2D doorCollider,
            SpriteRenderer renderer)
        {
            if (isActiveAndEnabled && session != null)
            {
                session.StampEarned -= HandleStampEarned;
            }

            session = targetSession;
            requiredStamps = stampsRequired;
            blockingCollider = doorCollider;
            doorRenderer = renderer;

            if (isActiveAndEnabled && session != null)
            {
                session.StampEarned += HandleStampEarned;
            }

            SyncLockState();
        }

        public bool CanInteract(InteractionContext context)
        {
            return !IsOpen;
        }

        public void Interact(InteractionContext context)
        {
            SyncLockState();
            context.ReportFeedback(IsOpen ? unlockedMessage : lockedMessage);
        }

        public void SyncLockState()
        {
            bool unlocked = session != null && session.State != null && session.State.Stamps >= requiredStamps;
            IsOpen = unlocked;

            if (blockingCollider != null)
            {
                blockingCollider.enabled = !unlocked;
            }

            if (doorRenderer != null)
            {
                doorRenderer.color = unlocked ? unlockedColor : lockedColor;
            }
        }

        private void HandleStampEarned(int _, QuestStage __)
        {
            SyncLockState();
        }
    }
}
