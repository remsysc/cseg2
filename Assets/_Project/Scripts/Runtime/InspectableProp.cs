using Clearance.Core;
using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class InspectableProp : MonoBehaviour, IInteractable
    {
        [SerializeField] private string displayName = "Object";
        [SerializeField] private string inspectPrompt;
        [SerializeField] private string inspectDescription = "Nothing unusual.";
        [SerializeField] private string[] acknowledgeObjectiveIds;
        [SerializeField] private string[] acknowledgeObjectiveTexts;
        [SerializeField] private string acknowledgeDialogueLine;

        public string Prompt => string.IsNullOrEmpty(inspectPrompt) ? $"Inspect {displayName}" : inspectPrompt;

        public void Configure(string propName, string prompt, string description)
        {
            displayName = propName;
            inspectPrompt = prompt;
            inspectDescription = description;
            acknowledgeObjectiveIds = null;
            acknowledgeObjectiveTexts = null;
            acknowledgeDialogueLine = string.Empty;
        }

        public void ConfigureObjectiveAcknowledgment(string[] objectiveIds, string[] objectiveTexts, string dialogueLine)
        {
            acknowledgeObjectiveIds = objectiveIds;
            acknowledgeObjectiveTexts = objectiveTexts;
            acknowledgeDialogueLine = dialogueLine;
        }

        public bool CanInteract(InteractionContext context)
        {
            return true;
        }

        public void Interact(InteractionContext context)
        {
            bool acknowledgedNew = false;
            if (context.Session != null && context.Session.State != null && acknowledgeObjectiveIds != null && acknowledgeObjectiveTexts != null)
            {
                RunState state = context.Session.State;
                int count = Mathf.Min(acknowledgeObjectiveIds.Length, acknowledgeObjectiveTexts.Length);
                for (int i = 0; i < count; i++)
                {
                    string objId = acknowledgeObjectiveIds[i];
                    string objText = acknowledgeObjectiveTexts[i];
                    bool alreadyDone = IsObjectiveConditionMet(state, objId);
                    if (state.AcknowledgeObjective(objId, objText, alreadyDone))
                    {
                        acknowledgedNew = true;
                    }
                }
            }

            if (acknowledgedNew && !string.IsNullOrWhiteSpace(acknowledgeDialogueLine))
            {
                context.ReportFeedback(acknowledgeDialogueLine);
                return;
            }

            context.ReportFeedback($"{displayName}: {inspectDescription}");
        }

        private static bool IsObjectiveConditionMet(RunState state, string objectiveId)
        {
            if (string.Equals(objectiveId, ObjectiveIds.FindClearanceForm, System.StringComparison.Ordinal))
            {
                return state.HasClearanceForm;
            }

            if (string.Equals(objectiveId, ObjectiveIds.FindSchoolId, System.StringComparison.Ordinal))
            {
                return state.HasSchoolId;
            }

            if (string.Equals(objectiveId, ObjectiveIds.FillWaterBucket, System.StringComparison.Ordinal))
            {
                return state.HasSavedWater;
            }

            return false;
        }
    }
}
