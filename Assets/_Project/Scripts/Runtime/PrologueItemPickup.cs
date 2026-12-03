using Clearance.Core;
using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class PrologueItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameSession session;
        [SerializeField] private PrologueItemKind itemKind = PrologueItemKind.ClearanceForm;
        [SerializeField] private string displayName = "Object";
        [SerializeField] private string pickupPrompt = "Pick Up Item";
        [SerializeField] private string pickupMessage = "Picked up item.";
        [SerializeField] private string afterPickupPrompt = "Inspect Object";
        [SerializeField] private string afterPickupMessage = "You already picked this up.";

        public PrologueItemKind ItemKind => itemKind;
        public string DisplayName => displayName;

        public string Prompt => IsAlreadyPickedUp() ? afterPickupPrompt : pickupPrompt;

        public void Configure(
            GameSession targetSession,
            PrologueItemKind kind,
            string propName,
            string initialPrompt,
            string collectedMessage,
            string postPickupPrompt,
            string postPickupMessage)
        {
            session = targetSession;
            itemKind = kind;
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
            bool pickedUpNow = context.Session.State.TryPickUpPrologueItem(itemKind);
            string detail = pickedUpNow ? pickupMessage : afterPickupMessage;
            context.ReportFeedback($"{displayName}: {detail}");
        }

        private bool IsAlreadyPickedUp()
        {
            return session != null && session.State != null && session.State.HasPrologueItem(itemKind);
        }
    }
}
