# NPC stamp and door progression

NPC stamp and door progression lets the user inspect locked door feedback on `Stamp1Door`, talk to `RegistrarNpc` (`Ma'am Luz (Placeholder)`) to earn Stamp 1, unlock `Stamp1Door`, and walk into Room 2.

## Sub-features

- `door-locked-prompt` displays `[E] Door (Requires 1 Stamp)` and reports `Locked. Stamp 1 required.` before Stamp 1.
- `npc-grant-stamp` displays `[E] Talk to Ma'am Luz (Placeholder)` near `RegistrarNpc`, increments `Stamps` from `0` to `1` on `E`, and updates feedback text.
- `npc-repeat-dialogue` shows the repeat line (`You already have Stamp 1. Head through the door.`) on a second `E` press without granting another stamp.
- `door-unlock-passable` disables `Stamp1Door`'s `BoxCollider2D` once `Stamps >= 1` so the player can walk east into Room 2 (`x > 2.5`).

## How to get to it (user POV)

- Walk near `Stamp1Door` at `(2.5, 0)` and press `E`.
- Walk near `RegistrarNpc` at `(-3.5, 2)` facing north (`W`) and press `E`.
- Walk east through `Stamp1Door` after earning Stamp 1.

## Driving it with unity-pipeline

Preconditions:

- `Assets/_Project/Scenes/Campus.unity` is open and Play Mode is advancing (`Time.frameCount` changed).
- `/Player` starts at `(-3.5, -1.5, 0)`, `/RegistrarNpc` is at `(-3.5, 2, 0)`, `/RoomGeometry/Stamp1Door` is at `(2.5, 0, 0)`, and `GameSession.State.Stamps == 0`.

- **Capture initial state.** Run `unity command capture game_view --project-path /home/rem/Desktop/unity/cseg2 -- --source camera --overlay true --width 640 --height 360 --output-path Logs/verify-clearance/npc-stamp-and-door/01-start.png`.
- **Approach NPC.** Hold `W` (`runtime simulate_key -- --key W --action down`), wait until `/Player` reaches `y > 0.7` (`unity command job wait --project-path /home/rem/Desktop/unity/cseg2 -- --condition '{"target":"/Player","member":"transform.position.y","op":"greaterThan","value":0.7}' --timeout 5`), then release (`--key W --action up`). `/DebugHudCanvas/PromptText` reads `[E] Talk to Ma'am Luz (Placeholder)`.
- **Capture prompt state.** Save `Logs/verify-clearance/npc-stamp-and-door/02-npc-prompt.png`.
- **Interact to earn Stamp 1.** Run `unity command runtime simulate_key --project-path /home/rem/Desktop/unity/cseg2 -- --key E --action press`. `GameSession.State.Stamps` becomes `1`, `Stage` becomes `Stamp2`, `/DebugHudCanvas/FeedbackText` contains `Here is Stamp 1`, and `/RoomGeometry/Stamp1Door` `DoorInteractable.IsOpen` becomes `true` with `BoxCollider2D.enabled == false`.
- **Verify repeat dialogue.** Press `E` a second time (`--key E --action press`). `Stamps` stays `1` and `FeedbackText` updates to `You already have Stamp 1. Head through the door.`.
- **Pass through unlocked door.** Move south toward `y < 0.1` (`S`), then hold `D` until `/Player` `transform.position.x > 3.2`. `/Player` crosses into Room 2 without being blocked.
- **Proof.** Capture `Logs/verify-clearance/npc-stamp-and-door/03-stamp-earned.png` and `04-room2.png`, read `Stamps`, `Stage`, `IsOpen`, `FeedbackText`, and `/Player` position via `script eval`, and verify 0 project errors in `console get -- --tail 50 --level error`.

## Gotchas

- `InteractionSensor` sits `0.65` units in front of `/Player` in `FacingDirection`. If the player stops facing away from `RegistrarNpc` or `Stamp1Door`, `PromptText` clears even when adjacent.
- `job wait` requires `target` and `find-type` to be mutually exclusive, and fails if a member path hits `null` (such as `CurrentTarget.Prompt` before overlap). Wait on `/Player` position (`transform.position`) or `Time.frameCount` instead.
- `Stamp1Door` sets `CanInteract` to `false` once `IsOpen` is `true`, so pressing `E` next to an already-open door produces no interaction feedback.
- Verify the locked door state before talking to `RegistrarNpc` if testing `door-locked-prompt`, because Stamp 1 permanently opens `Stamp1Door` for that run.
