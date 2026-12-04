# Player movement and collisions

Player movement lets the user walk in 8 directions across `Campus`, collide cleanly with room walls without tunneling, orient the forward interaction sensor, and sprint only once Stamp 2 is unlocked.

## Sub-features

- `move-cardinal` moves the player at walk speed (`3` units/s) along `W`/`A`/`S`/`D` and arrow keys.
- `move-diagonal` normalizes diagonal input so diagonal speed matches cardinal speed.
- `move-wall-stop` blocks movement against room walls (`WallLeft`, `WallRight`, `WallTop`, `WallBottom`, `DividerUpper`, `DividerLower`) without jitter or tunneling.
- `move-sprint-gated` keeps `LeftShift` at walk speed before Stamp 2 (`Stamps < 2`) and enables sprint (`5.5` units/s) at `Stamps >= 2`.

## How to get to it (user POV)

- Hold `W`, `A`, `S`, `D` (or `UpArrow`, `LeftArrow`, `DownArrow`, `RightArrow`) in `Campus` Play Mode.
- Hold `LeftShift` while moving to attempt sprinting.

## Driving it with unity-pipeline

Preconditions:

- `Assets/_Project/Scenes/Campus.unity` is open and Play Mode is advancing (`Time.frameCount` changed).
- `/Player` starts at `(-3.5, -1.5, 0)` with `Stamps == 0` and `IsSprintUnlocked == false`.
- Doctor checks pass with 0 console errors.

- **Walk north.** Hold `W` for several frames, then release. Run `unity command runtime simulate_key --project-path /home/rem/Desktop/unity/cseg2 -- --key W --action down`, wait with `unity command job wait --project-path /home/rem/Desktop/unity/cseg2 -- --condition '{"member":"UnityEngine.Time.frameCount","op":"changed"}' --timeout 10`, and release with `--key W --action up`. `/Player` `transform.position.y` increases above `-1.5` and `PlayerMotor.FacingDirection` equals `(0, 1)`.
- **Wall collision.** Walk left into `WallLeft` (`x = -8.5`, thickness `1`). Hold `A` (`--key A --action down`), advance frames, then release `--key A --action up`. `/Player` stops with `transform.position.x > -8.0` and never passes through `WallLeft`.
- **Locked sprint.** Hold `D` and `LeftShift` while `Stamps == 0`. `PlayerMotor.IsSprinting` remains `false`.
- **Unlocked sprint.** Earn 2 stamps via gameplay (`F3` twice while Debug HUD is toggled open, or NPC stamps) so `Stamps == 2`, then hold `D` and `LeftShift`. `PlayerMotor.IsSprinting` becomes `true` and velocity magnitude reaches `~5.5`.
- **Proof.** Capture baseline and post-move frames with `unity command capture game_view --project-path /home/rem/Desktop/unity/cseg2 -- --source camera --overlay true --width 640 --height 360 --output-path Logs/verify-clearance/player-movement/after-move.png` and read `/Player` coordinates via `script eval`.

## Gotchas

- Without `editor set_auto_tick`, Play Mode in an unfocused or batchmode Editor can stall at frame 1 so `Rigidbody2D` never integrates `FixedUpdate`.
- Always send `--action up` after `--action down`, otherwise the Input System key stays held across subsequent steps.
- `PlayerMotor.FacingDirection` snaps to the 4 cardinal axes; `InteractionSensor` offsets `0.65` units in that facing direction.
