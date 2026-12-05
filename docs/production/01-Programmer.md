# Programmer Deliverables — [name]

Group: **Two Direction (3CS-B)** · Owns: the Unity project (6000.6, URP 2D, 2D Isometric 2.5D), all C# code, scenes, importing all assets, builds. See [00-Production-Plan.md](00-Production-Plan.md) for the full semester timeline.

## 1. Engineering Rules

- **Pure core, thin shell.** Rules (clock, Attention, stamps, endings, puzzles, inventory, save data) live in plain C# with no `MonoBehaviour`, covered by EditMode tests. MonoBehaviours only read input, move things, and display state.
- **2D Isometric (2.5D) POV.** `Grid` uses `CellLayout.Isometric` (`1 × 0.5` units, `64 PPU`), `Renderer2D` sorts by `CustomAxis (0, 1, -0.26)` with `SpriteSortPoint.Pivot` at ground contact, and `PlayerMotor` applies `IsometricYScale = 0.5f` so ground-plane speed is uniform in all 8 directions.
- **Typed states.** Enums (`QuestStage`, `WatcherState`, `EndingType`, `RunFlag`, `PrologueItemKind`, `PrologueWaterSaveResult`, `UiOverlayMode`, `InventoryNoteId`, `InventoryIconKind`) and pure C# state types (`RunState`, `UiNavigationState`, `ObjectiveNotepadState`, `BrownoutFlickerState`, `DialogueBeat`) instead of boolean flags.
- **Content as data.** Dialogue, quiz, puzzles, pages as ScriptableObjects, imported from the Writer's CSV.
- **No comments in code**; names carry the intent.
- **Root-cause fixes only**; no null-guard band-aids over lifecycle bugs.
- **Done = proven**: EditMode tests green, Play Mode checked, 0 console errors, screenshot or recording posted.
- **Git:** work on topic branches (`feat/...`, `fix/...`), conventional commits, never commit straight to `main`.

## 2. Project Structure

```
Assets/_Project/
  Scripts/Core/          Clearance.Core.asmdef (pure C#, no engine references)
  Scripts/Runtime/       Clearance.Runtime.asmdef (MonoBehaviours, references Core)
  Scripts/Editor/        Clearance.Editor.asmdef (CSV importer, builder scripts)
  Tests/EditMode/        Clearance.Tests.EditMode.asmdef
  Tests/PlayMode/        Clearance.Tests.PlayMode.asmdef
  Data/                  ScriptableObject assets
  Art/  Audio/  Prefabs/  Scenes/
```

Scenes: `Title`, `House` (Prologue — locked), `Campus` (campus stamps/rooms provisional), `Ending`.

Installed packages to use (no new dependencies needed): Input System, 2D Tilemap + Extras, 2D Animation, Aseprite Importer, URP 2D (2D lights), Test Framework, uGUI/TextMeshPro, Timeline.

## 3. Dev Week 1 / School Week 2 — Foundations (Nov 30 – Dec 6, Online)

Goal: project cleanly structured on a topic branch, every core game rule and puzzle rule proven in EditMode tests, and a playable test room with working 2D movement, collisions, and interactions.

### Day-by-day

| Day | Tasks |
| --- | --- |
| Mon Nov 30 | Task 1 (project setup, folder/asmdef scaffold, fix `Assets/Editor.meta`) |
| Tue Dec 1 | Task 2 (`RunState` pure C# core + EditMode tests) |
| Wed Dec 2 | Task 3 (`JuanMemoryPuzzle` & `TrashSortingPuzzle` cores + EditMode tests); review Writer's map v1, Artist's style test, Audio sound list |
| Thu Dec 3 | Task 4 (Input System + `PlayerMotor` 2D movement & collision) |
| Fri Dec 4 | Task 5 (`IInteractable` + `PlayerInteractor` + placeholder NPC & locked Door) |
| Sat Dec 5 | Task 6 (`GameSession` + debug HUD + Pixel Perfect Camera in a test room) |
| Sun Dec 6 | Verification checklist, screen recording to group chat, push branch |

### Task 1 — Project setup
- [ ] Check `git status`: `Assets/Editor.meta` shows as deleted — resolve cleanly (restore it or remove the folder properly) before the first commit.
- [ ] Confirm `.gitignore` excludes `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `obj/`, builds.
- [ ] Create branch `feat/w1-foundations`.
- [ ] Create the folder structure and 5 assembly definitions from §2. `Clearance.Core` has `noEngineReferences: true`; test asmdefs reference `Clearance.Core` (and `Clearance.Runtime` for PlayMode).
- [ ] Create scenes `Title`, `Campus`, `Ending`; add them to Build Profiles in that order.
- **Done when:** project compiles with 0 errors and a smoke EditMode test runs green.

### Task 2 — `RunState` core (pure C#)
Implements concept doc §5.1, §5.2, §7, §10.
- [ ] `QuestStage` enum: `Prologue, Stamp1, Stamp2, Stamp3, Stamp4, Stamp5, Finale, Ending`.
- [ ] Clock: starts at 7:00 (`420` min), `Advance(ClockCost)` with typed costs (`MandatoryStep = 20`, `Detour = 15`, `WrongSearch = 15`, `WrongBinBatch = 15`, `WrongQuizAnswer = 15`, `Caught = 30`); reaching 12:00 (`720`) raises `BecameLate`.
- [ ] Attention: `int` `0..6`, clamped; capped at `5` while stage < `Stamp3`; reaching `6` at `Stamp3+` raises `ChaseTriggered`; `EarnStamp()` applies `−1`.
- [ ] Stamps `0..5`, notebook pages (set of 4 ids), keepsakes, one-shot flags (e.g. `AskedWhereStudents`).
- [ ] `Checkpoint` snapshot taken on each stamp; `RestoreCheckpoint()` for capture/retry.
- [ ] `EndingType Resolve()`: `Late` if clock ≥ `720`; `Cleared` if Attention ≤ `2`; otherwise `Present`; `HasTrueEpilogue` = `Cleared` and all 4 pages.
- [ ] Serializable `RunSaveData` DTO (plain fields) + mapping to/from `RunState` (file I/O comes in W14).
- **EditMode tests (minimum):** clean run ends at 10:20; 12:00 triggers `Late`; Attention clamps at 0 and 6; cap at 5 before Stamp 3; chase fires at 6 only from Stamp 3; stamp lowers Attention; ending table (`Cleared` at 2, `Present` at 3, `Late` overrides both); true epilogue needs all 4 pages; checkpoint restore returns exact prior state; save DTO round-trip is lossless.

### Task 3 — Puzzle cores (pure C#)
Implements concept doc §5.6.
- [ ] `JuanMemoryPuzzle`: spots `AcaciaTree, Bench, CrSinks`; solution `Bench`; `Search(spot)` returns `Found` / `Wrong`; wrong costs `WrongSearch` time; third clue unlocks after first wrong search or when asked again.
- [ ] `TrashSortingPuzzle`: items with `BinType { Nabubulok, DiNabubulok, Neither }`; `Drop(item, bin)` returns `Accepted` / `Rejected`; every 3rd rejection charges `WrongBinBatch`; the clearance slip is rejected by both bins and solved by `Keep(slip)`; complete when 6 sorted + slip kept.
- **EditMode tests:** correct/wrong search, clue unlock, time cost per wrong search; correct/wrong bin, penalty only on every 3rd rejection, slip rejected by both bins, completion condition.

### Task 4 — Player movement & 2D collision
- [ ] Configure Input Actions (`Move`, `Interact`, `Sprint`, `Pause`) using `Assets/Settings/InputSystem_Actions.inputactions` (or a project copy under `Assets/_Project/Data/`).
- [ ] `PlayerMotor`: `Rigidbody2D` (Dynamic, gravity 0, freeze Z rotation, Interpolate), movement in `FixedUpdate`, normalized vector; walk `3` units/s, sprint `5.5` units/s; sprint only when `RunState` says unlocked (after Stamp 2).
- [ ] Expose 4-direction facing vector for animation and interaction.
- **Done when:** walking into walls never jitters or tunnels; diagonal speed equals cardinal speed.

### Task 5 — Interaction system
- [ ] `IInteractable` with `Prompt` and `Interact(InteractionContext)`.
- [ ] `PlayerInteractor`: 2D trigger collider in front of the player, picks nearest interactable, surfaces prompt, invokes `Interact` on Interact input.
- [ ] Placeholder implementations: `NpcInteractable` (logs/displays one line) and `DoorInteractable` (unlocks at required stamp, otherwise shows locked message).
- **Done when:** prompt appears/disappears cleanly at range; locked door blocks before Stamp 1 and opens after.

### Task 6 — `GameSession`, debug HUD & Pixel Perfect Camera
- [ ] `GameSession` MonoBehaviour owns one `RunState` and forwards events (`StampEarned`, `ClockChanged`, `AttentionChanged`, `ChaseTriggered`, `BecameLate`).
- [ ] Debug HUD (TextMeshPro): clock, Attention, stamp count, stage. Editor-only debug keys: `+1 Attention`, `+15 min`, `Earn Stamp`.
- [ ] Orthographic camera following the player with Pixel Perfect Camera (`32` PPU, `640×360` reference, upscale render texture on).
- **Done when:** test room in `Campus` lets you walk, interact with a placeholder NPC to earn Stamp 1, see HUD update, and pass through a Stamp-1 door with 0 console errors.

### Dev Week 1 verification checklist
- [ ] All EditMode tests green (Test Runner or CLI).
- [ ] Play Mode: movement, wall collision, Stamp 1 unlock, and debug HUD verified.
- [ ] Console: 0 errors, 0 warnings from our code.
- [ ] Short screen recording posted in group chat.
- [ ] Branch pushed, PR opened.

## 4. Semester Roadmap (School Weeks 3–18)

| Term / Weeks | Programmer focus |
| --- | --- |
| **Prelim (W3–W5)** | Spacious 13-area 2.5D Isometric 2-story `House` greybox (`StairInteractable`, `CompositeCollider2D` wall geometry, 2F bedrooms including Papa's empty room / spare study / hallway, 1F foyer / parlor / sala / downstairs CR / dining / kitchen, backyard) + *Paper Lily*-style moody 2D point lighting & `HouseBrownoutController` (brief brownout flicker on Clearance pickup); `PrologueItemPickup` (separated Clearance Form & San Isidro ID with follow-up dialogue beats and build-time placement validation) + `WaterSavingInteractable` (non-spoiler brownout-gated *timba*) + `NotePickupInteractable`; `ClearanceHudController` (English UI screens, empty-at-start 4×3 grid inventory, Pause menu with `Objectives [O]`, event-driven clock beat toast, multi-beat sequential dialogue typewriter) + centered animated ballpen `ObjectiveNotepadView` (dynamic gameplay-acknowledged objectives, strikethrough, pagination) + `TitleScreenController`; CSV → ScriptableObject Visual Novel dialogue importer; Prelim prototype freeze |
| **Midterm (W7–W11)** | Campus Stamps 2–5 *(provisional)*; *Ang Bantay sa Balete* neutral encounter; progressive NPC repeated-talk tiers; Watcher AI (vantage points, breadcrumb chase, hiding during chase, Safe Zones, capture → checkpoint); lethal Shadow Echoes (Stamps 3–5 fixed patrols); Midterm Alpha freeze |
| **Finals (W13–W15)** | Endings scene (CLEARED + epilogue, PRESENT, LATE); Notebook UI; Title screen; Pause menu (`Time.timeScale = 0`); JSON save/Continue (`persistentDataPath`) + `PlayerPrefs` volume; Audio manager + dread layer + 3 stings; Particles, 2D light stage relighting, camera shake; Beta freeze |
| **Release (W16–W18)** | Bug fixes from QA & outside playtests, performance check, final Windows build, submission package |
