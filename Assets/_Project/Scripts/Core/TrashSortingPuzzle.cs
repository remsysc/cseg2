using System;
using System.Collections.Generic;

namespace Clearance.Core
{
    public enum TrashBinType
    {
        Nabubulok = 0,
        DiNabubulok = 1,
        Neither = 2
    }

    public enum TrashItemId
    {
        BananaPeel = 0,
        LeftoverRice = 1,
        DryLeaves = 2,
        PlasticCup = 3,
        StyroBox = 4,
        CandyWrapper = 5,
        ClearanceSlip1987 = 6
    }

    public enum TrashDropOutcome
    {
        Accepted = 0,
        Rejected = 1,
        AlreadyResolved = 2
    }

    public enum KeepSlipOutcome
    {
        Kept = 0,
        NotSlip = 1,
        AlreadyResolved = 2
    }

    public sealed class TrashSortingPuzzle
    {
        public const int TotalSortableItems = 6;
        public const int RejectionPenaltyBatchSize = 3;

        private static readonly Dictionary<TrashItemId, TrashBinType> ExpectedBins = new Dictionary<TrashItemId, TrashBinType>
        {
            { TrashItemId.BananaPeel, TrashBinType.Nabubulok },
            { TrashItemId.LeftoverRice, TrashBinType.Nabubulok },
            { TrashItemId.DryLeaves, TrashBinType.Nabubulok },
            { TrashItemId.PlasticCup, TrashBinType.DiNabubulok },
            { TrashItemId.StyroBox, TrashBinType.DiNabubulok },
            { TrashItemId.CandyWrapper, TrashBinType.DiNabubulok },
            { TrashItemId.ClearanceSlip1987, TrashBinType.Neither }
        };

        private readonly RunState runState;
        private readonly HashSet<TrashItemId> sortedItems = new HashSet<TrashItemId>();

        public int SortedCount => sortedItems.Count;
        public bool IsSlipKept { get; private set; }
        public bool IsComplete => sortedItems.Count == TotalSortableItems && IsSlipKept;
        public int RejectionCount { get; private set; }

        public TrashSortingPuzzle(RunState runState)
        {
            this.runState = runState ?? throw new ArgumentNullException(nameof(runState));
        }

        public static TrashBinType GetExpectedBin(TrashItemId item)
        {
            return ExpectedBins[item];
        }

        public TrashDropOutcome Drop(TrashItemId item, TrashBinType bin)
        {
            if (item == TrashItemId.ClearanceSlip1987)
            {
                if (IsSlipKept)
                {
                    return TrashDropOutcome.AlreadyResolved;
                }

                RecordRejection();
                return TrashDropOutcome.Rejected;
            }

            if (sortedItems.Contains(item))
            {
                return TrashDropOutcome.AlreadyResolved;
            }

            if (bin != TrashBinType.Neither && bin == GetExpectedBin(item))
            {
                sortedItems.Add(item);
                return TrashDropOutcome.Accepted;
            }

            RecordRejection();
            return TrashDropOutcome.Rejected;
        }

        public KeepSlipOutcome Keep(TrashItemId item)
        {
            if (item != TrashItemId.ClearanceSlip1987)
            {
                return KeepSlipOutcome.NotSlip;
            }

            if (IsSlipKept)
            {
                return KeepSlipOutcome.AlreadyResolved;
            }

            IsSlipKept = true;
            runState.AddKeepsake(KeepsakeId.JuanClearanceSlip1987);
            return KeepSlipOutcome.Kept;
        }

        private void RecordRejection()
        {
            RejectionCount += 1;
            if (RejectionCount % RejectionPenaltyBatchSize == 0)
            {
                runState.AdvanceClock(ClockCost.WrongBinBatch);
            }
        }
    }
}
