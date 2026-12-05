using System;
using System.Collections.Generic;

namespace Clearance.Core
{
    public sealed class RunState
    {
        public const int StartClockMinutes = 420;
        public const int LateClockMinutes = 720;
        public const int MinAttention = 0;
        public const int MaxAttentionBeforeStamp3 = 5;
        public const int MaxAttention = 6;
        public const int ClearedMaxAttention = 2;
        public const int SafeZoneAttention = 3;
        public const int MaxStamps = 5;
        public const int TotalNotebookPages = 4;

        private readonly HashSet<NotebookPageId> notebookPages = new HashSet<NotebookPageId>();
        private readonly HashSet<InventoryNoteId> collectedNotes = new HashSet<InventoryNoteId>();
        private readonly HashSet<KeepsakeId> keepsakes = new HashSet<KeepsakeId>();
        private readonly HashSet<RunFlag> flags = new HashSet<RunFlag>();
        private RunCheckpoint checkpoint;

        public QuestStage Stage { get; private set; }
        public int ClockMinutes { get; private set; }
        public int Attention { get; private set; }
        public int Stamps { get; private set; }
        public WatcherState WatcherState { get; private set; }
        public ObjectiveNotepadState Objectives { get; } = new ObjectiveNotepadState();

        public bool IsLate => ClockMinutes >= LateClockMinutes;
        public bool IsSprintUnlocked => Stamps >= 2;
        public bool HasCheckpoint => checkpoint != null;
        public bool HasClearanceForm => HasFlag(RunFlag.PickedUpClearance);
        public bool HasSchoolId => HasFlag(RunFlag.PickedUpSchoolId);
        public bool HasSavedWater => HasFlag(RunFlag.SavedWater);
        public bool CanSaveWater => HasClearanceForm && !HasSavedWater;
        public IReadOnlyCollection<NotebookPageId> NotebookPages => notebookPages;
        public IReadOnlyCollection<InventoryNoteId> CollectedNotes => collectedNotes;
        public IReadOnlyCollection<KeepsakeId> Keepsakes => keepsakes;
        public IReadOnlyCollection<RunFlag> Flags => flags;
        public bool HasTrueEpilogue => ResolveEnding() == EndingType.Cleared && notebookPages.Count == TotalNotebookPages;

        public event Action<int> ClockChanged;
        public event Action<int> AttentionChanged;
        public event Action<int, QuestStage> StampEarned;
        public event Action<RunFlag> FlagSet;
        public event Action<InventoryNoteId> NoteCollected;
        public event Action<NotebookPageId> NotebookPageCollected;
        public event Action<KeepsakeId> KeepsakeAdded;
        public event Action ChaseTriggered;
        public event Action BecameLate;
        public event Action BriefBrownoutTriggered;

        public RunState()
        {
            Stage = QuestStage.Prologue;
            ClockMinutes = StartClockMinutes;
            Attention = MinAttention;
            Stamps = 0;
            WatcherState = WatcherState.Absent;
        }

        public void AdvanceClock(ClockCost cost)
        {
            bool wasLate = IsLate;
            ClockMinutes += (int)cost;
            ClockChanged?.Invoke(ClockMinutes);
            if (!wasLate && IsLate)
            {
                BecameLate?.Invoke();
            }
        }

        public void AddAttention(int delta)
        {
            int cap = Stage < QuestStage.Stamp3 ? MaxAttentionBeforeStamp3 : MaxAttention;
            int next = Math.Clamp(Attention + delta, MinAttention, cap);
            if (next == Attention)
            {
                return;
            }

            Attention = next;
            AttentionChanged?.Invoke(Attention);

            if (Stage >= QuestStage.Stamp3 && Attention == MaxAttention && WatcherState != WatcherState.Hunting)
            {
                WatcherState = WatcherState.Hunting;
                ChaseTriggered?.Invoke();
            }
        }

        public void SetStage(QuestStage stage)
        {
            Stage = stage;
            UpdateWatcherStateFromStage();
        }

        public bool EarnStamp()
        {
            if (Stamps >= MaxStamps)
            {
                return false;
            }

            Stamps += 1;
            Stage = MapStageForStampCount(Stamps);
            UpdateWatcherStateFromStage();

            int loweredAttention = Math.Clamp(Attention - 1, MinAttention, MaxAttention);
            if (loweredAttention != Attention)
            {
                Attention = loweredAttention;
                AttentionChanged?.Invoke(Attention);
            }

            TakeCheckpoint();
            StampEarned?.Invoke(Stamps, Stage);
            return true;
        }

        public void EndChaseAtSafeZone()
        {
            WatcherState = Stage >= QuestStage.Stamp3 ? WatcherState.Watching : WatcherState.Absent;
            if (Attention != SafeZoneAttention)
            {
                Attention = SafeZoneAttention;
                AttentionChanged?.Invoke(Attention);
            }
        }

        public bool CollectNotebookPage(NotebookPageId pageId)
        {
            if (!notebookPages.Add(pageId))
            {
                return false;
            }

            NotebookPageCollected?.Invoke(pageId);
            return true;
        }

        public bool CollectNote(InventoryNoteId noteId)
        {
            if (!collectedNotes.Add(noteId))
            {
                return false;
            }

            NoteCollected?.Invoke(noteId);
            return true;
        }

        public bool HasNote(InventoryNoteId noteId)
        {
            return collectedNotes.Contains(noteId);
        }

        public bool AddKeepsake(KeepsakeId keepsakeId)
        {
            if (!keepsakes.Add(keepsakeId))
            {
                return false;
            }

            KeepsakeAdded?.Invoke(keepsakeId);
            return true;
        }

        public bool AcknowledgeObjective(string id, string text, bool alreadyCompleted = false)
        {
            return Objectives.TryAcknowledge(id, text, alreadyCompleted);
        }

        public bool CompleteObjective(string id)
        {
            return Objectives.TryComplete(id);
        }

        public bool SetFlag(RunFlag flag)
        {
            if (!flags.Add(flag))
            {
                return false;
            }

            FlagSet?.Invoke(flag);
            return true;
        }

        public bool HasFlag(RunFlag flag)
        {
            return flags.Contains(flag);
        }

        public bool HasPrologueItem(PrologueItemKind item)
        {
            return item switch
            {
                PrologueItemKind.ClearanceForm => HasClearanceForm,
                PrologueItemKind.SchoolId => HasSchoolId,
                _ => throw new ArgumentOutOfRangeException(nameof(item), item, "Unsupported prologue item.")
            };
        }

        public bool TryPickUpPrologueItem(PrologueItemKind item)
        {
            RunFlag flag = item switch
            {
                PrologueItemKind.ClearanceForm => RunFlag.PickedUpClearance,
                PrologueItemKind.SchoolId => RunFlag.PickedUpSchoolId,
                _ => throw new ArgumentOutOfRangeException(nameof(item), item, "Unsupported prologue item.")
            };

            bool pickedUp = SetFlag(flag);
            if (!pickedUp)
            {
                return false;
            }

            string objectiveId = item == PrologueItemKind.ClearanceForm
                ? ObjectiveIds.FindClearanceForm
                : ObjectiveIds.FindSchoolId;
            Objectives.TryComplete(objectiveId);
            if (item == PrologueItemKind.ClearanceForm)
            {
                BriefBrownoutTriggered?.Invoke();
            }

            return true;
        }

        public PrologueWaterSaveResult TrySaveWater()
        {
            if (HasSavedWater)
            {
                return PrologueWaterSaveResult.AlreadySaved;
            }

            if (!HasClearanceForm)
            {
                return PrologueWaterSaveResult.RequiresClearance;
            }

            SetFlag(RunFlag.SavedWater);
            Objectives.TryComplete(ObjectiveIds.FillWaterBucket);
            return PrologueWaterSaveResult.Saved;
        }

        public bool TryAskWhereStudents()
        {
            if (!SetFlag(RunFlag.AskedWhereStudents))
            {
                return false;
            }

            AddAttention(1);
            return true;
        }

        public void TakeCheckpoint()
        {
            checkpoint = new RunCheckpoint(
                Stage,
                ClockMinutes,
                Attention,
                Stamps,
                notebookPages,
                collectedNotes,
                keepsakes,
                flags,
                Objectives.Entries);
        }

        public void RestoreCheckpoint()
        {
            if (checkpoint == null)
            {
                throw new InvalidOperationException("Cannot restore checkpoint before one has been taken.");
            }

            int previousClock = ClockMinutes;
            int previousAttention = Attention;

            Stage = checkpoint.Stage;
            ClockMinutes = checkpoint.ClockMinutes;
            Attention = checkpoint.Attention;
            Stamps = checkpoint.Stamps;

            notebookPages.Clear();
            foreach (NotebookPageId page in checkpoint.NotebookPages)
            {
                notebookPages.Add(page);
            }

            collectedNotes.Clear();
            foreach (InventoryNoteId note in checkpoint.CollectedNotes)
            {
                collectedNotes.Add(note);
            }

            keepsakes.Clear();
            foreach (KeepsakeId keepsake in checkpoint.Keepsakes)
            {
                keepsakes.Add(keepsake);
            }

            flags.Clear();
            foreach (RunFlag flag in checkpoint.Flags)
            {
                flags.Add(flag);
            }

            Objectives.CopyFrom(checkpoint.Objectives);

            WatcherState = Stage >= QuestStage.Stamp3 ? WatcherState.Watching : WatcherState.Absent;

            if (ClockMinutes != previousClock)
            {
                ClockChanged?.Invoke(ClockMinutes);
            }

            if (Attention != previousAttention)
            {
                AttentionChanged?.Invoke(Attention);
            }
        }

        public void HandleCapture()
        {
            RestoreCheckpoint();
            AdvanceClock(ClockCost.Caught);
        }

        public EndingType ResolveEnding()
        {
            if (ClockMinutes >= LateClockMinutes)
            {
                return EndingType.Late;
            }

            return Attention <= ClearedMaxAttention ? EndingType.Cleared : EndingType.Present;
        }

        public RunSaveData ToSaveData()
        {
            SerializeObjectives(Objectives.Entries, out string[] objIds, out string[] objTexts, out bool[] objCompleted);

            var data = new RunSaveData
            {
                Stage = (int)Stage,
                ClockMinutes = ClockMinutes,
                Attention = Attention,
                Stamps = Stamps,
                NotebookPages = ToIntArray(notebookPages),
                CollectedNotes = ToIntArray(collectedNotes),
                Keepsakes = ToIntArray(keepsakes),
                Flags = ToIntArray(flags),
                ObjectiveIds = objIds,
                ObjectiveTexts = objTexts,
                ObjectiveCompleted = objCompleted,
                HasCheckpoint = checkpoint != null
            };

            if (checkpoint != null)
            {
                SerializeObjectives(checkpoint.Objectives, out string[] cpObjIds, out string[] cpObjTexts, out bool[] cpObjCompleted);
                data.CheckpointStage = (int)checkpoint.Stage;
                data.CheckpointClockMinutes = checkpoint.ClockMinutes;
                data.CheckpointAttention = checkpoint.Attention;
                data.CheckpointStamps = checkpoint.Stamps;
                data.CheckpointNotebookPages = ToIntArray(checkpoint.NotebookPages);
                data.CheckpointCollectedNotes = ToIntArray(checkpoint.CollectedNotes);
                data.CheckpointKeepsakes = ToIntArray(checkpoint.Keepsakes);
                data.CheckpointFlags = ToIntArray(checkpoint.Flags);
                data.CheckpointObjectiveIds = cpObjIds;
                data.CheckpointObjectiveTexts = cpObjTexts;
                data.CheckpointObjectiveCompleted = cpObjCompleted;
            }
            else
            {
                data.CheckpointNotebookPages = Array.Empty<int>();
                data.CheckpointCollectedNotes = Array.Empty<int>();
                data.CheckpointKeepsakes = Array.Empty<int>();
                data.CheckpointFlags = Array.Empty<int>();
                data.CheckpointObjectiveIds = Array.Empty<string>();
                data.CheckpointObjectiveTexts = Array.Empty<string>();
                data.CheckpointObjectiveCompleted = Array.Empty<bool>();
            }

            return data;
        }

        public static RunState FromSaveData(RunSaveData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var state = new RunState
            {
                Stage = (QuestStage)data.Stage,
                ClockMinutes = data.ClockMinutes,
                Attention = Math.Clamp(data.Attention, MinAttention, MaxAttention),
                Stamps = Math.Clamp(data.Stamps, 0, MaxStamps)
            };

            state.UpdateWatcherStateFromStage();

            if (data.NotebookPages != null)
            {
                foreach (int value in data.NotebookPages)
                {
                    state.notebookPages.Add((NotebookPageId)value);
                }
            }

            if (data.CollectedNotes != null)
            {
                foreach (int value in data.CollectedNotes)
                {
                    state.collectedNotes.Add((InventoryNoteId)value);
                }
            }

            if (data.Keepsakes != null)
            {
                foreach (int value in data.Keepsakes)
                {
                    state.keepsakes.Add((KeepsakeId)value);
                }
            }

            if (data.Flags != null)
            {
                foreach (int value in data.Flags)
                {
                    state.flags.Add((RunFlag)value);
                }
            }

            state.Objectives.CopyFrom(DeserializeObjectives(data.ObjectiveIds, data.ObjectiveTexts, data.ObjectiveCompleted));

            if (data.HasCheckpoint)
            {
                state.checkpoint = new RunCheckpoint(
                    (QuestStage)data.CheckpointStage,
                    data.CheckpointClockMinutes,
                    data.CheckpointAttention,
                    data.CheckpointStamps,
                    ConvertEnums<NotebookPageId>(data.CheckpointNotebookPages),
                    ConvertEnums<InventoryNoteId>(data.CheckpointCollectedNotes),
                    ConvertEnums<KeepsakeId>(data.CheckpointKeepsakes),
                    ConvertEnums<RunFlag>(data.CheckpointFlags),
                    DeserializeObjectives(data.CheckpointObjectiveIds, data.CheckpointObjectiveTexts, data.CheckpointObjectiveCompleted));
            }

            return state;
        }

        public static string FormatClock(int minutes)
        {
            int clamped = Math.Max(0, minutes);
            int hour24 = (clamped / 60) % 24;
            int minute = clamped % 60;
            string period = hour24 >= 12 ? "PM" : "AM";
            int hour12 = hour24 % 12;
            if (hour12 == 0)
            {
                hour12 = 12;
            }

            return $"{hour12}:{minute:00} {period}";
        }

        private void UpdateWatcherStateFromStage()
        {
            if (Stage < QuestStage.Stamp3)
            {
                WatcherState = WatcherState.Absent;
                return;
            }

            if (WatcherState != WatcherState.Hunting)
            {
                WatcherState = WatcherState.Watching;
            }
        }

        private static QuestStage MapStageForStampCount(int stamps)
        {
            return stamps switch
            {
                1 => QuestStage.Stamp2,
                2 => QuestStage.Stamp3,
                3 => QuestStage.Stamp4,
                4 => QuestStage.Stamp5,
                5 => QuestStage.Finale,
                _ => throw new ArgumentOutOfRangeException(nameof(stamps), stamps, "Stamp count must be between 1 and 5.")
            };
        }

        private static int[] ToIntArray<T>(IEnumerable<T> values) where T : Enum
        {
            var list = new List<int>();
            foreach (T value in values)
            {
                list.Add(Convert.ToInt32(value));
            }

            list.Sort();
            return list.ToArray();
        }

        private static IEnumerable<T> ConvertEnums<T>(int[] values) where T : Enum
        {
            if (values == null)
            {
                yield break;
            }

            foreach (int value in values)
            {
                yield return (T)Enum.ToObject(typeof(T), value);
            }
        }

        private static void SerializeObjectives(
            IReadOnlyList<ObjectiveEntry> source,
            out string[] ids,
            out string[] texts,
            out bool[] completed)
        {
            if (source == null || source.Count == 0)
            {
                ids = Array.Empty<string>();
                texts = Array.Empty<string>();
                completed = Array.Empty<bool>();
                return;
            }

            ids = new string[source.Count];
            texts = new string[source.Count];
            completed = new bool[source.Count];
            for (int i = 0; i < source.Count; i++)
            {
                ids[i] = source[i].Id;
                texts[i] = source[i].Text;
                completed[i] = source[i].IsCompleted;
            }
        }

        private static IEnumerable<ObjectiveEntry> DeserializeObjectives(string[] ids, string[] texts, bool[] completed)
        {
            if (ids == null || texts == null)
            {
                yield break;
            }

            int count = Math.Min(ids.Length, texts.Length);
            for (int i = 0; i < count; i++)
            {
                bool isDone = completed != null && i < completed.Length && completed[i];
                if (!string.IsNullOrWhiteSpace(ids[i]) && !string.IsNullOrWhiteSpace(texts[i]))
                {
                    yield return new ObjectiveEntry(ids[i], texts[i], isDone);
                }
            }
        }
    }
}
