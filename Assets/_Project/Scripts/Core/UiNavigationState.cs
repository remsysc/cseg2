using System;

namespace Clearance.Core
{
    public sealed class UiNavigationState
    {
        public UiOverlayMode Mode { get; private set; }
        public int SelectedItemIndex { get; private set; }
        public string DialogueSpeaker { get; private set; }
        public string DialogueBody { get; private set; }
        public float MasterVolume { get; private set; }
        public float MusicVolume { get; private set; }
        public float SfxVolume { get; private set; }

        public bool IsGameplayInputBlocked => Mode != UiOverlayMode.GameplayHud;
        public bool ShouldPauseTime => Mode == UiOverlayMode.PauseMenu;
        public bool HasDialogue => Mode == UiOverlayMode.Dialogue && !string.IsNullOrEmpty(DialogueBody);

        public event Action StateChanged;

        public UiNavigationState()
        {
            Mode = UiOverlayMode.GameplayHud;
            SelectedItemIndex = 0;
            DialogueSpeaker = string.Empty;
            DialogueBody = string.Empty;
            MasterVolume = 0.85f;
            MusicVolume = 0.75f;
            SfxVolume = 0.85f;
        }

        public void OpenDialogue(string speaker, string body)
        {
            if (string.IsNullOrWhiteSpace(body))
            {
                return;
            }

            DialogueSpeaker = string.IsNullOrWhiteSpace(speaker) ? "Luna" : speaker.Trim();
            DialogueBody = body.Trim();
            Mode = UiOverlayMode.Dialogue;
            StateChanged?.Invoke();
        }

        public void DismissDialogue()
        {
            if (Mode != UiOverlayMode.Dialogue)
            {
                return;
            }

            DialogueSpeaker = string.Empty;
            DialogueBody = string.Empty;
            Mode = UiOverlayMode.GameplayHud;
            StateChanged?.Invoke();
        }

        public void ToggleInventory()
        {
            if (Mode == UiOverlayMode.Inventory)
            {
                Mode = UiOverlayMode.GameplayHud;
                StateChanged?.Invoke();
                return;
            }

            if (Mode == UiOverlayMode.Dialogue)
            {
                return;
            }

            Mode = UiOverlayMode.Inventory;
            SelectedItemIndex = 0;
            StateChanged?.Invoke();
        }

        public void OpenInventory()
        {
            Mode = UiOverlayMode.Inventory;
            SelectedItemIndex = 0;
            StateChanged?.Invoke();
        }

        public void ToggleObjectives()
        {
            if (Mode == UiOverlayMode.Objectives)
            {
                Mode = UiOverlayMode.GameplayHud;
                StateChanged?.Invoke();
                return;
            }

            if (Mode == UiOverlayMode.Dialogue)
            {
                return;
            }

            Mode = UiOverlayMode.Objectives;
            StateChanged?.Invoke();
        }

        public void OpenObjectives()
        {
            Mode = UiOverlayMode.Objectives;
            StateChanged?.Invoke();
        }

        public void TogglePause()
        {
            if (Mode == UiOverlayMode.PauseMenu)
            {
                Mode = UiOverlayMode.GameplayHud;
                StateChanged?.Invoke();
                return;
            }

            if (Mode == UiOverlayMode.Inventory || Mode == UiOverlayMode.Objectives || Mode == UiOverlayMode.Dialogue)
            {
                DialogueSpeaker = string.Empty;
                DialogueBody = string.Empty;
                Mode = UiOverlayMode.GameplayHud;
                StateChanged?.Invoke();
                return;
            }

            Mode = UiOverlayMode.PauseMenu;
            StateChanged?.Invoke();
        }

        public void CloseOverlay()
        {
            if (Mode == UiOverlayMode.GameplayHud)
            {
                return;
            }

            DialogueSpeaker = string.Empty;
            DialogueBody = string.Empty;
            Mode = UiOverlayMode.GameplayHud;
            StateChanged?.Invoke();
        }

        public void MoveGridSelection(int deltaCol, int deltaRow, int columns, int itemCount)
        {
            if (itemCount <= 0 || columns <= 0)
            {
                SelectedItemIndex = 0;
                return;
            }

            int clampedCurrent = Math.Clamp(SelectedItemIndex, 0, itemCount - 1);
            int next = clampedCurrent + deltaCol + (deltaRow * columns);
            if (next < 0)
            {
                next = 0;
            }
            else if (next >= itemCount)
            {
                next = itemCount - 1;
            }

            if (next != SelectedItemIndex)
            {
                SelectedItemIndex = next;
                StateChanged?.Invoke();
            }
        }

        public void SetSelection(int index, int itemCount)
        {
            if (itemCount <= 0)
            {
                SelectedItemIndex = 0;
                return;
            }

            int clamped = Math.Clamp(index, 0, itemCount - 1);
            if (clamped != SelectedItemIndex)
            {
                SelectedItemIndex = clamped;
                StateChanged?.Invoke();
            }
        }

        public void SetVolumes(float master, float music, float sfx)
        {
            MasterVolume = Math.Clamp(master, 0f, 1f);
            MusicVolume = Math.Clamp(music, 0f, 1f);
            SfxVolume = Math.Clamp(sfx, 0f, 1f);
            StateChanged?.Invoke();
        }
    }
}
