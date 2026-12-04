using NUnit.Framework;
using Clearance.Core;

namespace Clearance.Tests.EditMode
{
    public sealed class TrashSortingPuzzleTests
    {
        [Test]
        public void SixItemsAcceptedInMatchingBinsAndSlipKeptCompletesPuzzle()
        {
            var state = new RunState();
            var puzzle = new TrashSortingPuzzle(state);

            Assert.That(puzzle.Drop(TrashItemId.BananaPeel, TrashBinType.Nabubulok), Is.EqualTo(TrashDropOutcome.Accepted));
            Assert.That(puzzle.Drop(TrashItemId.LeftoverRice, TrashBinType.Nabubulok), Is.EqualTo(TrashDropOutcome.Accepted));
            Assert.That(puzzle.Drop(TrashItemId.DryLeaves, TrashBinType.Nabubulok), Is.EqualTo(TrashDropOutcome.Accepted));
            Assert.That(puzzle.Drop(TrashItemId.PlasticCup, TrashBinType.DiNabubulok), Is.EqualTo(TrashDropOutcome.Accepted));
            Assert.That(puzzle.Drop(TrashItemId.StyroBox, TrashBinType.DiNabubulok), Is.EqualTo(TrashDropOutcome.Accepted));
            Assert.That(puzzle.Drop(TrashItemId.CandyWrapper, TrashBinType.DiNabubulok), Is.EqualTo(TrashDropOutcome.Accepted));
            Assert.That(puzzle.SortedCount, Is.EqualTo(6));
            Assert.That(puzzle.IsComplete, Is.False);

            Assert.That(puzzle.Keep(TrashItemId.ClearanceSlip1987), Is.EqualTo(KeepSlipOutcome.Kept));
            Assert.That(puzzle.IsSlipKept, Is.True);
            Assert.That(puzzle.IsComplete, Is.True);
            Assert.That(state.Keepsakes, Contains.Item(KeepsakeId.JuanClearanceSlip1987));
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes));
        }

        [Test]
        public void PenaltyAppliesOnlyOnEveryThirdRejection()
        {
            var state = new RunState();
            var puzzle = new TrashSortingPuzzle(state);

            Assert.That(puzzle.Drop(TrashItemId.BananaPeel, TrashBinType.DiNabubulok), Is.EqualTo(TrashDropOutcome.Rejected));
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes));

            Assert.That(puzzle.Drop(TrashItemId.PlasticCup, TrashBinType.Nabubulok), Is.EqualTo(TrashDropOutcome.Rejected));
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes));

            Assert.That(puzzle.Drop(TrashItemId.StyroBox, TrashBinType.Nabubulok), Is.EqualTo(TrashDropOutcome.Rejected));
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes + (int)ClockCost.WrongBinBatch));

            Assert.That(puzzle.Drop(TrashItemId.DryLeaves, TrashBinType.DiNabubulok), Is.EqualTo(TrashDropOutcome.Rejected));
            Assert.That(puzzle.Drop(TrashItemId.LeftoverRice, TrashBinType.DiNabubulok), Is.EqualTo(TrashDropOutcome.Rejected));
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes + (int)ClockCost.WrongBinBatch));

            Assert.That(puzzle.Drop(TrashItemId.CandyWrapper, TrashBinType.Nabubulok), Is.EqualTo(TrashDropOutcome.Rejected));
            Assert.That(state.ClockMinutes, Is.EqualTo(RunState.StartClockMinutes + 2 * (int)ClockCost.WrongBinBatch));
        }

        [Test]
        public void ClearanceSlipIsRejectedByBothBins()
        {
            var state = new RunState();
            var puzzle = new TrashSortingPuzzle(state);

            Assert.That(puzzle.Drop(TrashItemId.ClearanceSlip1987, TrashBinType.Nabubulok), Is.EqualTo(TrashDropOutcome.Rejected));
            Assert.That(puzzle.Drop(TrashItemId.ClearanceSlip1987, TrashBinType.DiNabubulok), Is.EqualTo(TrashDropOutcome.Rejected));
            Assert.That(puzzle.RejectionCount, Is.EqualTo(2));
            Assert.That(puzzle.IsSlipKept, Is.False);
            Assert.That(puzzle.Keep(TrashItemId.BananaPeel), Is.EqualTo(KeepSlipOutcome.NotSlip));
        }
    }
}
