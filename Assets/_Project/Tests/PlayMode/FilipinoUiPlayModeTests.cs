using System.Collections;
using Clearance.Core;
using Clearance.Runtime;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Clearance.Tests.PlayMode
{
    public sealed class FilipinoUiPlayModeTests
    {
        private GameObject root;
        private GameSession session;
        private PlayerMotor motor;
        private PlayerInteractor interactor;
        private ClearanceHudController hud;
        private ObjectiveNotepadView notepadView;

        private GameObject clockBeatRoot;
        private CanvasGroup clockBeatGroup;
        private TMP_Text clockBeatText;
        private GameObject dialogueRoot;
        private TMP_Text dialogueSpeaker;
        private TMP_Text dialogueBody;
        private GameObject inventoryRoot;
        private UnityEngine.UI.Button[] slotButtons;
        private UnityEngine.UI.Image[] slotBgs;
        private UnityEngine.UI.Image[] slotIcons;
        private TMP_Text detailTitle;
        private TMP_Text detailBody;
        private GameObject pauseRoot;

        private GameObject notepadRoot;
        private CanvasGroup notepadGroup;
        private TMP_Text[] notepadLines;
        private UnityEngine.UI.Image[] notepadStrikes;
        private UnityEngine.UI.Button prevPageBtn;
        private UnityEngine.UI.Button nextPageBtn;
        private TMP_Text pageIndicatorText;

        [SetUp]
        public void SetUp()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            root = new GameObject("UiPlayModeTestRoot");

            var sessionObj = new GameObject("GameSession");
            sessionObj.transform.SetParent(root.transform);
            session = sessionObj.AddComponent<GameSession>();
            session.Initialize(new RunState());

            var playerObj = new GameObject("Player");
            playerObj.transform.SetParent(root.transform);
            playerObj.AddComponent<BoxCollider2D>();
            motor = playerObj.AddComponent<PlayerMotor>();
            motor.Configure(session, null);

            var sensorObj = new GameObject("InteractionSensor");
            sensorObj.transform.SetParent(playerObj.transform);
            var sensorCol = sensorObj.AddComponent<CircleCollider2D>();
            sensorCol.isTrigger = true;
            interactor = sensorObj.AddComponent<PlayerInteractor>();
            interactor.Configure(session, motor, null);

            var canvasObj = new GameObject("TestHudCanvas");
            canvasObj.transform.SetParent(root.transform);
            canvasObj.AddComponent<Canvas>();

            clockBeatRoot = new GameObject("ClockBeatRoot");
            clockBeatRoot.transform.SetParent(canvasObj.transform);
            clockBeatGroup = clockBeatRoot.AddComponent<CanvasGroup>();
            clockBeatText = CreateLabel(clockBeatRoot.transform, "ClockBeatText");

            dialogueRoot = new GameObject("DialogueRoot");
            dialogueRoot.transform.SetParent(canvasObj.transform);
            dialogueSpeaker = CreateLabel(dialogueRoot.transform, "DialogueSpeaker");
            dialogueBody = CreateLabel(dialogueRoot.transform, "DialogueBody");

            inventoryRoot = new GameObject("InventoryRoot");
            inventoryRoot.transform.SetParent(canvasObj.transform);
            slotButtons = new UnityEngine.UI.Button[8];
            slotBgs = new UnityEngine.UI.Image[8];
            slotIcons = new UnityEngine.UI.Image[8];
            for (int i = 0; i < 8; i++)
            {
                slotButtons[i] = CreateButton(inventoryRoot.transform, $"Slot_{i}");
                slotBgs[i] = slotButtons[i].GetComponent<UnityEngine.UI.Image>();
                var iconObj = new GameObject($"SlotIcon_{i}");
                iconObj.transform.SetParent(slotButtons[i].transform);
                slotIcons[i] = iconObj.AddComponent<UnityEngine.UI.Image>();
                iconObj.SetActive(false);
            }

            detailTitle = CreateLabel(inventoryRoot.transform, "DetailTitle");
            detailBody = CreateLabel(inventoryRoot.transform, "DetailBody");

            pauseRoot = new GameObject("PauseRoot");
            pauseRoot.transform.SetParent(canvasObj.transform);

            notepadRoot = new GameObject("ObjectiveNotepadRoot");
            notepadRoot.transform.SetParent(canvasObj.transform);
            notepadRoot.AddComponent<RectTransform>();
            notepadGroup = notepadRoot.AddComponent<CanvasGroup>();
            notepadLines = new TMP_Text[ObjectiveNotepadState.MaxEntriesPerPage];
            notepadStrikes = new UnityEngine.UI.Image[ObjectiveNotepadState.MaxEntriesPerPage];
            for (int i = 0; i < ObjectiveNotepadState.MaxEntriesPerPage; i++)
            {
                notepadLines[i] = CreateLabel(notepadRoot.transform, $"Line_{i}");
                var strikeObj = new GameObject($"Strike_{i}");
                strikeObj.transform.SetParent(notepadRoot.transform);
                var strikeImg = strikeObj.AddComponent<UnityEngine.UI.Image>();
                strikeImg.type = UnityEngine.UI.Image.Type.Filled;
                strikeImg.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
                notepadStrikes[i] = strikeImg;
            }

            prevPageBtn = CreateButton(notepadRoot.transform, "PrevPageBtn");
            nextPageBtn = CreateButton(notepadRoot.transform, "NextPageBtn");
            pageIndicatorText = CreateLabel(notepadRoot.transform, "PageIndicator");

            notepadView = canvasObj.AddComponent<ObjectiveNotepadView>();
            notepadView.Configure(
                session,
                notepadRoot,
                notepadRoot.GetComponent<RectTransform>(),
                notepadGroup,
                notepadLines,
                notepadStrikes,
                prevPageBtn,
                nextPageBtn,
                pageIndicatorText,
                null);

            hud = canvasObj.AddComponent<ClearanceHudController>();
            hud.ConfigureReferences(
                session,
                interactor,
                motor,
                notepadView,
                null,
                clockBeatRoot,
                clockBeatRoot.GetComponent<RectTransform>(),
                clockBeatGroup,
                clockBeatText,
                null,
                null,
                dialogueRoot,
                dialogueSpeaker,
                dialogueBody,
                null,
                null,
                inventoryRoot,
                null,
                slotButtons,
                slotBgs,
                slotIcons,
                null,
                null,
                null,
                detailTitle,
                null,
                detailBody,
                pauseRoot,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            if (root != null)
            {
                Object.Destroy(root);
            }
        }

        [UnityTest]
        public IEnumerator InventoryGridStartsEmptyAndPopulatesOnlyPickedUpItemsAndNotes()
        {
            yield return null;

            hud.ToggleInventory();
            yield return null;

            Assert.That(inventoryRoot.activeSelf, Is.True);
            Assert.That(hud.CurrentInventoryCount, Is.EqualTo(0));
            Assert.That(detailTitle.text, Is.EqualTo("Empty"));
            Assert.That(slotIcons[0].gameObject.activeSelf, Is.False);

            session.State.CollectNote(InventoryNoteId.MamasNote);
            session.State.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm);
            yield return null;

            Assert.That(hud.CurrentInventoryCount, Is.EqualTo(2));
            Assert.That(slotIcons[0].gameObject.activeSelf, Is.True);
            Assert.That(slotIcons[1].gameObject.activeSelf, Is.True);
            Assert.That(slotIcons[2].gameObject.activeSelf, Is.False);
            Assert.That(detailTitle.text, Is.EqualTo("Clearance Form"));

            hud.SelectInventorySlot(1);
            yield return null;
            Assert.That(detailTitle.text, Is.EqualTo("Mama's Note"));
        }

        [UnityTest]
        public IEnumerator PauseAndInventoryBlockPlayerMovementAndRestoreTimeScale()
        {
            yield return null;

            Assert.That(motor.IsMovementBlocked, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(pauseRoot.activeSelf, Is.False);
            Assert.That(hud.IsClockBeatVisible, Is.False);

            hud.TogglePause();
            yield return null;

            Assert.That(pauseRoot.activeSelf, Is.True);
            Assert.That(motor.IsMovementBlocked, Is.True);
            Assert.That(Time.timeScale, Is.EqualTo(0f));

            hud.TogglePause();
            yield return null;

            Assert.That(pauseRoot.activeSelf, Is.False);
            Assert.That(motor.IsMovementBlocked, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));

            hud.ToggleInventory();
            yield return null;

            Assert.That(inventoryRoot.activeSelf, Is.True);
            Assert.That(motor.IsMovementBlocked, Is.True);
            Assert.That(Time.timeScale, Is.EqualTo(1f));

            hud.ToggleInventory();
            yield return null;

            Assert.That(inventoryRoot.activeSelf, Is.False);
            Assert.That(motor.IsMovementBlocked, Is.False);
        }

        [UnityTest]
        public IEnumerator ObjectiveNotepadStaysHiddenOnHudAndOpensCenteredWithStrikethroughAndPagination()
        {
            yield return null;

            Assert.That(notepadView.IsNotepadVisible, Is.False);

            session.State.CollectNote(InventoryNoteId.MamasNote);
            session.State.AcknowledgeObjective(ObjectiveIds.FindClearanceForm, "Find my Clearance Form");
            session.State.AcknowledgeObjective(ObjectiveIds.FindSchoolId, "Find my San Isidro ID");
            yield return null;

            Assert.That(notepadView.IsNotepadVisible, Is.False);

            hud.ToggleObjectives();
            yield return null;

            Assert.That(notepadView.IsNotepadVisible, Is.True);
            Assert.That(motor.IsMovementBlocked, Is.True);
            Assert.That(notepadLines[0].text, Does.Contain("Find my Clearance Form"));
            Assert.That(notepadStrikes[0].gameObject.activeSelf, Is.False);

            session.State.TryPickUpPrologueItem(PrologueItemKind.ClearanceForm);
            yield return new WaitForSecondsRealtime(0.42f);

            Assert.That(notepadStrikes[0].gameObject.activeSelf, Is.True);
            Assert.That(notepadStrikes[0].fillAmount, Is.GreaterThanOrEqualTo(0.95f));

            session.State.AcknowledgeObjective(ObjectiveIds.FillWaterBucket, "Fill the backyard water bucket");
            session.State.AcknowledgeObjective(ObjectiveIds.HeadToSchool, "Head out for San Isidro High");
            session.State.AcknowledgeObjective("campus_stamp_1", "Visit the Registrar");
            yield return new WaitForSecondsRealtime(0.32f);

            Assert.That(notepadView.DisplayedPageIndex, Is.EqualTo(1));
            Assert.That(pageIndicatorText.text, Is.EqualTo("2 / 2"));
            Assert.That(prevPageBtn.gameObject.activeSelf, Is.True);
            Assert.That(prevPageBtn.interactable, Is.True);
            Assert.That(nextPageBtn.interactable, Is.False);

            notepadView.GoToPreviousPage();
            yield return new WaitForSecondsRealtime(0.32f);

            Assert.That(notepadView.DisplayedPageIndex, Is.EqualTo(0));
            Assert.That(pageIndicatorText.text, Is.EqualTo("1 / 2"));
            Assert.That(nextPageBtn.interactable, Is.True);

            hud.ToggleObjectives();
            yield return null;
            Assert.That(notepadView.IsNotepadVisible, Is.False);
            Assert.That(motor.IsMovementBlocked, Is.False);
        }

        [UnityTest]
        public IEnumerator DialogueOpensOnFeedbackAndClockBeatAppearsOnlyWhenTimeMoves()
        {
            yield return null;

            Assert.That(hud.IsClockBeatVisible, Is.False);

            hud.OpenDialogue("Juan Dela Paz", "Nakikita ko pa yung langit nun.");
            yield return null;

            Assert.That(dialogueRoot.activeSelf, Is.True);
            Assert.That(dialogueSpeaker.text, Is.EqualTo("Juan Dela Paz"));
            Assert.That(dialogueBody.text, Is.EqualTo("Nakikita ko pa yung langit nun."));
            Assert.That(motor.IsMovementBlocked, Is.True);

            hud.AdvanceDialogue();
            hud.AdvanceDialogue();
            yield return null;

            Assert.That(dialogueRoot.activeSelf, Is.False);
            Assert.That(motor.IsMovementBlocked, Is.False);

            session.State.EarnStamp();
            session.State.AdvanceClock(ClockCost.MandatoryStep);
            yield return null;

            Assert.That(hud.IsClockBeatVisible, Is.True);
            Assert.That(clockBeatText.text, Is.EqualTo("7:20 AM"));
        }

        [UnityTest]
        public IEnumerator MultiBeatDialogueAdvancesThroughSeparateSpeakersBeforeClosing()
        {
            yield return null;

            var beats = new[]
            {
                new DialogueBeat("Spare Worktable", "Picked up your tattered Clearance Form."),
                new DialogueBeat("Luna", "The power is unstable..."),
                new DialogueBeat("Luna", "I should fill the backyard water bucket before the pipes lose pressure.")
            };

            hud.OpenDialogueSequence(beats);
            yield return null;

            Assert.That(dialogueRoot.activeSelf, Is.True);
            Assert.That(dialogueSpeaker.text, Is.EqualTo("Spare Worktable"));
            Assert.That(dialogueBody.text, Is.EqualTo("Picked up your tattered Clearance Form."));

            hud.AdvanceDialogue();
            hud.AdvanceDialogue();
            yield return null;

            Assert.That(dialogueRoot.activeSelf, Is.True);
            Assert.That(dialogueSpeaker.text, Is.EqualTo("Luna"));
            Assert.That(dialogueBody.text, Is.EqualTo("The power is unstable..."));

            hud.AdvanceDialogue();
            hud.AdvanceDialogue();
            yield return null;

            Assert.That(dialogueRoot.activeSelf, Is.True);
            Assert.That(dialogueSpeaker.text, Is.EqualTo("Luna"));
            Assert.That(dialogueBody.text, Is.EqualTo("I should fill the backyard water bucket before the pipes lose pressure."));

            hud.AdvanceDialogue();
            hud.AdvanceDialogue();
            yield return null;

            Assert.That(dialogueRoot.activeSelf, Is.False);
            Assert.That(motor.IsMovementBlocked, Is.False);
        }

        private static TMP_Text CreateLabel(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            return go.AddComponent<TextMeshProUGUI>();
        }

        private static UnityEngine.UI.Button CreateButton(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.AddComponent<UnityEngine.UI.Image>();
            return go.AddComponent<UnityEngine.UI.Button>();
        }
    }
}
