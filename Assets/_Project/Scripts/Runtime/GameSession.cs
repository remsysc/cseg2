using System;
using Clearance.Core;
using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class GameSession : MonoBehaviour
    {
        public RunState State { get; private set; }

        public event Action<int> ClockChanged;
        public event Action<int> AttentionChanged;
        public event Action<int, QuestStage> StampEarned;
        public event Action<RunFlag> FlagSet;
        public event Action ChaseTriggered;
        public event Action BecameLate;

        private void Awake()
        {
            if (State == null)
            {
                Initialize(new RunState());
            }
        }

        private void OnDestroy()
        {
            Unsubscribe(State);
        }

        public void Initialize(RunState runState)
        {
            if (runState == null)
            {
                throw new ArgumentNullException(nameof(runState));
            }

            Unsubscribe(State);
            State = runState;
            Subscribe(State);
        }

        private void Subscribe(RunState runState)
        {
            if (runState == null)
            {
                return;
            }

            runState.ClockChanged += HandleClockChanged;
            runState.AttentionChanged += HandleAttentionChanged;
            runState.StampEarned += HandleStampEarned;
            runState.FlagSet += HandleFlagSet;
            runState.ChaseTriggered += HandleChaseTriggered;
            runState.BecameLate += HandleBecameLate;
        }

        private void Unsubscribe(RunState runState)
        {
            if (runState == null)
            {
                return;
            }

            runState.ClockChanged -= HandleClockChanged;
            runState.AttentionChanged -= HandleAttentionChanged;
            runState.StampEarned -= HandleStampEarned;
            runState.FlagSet -= HandleFlagSet;
            runState.ChaseTriggered -= HandleChaseTriggered;
            runState.BecameLate -= HandleBecameLate;
        }

        private void HandleClockChanged(int clockMinutes)
        {
            ClockChanged?.Invoke(clockMinutes);
        }

        private void HandleAttentionChanged(int attention)
        {
            AttentionChanged?.Invoke(attention);
        }

        private void HandleStampEarned(int stamps, QuestStage stage)
        {
            StampEarned?.Invoke(stamps, stage);
        }

        private void HandleFlagSet(RunFlag flag)
        {
            FlagSet?.Invoke(flag);
        }

        private void HandleChaseTriggered()
        {
            ChaseTriggered?.Invoke();
        }

        private void HandleBecameLate()
        {
            BecameLate?.Invoke();
        }
    }
}
