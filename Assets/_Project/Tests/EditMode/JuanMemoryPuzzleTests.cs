using NUnit.Framework;
using Clearance.Core;

namespace Clearance.Tests.EditMode
{
    public sealed class JuanMemoryPuzzleTests
    {
        [Test]
        public void SearchingBenchSolvesWithZeroTimeCost()
        {
            var state = new RunState();
            var puzzle = new JuanMemoryPuzzle(state);

            JuanSearchOutcome outcome = puzzle.Search(JuanSearchSpot.Bench);

            Assert.That(outcome, Is.EqualTo(JuanSearchOutcome.Found));
            Assert.That(puzzle.IsSolved, Is.True);
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes));
            Assert.That(puzzle.Search(JuanSearchSpot.AcaciaTree), Is.EqualTo(JuanSearchOutcome.AlreadySolved));
        }

        [Test]
        public void WrongSearchChargesTimeAndUnlocksThirdClue()
        {
            var state = new RunState();
            var puzzle = new JuanMemoryPuzzle(state);

            JuanSearchOutcome first = puzzle.Search(JuanSearchSpot.AcaciaTree);
            Assert.That(first, Is.EqualTo(JuanSearchOutcome.Wrong));
            Assert.That(puzzle.IsThirdClueUnlocked, Is.True);
            Assert.That(puzzle.WrongSearchCount, Is.EqualTo(1));
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes + (int)ClockCost.WrongSearch));

            JuanSearchOutcome second = puzzle.Search(JuanSearchSpot.CrSinks);
            Assert.That(second, Is.EqualTo(JuanSearchOutcome.Wrong));
            Assert.That(puzzle.WrongSearchCount, Is.EqualTo(2));
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes + 2 * (int)ClockCost.WrongSearch));
        }

        [Test]
        public void RequestExtraClueUnlocksThirdClueWithoutTimeCost()
        {
            var state = new RunState();
            var puzzle = new JuanMemoryPuzzle(state);

            puzzle.RequestExtraClue();

            Assert.That(puzzle.IsThirdClueUnlocked, Is.True);
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes));
        }
    }
}
