# Production Plan — Last Day Clearance (CSEG2)

Group: **Two Direction** · Section: **3CS-B** · Genre: **2.5D Isometric Psychological Horror Puzzle Escape**

Source of truth for the game: [Last-Day-Clearance-Refined-Concept.md](../Last-Day-Clearance-Refined-Concept.md). If anything here conflicts with the concept doc, the concept doc wins — raise it in the group chat.

## 1. Team

| Role | Name | Owns | Deliverables doc |
| --- | --- | --- | --- |
| Programmer / Unity lead | [name] | Unity project, all code, scenes, importing every asset, builds | [01-Programmer.md](01-Programmer.md) |
| Artist | [name] | Sprites, tilesets, UI art, VFX textures, title and ending art | [02-Artist.md](02-Artist.md) |
| Writer / Narrative | [name] | Script and dialogue, quiz, notebook pages, campus map layout, player guide | [03-Writer.md](03-Writer.md) |
| Audio + QA | [name] | Music, ambience, SFX, test plan, playtests, bug tracking, credits and licenses | [04-Audio-QA.md](04-Audio-QA.md) |

## 2. Semester Timeline (CCS 2nd Sem, A.Y. 2026–2027)

Aligned with the class schedule and CSEG2 syllabus grading periods. Exam weeks, Christmas break, and Holy Week have no mandatory dev deliverables.

### Prelim — Foundations & Prototype (Syllabus: Navigation, Scripting, Movement, 2D Physics)

| School Week | Dates | Mode | Milestone / Focus |
| --- | --- | --- | --- |
| **W2 (Dev W1)** | **Nov 30 – Dec 6, 2026** | Online | **Foundations:** project setup, `RunState` & puzzle cores tested, movement & interaction, map layout v1, art style locked, sound list approved |
| W3 | Dec 7 – Dec 13, 2026 | F2F | 2.5D Isometric POV (`House.unity` + `Campus.unity` greybox), distinguishable character/prop placeholders, item investigation (`InspectableProp`), `GameSession` + simple debug UI, Pixel Perfect camera (`64 PPU`); Luna sprite + house/core 2.5D tilesets; Prologue–Stamp 2 script |
| W4 | Dec 14 – Dec 20, 2026 | Online | Inventory System + Item Investigate UI, CSV → ScriptableObject Visual Novel dialogue importer & UI, import Gate/Registrar art & first SFX |
| *Break* | *Dec 21 – Jan 3* | *Holiday* | *No mandatory work* |
| W5 | Jan 4 – Jan 10, 2027 | F2F | **Prelim Prototype Freeze:** 2.5D Isometric House Prologue + Stamp 1 playable with distinguishable placeholders/art, VN dialogues, Inventory, Item Investigate, Simple UI, and puzzles |
| W6 | Jan 11 – Jan 17, 2027 | **PRELIM EXAM** | Exam week (no dev sprint) |

### Midterm — Mechanics, Puzzles & AI (Syllabus: Interactions, Spawning, Health/Attention, Hazards, AI)

| School Week | Dates | Mode | Milestone / Focus |
| --- | --- | --- | --- |
| W7 | Jan 18 – Jan 24, 2027 | Online | Stamp 2: Juan's Memory puzzle, Garden/CR art, Sprint unlock, CR stall optional lore, Test Plan v1 |
| W8 | Jan 25 – Jan 31, 2027 | F2F | Stamp 3: Nabubulok/Di-nabubulok sorting, Faculty Room, class-photo sting, Attention HUD eye |
| W9 | Feb 1 – Feb 7, 2027 | Online | Stamp 4 (Library quiz, book lookups, dimming, lockdown) + Stamp 5 (Canteen, Juan reunion) |
| W10 | Feb 8 – Feb 14, 2027 | F2F | Watcher AI (scripted vantage points, breadcrumb chase, hide spots, Safe Zones, capture → checkpoint) + Finale hallway |
| W11 | Feb 15 – Feb 21, 2027 | Online | **Midterm Alpha Freeze:** all 5 stamps + finale playable start-to-finish; full team playtest |
| W12 | Feb 22 – Feb 28, 2027 | **MIDTERM EXAM** | Exam week (no dev sprint) |

### Finals — Polish, Manager, Persistence & Release (Syllabus: UI/Pause, Audio, Particles, Anim, Save)

| School Week | Dates | Mode | Milestone / Focus |
| --- | --- | --- | --- |
| W13 | Mar 1 – Mar 7, 2027 | F2F | Endings scene (CLEARED + True epilogue, PRESENT, LATE), Notebook UI, Title screen |
| W14 | Mar 8 – Mar 14, 2027 | Online | Pause menu (`Time.timeScale = 0`), JSON save/Continue, `PlayerPrefs` volume, Audio manager + dread layer + 3 stings |
| W15 | Mar 15 – Mar 21, 2027 | F2F | **Beta / Feature Freeze:** particles, 2D light stage relighting, final animations, camera shake, proofread pass |
| W16 | Mar 22 – Mar 28, 2027 | **HOLY WEEK** | Buffer / light bug triage only |
| W17 | Mar 29 – Apr 4, 2027 | Online | 3+ outside playtests, bug fixes, final credits & licenses, release build |
| W18 | Apr 5 – Apr 10, 2027 | **FINAL EXAM** | **Project submission & defense** |

## 3. Weekly Rhythm

- **Wednesday:** mid-week check-in in the group chat (what's done, what's blocked — 3 lines each).
- **Friday:** weekly deliveries uploaded to the shared drive.
- **Sunday:** programmer posts a build or screen recording; everyone reviews their own content in-game and reports issues to QA.
- **F2F weeks (W3, W5, W8, W10, W13, W15):** use class/campus time for live playtesting and quick art/writing reviews.

## 4. Handoff Rules

Only the programmer opens and edits the Unity project. Everyone else delivers files to the shared drive; the programmer imports them (avoids Unity scene and `.meta` merge conflicts).

Shared drive layout:

```
CSEG2-LastDayClearance/
  01-art/       (one subfolder per school week: w02, w03, ...)
  02-audio/
  03-writing/   (script spreadsheet link, map layout, guides)
  04-qa/        (test plan, bug tracker link, playtest notes)
  05-builds/    (programmer uploads builds here)
  06-credits/   (licenses and credits sheet)
```

File naming: lowercase, underscores, prefix by type — `chr_` characters, `tile_` tiles, `prop_` props, `ui_` UI, `vfx_` effects, `amb_` ambience, `sfx_` sound effects, `mus_` music. Example: `chr_luna_walk_down.aseprite`, `sfx_stamp_thump.wav`.

A delivery is not done until it is (1) in the right folder, (2) named correctly, (3) listed in the credits sheet if anything third-party was used.

## 5. Major Deliverable Milestones

| Deliverable | Owner | Reviewer | Due |
| --- | --- | --- | --- |
| Campus map layout v1 | Writer | Programmer | Wed Dec 2 (W2) |
| Art style test + palette | Artist | Whole team | Wed Dec 2 (W2) |
| Sound list + sources plan | Audio + QA | Programmer | Wed Dec 2 (W2) |
| Core C# systems + EditMode tests + Movement | Programmer | Audio + QA | Sun Dec 6 (W2) |
| Script: Prologue, Stamps 1–2 | Writer | Programmer | Fri Dec 11 (W3) |
| Player sprite + core tilesets | Artist | Programmer | Fri Dec 11 (W3) |
| Prelim prototype (Stamp 1 playable) | Programmer | Whole team | Fri Jan 8 (W5) |
| Test plan v1 + Week 2 audio | Audio + QA | Programmer | Fri Jan 22 (W7) |
| Script: Stamps 3–5, quiz, notebook pages | Writer | Programmer | Fri Jan 29 (W8) |
| All characters, interiors, puzzle props | Artist | Programmer | Fri Feb 5 (W9) |
| All SFX + room ambience | Audio + QA | Programmer | Fri Feb 12 (W10) |
| Midterm Alpha (all 5 stamps playable) | Programmer | Whole team | Fri Feb 19 (W11) |
| Endings text, variants, player guide | Writer | Whole team | Fri Mar 5 (W13) |
| UI, title, ending illustrations, VFX textures | Artist | Programmer | Fri Mar 12 (W14) |
| Music + 3 stings | Audio + QA | Whole team | Fri Mar 12 (W14) |
| Beta freeze (all features + polish) | Programmer | Whole team | Fri Mar 19 (W15) |
| Outside playtests (3+ players) + final credits | Audio + QA | Whole team | Thu Apr 1 (W17) |
| Final build + submission package | Programmer | Whole team | Apr 5–10 (W18) |

## 6. Scope Cut List (cut in this order if we fall behind)

1. Character portraits in dialogue boxes
2. True epilogue shot (keep the CLEARED ending without it)
3. Library lockdown scripted moment (keep wrong-answer dimming)
4. Separate music for each ending (reuse one track)
5. Watcher 4-direction walk (use 2 directions)

Never cut: the 5 stamps, the clock, Attention, the 3 endings, pause menu, save/Continue — these are graded syllabus topics (see concept doc §13).

## 7. Risks

| Risk | Plan |
| --- | --- |
| Momentum drops over Christmas break (Dec 21 – Jan 3) | Lock clean core + Stamp 1 before break so W5 is just polish |
| Exam weeks (W6, W12) & Holy Week (W16) stall work | No dev milestones scheduled during exam weeks or Holy Week |
| Art arrives late | Programmer keeps greybox placeholders working; game is always playable |
| Copyrighted assets slip in | Every third-party file goes in the credits sheet with its license before import |
| Scope creep | New ideas go in a "post-submission" list, not into the build |
