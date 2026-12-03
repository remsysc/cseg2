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
        private readonly HashSet<KeepsakeId> keepsakes = new HashSet<KeepsakeId>();
        private readonly HashSet<RunFlag> flags = new HashSet<RunFlag>();
        private RunCheckpoint checkpoint;

        public QuestStage Stage { get; private set; }
        public int ClockMinutes { get; private set; }
        public int Attention { get; private set; }
        public int Stamps { get; private set; }
        public WatcherState WatcherState { get; private set; }

        public bool IsLate => ClockMinutes >= LateClockMinutes;
        public bool IsSprintUnlocked => Stamps >= 2;
        public bool HasCheckpoint => checkpoint != null;
        public bool HasClearanceForm => HasFlag(RunFlag.PickedUpClearance);
        public bool HasSchoolId => HasFlag(RunFlag.PickedUpSchoolId);
        public bool HasSavedWater => HasFlag(RunFlag.SavedWater);
        public bool CanSaveWater => HasClearanceForm && !HasSavedWater;
        public IReadOnlyCollection<NotebookPageId> NotebookPages => notebookPages;
        public IReadOnlyCollection<KeepsakeId> Keepsakes => keepsakes;
        public IReadOnlyCollection<RunFlag> Flags => flags;
        public bool HasTrueEpilogue => ResolveEnding() == EndingType.Cleared && notebookPages.Count == TotalNotebookPages;

        public event Action<int> ClockChanged;
        public event Action<int> AttentionChanged;
        public event Action<int, QuestStage> StampEarned;
        public event Action<RunFlag> FlagSet;
        public event Action ChaseTriggered;
        public event Action BecameLate;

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
            return notebookPages.Add(pageId);
        }

        public bool AddKeepsake(KeepsakeId keepsakeId)
        {
            return keepsakes.Add(keepsakeId);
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

            return SetFlag(flag);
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
                keepsakes,
                flags);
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
            var data = new RunSaveData
            {
                Stage = (int)Stage,
                ClockMinutes = ClockMinutes,
                Attention = Attention,
                Stamps = Stamps,
                NotebookPages = ToIntArray(notebookPages),
                Keepsakes = ToIntArray(keepsakes),
                Flags = ToIntArray(flags),
                HasCheckpoint = checkpoint != null
            };

            if (checkpoint != null)
            {
                data.CheckpointStage = (int)checkpoint.Stage;
                data.CheckpointClockMinutes = checkpoint.ClockMinutes;
                data.CheckpointAttention = checkpoint.Attention;
                data.CheckpointStamps = checkpoint.Stamps;
                data.CheckpointNotebookPages = ToIntArray(checkpoint.NotebookPages);
                data.CheckpointKeepsakes = ToIntArray(checkpoint.Keepsakes);
                data.CheckpointFlags = ToIntArray(checkpoint.Flags);
            }
            else
            {
                data.CheckpointNotebookPages = Array.Empty<int>();
                data.CheckpointKeepsakes = Array.Empty<int>();
                data.CheckpointFlags = Array.Empty<int>();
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

            if (data.HasCheckpoint)
            {
                state.checkpoint = new RunCheckpoint(
                    (QuestStage)data.CheckpointStage,
                    data.CheckpointClockMinutes,
                    data.CheckpointAttention,
                    data.CheckpointStamps,
                    ConvertEnums<NotebookPageId>(data.CheckpointNotebookPages),
                    ConvertEnums<KeepsakeId>(data.CheckpointKeepsakes),
                    ConvertEnums<RunFlag>(data.CheckpointFlags));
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
    }
}
