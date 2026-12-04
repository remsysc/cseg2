# Debug HUD and editor hotkeys

Debug HUD keeps the status overlay hidden during normal play (`StatusText` inactive) and lets an Editor user toggle live `RunState` telemetry with `F12` or `` ` `` and trigger `F1`/`F2`/`F3` state steps when open.

## Sub-features

- `hud-hidden-by-default` starts `Campus` Play Mode with `/DebugHudCanvas/StatusText` inactive (`activeSelf == false`).
- `hud-toggle` toggles `StatusText` active/inactive on `F12` or `Backquote` press.
- `hud-hotkeys-gated` ignores `F1`, `F2`, and `F3` while `StatusText` is hidden.
- `hud-hotkeys-active` applies `+1` Attention (`F1`), `+15m` Clock (`F2`), and `EarnStamp()` (`F3`) when `StatusText` is visible and updates rendered HUD text.

## How to get to it (user POV)

- Enter Play Mode in `Campus` and observe the top-left corner (`StatusText` is hidden).
- Press `F12` or `` ` `` (`Backquote`) to toggle the status overlay on or off.
- While the overlay is visible in the Unity Editor, press `F1`, `F2`, or `F3`.

## Driving it with unity-pipeline

Preconditions:

- `Assets/_Project/Scenes/Campus.unity` is open and Play Mode is advancing (`Time.frameCount` changed).
- `DebugHudView` starts with `showDebugStatus == false`.

- **Verify hidden default.** Confirm `GameObject.Find("/DebugHudCanvas").transform.Find("StatusText").gameObject.activeSelf` is `false`.
- **Toggle HUD open, exercise hotkeys, and close HUD in one batched `script eval --file` call.** Inside the script, queue `StateEvent.From(Keyboard.current, out var ptr)` for `f12Key` (`1f`) **without** calling `InputSystem.Update()`, `await Wait.Until(() => Time.frameCount > f0)` so `DebugHudView.Update()` observes `wasPressedThisFrame == true`, then queue `f12Key` (`0f`). `StatusText.activeSelf` becomes `true` and `TMP_Text.text` shows `Clock: 7:00 AM`, `Attention: 0/6`, `Stamps: 0/5`, `Stage: Prologue`. Use the same `StateEvent` + frame-advance pattern for `f1Key`, `f2Key`, `f3Key`, and `backquoteKey` (closing `StatusText` back to `activeSelf == false`).
- **Proof.** Capture `Logs/verify-clearance/debug-hud/hud-open.png` while `StatusText` is visible and verify 0 console errors.

## Gotchas

- `runtime simulate_key` flushes `InputSystem.Update()` synchronously out-of-band, clearing `KeyControl.wasPressedThisFrame` before `DebugHudView.Update()` runs. Queue a `StateEvent` onto `Keyboard.current` without calling `InputSystem.Update()` and advance one frame (`Wait.Until(() => Time.frameCount > f0)`) so the PlayerLoop delivers `wasPressedThisFrame` to `DebugHudView.Update()`.
- `DebugHudView` compiles hotkeys inside `#if UNITY_EDITOR`, so `F12`/`Backquote`/`F1`/`F2`/`F3` do not exist in standalone player builds.
- Pressing `F1` while `showDebugStatus` is `false` intentionally does nothing; open the HUD first when using hotkeys to reach later stages.
- `StatusText` is on a `ScreenSpaceOverlay` canvas; use `capture game_view -- --source camera --overlay true` so the overlay text renders into the screenshot.
