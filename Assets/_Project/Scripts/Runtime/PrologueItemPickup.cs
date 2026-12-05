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
        [SerializeField] private string[] pickupFollowUpLines = new string[0];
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
            pickupFollowUpLines = new string[0];
            afterPickupPrompt = postPickupPrompt;
            afterPickupMessage = postPickupMessage;
        }

        public void ConfigureFollowUpDialogue(params string[] lines)
        {
            pickupFollowUpLines = lines ?? new string[0];
        }

        public bool CanInteract(InteractionContext context)
        {
            return context.Session != null;
        }

        public void Interact(InteractionContext context)
        {
            RunState state = context.Session.State;
            bool pickedUpNow = state.TryPickUpPrologueItem(itemKind);
            if (pickedUpNow && itemKind == PrologueItemKind.ClearanceForm)
            {
                state.AcknowledgeObjective(ObjectiveIds.FillWaterBucket, "Fill the backyard water bucket", state.HasSavedWater);
            }

            if (pickedUpNow && state.HasClearanceForm && state.HasSchoolId && state.HasSavedWater)
            {
                state.AcknowledgeObjective(ObjectiveIds.HeadToSchool, "Head out for San Isidro High");
            }

            string detail = pickedUpNow ? pickupMessage : afterPickupMessage;
            if (pickedUpNow && pickupFollowUpLines != null && pickupFollowUpLines.Length > 0)
            {
                string combined = $"{displayName}: {detail}\n{string.Join("\n", pickupFollowUpLines)}";
                context.ReportFeedback(combined);
                return;
            }

            context.ReportFeedback($"{displayName}: {detail}");
        }

        private bool IsAlreadyPickedUp()
        {
            return session != null && session.State != null && session.State.HasPrologueItem(itemKind);
        }
    }
}
