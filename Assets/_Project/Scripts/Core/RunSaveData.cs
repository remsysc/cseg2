using System;

namespace Clearance.Core
{
    [Serializable]
    public sealed class RunSaveData
    {
        public int Stage;
        public int ClockMinutes;
        public int Attention;
        public int Stamps;
        public int[] NotebookPages;
        public int[] CollectedNotes;
        public int[] Keepsakes;
        public int[] Flags;
        public string[] ObjectiveIds;
        public string[] ObjectiveTexts;
        public bool[] ObjectiveCompleted;
        public bool HasCheckpoint;
        public int CheckpointStage;
        public int CheckpointClockMinutes;
        public int CheckpointAttention;
        public int CheckpointStamps;
        public int[] CheckpointNotebookPages;
        public int[] CheckpointCollectedNotes;
        public int[] CheckpointKeepsakes;
        public int[] CheckpointFlags;
        public string[] CheckpointObjectiveIds;
        public string[] CheckpointObjectiveTexts;
        public bool[] CheckpointObjectiveCompleted;
    }
}
