using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class InspectableProp : MonoBehaviour, IInteractable
    {
        [SerializeField] private string displayName = "Object";
        [SerializeField] private string inspectPrompt;
        [SerializeField] private string inspectDescription = "Nothing unusual.";

        public string Prompt => string.IsNullOrEmpty(inspectPrompt) ? $"Inspect {displayName}" : inspectPrompt;

        public void Configure(string propName, string prompt, string description)
        {
            displayName = propName;
            inspectPrompt = prompt;
            inspectDescription = description;
        }

        public bool CanInteract(InteractionContext context)
        {
            return true;
        }

        public void Interact(InteractionContext context)
        {
            context.ReportFeedback($"{displayName}: {inspectDescription}");
        }
    }
}
