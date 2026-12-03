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

- **Verify hidden default.** Read `UnityEngine.GameObject.Find("/DebugHudCanvas").transform.Find("StatusText").gameObject.activeSelf` via `script eval` and press `F1` (`runtime simulate_key -- --key F1 --action press`). `activeSelf` is `false` and `GameSession.State.Attention` remains `0`.
- **Toggle HUD open.** Run `unity command runtime simulate_key --project-path /home/rem/Desktop/unity/cseg2 -- --key F12 --action press` and advance a frame. `StatusText.activeSelf` becomes `true` and `TMP_Text.text` shows `Clock: 07:00`, `Attention: 0/6`, `Stamps: 0/5`, `Stage: Prologue`.
- **Exercise debug hotkeys.** Press `F1`, `F2`, and `F3` (`runtime simulate_key -- --key <Key> --action press`). `Attention` increments then lowers by 1 on stamp, `ClockMinutes` advances from `420` (`07:00`) to `435` (`07:15`), `Stamps` becomes `1`, and `StatusText.text` reflects all updates.
- **Toggle HUD closed.** Press `Backquote` (`--key Backquote --action press`). `StatusText.activeSelf` returns to `false`.
- **Proof.** Capture `Logs/verify-clearance/debug-hud/hud-open.png` while `StatusText` is visible and verify 0 console errors.

## Gotchas

- `DebugHudView` compiles hotkeys inside `#if UNITY_EDITOR`, so `F12`/`Backquote`/`F1`/`F2`/`F3` do not exist in standalone player builds.
- Pressing `F1` while `showDebugStatus` is `false` intentionally does nothing; open the HUD first when using hotkeys to reach later stages.
- `StatusText` is on a `ScreenSpaceOverlay` canvas; use `capture game_view -- --source camera --overlay true` so the overlay text renders into the screenshot.
