# Scenes and test suites

Scenes and test suites verifies that `Title`, `Campus`, and `Ending` scenes load cleanly in Build Settings order and that all EditMode and PlayMode automated tests pass without errors.

## Sub-features

- `build-scenes-load` opens `Title.unity`, `Campus.unity`, and `Ending.unity` with zero console errors.
- `editmode-suite` runs all `Clearance.Tests.EditMode` tests (`RunStateTests`, `JuanMemoryPuzzleTests`, `TrashSortingPuzzleTests`).
- `playmode-suite` runs all `Clearance.Tests.PlayMode` tests (`FoundationsPlayModeTests`).

## How to get to it (user POV)

- Open `Title.unity`, `Campus.unity`, or `Ending.unity` in the Unity Editor or launch a player build starting at `Title`.
- Run Unity Test Runner (`EditMode` and `PlayMode`) from the Editor or CLI.

## Driving it with unity-pipeline

Preconditions:

- For scene checks: batchmode or interactive Editor is connected via Pipeline and `playMode == "stopped"`.
- For `unity test` CLI runs: NO Unity Editor process currently holds the `/home/rem/Desktop/unity/cseg2` `Library/` lock (`unity status` count `0`).

- **Load all build scenes.** Open each scene in order (`unity command scene open --project-path /home/rem/Desktop/unity/cseg2 -- --path Assets/_Project/Scenes/Title.unity`, then `Campus.unity`, then `Ending.unity`) and verify `scene list_open` reports `"isLoaded": true` and `console get -- --tail 50 --level error` returns 0 errors.
- **Capture Title and Ending baselines (optional visual check).** Enter Play Mode on `Title.unity` or `Ending.unity` and capture `Logs/verify-clearance/scenes/title.png` / `ending.png`.
- **Close Editor before CLI test suites.** Run `unity close /home/rem/Desktop/unity/cseg2 --format json` if this run opened an Editor.
- **Run EditMode suite.** Run `unity test /home/rem/Desktop/unity/cseg2 --mode EditMode --output /home/rem/Desktop/unity/cseg2/Logs/verify-clearance/editmode.xml -- -nographics`. Exit code is `0` and XML `result="Passed"` with `failed="0"`.
- **Run PlayMode suite.** Run `unity test /home/rem/Desktop/unity/cseg2 --mode PlayMode --output /home/rem/Desktop/unity/cseg2/Logs/verify-clearance/playmode.xml -- -nographics`. Exit code is `0` and XML `result="Passed"` with `failed="0"`.

## Gotchas

- Running `unity test` while an Editor has `/home/rem/Desktop/unity/cseg2` open fails on the `Library/` folder lock. Always close your verification Editor first, or run `unity command test run --mode editor|playmode` inside the open Editor instead.
- `Title.unity` and `Ending.unity` are currently placeholder scenes with static `TitleLabel` text and no scene-transition buttons wired yet.
