# Audio + QA Deliverables — [name]

Owns: all sound and music, the test plan, playtests, the bug tracker, and the credits/licenses sheet. Deliver audio to `02-audio/`, QA files to `04-qa/`, credits to `06-credits/`. See [00-Production-Plan.md](00-Production-Plan.md) for the semester timeline.

## Part A — Audio

### 1. Audio Spec

| Setting | Value |
| --- | --- |
| Format | WAV 44.1 kHz 16-bit (SFX); WAV or OGG for music and ambience |
| Channels | Mono for SFX, stereo for music and ambience |
| Loudness | Peak no higher than −1 dBFS; similar sounds at similar volume |
| Loops | Seamless (no click at the loop point); mark them `_loop` in the filename |
| Sources | Your own recordings, CC0 (e.g. Freesound CC0, Kenney, Sonniss GDC bundles), or CC-BY with credit. **No ripped game/movie/YouTube audio.** The school hymn loop must be an original melody |

### 2. Sound List

| File | Use | Priority | Target School Week |
| --- | --- | --- | --- |
| `sfx_footstep_tile_01..04`, `sfx_footstep_grass_01..04` | walking (sprint reuses them faster) | P1 | W4 |
| `sfx_door_open`, `sfx_door_locked_rattle` | doors | P1 | W4 |
| `sfx_interact`, `sfx_item_pickup`, `sfx_page_pickup`, `sfx_stamp_thump` | interactions & stamps | P1 | W4 |
| `sfx_typewriter_loop`, `mus_hymn_radio_loop` | Ma'am Luz, guard booth radio | P1 | W4 |
| `amb_outside_rain_light_loop`, `amb_outside_rain_heavy_loop` | outdoor areas | P1 | W4 |
| `sfx_knock`, `amb_breathing_loop`, `sfx_search_rustle`, `sfx_wrong_soft` | CR stall & Juan's Memory | P1 | W7 |
| `sfx_trash_drop_bin`, `sfx_bin_reject_clatter`, `sfx_slip_roll` | trash sorting | P1 | W8 |
| `amb_hallway_fans_hum_loop`, `amb_cr_drip_loop`, `amb_library_quiet_loop`, `amb_canteen_loop` | room ambience | P1 | W10 |
| `sfx_chalk_writing_loop`, `sfx_broom_sweep` | Ma'am Reyes, Mang Celso | P2 | W10 |
| `sfx_quiz_correct`, `sfx_quiz_wrong`, `sfx_lights_dim` | library quiz | P1 | W10 |
| `sfx_pen_scratch`, `sfx_noon_bell` | capture, LATE ending | P1 | W10 |
| `amb_dread_drone_loop`, `sfx_heartbeat_loop` | Attention layers + proximity heartbeat (speeds up as Watcher / Shadow Echo nears) | P1 | W10 |
| `sfx_brownout_flicker`, `sfx_radio_flood_loop`, `sfx_timba_fill` | House Prologue (brownout, radio weather warning, backyard *timba*) | P1 | W4 |
| `sfx_ui_click`, `sfx_ui_hover`, `sfx_notebook_open`, `sfx_pause` | UI | P2 | W10 |
| `sfx_sting_cr`, `sfx_sting_photo`, `sfx_sting_ending` | the only 3 stings in the game | P1 | W14 |
| `mus_title_loop`, `mus_chase_loop` | title screen & Watcher chase | P1 | W14 |
| `mus_ending_cleared`, `mus_ending_present` | endings (can reuse one if short on time) | P2 | W14 |

### 3. Audio Deliveries

| Due | Deliver |
| --- | --- |
| **Wed Dec 2 (W2)** | This list reviewed + where each sound will come from (record / source link) |
| Fri Dec 18 (W4) | Prelim audio pack (footsteps, doors, interactions, typewriter, hymn radio, rain) |
| Fri Jan 22 (W7) | Stamp 2 audio (CR knock/breathing, search sounds) |
| Fri Feb 12 (W10) | All remaining SFX, room ambience, Attention dread & heartbeat |
| Fri Mar 12 (W14) | 3 stings + all music tracks |

## Part B — QA

### 4. Test Plan — due Fri Jan 22 (W7) (`04-qa/test-plan`)

A checklist spreadsheet. Each row: `id`, `area`, `steps`, `expected result`, `pass/fail`, `build tested`. Must cover at least:

- **2.5D Isometric POV & Y-Sorting:** characters and props sort cleanly by ground pivot (`CustomAxis`) when walking behind/in front of furniture; isometric wall colliders block cleanly without snagging doorways.
- **Prelim Checklist Coverage:** distinguishable character/prop placeholders, playable 13-area House + Backyard greybox, Item Investigate descriptions, Inventory items, Simple UI readability, and Visual Novel dialogue flow.
- **House Prologue Gating & Layout:** Clearance Form (`2F Spare Study Room`) and San Isidro ID (`1F Entry Foyer`) are in separate rooms (never on the same prop); backyard *timba* blocks water saving before picking up the Clearance Form (even with ID picked up) and unlocks afterward; 2F Papa's empty room replaces the old upstairs bathroom cleanly.
- **Full runs:** one run for each ending — CLEARED, CLEARED + true epilogue (all 4 pages), PRESENT, LATE.
- **Clock:** clean run arrives at 10:20; every cost in concept doc §5.1 applies once; 12:00 triggers LATE immediately.
- **Attention:** each source in §5.2 changes the eye; capped below the chase before Stamp 3; chase at full eye from Stamp 3.
- **Puzzles:** every wrong search spot; every wrong bin; the clearance slip rejected by both bins; puzzle can't get stuck.
- **Watcher & Shadow Echoes:** hiding works (including ducking into Hide Spots during a chase), moving while hidden reveals you, proximity heartbeat speeds up as enemy nears, safe zones end the chase, touching a Shadow Echo or capture restores the last stamp with +30 min.
- **Doors:** each locked door refuses before its stamp and opens after.
- **Pause and save:** pause freezes everything; Continue resumes at the last stamp; finishing an ending deletes the save; volume settings persist.
- **General:** no soft-locks, no text overflowing the dialogue box, 0 visible errors.

### 5. Bug Tracker (`04-qa/bugs`)

Spreadsheet or Google Form with: `id`, `date`, `build`, `steps to reproduce`, `expected`, `actual`, `severity` (Blocker / Major / Minor / Cosmetic), `screenshot/video`, `status` (Open / Fixed / Verified). Only QA marks a bug **Verified** after re-testing it.

### 6. Playtests

| When | What |
| --- | --- |
| W5 (Jan 4–10, F2F) | Team plays the Prelim prototype (Stamp 1); log bugs |
| W11 (Feb 15–21) | Full Midterm Alpha run by each teammate; time each run (target 12–15 min) |
| W15 (Mar 15–21, F2F) | Beta check — verify all art, audio, pause, save/Continue |
| W17 (Mar 29 – Apr 1) | 3+ outside players (not on the team). Watch silently, note where they get stuck, scared, or bored; ask 5 questions afterwards (Was it scary? Was the goal clear? Did you understand Attention? Which ending? Playtime?) |

Deliver a one-page summary of the outside playtests by **Thu Apr 1 (W17)**.

## Part C — Credits and Licenses (`06-credits/`)

A sheet with: `asset/file`, `type` (art, audio, font, code), `author`, `source URL`, `license`, `credit text required`. Every third-party file is added **before** it goes into the game. Final credits text due **Thu Apr 1 (W17)**.
