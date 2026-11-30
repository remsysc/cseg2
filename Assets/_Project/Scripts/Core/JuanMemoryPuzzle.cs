using System;

namespace Clearance.Core
{
    public enum JuanSearchSpot
    {
        AcaciaTree = 0,
        Bench = 1,
        CrSinks = 2
    }

    public enum JuanSearchOutcome
    {
        Found = 0,
        Wrong = 1,
        AlreadySolved = 2
    }

    public sealed class JuanMemoryPuzzle
    {
        private readonly RunState runState;

        public bool IsSolved { get; private set; }
        public bool IsThirdClueUnlocked { get; private set; }
        public int WrongSearchCount { get; private set; }

        public JuanMemoryPuzzle(RunState runState)
        {
            this.runState = runState ?? throw new ArgumentNullException(nameof(runState));
        }

        public void RequestExtraClue()
        {
            IsThirdClueUnlocked = true;
        }

        public JuanSearchOutcome Search(JuanSearchSpot spot)
        {
            if (IsSolved)
            {
                return JuanSearchOutcome.AlreadySolved;
            }

            if (spot == JuanSearchSpot.Bench)
            {
                IsSolved = true;
                return JuanSearchOutcome.Found;
            }

            WrongSearchCount += 1;
            IsThirdClueUnlocked = true;
            runState.AdvanceClock(ClockCost.WrongSearch);
            return JuanSearchOutcome.Wrong;
        }
    }
}
