using NUnit.Framework;
using Clearance.Core;

namespace Clearance.Tests.EditMode
{
    public sealed class RunStateTests
    {
        [Test]
        public void CleanRunEndsAtTenTwentyCleared()
        {
            var state = new RunState();
            for (int i = 0; i < 10; i++)
            {
                state.AdvanceClock(ClockCost.MandatoryStep);
                if (i % 2 == 1)
                {
                    state.EarnStamp();
                }
            }

            Assert.That(state.ClockMinutes, Is.EqualTo(620));
            Assert.That(RunState.FormatClock(state.ClockMinutes), Is.EqualTo("10:20 AM"));
            Assert.That(state.Stamps, Is.EqualTo(5));
            Assert.That(state.Stage, Is.EqualTo(QuestStage.Finale));
            Assert.That(state.IsLate, Is.False);
            Assert.That(state.ResolveEnding(), Is.EqualTo(EndingType.Cleared));
        }

        [Test]
        public void ReachingNoonTriggersBecameLateAndLateEnding()
        {
            var state = new RunState();
            int lateEvents = 0;
            state.BecameLate += () => lateEvents++;

            for (int i = 0; i < 15; i++)
            {
                state.AdvanceClock(ClockCost.MandatoryStep);
            }

            Assert.That(state.ClockMinutes, Is.EqualTo(720));
            Assert.That(RunState.FormatClock(state.ClockMinutes), Is.EqualTo("12:00 PM"));
            Assert.That(state.IsLate, Is.True);
            Assert.That(lateEvents, Is.EqualTo(1));
            Assert.That(state.ResolveEnding(), Is.EqualTo(EndingType.Late));

            state.AdvanceClock(ClockCost.Detour);
            Assert.That(lateEvents, Is.EqualTo(1));
        }

        [Test]
        public void AttentionClampsBetweenZeroAndSix()
        {
            var state = new RunState();
            state.AddAttention(-5);
            Assert.That(state.Attention, Is.EqualTo(0));

            state.SetStage(QuestStage.Stamp3);
            state.AddAttention(20);
            Assert.That(state.Attention, Is.EqualTo(6));
        }

        [Test]
        public void AttentionCapsAtFiveBeforeStampThreeWithoutChase()
        {
            var state = new RunState();
            int chaseEvents = 0;
            state.ChaseTriggered += () => chaseEvents++;

            state.AddAttention(10);

            Assert.That(state.Attention, Is.EqualTo(5));
            Assert.That(state.WatcherState, Is.EqualTo(WatcherState.Absent));
            Assert.That(chaseEvents, Is.EqualTo(0));
        }

        [Test]
        public void AttentionSixAtStampThreeOrLaterTriggersChase()
        {
            var state = new RunState();
            int chaseEvents = 0;
            state.ChaseTriggered += () => chaseEvents++;

            state.EarnStamp();
            state.EarnStamp();
            Assert.That(state.Stage, Is.EqualTo(QuestStage.Stamp3));
            Assert.That(state.IsSprintUnlocked, Is.True);
            Assert.That(state.WatcherState, Is.EqualTo(WatcherState.Watching));

            state.AddAttention(6);

            Assert.That(state.Attention, Is.EqualTo(6));
            Assert.That(state.WatcherState, Is.EqualTo(WatcherState.Hunting));
            Assert.That(chaseEvents, Is.EqualTo(1));
        }

        [Test]
        public void EarnStampLowersAttentionByOneAndUnlocksSprintAtTwo()
        {
            var state = new RunState();
            state.AddAttention(3);
            Assert.That(state.IsSprintUnlocked, Is.False);

            Assert.That(state.EarnStamp(), Is.True);
            Assert.That(state.Attention, Is.EqualTo(2));
            Assert.That(state.IsSprintUnlocked, Is.False);

            Assert.That(state.EarnStamp(), Is.True);
            Assert.That(state.Attention, Is.EqualTo(1));
            Assert.That(state.IsSprintUnlocked, Is.True);
        }

        [TestCase(0, 620, EndingType.Cleared)]
        [TestCase(2, 719, EndingType.Cleared)]
        [TestCase(3, 620, EndingType.Present)]
        [TestCase(6, 719, EndingType.Present)]
        [TestCase(0, 720, EndingType.Late)]
        [TestCase(3, 720, EndingType.Late)]
        public void EndingResolutionMatchesDesignTable(int attention, int targetMinutes, EndingType expected)
        {
            var state = new RunState();
            state.SetStage(QuestStage.Stamp3);
            state.AddAttention(attention);

            while (state.ClockMinutes < targetMinutes)
            {
                if (targetMinutes - state.ClockMinutes >= 30)
                {
                    state.AdvanceClock(ClockCost.Caught);
                }
                else if (targetMinutes - state.ClockMinutes >= 20)
                {
                    state.AdvanceClock(ClockCost.MandatoryStep);
                }
                else
                {
                    state.AdvanceClock(ClockCost.Detour);
                }
            }

            if (targetMinutes == 719)
            {
                state = new RunState();
                state.SetStage(QuestStage.Stamp3);
                state.AddAttention(attention);
                for (int i = 0; i < 19; i++)
                {
                    state.AdvanceClock(ClockCost.Detour);
                }
            }

            Assert.That(state.ResolveEnding(), Is.EqualTo(expected));
        }

        [Test]
        public void TrueEpilogueRequiresClearedAndAllFourPages()
        {
            var state = new RunState();
            state.CollectNotebookPage(NotebookPageId.RegistrarDrawer);
            state.CollectNotebookPage(NotebookPageId.CrStall);
            state.CollectNotebookPage(NotebookPageId.ClassPhoto1987);
            Assert.That(state.HasTrueEpilogue, Is.False);

            state.CollectNotebookPage(NotebookPageId.LibraryYearbook);
            Assert.That(state.HasTrueEpilogue, Is.True);

            state.SetStage(QuestStage.Stamp3);
            state.AddAttention(3);
            Assert.That(state.HasTrueEpilogue, Is.False);
        }

        [Test]
        public void CheckpointRestoreReturnsExactPriorState()
        {
            var state = new RunState();
            state.AdvanceClock(ClockCost.MandatoryStep);
            state.AddAttention(2);
            state.CollectNotebookPage(NotebookPageId.RegistrarDrawer);
            state.AddKeepsake(KeepsakeId.JuanCanteenCoupon1987);
            state.TryAskWhereStudents();
            state.EarnStamp();

            int checkpointClock = state.ClockMinutes;
            int checkpointAttention = state.Attention;
            int checkpointStamps = state.Stamps;
            QuestStage checkpointStage = state.Stage;

            state.AdvanceClock(ClockCost.Detour);
            state.AddAttention(2);
            state.CollectNotebookPage(NotebookPageId.CrStall);
            state.AddKeepsake(KeepsakeId.JuanRealId1987);

            state.RestoreCheckpoint();

            Assert.That(state.ClockMinutes, Is.EqualTo(checkpointClock));
            Assert.That(state.Attention, Is.EqualTo(checkpointAttention));
            Assert.That(state.Stamps, Is.EqualTo(checkpointStamps));
            Assert.That(state.Stage, Is.EqualTo(checkpointStage));
            Assert.That(state.NotebookPages, Is.EquivalentTo(new[] { NotebookPageId.RegistrarDrawer }));
            Assert.That(state.Keepsakes, Is.EquivalentTo(new[] { KeepsakeId.JuanCanteenCoupon1987 }));
            Assert.That(state.HasFlag(RunFlag.AskedWhereStudents), Is.True);

            state.HandleCapture();
            Assert.That(state.ClockMinutes, Is.EqualTo(checkpointClock + (int)ClockCost.Caught));
        }

        [Test]
        public void SaveDataRoundTripIsLossless()
        {
            var original = new RunState();
            original.AdvanceClock(ClockCost.MandatoryStep);
            original.AddAttention(3);
            original.CollectNotebookPage(NotebookPageId.RegistrarDrawer);
            original.AddKeepsake(KeepsakeId.JuanCanteenCoupon1987);
            original.TryAskWhereStudents();
            original.EarnStamp();
            original.EarnStamp();
            original.CollectNotebookPage(NotebookPageId.LibraryYearbook);
            original.AddAttention(2);

            RunSaveData dto = original.ToSaveData();
            RunState restored = RunState.FromSaveData(dto);

            Assert.That(restored.Stage, Is.EqualTo(original.Stage));
            Assert.That(restored.ClockMinutes, Is.EqualTo(original.ClockMinutes));
            Assert.That(restored.Attention, Is.EqualTo(original.Attention));
            Assert.That(restored.Stamps, Is.EqualTo(original.Stamps));
            Assert.That(restored.WatcherState, Is.EqualTo(original.WatcherState));
            Assert.That(restored.NotebookPages, Is.EquivalentTo(original.NotebookPages));
            Assert.That(restored.Keepsakes, Is.EquivalentTo(original.Keepsakes));
            Assert.That(restored.Flags, Is.EquivalentTo(original.Flags));
            Assert.That(restored.HasCheckpoint, Is.True);

            restored.RestoreCheckpoint();
            original.RestoreCheckpoint();
            Assert.That(restored.ClockMinutes, Is.EqualTo(original.ClockMinutes));
            Assert.That(restored.Attention, Is.EqualTo(original.Attention));
            Assert.That(restored.Stamps, Is.EqualTo(original.Stamps));
            Assert.That(restored.Stage, Is.EqualTo(original.Stage));
            Assert.That(restored.NotebookPages, Is.EquivalentTo(original.NotebookPages));
        }

        [Test]
        public void SavingWaterRequiresClearanceAndIgnoresSchoolIdOnly()
        {
            var state = new RunState();

            Assert.That(state.HasClearanceForm, Is.False);
            Assert.That(state.HasSchoolId, Is.False);
            Assert.That(state.HasSavedWater, Is.False);
            Assert.That(state.CanSaveWater, Is.False);
            Assert.That(state.TrySaveWater(), Is.EqualTo(PrologueWaterSaveResult.RequiresClearance));
            Assert.That(state.HasSavedWater, Is.False);

            Assert.That(state.TryPickUpPrologueItem(PrologueItemKind.SchoolId), Is.True);
            Assert.That(state.TryPickUpPrologueItem(PrologueItemKind.SchoolId), Is.False);
            Assert.That(state.HasSchoolId, Is.True);
            Assert.That(state.CanSaveWater, Is.False);
            Assert.That(state.TrySaveWater(), Is.EqualTo(PrologueWaterSaveResult.RequiresClearance));
            Assert.That(state.HasSavedWater, Is.False);
        }

        [Test]
        public void SavingWaterSucceedsOnlyAfterClearanceAndIsIdempotent()
        {
            var state = new RunState();
            int flagEvents = 0;
            state.FlagSet += _ => flagEvents++;

            Assert.That(state.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm), Is.True);
            Assert.That(state.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm), Is.False);
            Assert.That(state.HasClearanceForm, Is.True);
            Assert.That(state.CanSaveWater, Is.True);
            Assert.That(flagEvents, Is.EqualTo(1));

            Assert.That(state.TrySaveWater(), Is.EqualTo(PrologueWaterSaveResult.Saved));
            Assert.That(state.HasSavedWater, Is.True);
            Assert.That(state.CanSaveWater, Is.False);
            Assert.That(flagEvents, Is.EqualTo(2));

            Assert.That(state.TrySaveWater(), Is.EqualTo(PrologueWaterSaveResult.AlreadySaved));
            Assert.That(flagEvents, Is.EqualTo(2));
        }

        [Test]
        public void PrologueFlagsSurviveCheckpointAndSaveRoundTrip()
        {
            var state = new RunState();
            state.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm);
            state.TryPickUpPrologueItem(PrologueItemKind.SchoolId);
            state.TrySaveWater();
            state.TakeCheckpoint();

            RunState restored = RunState.FromSaveData(state.ToSaveData());
            Assert.That(restored.HasClearanceForm, Is.True);
            Assert.That(restored.HasSchoolId, Is.True);
            Assert.That(restored.HasSavedWater, Is.True);

            restored.RestoreCheckpoint();
            Assert.That(restored.HasClearanceForm, Is.True);
            Assert.That(restored.HasSchoolId, Is.True);
            Assert.That(restored.HasSavedWater, Is.True);
        }

        [Test]
        public void BriefBrownoutEventFiresOnceOnClearancePickupOnly()
        {
            var state = new RunState();
            int brownoutCount = 0;
            state.BriefBrownoutTriggered += () => brownoutCount++;

            state.TryPickUpPrologueItem(PrologueItemKind.SchoolId);
            Assert.That(brownoutCount, Is.EqualTo(0));

            state.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm);
            Assert.That(brownoutCount, Is.EqualTo(1));

            state.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm);
            Assert.That(brownoutCount, Is.EqualTo(1));
        }

        [Test]
        public void BrownoutFlickerStateDipsAndRecoversDeterministically()
        {
            var flicker = new BrownoutFlickerState();
            Assert.That(flicker.IsActive, Is.False);
            Assert.That(flicker.HasTriggered, Is.False);
            Assert.That(flicker.ElectricLightMultiplier, Is.EqualTo(1f));
            Assert.That(flicker.AmbientLightMultiplier, Is.EqualTo(1f));

            flicker.Trigger();
            Assert.That(flicker.IsActive, Is.True);
            Assert.That(flicker.HasTriggered, Is.True);
            Assert.That(flicker.ElectricLightMultiplier, Is.LessThan(0.25f));
            Assert.That(flicker.AmbientLightMultiplier, Is.LessThan(0.9f));

            flicker.Tick(0.60f);
            Assert.That(flicker.IsActive, Is.True);
            Assert.That(flicker.ElectricLightMultiplier, Is.LessThan(0.05f));
            Assert.That(flicker.AmbientLightMultiplier, Is.LessThan(0.55f));

            flicker.Tick(BrownoutFlickerState.TotalDurationSeconds);
            Assert.That(flicker.IsActive, Is.False);
            Assert.That(flicker.ElectricLightMultiplier, Is.EqualTo(1f));
            Assert.That(flicker.AmbientLightMultiplier, Is.EqualTo(1f));
        }
    }
}
