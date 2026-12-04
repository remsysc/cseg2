using System;
using Clearance.Core;
using UnityEngine;

namespace Clearance.Runtime
{
    public sealed class GameSession : MonoBehaviour
    {
        public RunState State { get; private set; }

        public event Action<int> ClockChanged;
        public event Action<int> AttentionChanged;
        public event Action<int, QuestStage> StampEarned;
        public event Action<RunFlag> FlagSet;
        public event Action<InventoryNoteId> NoteCollected;
        public event Action<NotebookPageId> NotebookPageCollected;
        public event Action<KeepsakeId> KeepsakeAdded;
        public event Action<ObjectiveEntry, int> ObjectiveAdded;
        public event Action<ObjectiveEntry, int> ObjectiveCompleted;
        public event Action<int, int> ObjectivePageChanged;
        public event Action ChaseTriggered;
        public event Action BecameLate;

        private void Awake()
        {
            if (State == null)
            {
                Initialize(new RunState());
            }
        }

        private void OnDestroy()
        {
            Unsubscribe(State);
        }

        public void Initialize(RunState runState)
        {
            if (runState == null)
            {
                throw new ArgumentNullException(nameof(runState));
            }

            Unsubscribe(State);
            State = runState;
            Subscribe(State);
        }

        private void Subscribe(RunState runState)
        {
            if (runState == null)
            {
                return;
            }

            runState.ClockChanged += HandleClockChanged;
            runState.AttentionChanged += HandleAttentionChanged;
            runState.StampEarned += HandleStampEarned;
            runState.FlagSet += HandleFlagSet;
            runState.NoteCollected += HandleNoteCollected;
            runState.NotebookPageCollected += HandleNotebookPageCollected;
            runState.KeepsakeAdded += HandleKeepsakeAdded;
            runState.Objectives.ObjectiveAdded += HandleObjectiveAdded;
            runState.Objectives.ObjectiveCompleted += HandleObjectiveCompleted;
            runState.Objectives.PageChanged += HandleObjectivePageChanged;
            runState.ChaseTriggered += HandleChaseTriggered;
            runState.BecameLate += HandleBecameLate;
        }

        private void Unsubscribe(RunState runState)
        {
            if (runState == null)
            {
                return;
            }

            runState.ClockChanged -= HandleClockChanged;
            runState.AttentionChanged -= HandleAttentionChanged;
            runState.StampEarned -= HandleStampEarned;
            runState.FlagSet -= HandleFlagSet;
            runState.NoteCollected -= HandleNoteCollected;
            runState.NotebookPageCollected -= HandleNotebookPageCollected;
            runState.KeepsakeAdded -= HandleKeepsakeAdded;
            runState.Objectives.ObjectiveAdded -= HandleObjectiveAdded;
            runState.Objectives.ObjectiveCompleted -= HandleObjectiveCompleted;
            runState.Objectives.PageChanged -= HandleObjectivePageChanged;
            runState.ChaseTriggered -= HandleChaseTriggered;
            runState.BecameLate -= HandleBecameLate;
        }

        private void HandleClockChanged(int clockMinutes) => ClockChanged?.Invoke(clockMinutes);
        private void HandleAttentionChanged(int attention) => AttentionChanged?.Invoke(attention);
        private void HandleStampEarned(int stamps, QuestStage stage) => StampEarned?.Invoke(stamps, stage);
        private void HandleFlagSet(RunFlag flag) => FlagSet?.Invoke(flag);
        private void HandleNoteCollected(InventoryNoteId noteId) => NoteCollected?.Invoke(noteId);
        private void HandleNotebookPageCollected(NotebookPageId pageId) => NotebookPageCollected?.Invoke(pageId);
        private void HandleKeepsakeAdded(KeepsakeId keepsakeId) => KeepsakeAdded?.Invoke(keepsakeId);
        private void HandleObjectiveAdded(ObjectiveEntry entry, int pageIndex) => ObjectiveAdded?.Invoke(entry, pageIndex);
        private void HandleObjectiveCompleted(ObjectiveEntry entry, int pageIndex) => ObjectiveCompleted?.Invoke(entry, pageIndex);
        private void HandleObjectivePageChanged(int pageIndex, int direction) => ObjectivePageChanged?.Invoke(pageIndex, direction);
        private void HandleChaseTriggered() => ChaseTriggered?.Invoke();
        private void HandleBecameLate() => BecameLate?.Invoke();
    }
}
