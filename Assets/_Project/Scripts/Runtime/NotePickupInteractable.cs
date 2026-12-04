using Clearance.Core;
using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class NotePickupInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameSession session;
        [SerializeField] private InventoryNoteId noteId = InventoryNoteId.MamasNote;
        [SerializeField] private string displayName = "Note";
        [SerializeField] private string pickupPrompt = "Pick Up Note";
        [SerializeField] private string pickupMessage = "Picked up note.";
        [SerializeField] private string afterPickupPrompt = "Inspect Spot";
        [SerializeField] private string afterPickupMessage = "You already tucked this note into your inventory.";

        public InventoryNoteId NoteId => noteId;
        public string DisplayName => displayName;
        public string Prompt => IsAlreadyCollected() ? afterPickupPrompt : pickupPrompt;

        public void Configure(
            GameSession targetSession,
            InventoryNoteId targetNoteId,
            string propName,
            string initialPrompt,
            string collectedMessage,
            string postPickupPrompt,
            string postPickupMessage)
        {
            session = targetSession;
            noteId = targetNoteId;
            displayName = propName;
            pickupPrompt = initialPrompt;
            pickupMessage = collectedMessage;
            afterPickupPrompt = postPickupPrompt;
            afterPickupMessage = postPickupMessage;
        }

        public bool CanInteract(InteractionContext context)
        {
            return context.Session != null;
        }

        public void Interact(InteractionContext context)
        {
            bool collectedNow = context.Session.State.CollectNote(noteId);
            string detail = collectedNow ? pickupMessage : afterPickupMessage;
            context.ReportFeedback($"{displayName}: {detail}");
        }

        private bool IsAlreadyCollected()
        {
            return session != null && session.State != null && session.State.HasNote(noteId);
        }
    }
}
