using System;
using System.Collections.Generic;
using System.Text;

namespace Clearance.Core
{
    public enum InventoryIconKind
    {
        ClearanceForm = 0,
        SchoolId = 1,
        Note = 2,
        NotebookPage = 3,
        Coupon = 4,
        OldSlip = 5,
        RelicId = 6,
        Handkerchief = 7
    }

    public readonly struct HudStatusSnapshot
    {
        public string Header { get; }
        public int StampsEarned { get; }
        public int MaxStamps { get; }
        public string ClockText { get; }
        public int AttentionLevel { get; }
        public bool IsWatcherActive { get; }
        public bool IsLate { get; }
        public bool IsSprintUnlocked { get; }
        public int NotebookPagesCollected { get; }
        public int TotalNotebookPages { get; }

        public HudStatusSnapshot(
            string header,
            int stampsEarned,
            int maxStamps,
            string clockText,
            int attentionLevel,
            bool isWatcherActive,
            bool isLate,
            bool isSprintUnlocked,
            int notebookPagesCollected,
            int totalNotebookPages)
        {
            Header = header;
            StampsEarned = stampsEarned;
            MaxStamps = maxStamps;
            ClockText = clockText;
            AttentionLevel = attentionLevel;
            IsWatcherActive = isWatcherActive;
            IsLate = isLate;
            IsSprintUnlocked = isSprintUnlocked;
            NotebookPagesCollected = notebookPagesCollected;
            TotalNotebookPages = totalNotebookPages;
        }
    }

    public readonly struct InventoryEntry
    {
        public string Id { get; }
        public string DisplayName { get; }
        public string CategoryLabel { get; }
        public string Description { get; }
        public InventoryIconKind IconKind { get; }

        public InventoryEntry(
            string id,
            string displayName,
            string categoryLabel,
            string description,
            InventoryIconKind iconKind)
        {
            Id = id;
            DisplayName = displayName;
            CategoryLabel = categoryLabel;
            Description = description;
            IconKind = iconKind;
        }
    }

    public readonly struct DialogueBeat
    {
        public string Speaker { get; }
        public string Body { get; }

        public DialogueBeat(string speaker, string body)
        {
            Speaker = speaker;
            Body = body;
        }
    }

    public static class ClearanceUiPresenter
    {
        public static HudStatusSnapshot BuildStatus(RunState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            string header = state.Stage == QuestStage.Prologue
                ? "PROLOGUE · HOME"
                : $"CLEARANCE · {state.Stamps} / {RunState.MaxStamps}";

            string clockText = state.Stage == QuestStage.Prologue && state.ClockMinutes == RunState.StartClockMinutes
                ? "5:30 AM"
                : RunState.FormatClock(state.ClockMinutes);

            bool isWatcherActive = state.WatcherState != WatcherState.Absent;

            return new HudStatusSnapshot(
                header,
                state.Stamps,
                RunState.MaxStamps,
                clockText,
                state.Attention,
                isWatcherActive,
                state.IsLate,
                state.IsSprintUnlocked,
                state.NotebookPages.Count,
                RunState.TotalNotebookPages);
        }

        public static void BuildInventory(RunState state, List<InventoryEntry> destination)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            destination.Clear();

            if (state.HasClearanceForm)
            {
                destination.Add(new InventoryEntry(
                    "clearance_form",
                    "Clearance Form",
                    $"Key Item · Stamps {state.Stamps}/{RunState.MaxStamps}",
                    BuildClearanceDescription(state),
                    InventoryIconKind.ClearanceForm));
            }

            if (state.HasSchoolId)
            {
                destination.Add(new InventoryEntry(
                    "school_id",
                    "San Isidro School ID",
                    "Student ID",
                    "Luna Cruz · Grade 12, Section Sampaguita. Lanyard slightly frayed from two weeks of fever.",
                    InventoryIconKind.SchoolId));
            }

            if (state.HasNote(InventoryNoteId.MamasNote))
            {
                destination.Add(new InventoryEntry(
                    "note_mama",
                    "Mama's Note",
                    "Note",
                    "Folded neatly beside her alarm clock: \"Sinangag sa mesa, anak. Uwi ka agad.\"",
                    InventoryIconKind.Note));
            }

            if (state.HasNote(InventoryNoteId.ElectricBillNotice))
            {
                destination.Add(new InventoryEntry(
                    "note_electric_bill",
                    "Electric Bill Notice",
                    "Note",
                    "A red-stamped disconnection warning left beside the covered breakfast plate. Final notice before the storm.",
                    InventoryIconKind.Note));
            }

            if (ContainsKeepsake(state, KeepsakeId.JuanCanteenCoupon1987))
            {
                destination.Add(new InventoryEntry(
                    "juan_coupon",
                    "1987 Canteen Coupon",
                    "Item",
                    "Yellowed paper stub stamped S.Y. 1987-1988. Good for three fishballs at Aling Nena's stall.",
                    InventoryIconKind.Coupon));
            }

            if (ContainsKeepsake(state, KeepsakeId.JuanClearanceSlip1987))
            {
                destination.Add(new InventoryEntry(
                    "juan_slip",
                    "Old Clearance Slip (1987)",
                    "Item",
                    "Rolled out of both trash bins. Marked 'Dela Paz, J. - 1987' with a smudged Prefect signature.",
                    InventoryIconKind.OldSlip));
            }

            if (ContainsKeepsake(state, KeepsakeId.JuanRealId1987))
            {
                destination.Add(new InventoryEntry(
                    "juan_id",
                    "Juan's 1987 ID",
                    "Item",
                    "Laminated student ID found beneath the garden bench. The photo is faded by rainwater.",
                    InventoryIconKind.RelicId));
            }

            if (ContainsPage(state, NotebookPageId.RegistrarDrawer))
            {
                destination.Add(new InventoryEntry(
                    "page_registrar",
                    "Page I · Attendance Roll",
                    "Note",
                    "One student per semester since 1987, each the last to clear. Every single line ends in the same ink: 'Cleared - Present.'",
                    InventoryIconKind.NotebookPage));
            }

            if (ContainsPage(state, NotebookPageId.CrStall))
            {
                destination.Add(new InventoryEntry(
                    "page_cr",
                    "Page II · Wet Margin Note",
                    "Note",
                    "\"Sabi ni Sir hintayin ko daw hanggang ma-clear ako. Tumataas na yung tubig.\"",
                    InventoryIconKind.NotebookPage));
            }

            if (ContainsPage(state, NotebookPageId.ClassPhoto1987))
            {
                destination.Add(new InventoryEntry(
                    "page_photo",
                    "Page III · Class Photo 1987",
                    "Note",
                    "Caption beneath the faded frame: \"Sampaguita 1987-88. Absent: Dela Paz, J.\"",
                    InventoryIconKind.NotebookPage));
            }

            if (ContainsPage(state, NotebookPageId.LibraryYearbook))
            {
                destination.Add(new InventoryEntry(
                    "page_yearbook",
                    "Page IV · Perfect Records",
                    "Note",
                    "Yearbook clipping: \"Regional Perfect Records Award, 1987. 100% Attendance. 100% Cleared.\"",
                    InventoryIconKind.NotebookPage));
            }
        }

        public static void ParseDialogueFeedback(string rawFeedback, out string speaker, out string body)
        {
            if (string.IsNullOrWhiteSpace(rawFeedback))
            {
                speaker = string.Empty;
                body = string.Empty;
                return;
            }

            string trimmed = rawFeedback.Trim();
            int colonIndex = trimmed.IndexOf(':');
            if (colonIndex > 0 && colonIndex <= 24)
            {
                string candidateSpeaker = trimmed.Substring(0, colonIndex).Trim();
                string remainder = trimmed.Substring(colonIndex + 1).Trim();
                if (!string.IsNullOrEmpty(candidateSpeaker) && !string.IsNullOrEmpty(remainder))
                {
                    speaker = candidateSpeaker;
                    body = remainder;
                    return;
                }
            }

            speaker = "Luna";
            body = trimmed;
        }

        public static void ParseDialogueBeats(string rawFeedback, List<DialogueBeat> destination)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            destination.Clear();
            if (string.IsNullOrWhiteSpace(rawFeedback))
            {
                return;
            }

            string[] lines = rawFeedback.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                ParseDialogueFeedback(lines[i], out string speaker, out string body);
                if (!string.IsNullOrWhiteSpace(body))
                {
                    destination.Add(new DialogueBeat(speaker, body));
                }
            }
        }

        private static string BuildClearanceDescription(RunState state)
        {
            var sb = new StringBuilder(256);
            sb.AppendLine("Tattered and damp at the corners. Five signatory boxes wait for stamps before 12:00 PM.");
            sb.AppendLine();
            sb.AppendLine(state.Stamps >= 1 ? "[x] 1. Ma'am Luz & Mang Berto" : "[ ] 1. Registrar & Gate");
            sb.AppendLine(state.Stamps >= 2 ? "[x] 2. Juan Dela Paz" : "[ ] 2. Student Council");
            sb.AppendLine(state.Stamps >= 3 ? "[x] 3. Ma'am Reyes" : "[ ] 3. Class Adviser");
            sb.AppendLine(state.Stamps >= 4 ? "[x] 4. Ms. Ofelia" : "[ ] 4. Library");
            sb.Append(state.Stamps >= 5 ? "[x] 5. Aling Nena" : "[ ] 5. Canteen");
            return sb.ToString();
        }

        private static bool ContainsKeepsake(RunState state, KeepsakeId target)
        {
            foreach (KeepsakeId item in state.Keepsakes)
            {
                if (item == target)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsPage(RunState state, NotebookPageId target)
        {
            foreach (NotebookPageId page in state.NotebookPages)
            {
                if (page == target)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
