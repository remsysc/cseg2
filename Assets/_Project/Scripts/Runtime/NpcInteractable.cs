using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class NpcInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string displayName = "Registrar";
        [SerializeField] private string dialogueLine = "Here is your first clearance stamp.";
        [SerializeField] private string alreadyStampedLine = "You already have my stamp. Head through the door.";
        [SerializeField] private bool grantsStamp = true;
        [SerializeField] private int requiredStampsToGrant = 0;

        private bool stampGranted;

        public string Prompt => $"Talk to {displayName}";

        public void Configure(
            string npcName,
            string line,
            string repeatLine,
            bool shouldGrantStamp,
            int requiredStamps)
        {
            displayName = npcName;
            dialogueLine = line;
            alreadyStampedLine = repeatLine;
            grantsStamp = shouldGrantStamp;
            requiredStampsToGrant = requiredStamps;
        }

        public bool CanInteract(InteractionContext context)
        {
            return context.Session != null;
        }

        public void Interact(InteractionContext context)
        {
            if (grantsStamp && !stampGranted && context.Session.State.Stamps >= requiredStampsToGrant)
            {
                if (context.Session.State.EarnStamp())
                {
                    stampGranted = true;
                    context.ReportFeedback($"{displayName}: {dialogueLine} (Stamp {context.Session.State.Stamps}/5)");
                    return;
                }
            }

            string line = stampGranted ? alreadyStampedLine : dialogueLine;
            context.ReportFeedback($"{displayName}: {line}");
        }
    }
}
