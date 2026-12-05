using System.Collections.Generic;
using Clearance.Core;
using NUnit.Framework;

namespace Clearance.Tests.EditMode
{
    public sealed class UiNavigationStateTests
    {
        [Test]
        public void DefaultStateIsGameplayHudAndUnblocked()
        {
            var nav = new UiNavigationState();

            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.GameplayHud));
            Assert.That(nav.IsGameplayInputBlocked, Is.False);
            Assert.That(nav.ShouldPauseTime, Is.False);
            Assert.That(nav.HasDialogue, Is.False);
        }

        [Test]
        public void OpenAndDismissDialogueBlocksInputWithoutPausingTime()
        {
            var nav = new UiNavigationState();
            nav.OpenDialogue("Mang Berto", "Walang clearance, walang uwian.");

            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.Dialogue));
            Assert.That(nav.IsGameplayInputBlocked, Is.True);
            Assert.That(nav.ShouldPauseTime, Is.False);
            Assert.That(nav.HasDialogue, Is.True);
            Assert.That(nav.DialogueSpeaker, Is.EqualTo("Mang Berto"));
            Assert.That(nav.DialogueBody, Is.EqualTo("Walang clearance, walang uwian."));

            nav.DismissDialogue();

            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.GameplayHud));
            Assert.That(nav.IsGameplayInputBlocked, Is.False);
            Assert.That(nav.HasDialogue, Is.False);
        }

        [Test]
        public void ToggleInventorySupportsTwoDimensionalGridNavigation()
        {
            var nav = new UiNavigationState();
            nav.ToggleInventory();

            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.Inventory));
            Assert.That(nav.IsGameplayInputBlocked, Is.True);
            Assert.That(nav.ShouldPauseTime, Is.False);
            Assert.That(nav.SelectedItemIndex, Is.EqualTo(0));

            nav.MoveGridSelection(1, 0, 4, 6);
            Assert.That(nav.SelectedItemIndex, Is.EqualTo(1));

            nav.MoveGridSelection(0, 1, 4, 6);
            Assert.That(nav.SelectedItemIndex, Is.EqualTo(5));

            nav.MoveGridSelection(1, 0, 4, 6);
            Assert.That(nav.SelectedItemIndex, Is.EqualTo(5));

            nav.MoveGridSelection(0, -1, 4, 6);
            Assert.That(nav.SelectedItemIndex, Is.EqualTo(1));

            nav.TogglePause();
            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.GameplayHud));
        }

        [Test]
        public void TogglePausePausesTimeAndResumesCleanly()
        {
            var nav = new UiNavigationState();
            nav.TogglePause();

            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.PauseMenu));
            Assert.That(nav.ShouldPauseTime, Is.True);
            Assert.That(nav.IsGameplayInputBlocked, Is.True);

            nav.OpenInventory();
            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.Inventory));
            Assert.That(nav.ShouldPauseTime, Is.False);

            nav.OpenObjectives();
            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.Objectives));
            Assert.That(nav.ShouldPauseTime, Is.False);
            Assert.That(nav.IsGameplayInputBlocked, Is.True);

            nav.CloseOverlay();
            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.GameplayHud));
            Assert.That(nav.ShouldPauseTime, Is.False);
            Assert.That(nav.IsGameplayInputBlocked, Is.False);
        }

        [Test]
        public void InventoryStartsCompletelyEmptyAndAddsOnlyPickedUpItemsAndNotes()
        {
            var state = new RunState();
            var inventory = new List<InventoryEntry>();

            ClearanceUiPresenter.BuildInventory(state, inventory);
            Assert.That(inventory.Count, Is.EqualTo(0));
            Assert.That(state.Objectives.HasObjectives, Is.False);

            Assert.That(state.CollectNote(InventoryNoteId.MamasNote), Is.True);
            Assert.That(state.Objectives.HasObjectives, Is.False);

            ClearanceUiPresenter.BuildInventory(state, inventory);
            Assert.That(inventory.Count, Is.EqualTo(1));
            Assert.That(inventory[0].Id, Is.EqualTo("note_mama"));
            Assert.That(inventory[0].IconKind, Is.EqualTo(InventoryIconKind.Note));

            state.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm);
            state.TryPickUpPrologueItem(PrologueItemKind.SchoolId);
            state.TrySaveWater();

            ClearanceUiPresenter.BuildInventory(state, inventory);
            Assert.That(inventory.Count, Is.EqualTo(3));
            Assert.That(inventory.Exists(i => i.Id == "clearance_form"), Is.True);
            Assert.That(inventory.Exists(i => i.Id == "school_id"), Is.True);
            Assert.That(inventory.Exists(i => i.Id == "note_mama"), Is.True);
            Assert.That(inventory.Exists(i => i.Id == "saved_water"), Is.False);
        }

        [Test]
        public void DynamicObjectivesPaginateCompleteAndRoundTripThroughSave()
        {
            var state = new RunState();
            Assert.That(state.Objectives.HasObjectives, Is.False);
            Assert.That(state.Objectives.PageCount, Is.EqualTo(1));

            Assert.That(state.AcknowledgeObjective(ObjectiveIds.FindClearanceForm, "Find my Clearance Form"), Is.True);
            Assert.That(state.AcknowledgeObjective(ObjectiveIds.FindSchoolId, "Find my San Isidro ID"), Is.True);
            Assert.That(state.AcknowledgeObjective(ObjectiveIds.FillWaterBucket, "Fill the backyard water bucket"), Is.True);
            Assert.That(state.AcknowledgeObjective(ObjectiveIds.HeadToSchool, "Head out for San Isidro High"), Is.True);
            Assert.That(state.Objectives.PageCount, Is.EqualTo(1));
            Assert.That(state.Objectives.HasNextPage, Is.False);

            Assert.That(state.AcknowledgeObjective("campus_stamp_1", "Visit the Registrar"), Is.True);
            Assert.That(state.Objectives.PageCount, Is.EqualTo(2));
            Assert.That(state.Objectives.CurrentPageIndex, Is.EqualTo(1));
            Assert.That(state.Objectives.HasPreviousPage, Is.True);
            Assert.That(state.Objectives.HasNextPage, Is.False);

            Assert.That(state.Objectives.PreviousPage(), Is.True);
            Assert.That(state.Objectives.CurrentPageIndex, Is.EqualTo(0));
            Assert.That(state.Objectives.HasNextPage, Is.True);

            var pageZero = new List<ObjectiveEntry>();
            state.Objectives.GetPageEntries(0, pageZero);
            Assert.That(pageZero.Count, Is.EqualTo(4));

            Assert.That(state.Objectives.NextPage(), Is.True);
            Assert.That(state.Objectives.CurrentPageIndex, Is.EqualTo(1));

            state.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm);
            Assert.That(state.Objectives.IsCompleted(ObjectiveIds.FindClearanceForm), Is.True);
            Assert.That(state.Objectives.IsCompleted(ObjectiveIds.FindSchoolId), Is.False);

            state.TakeCheckpoint();
            RunState restored = RunState.FromSaveData(state.ToSaveData());
            Assert.That(restored.Objectives.Entries.Count, Is.EqualTo(5));
            Assert.That(restored.Objectives.IsCompleted(ObjectiveIds.FindClearanceForm), Is.True);
            Assert.That(restored.Objectives.IsCompleted(ObjectiveIds.FindSchoolId), Is.False);
        }

        [Test]
        public void StatusHeaderUsesEnglishWithoutTagalog()
        {
            var state = new RunState();
            HudStatusSnapshot initial = ClearanceUiPresenter.BuildStatus(state);

            Assert.That(initial.Header, Is.EqualTo("PROLOGUE · HOME"));
            Assert.That(initial.ClockText, Is.EqualTo("5:30 AM"));

            state.EarnStamp();
            state.EarnStamp();
            state.EarnStamp();
            HudStatusSnapshot midCampus = ClearanceUiPresenter.BuildStatus(state);
            Assert.That(midCampus.StampsEarned, Is.EqualTo(3));
            Assert.That(midCampus.IsSprintUnlocked, Is.True);
            Assert.That(midCampus.IsWatcherActive, Is.True);
        }

        [Test]
        public void PresenterParsesSpeakerPrefixOrDefaultsToLuna()
        {
            ClearanceUiPresenter.ParseDialogueFeedback("Ma'am Luz: Matagal ka na naming hinihintay.", out string speaker, out string body);
            Assert.That(speaker, Is.EqualTo("Ma'am Luz"));
            Assert.That(body, Is.EqualTo("Matagal ka na naming hinihintay."));

            ClearanceUiPresenter.ParseDialogueFeedback("You fill the blue timba with water.", out string defaultSpeaker, out string defaultBody);
            Assert.That(defaultSpeaker, Is.EqualTo("Luna"));
            Assert.That(defaultBody, Is.EqualTo("You fill the blue timba with water."));
        }

        [Test]
        public void DialogueSequenceStepsThroughSeparateBeatsAndClosesOnFinalDismiss()
        {
            var beats = new List<DialogueBeat>();
            ClearanceUiPresenter.ParseDialogueBeats(
                "Spare Worktable: Picked up your tattered Clearance Form.\nLuna: The power is unstable...\nLuna: I should fill the backyard water bucket.",
                beats);

            Assert.That(beats.Count, Is.EqualTo(3));
            Assert.That(beats[0].Speaker, Is.EqualTo("Spare Worktable"));
            Assert.That(beats[1].Speaker, Is.EqualTo("Luna"));
            Assert.That(beats[1].Body, Is.EqualTo("The power is unstable..."));
            Assert.That(beats[2].Speaker, Is.EqualTo("Luna"));
            Assert.That(beats[2].Body, Is.EqualTo("I should fill the backyard water bucket."));

            var nav = new UiNavigationState();
            nav.OpenDialogueSequence(beats);
            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.Dialogue));
            Assert.That(nav.DialogueSpeaker, Is.EqualTo("Spare Worktable"));
            Assert.That(nav.PendingDialogueCount, Is.EqualTo(2));

            nav.DismissDialogue();
            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.Dialogue));
            Assert.That(nav.DialogueSpeaker, Is.EqualTo("Luna"));
            Assert.That(nav.DialogueBody, Is.EqualTo("The power is unstable..."));
            Assert.That(nav.PendingDialogueCount, Is.EqualTo(1));

            nav.DismissDialogue();
            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.Dialogue));
            Assert.That(nav.DialogueSpeaker, Is.EqualTo("Luna"));
            Assert.That(nav.DialogueBody, Is.EqualTo("I should fill the backyard water bucket."));
            Assert.That(nav.PendingDialogueCount, Is.EqualTo(0));

            nav.DismissDialogue();
            Assert.That(nav.Mode, Is.EqualTo(UiOverlayMode.GameplayHud));
            Assert.That(nav.HasDialogue, Is.False);
        }
    }
}
