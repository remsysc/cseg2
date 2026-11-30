using System;

namespace Clearance.Runtime
{
    public readonly struct InteractionContext
    {
        public GameSession Session { get; }
        public PlayerMotor Motor { get; }
        private readonly Action<string> feedbackSink;

        public InteractionContext(GameSession session, PlayerMotor motor, Action<string> feedbackSink)
        {
            Session = session;
            Motor = motor;
            this.feedbackSink = feedbackSink;
        }

        public void ReportFeedback(string message)
        {
            feedbackSink?.Invoke(message);
        }
    }

    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract(InteractionContext context);
        void Interact(InteractionContext context);
    }
}
