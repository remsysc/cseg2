using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class StairInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptText = "Use Stairs";
        [SerializeField] private string transitionMessage = "Moved to the next floor.";
        [SerializeField] private Vector3 destinationPosition;

        public string Prompt => string.IsNullOrEmpty(promptText) ? "Use Stairs" : promptText;

        public void Configure(string prompt, string message, Vector3 targetPosition)
        {
            promptText = prompt;
            transitionMessage = message;
            destinationPosition = targetPosition;
        }

        public bool CanInteract(InteractionContext context)
        {
            return context.Motor != null;
        }

        public void Interact(InteractionContext context)
        {
            Transform playerTransform = context.Motor.transform;
            playerTransform.position = destinationPosition;
            if (playerTransform.TryGetComponent(out Rigidbody2D body))
            {
                body.linearVelocity = Vector2.zero;
            }

            Physics2D.SyncTransforms();
            context.ReportFeedback(transitionMessage);
        }
    }
}
