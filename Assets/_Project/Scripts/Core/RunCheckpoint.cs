using System;
using System.Collections.Generic;

namespace Clearance.Core
{
    public sealed class RunCheckpoint
    {
        public QuestStage Stage { get; }
        public int ClockMinutes { get; }
        public int Attention { get; }
        public int Stamps { get; }
        public IReadOnlyList<NotebookPageId> NotebookPages { get; }
        public IReadOnlyList<KeepsakeId> Keepsakes { get; }
        public IReadOnlyList<RunFlag> Flags { get; }

        public RunCheckpoint(
            QuestStage stage,
            int clockMinutes,
            int attention,
            int stamps,
            IEnumerable<NotebookPageId> notebookPages,
            IEnumerable<KeepsakeId> keepsakes,
            IEnumerable<RunFlag> flags)
        {
            Stage = stage;
            ClockMinutes = clockMinutes;
            Attention = attention;
            Stamps = stamps;
            NotebookPages = new List<NotebookPageId>(notebookPages ?? Array.Empty<NotebookPageId>()).AsReadOnly();
            Keepsakes = new List<KeepsakeId>(keepsakes ?? Array.Empty<KeepsakeId>()).AsReadOnly();
            Flags = new List<RunFlag>(flags ?? Array.Empty<RunFlag>()).AsReadOnly();
        }
    }
}
