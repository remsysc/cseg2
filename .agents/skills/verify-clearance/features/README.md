# Last Day Clearance (`cseg2`) verification map

This directory is the maintained source for verifying user-facing behavior of Last Day Clearance (`cseg2`). Read this index before driving the app, then follow the matching feature file.

## Baseline preconditions

- Launch `/home/rem/Desktop/unity/cseg2` in a single batchmode Unity `6000.6.10f1` Editor (`unity open /home/rem/Desktop/unity/cseg2 --batchmode --until-ready --timeout 120 --format json`).
- Do not open a second Editor or run `unity test` while an Editor instance holds the `Library/` lock.
- Open `Assets/_Project/Scenes/Campus.unity` for gameplay recipes unless a feature names another scene.
- Run the Doctor checks in [../SKILL.md](../SKILL.md) and confirm `"state": "ready"`, `"compiling": false`, and `"isLoaded": true`.
- Never stop or modify an Editor or Play Mode session that was already running before this verification run.

## Driving conventions

- Start every recipe from a fresh Play Mode entry on the baseline scene unless preconditions state otherwise.
- Drive gameplay via `unity command runtime simulate_key` (`W`, `A`, `S`, `D`, `E`, `LeftShift`, `F1`, `F2`, `F3`, `F12`, `Backquote`) rather than calling `PlayerMotor.SetInputOverride` or `RunState` mutators directly.
- Wait for `UnityEngine.Time.frameCount` to advance via `unity command job wait` before asserting movement, collision, or UI updates.
- Treat every command as literal and pass `--project-path /home/rem/Desktop/unity/cseg2` with a `--` fence before Pipeline command flags.
- Exit Play Mode and close any Editor launched by the run during cleanup without removing proof artifacts under `Logs/verify-clearance/`.

## Proof and skip reporting

- Capture before-action and after-action state, not only the final screen.
- Visual proof uses `capture game_view -- --source camera --overlay true --width 640 --height 360 --output-path Logs/verify-clearance/<feature>/<step>.png`.
- State proof reads `/GameSession`, `/Player`, `/RoomGeometry/Stamp1Door`, and `/DebugHudCanvas/*` text via `script eval`, paired with `console get -- --tail 50 --level error` showing 0 project errors.
- Record the feature ID and entry point used with every artifact.
- Report any unreachable path with the attempted command and unmet precondition; never report a skipped entry point as verified through another path.

## Feature entry contract

Each feature file starts with an H1 title and one paragraph describing user-visible behavior, followed by exactly four H2 sections in order:

1. `Sub-features` lists short IDs with one line per behavior.
2. `How to get to it (user POV)` lists every user entry point.
3. `Driving it with unity-pipeline` starts with `Preconditions:` and pairs each user action with an exact command and observable result.
4. `Gotchas` lists traps that can waste or invalidate a verification run.

## Features

- [Player movement and collisions](./player-movement.md) covers 2D cardinal/diagonal movement, wall blocking, facing sensor updates, and sprint gating.
- [NPC stamp and door progression](./npc-stamp-and-door.md) covers locked door feedback, talking to `RegistrarNpc` to earn Stamp 1, door unlock, and entering Room 2.
- [Debug HUD and editor hotkeys](./debug-hud.md) covers default overlay visibility, `F12`/`` ` `` toggle, and `F1`/`F2`/`F3` debug actions.
- [Scenes and test suites](./scene-build-and-tests.md) covers `Title`/`Campus`/`Ending` scene loading and EditMode/PlayMode test suites.
