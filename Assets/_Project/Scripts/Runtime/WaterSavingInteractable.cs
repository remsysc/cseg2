using Clearance.Core;
using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class WaterSavingInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameSession session;
        [SerializeField] private string displayName = "Faucet & Bucket";
        [SerializeField] private string lockedPrompt = "Check Faucet & Bucket";
        [SerializeField] private string readyPrompt = "Fill Water Bucket";
        [SerializeField] private string completedPrompt = "Inspect Full Bucket";
        [SerializeField] private string requiresClearanceMessage = "Mama's blue timba sits beside the faucet. The water pressure is steady for now.";
        [SerializeField] private string savedWaterMessage = "You fill the blue timba with water before another brownout hits. Cold rain drips from the eaves.";
        [SerializeField] private string alreadySavedMessage = "The blue timba is already filled to the brim.";

        public string Prompt
        {
            get
            {
                if (session == null || session.State == null)
                {
                    return lockedPrompt;
                }

                if (session.State.HasSavedWater)
                {
                    return completedPrompt;
                }

                return session.State.CanSaveWater ? readyPrompt : lockedPrompt;
            }
        }

        public void Configure(
            GameSession targetSession,
            string propName,
            string preClearancePrompt,
            string unlockedPrompt,
            string postSavePrompt,
            string blockedMessage,
            string successMessage,
            string repeatMessage)
        {
            session = targetSession;
            displayName = propName;
            lockedPrompt = preClearancePrompt;
            readyPrompt = unlockedPrompt;
            completedPrompt = postSavePrompt;
            requiresClearanceMessage = blockedMessage;
            savedWaterMessage = successMessage;
            alreadySavedMessage = repeatMessage;
        }

        public bool CanInteract(InteractionContext context)
        {
            return context.Session != null;
        }

        public void Interact(InteractionContext context)
        {
            RunState state = context.Session.State;
            PrologueWaterSaveResult result = state.TrySaveWater();
            if (result == PrologueWaterSaveResult.Saved && state.HasClearanceForm && state.HasSchoolId)
            {
                state.AcknowledgeObjective(ObjectiveIds.HeadToSchool, "Head out for San Isidro High");
            }

            string detail = result switch
            {
                PrologueWaterSaveResult.Saved => savedWaterMessage,
                PrologueWaterSaveResult.RequiresClearance => requiresClearanceMessage,
                PrologueWaterSaveResult.AlreadySaved => alreadySavedMessage,
                _ => requiresClearanceMessage
            };

            context.ReportFeedback($"{displayName}: {detail}");
        }
    }
}
