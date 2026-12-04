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
        public int[] Keepsakes;
        public int[] Flags;
        public bool HasCheckpoint;
        public int CheckpointStage;
        public int CheckpointClockMinutes;
        public int CheckpointAttention;
        public int CheckpointStamps;
        public int[] CheckpointNotebookPages;
        public int[] CheckpointKeepsakes;
        public int[] CheckpointFlags;
    }
}
