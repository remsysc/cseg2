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
        public IReadOnlyList<InventoryNoteId> CollectedNotes { get; }
        public IReadOnlyList<KeepsakeId> Keepsakes { get; }
        public IReadOnlyList<RunFlag> Flags { get; }
        public IReadOnlyList<ObjectiveEntry> Objectives { get; }

        public RunCheckpoint(
            QuestStage stage,
            int clockMinutes,
            int attention,
            int stamps,
            IEnumerable<NotebookPageId> notebookPages,
            IEnumerable<InventoryNoteId> collectedNotes,
            IEnumerable<KeepsakeId> keepsakes,
            IEnumerable<RunFlag> flags,
            IEnumerable<ObjectiveEntry> objectives)
        {
            Stage = stage;
            ClockMinutes = clockMinutes;
            Attention = attention;
            Stamps = stamps;
            NotebookPages = new List<NotebookPageId>(notebookPages ?? Array.Empty<NotebookPageId>()).AsReadOnly();
            CollectedNotes = new List<InventoryNoteId>(collectedNotes ?? Array.Empty<InventoryNoteId>()).AsReadOnly();
            Keepsakes = new List<KeepsakeId>(keepsakes ?? Array.Empty<KeepsakeId>()).AsReadOnly();
            Flags = new List<RunFlag>(flags ?? Array.Empty<RunFlag>()).AsReadOnly();
            Objectives = new List<ObjectiveEntry>(objectives ?? Array.Empty<ObjectiveEntry>()).AsReadOnly();
        }
    }
}
