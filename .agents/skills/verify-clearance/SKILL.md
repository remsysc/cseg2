---
name: verify-clearance
description: "Verify user-facing behavior of Last Day Clearance (cseg2) in a live Unity 6 Play Mode session and automated test suites using Unity CLI + Pipeline. Use when verifying gameplay, UI, movement, interactions, scenes, or PR readiness in /home/rem/Desktop/unity/cseg2."
---

# Verify Last Day Clearance (`cseg2`)

Drives the real Unity `6000.6.10f1` project at `/home/rem/Desktop/unity/cseg2` through `unity` CLI (`1.1.0+`) and the installed `com.unity.pipeline` (`1.0.1`) package.

Read [features/README.md](features/README.md) first, then follow the matching feature recipe under [features/](features/).

## 0. Scope & Token Discipline

- **Scope checks to the diff:**
  - *Pure C# / non-behavioral refactors (`Clearance.Core`, field renames, docs):* Run `script recompile` + `EditMode` suite only (~2 calls). Stop if green.
  - *Gameplay/runtime changes already covered by `[UnityTest]`:* Run `EditMode` + `PlayMode` suites (~4 calls; inside an open Editor use `unity command test run --mode playmode --async-tests true` and poll `unity command test status`). Do **not** manually re-walk behaviors already asserted by `PlayMode` tests unless scene/UI visuals changed or a full sweep is requested.
  - *Scene / UI / visual / uncovered interactive changes:* Run live Play Mode **only** for the changed feature.
- **Ban multi-turn `simulate_key` puppeteering:** Never run `simulate_key --action down`, `job wait`, and `simulate_key --action up` as separate CLI turns (each turn re-reads full context and adds 1–2s latency that overshoots targets). Batch the entire input sequence and `await Wait.Until(...)` checks into **one** scratch `.cs` file and run it in a **single** `unity command script eval --project-path /home/rem/Desktop/unity/cseg2 -- --file <scratch.cs>` call, followed by `capture game_view`.

## Isolation rule

Only one Unity Editor process can hold the `Library/` lock on `/home/rem/Desktop/unity/cseg2`. Never launch a second Editor or run `unity test` while another Editor is open on this project. Never stop or close an Editor or Play Mode session that this verification run did not start.

## 1. Launch

1. Check whether an Editor is already running (note: exits `12` with `STATUS_NO_INSTANCES` when `data.count` is `0`, so do not chain with `&&`):

```bash
unity status --project-path /home/rem/Desktop/unity/cseg2 --format json
```

2. If `data.count` is `0` (exit `12`), start a headless batchmode Editor and wait until Pipeline reports `ready`:

```bash
unity open /home/rem/Desktop/unity/cseg2 --batchmode --until-ready --timeout 120 --format json
```

Record `data.launchedPid` so cleanup closes only the session you started.

3. Open the target scene (batchmode starts on an empty untitled scene) and record the initial console cursor before entering Play Mode:

```bash
unity command scene open --project-path /home/rem/Desktop/unity/cseg2 -- --path Assets/_Project/Scenes/Campus.unity
unity command console status --project-path /home/rem/Desktop/unity/cseg2 --format json
```

4. Enable auto-tick (required so an unfocused/batchmode Editor advances frames), enter Play Mode, wait for domain reload reconnect, prove `Time.frameCount` is advancing, and attach a synthetic `VerifyKeyboard` so Linux batchmode OS keyboard polling does not reset or ignore `runtime simulate_key` events:

```bash
unity command editor set_auto_tick --project-path /home/rem/Desktop/unity/cseg2
unity command editor.playmode start --project-path /home/rem/Desktop/unity/cseg2
unity status --until-ready --project-path /home/rem/Desktop/unity/cseg2 --format json
unity command job wait --project-path /home/rem/Desktop/unity/cseg2 -- --condition '{"member":"UnityEngine.Time.frameCount","op":"changed"}' --timeout 10
unity command script eval --project-path /home/rem/Desktop/unity/cseg2 -- --code 'UnityEngine.InputSystem.InputSystem.settings.backgroundBehavior = UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus; UnityEngine.InputSystem.InputSystem.settings.editorInputBehaviorInPlayMode = UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView; var vk = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>("VerifyKeyboard"); vk.MakeCurrent(); return vk.name;'
```

## 2. Doctor

Run this read-only check whenever starting a session or diagnosing a stall:

```bash
unity status --project-path /home/rem/Desktop/unity/cseg2 --format json
unity command editor status --project-path /home/rem/Desktop/unity/cseg2 --format json
unity command scene list_open --project-path /home/rem/Desktop/unity/cseg2 --format json
unity command console status --project-path /home/rem/Desktop/unity/cseg2 --format json
```

Healthy requirements:
- `unity status` lists 1 instance for `/home/rem/Desktop/unity/cseg2` with `"version": "6000.6.10f1"` and `"state": "ready"`.
- `editor status` reports `"status": "ready"`, `"compiling": false`, `"domainReloadInProgress": false`.
- `scene list_open` shows `"isLoaded": true` for the expected scene (e.g., `Assets/_Project/Scenes/Campus.unity`).
- If `unity status` reports Safe Mode or `compiling: true`, read `console get -- --level error` before retrying.

## 3. Drive

Drive gameplay through real Input System events (`StateEvent` inside a single batched `script eval --file` script), not internal C# setters (`PlayerMotor.SetInputOverride`, `RunState.EarnStamp`, etc.), unless a feature explicitly documents an Editor hotkey (`F1`/`F2`/`F3`/`F12`).

- Batch multi-step movement, key holds, `await Wait.Until(...)` positioning, and state reads into **one** scratch `.cs` script executed in a single `script eval --file` call (calling `InputSystem.Update()` after each movement/button `StateEvent`, and clearing movement keys in `finally` to prevent stuck keys). Set `Application.runInBackground = true;` at the top of the script so an unfocused GUI Editor keeps ticking, and bound holds using `Time.time - t0 >= seconds` (with an explicit `timeoutMs` argument on `Wait.Until`) rather than counting predicate invocations. Note: `runtime simulate_key` is only suitable for one-shot held-input actions (`interactAction` / `PlayerMotor`), not multi-step walks or `wasPressedThisFrame` checks (`DebugHudView`).

```bash
unity command script eval --project-path /home/rem/Desktop/unity/cseg2 --format json -- --file /path/to/scratch/DriveFeature.cs
```

- For `MonoBehaviour.Update()` checks that read `Keyboard.current.<key>.wasPressedThisFrame` (e.g., `DebugHudView`), queue `StateEvent.From(Keyboard.current, out var ptr)` **without** calling `InputSystem.Update()`, await `Wait.Until(() => Time.frameCount > f0)`, then queue key release.

## 4. Evidence

Store all proof artifacts under `Logs/verify-clearance/<feature>/` (gitignored under `Logs/`, preserved across cleanup).

- **Action & result captures:** Capture before-action and after-action frames with URP overlay UI included:

```bash
unity command capture game_view --project-path /home/rem/Desktop/unity/cseg2 -- --source camera --overlay true --width 640 --height 360 --output-path Logs/verify-clearance/<feature>/<step>.png
```

- **Console verification:** Check all errors logged since the initial `console status` cursor (or tail):

```bash
unity command console get --project-path /home/rem/Desktop/unity/cseg2 -- --tail 50 --level error
```

Require 0 errors/exceptions from project code (`Clearance.*`, `Debug.Assert` failures, or `NullReferenceException`).

- **Automated test suites (when no Editor holds the project lock):**

```bash
unity test /home/rem/Desktop/unity/cseg2 --mode EditMode --output /home/rem/Desktop/unity/cseg2/Logs/verify-clearance/editmode.xml -- -nographics
unity test /home/rem/Desktop/unity/cseg2 --mode PlayMode --output /home/rem/Desktop/unity/cseg2/Logs/verify-clearance/playmode.xml -- -nographics
```

- **Proof standards:** Exercise the real user input path (`runtime simulate_key` or `StateEvent`), inspect the rendered PNG and state output, verify both UI feedback and world/door/session side effects, and never weaken a failing assertion to pass. When verifying a newly built or modified `Tilemap` scene, include a live push against a wall collider asserting zero displacement past the boundary rather than testing open-floor traversal alone.

## 5. Cleanup

Run cleanup after every verification pass (including failed runs), touching only what this run started and keeping `Logs/verify-clearance/` intact:

1. If this run started Play Mode:

```bash
unity command editor.playmode stop --project-path /home/rem/Desktop/unity/cseg2
unity command editor set_auto_tick --project-path /home/rem/Desktop/unity/cseg2 -- --enabled false
```

2. If this run launched the Editor (`unity open`), close that project Editor cleanly (exits without saving scene edits):

```bash
unity close /home/rem/Desktop/unity/cseg2 --format json
```

Never kill processes by image name (`pkill Unity`). Confirm `Logs/verify-clearance/` artifacts remain on disk after `unity close`.
