# Last Day Clearance — Refined Concept & Story (CSEG2 Cut)

Group: Two Direction (3CS-B) · Working title (was *First Day Clearance*) · Engine: Unity 6 (6000.6), 2D URP, 2D Isometric (2.5D) · Genre: 2.5D Isometric Psychological Horror Puzzle Escape · Inspiration: Paper Lily · Target playtime: **12–15 minutes** for one run

> Refinement note: this revises the Horror Edition concept for a CSEG2-sized project. The premise is corrected: clearance happens at the end of a semester, so the player is a regular student finishing clearance on the last day, not a transferee on the first day of *First Day Clearance*. The 5-Stamp loop, Filipino school setting, Taglish dialogue, the Watcher, and the Attention eye are kept. Systems that are expensive to build or contradict each other are simplified, and the game now has a complete story with a hidden truth the team can write toward.
>
> **Current Lock Status:** **Luna Cruz** (`she/her`, `iha`), **Mama's unseen presence**, the **Playable 2-Story House & Backyard Prologue**, and the **Campus Horror Lore** (1987 cover-up, balete tree *pamahiin*, Watcher as lingering 1987 Prefect spirit, *Ang Bantay sa Balete*, progressive NPC weirdness, lethal Shadow Echoes, Chase Hiding & proximity heartbeat) are **locked**. Specific **campus Stamps 1–5, campus areas, mini-puzzles, and campus progression beats** are **subject to change (provisional)**.

---

## 1. Scope Targets (the CSEG2 contract)

| Constraint | Target |
| --- | --- |
| Playtime (one clean run) | 12–15 minutes |
| Scenes | 1 playable House Prologue + 1 campus scene (rooms gated by doors, campus layout provisional) + Title + Ending |
| Areas | **Locked:** Spacious 2-story House (13 areas: 2F Luna's Bedroom, Upstairs Hallway & Gallery, Papa's Empty Room [deceased], Mama's Master Bedroom, Spare Study/Storage Room, Stairwell Landing; 1F Entry Foyer, Family Parlor, Living Room/Sala, Downstairs CR, Dining Room, Kitchen & Pantry, Backyard) · **Subject to change:** Gate, Registrar, Garden, CR, Hallway, Faculty Room, Library, Canteen, Prefect's Office |
| NPCs | 7 + *Ang Bantay sa Balete* (neutral) + the Watcher *(campus signatories subject to change)* |
| Quests | House Prologue (**locked**) + 5 campus stamps + finale *(campus stamps subject to change)* |
| Endings | 2 endings + 1 fail ending + optional epilogue line |
| Collectibles | 4 notebook pages |
| Mini puzzles | 3: Juan's Memory, trash sorting, library quiz |
| Horror stings | 3 (CR stall, class photo, final ending) |
| Dialogue | 3–4 lines per NPC beat, Taglish |

**Playtime budget**

| Segment | Minutes |
| --- | --- |
| Prologue + Stamp 1 | 2 |
| Stamp 2 | 2.5 |
| Stamp 3 | 2.5 |
| Stamp 4 | 2.5 |
| Stamp 5 + finale hallway | 2.5 |
| Ending | 1 |

**Prelim Checklist Alignment (Professor Scope)**

| Checklist Item | Implementation Scope |
| --- | --- |
| Character Placeholder | Distinguishable upright 2.5D sprites (Luna's uniform/lanyard vs. NPC silhouettes) |
| 2D Isometric (2.5D) | 2:1 diamond floor grid (`1×0.5` units, `64 PPU`), extruded 2.5D walls with cutaway front edges, Y-axis depth sorting |
| Puzzles | Prologue tasks + core Stamp puzzles (`JuanMemoryPuzzle`, `TrashSortingPuzzle`) |
| Inventory System | Traditional empty-at-start 4×3 grid inventory (`Tab` / `I`) holding all picked-up items, Clearance Form, and notes with zero uncollected hints |
| Item Investigate | Interactable props (`InspectableProp`, `NotePickupInteractable`) surfacing environmental clues, lore descriptions, and dynamic gameplay objective acknowledgments |
| Simple UI | English UI screens (Tagalog limited to dialogue/descriptions), minimal gameplay HUD (event-driven clock beat toast, interaction prompt, Attention vignette), Pause menu (`Resume`, `Inventory [Tab]`, `Objectives [O]`, audio sliders, `Quit to Title`), and a centered animated ballpen Objectives notepad modal with strikethrough and `< Prev` / `Next >` pagination |
| Visual Novel Dialogues | Multi-beat sequential dialogue queue with per-beat speaker nameplates, typewriter reveal, choices, and Taglish narrative beats |

---

## 2. The Pitch

It is the last day of the first semester at San Isidro National High School. **Luna Cruz**, Grade 12, missed the last two weeks of classes due to a lingering, unexplained *nabati* fever after a *takipsilim* incident behind the school's old **balete tree**, and is the only student whose clearance form is still blank. Everyone else is cleared and already home for the semestral break. Signal No. 1 is up, classes were suspended, and the gate closes at **12:00 PM**.

No clearance, no report card. And Mang Berto is very clear: no clearance, no going home.

Every signatory is still at their post. They are polite. None of them blink. And somewhere in the second-floor windows, a tall teacher with a clipboard is checking who is still on campus.

Finish the clearance. Get out before the gate closes. Don't be late. Don't be noticed.

**Theme:** Belonging should not cost you your name. The horror is end-of-semester pressure made literal — a school that cares more about complete records than about the students inside them.

---

## 3. Story

### 3.1 Characters

| Character | Role | Hook |
| --- | --- | --- |
| **Luna Cruz** (player) | 17, Grade 12, Section Sampaguita (female, *iha*) | Quiet scholarship student recovering from a 2-week *nabati* fever; carries family financial pressure and bullying scars. Speaks only through dialogue choices. |
| **Marites "Mama" Cruz** | Luna's mother (unseen) | Exhausted single mom; her presence fills the 2-story house, parting words, *pamahiin* salt handkerchief, and phone texts. |
| **Mang Berto** | Security guard at the gate | Kind, repeats the rule: *"Walang clearance, walang uwian."* Calls Luna *iha*. His wristwatch is stopped at 12:00. |
| **Ma'am Luz** | Registrar | Types on an old typewriter, never looks up. Luna's clearance form is already filled out — in someone else's handwriting. |
| **Juan Dela Paz** | Friendly "classmate" | Eager, talks a bit old-fashioned, uniform patch is a different design. Lost his ID, so no one will sign his clearance. He is the 1987 student who never got cleared. |
| **Mang Celso** | Janitor | Sweeps the same hallway forever. Calls Luna *iha*. Trash rolls back out of the bin. |
| **Ma'am Reyes** | Class adviser, Faculty Room | Writes on the board with her back turned. *"Ikaw na lang ang hindi pa cleared."* |
| **Ms. Ofelia** | Librarian | Says Luna has an overdue book Luna never borrowed. Asks the same five questions about it to every student, and keeps score. |
| **Aling Nena** | Canteen lady | Says Luna still owes for fishballs. Cooks them with no fire, no oil, no delivery truck. |
| **Ang Bantay sa Balete** | Neutral folklore entity (Garden) | Ancient spirit bound to the balete tree, outside the 1987 school curse. Helps Luna if shown *pamahiin* respect (*Tabi-tabi po* / Mama's *baon*), or kills/swallows her if disrespected. |
| **The Watcher** | The horror, the last signatory | Lingering spirit of the 1987 Prefect of Discipline. Tall, thin, faculty uniform, clipboard; face always just out of frame. Patrols, chases at Attention 6, and speaks once at the end. |

### 3.2 The Hidden Truth & Luna's Backstory (team bible — never stated outright in-game)

- **Luna's Backstory & *Pamahiin* Sickness (Locked):** Luna attends San Isidro on a tight scholarship; her single mother Marites ("Mama") scrapes by and measures survival in clean grades and complete paperwork. At school, Sampaguita classmates dump chores on Luna and, two weeks before sembreak at *takipsilim*, throw her folder behind the **old balete tree** (already avoided by students at night). Rushing in without saying *"Tabi-tabi po"* and answering *"Present"* to an unseen voice calling her name in the dark left her *nabati* with a two-week fever—pre-registering her name in the school's ledger and aging her clearance slip at home.
- **October 1987, last day of the first semester (Locked Lore):** A typhoon signal is raised, but the Prefect of Discipline orders that no student leaves campus uncleared: San Isidro is competing for a regional *Perfect Records* award — 100% attendance, 100% cleared.
- A graduating student, **Juan Dela Paz**, loses his ID that morning. Without it, no one will sign his clearance. Told to "wait until cleared," he shelters in the boys' CR. The campus floods. He is never found.
- The school reports *no casualties*. The Prefect signs Juan's clearance anyway and marks him **PRESENT** to keep the record perfect.
- The school has kept that record ever since. Every semester, on the last day, the one student who is still uncleared gets a morning that does not end. If that student draws too much of the Watcher's attention, they never leave: the school absorbs them into its records. Their face replaces a student in an old class photo, and the Prefect writes their name into the roll as **PRESENT** in his own handwriting. In the PRESENT ending this happens to Luna, and Juan is finally let go.
- **The Watcher** is the **lingering spirit of the 1987 Prefect of Discipline**, still patrolling with his clipboard to keep order and enforce his *Perfect Records* lie. He does not punish the late — he **keeps** the noticed.
- **Escalation & NPCs (Locked Rules):** Once Luna acknowledges something is wrong (from Stamp 3 onward), the environment shifts from overcast morning to cold/storm-lit flood traces, **Shadow Echoes** (lethal fixed-patrol silhouettes of past victims) spawn in hallways, and existing NPCs remain useful across later stamps while growing **progressively weirder if talked to repeatedly** (3-tier degradation).
- Juan is still looking for his ID because without it he can never be cleared, and never go home.

**What the player can learn:** only fragments — dialogue slips, the 1987 class photo, and 4 notebook pages. A curious player can piece it together; a cautious player can finish without ever knowing.

### 3.3 Story Beats

**Prologue — Playable 2-Story House & Backyard (5:30 AM, LOCKED).**
- **Black Screen:** Luna's inner monologue about her two-week fever and hearing her name when she closes her eyes. Through the thin wall, she hears Mama's parting reminder (*sinangag* on the table, clearance needed for the scholarship, *"Uwi ka agad"*) before the front door clicks shut.
- **Spacious 2-Story House & Backyard (13 Enterable Areas):** Inspired by *Paper Lily*, the house is expanded for room-to-room exploration. Starting in her **2nd-floor bedroom** (bed, wardrobe, study desk, bag/*baon* with Mama's tucked salt handkerchief), Luna can explore the **upstairs hallway & gallery** (honor medals), **Papa's empty room** (dimly lit and untouched since his passing in this timeline—stripped bed, stopped wristwatch, empty wardrobe, sealed keepsake box), **Mama's master bedroom** (*"Uwi ka agad"* note), the **2F spare study/storage room**, and the **stairwell landing**. Downstairs holds the **entry foyer**, **family parlor**, **living room (sala)**, **downstairs CR** (the house's single bathroom), **dining room** (*sinangag* beside the red-stamped **Electric Bill Disconnection Notice** and radio), **kitchen & pantry**, and **fenced backyard**.
- **Separated Pickups, Clearance-Gated Water Saving & Radio:** The **Clearance Form** (2F Spare Study Room worktable) and **San Isidro ID** (1F Entry Foyer console) are always placed in separate rooms—never on the same prop. Picking up the tattered, damp **Clearance Form** triggers the brownout beat (*"mag-iipon muna ako ng tubig sa timba"*) and is **required before the game allows Luna to save water** at the backyard faucet/*timba* (checking the faucet beforehand reminds her to grab the Clearance Form first). Returning to the **dining room** afterward leads into the **radio flood warning**.

**Gate Arrival — 6:58 AM *(Campus beats below are provisional / subject to change)*.** A tricycle drops Luna off under grey clouds. Phone buzzes: *Mama: "Anak, Signal No. 1 na daw. Tapusin mo lang clearance mo tapos umuwi ka agad ha."* No signal after that. A radio in the guard booth loops the same four bars of the school hymn. Mang Berto inspects Luna's tattered form one beat too long before waving her to the Registrar.

> MANG BERTO: "Ikaw na lang pala, iha. Lahat sila nakauwi na. Luma na tingnan 'yan... dalhin mo na muna kay Ma'am Luz."
> MANG BERTO: "Hanggang alas dose lang bukas ang gate. Walang clearance, walang uwian. At... wag kang tatakbo sa hallway, ha?"

**Act 1 — Stamp 1: The Form (Gate & Registrar) *(Subject to Change)*.** Ma'am Luz types without looking up, takes Luna's tattered slip, and slides back a crisp replacement clearance form — already filled out, every field correct, in handwriting Luna doesn't recognize. She validates Luna's ID. Luna returns to Mang Berto, who stares one beat too long before signing the first box.

> MA'AM LUZ: "Cruz, Luna. Grade 12, Sampaguita." *(typing never stops)* "Matagal ka na naming hinihintay."

**Act 1 — Stamp 2: A Friend in Need (Garden & CR) *(Subject to Change)*.** Juan appears in the garden, cheerful and relieved to see someone else still uncleared. He lost his ID and no one will sign for him. He can't remember where he left it, only fragments (see §5.6, *Juan's Memory*). Three possible spots: behind the **balete tree**, under the garden bench by the leaking faucet, and the CR sinks. The clues point to the bench. Checking the balete tree can also awaken **Ang Bantay sa Balete** (neutral spirit: *Tabi-tabi po* / Mama's *baon* helps Luna; disrespecting it causes its roots/shadows to swallow her). Inside the CR, one stall is locked and something behind it breathes. Knocking twice is optional: the breathing stops, the door swings open, and Notebook Page 2 lies on the wet floor. The ID reads **S.Y. 1987–1988**. Juan doesn't let you look at it long. As thanks, he signs as student-council officer for the second box.

> JUAN: "Uy, salamat! Akala ko ako na lang ulit ang matitira ngayong sem."
> JUAN: "Tara, turuan kita ng shortcut. Pero pag tumakbo ka... maingay. Napapansin ka."

Juan teaches Sprint and gives his old Canteen Coupon (also dated 1987).

**Act 2 — Stamp 3: General Cleaning (Hallway & Faculty Room) *(Subject to Change)*.** Ma'am Reyes won't sign until Section Sampaguita's general cleaning is done. Mang Celso points at two bins, *Nabubulok* and *Di-nabubulok*, and a pile of trash: Luna must sort it (see §5.6, *Nabubulok o Di-nabubulok*). The last item fits neither bin and keeps rolling back out while Luna watches. Reward: the Faculty Room key. Inside, Ma'am Reyes writes on the board with her back turned. The wall of class photos: every batch since 1987 has one student whose face is Luna's, pasted on. **Sting #2.** From this stamp on, Luna acknowledges something is wrong—the Watcher is visible at scripted windows and hallway ends, **Shadow Echoes** patrol hallways, and NPCs turn noticeably uncanny.

> MA'AM REYES: "Ikaw na lang ang hindi pa cleared."
> MA'AM REYES: "Yung iba na nahuli dati... hindi na nakauwi."

**Act 2 — Stamp 4: Library Accountability (Library) *(Subject to Change)*.** Ms. Ofelia's records say Luna never returned *Kasaysayan ng San Isidro*, borrowed in 1987. She will waive it if Luna answers five questions from it; the answers are in books on the tables. Each wrong answer dims the lights one step and costs time. Three wrong answers lock the exit for one scripted moment: the Watcher's silhouette passes behind the frosted glass, then the door unlocks. A restricted shelf holds the 1987 yearbook (Notebook Page 4).

> MS. OFELIA: "Same questions lang, iha. Pareho ng tinanong ko sa kanila."

**Act 3 — Stamp 5: Unpaid Recess (Canteen) *(Subject to Change)*.** Aling Nena won't sign: Luna "owes" for three fishballs. Juan's coupon pays it, and she cooks them with no fire. Juan is not in the garden anymore. Crossing the hallway to find him, the Watcher walks past the far end — Luna must walk, not run, or hide in the Janitor's closet. Juan is waiting outside the Prefect's Office. Luna gives him the fishballs and, if Luna still has it, his real ID.

> ALING NENA: "May utang ka pa. Fishball? Luto na yan. Laging luto na yan."
> JUAN: "Alam mo, hindi ko na maalala kung anong lasa nito." *(beat)* "Salamat, Luna. Talaga."

Aling Nena's box gets stamped — with the old 1987 stamp.

**Finale — The Prefect's Office *(Subject to Change)*.** One box left: *Prefect of Discipline*. The long second-floor hallway ends at a door with a frosted glass window. The Watcher stands beside it, holding its clipboard. Luna must walk up and hand over the form. It says its only line:

> THE WATCHER: "...Present?"

What happens next depends on how noticed Luna is (see §7).

---

## 4. Core Loop & Progression

Linear: each stamp unlocks the next area. Horror escalates by stamp.

| Stamp | Signatory | Area unlocked after | Watcher state | Main risk |
| --- | --- | --- | --- | --- |
| 1 | Registrar & Guard | Garden & CR | Absent | Peeking into the Registrar's drawer |
| 2 | Juan (student council) | Hallway & Faculty Room | Absent (breathing in CR only) | Knocking on the stall |
| 3 | Adviser (Ma'am Reyes) | Library | Watching (scripted windows) | Running in hallways |
| 4 | Librarian | Canteen | Watching | Wrong quiz answers |
| 5 | Canteen | Prefect's Office hallway | Present at hallway end | Running past it, chase |

**Fixes from the previous draft:** Canteen is unlocked only by Stamp 4 (it was listed twice). "Sanity" is removed everywhere — Attention is the only meter. Getting caught and running out of time are now two different outcomes (see §7).

---

## 5. Key Mechanics

### 5.1 Event-Driven Clock (fail state)

The clock does **not** run in real time — the game is about reading and noticing, not rushing. Time advances only on actions:

| Event | Time cost |
| --- | --- |
| Each mandatory step (10 total, 2 per stamp) | +20 min |
| Optional detour (forbidden door, restricted shelf, Registrar drawer) | +15 min |
| Wrong hiding-spot search (Stamp 2) | +15 min |
| Every 3rd wrong bin (Stamp 3) | +15 min |
| Wrong quiz answer | +15 min |
| Caught by the Watcher (checkpoint reload) | +30 min |

A clean run reaches the Prefect's Office at **10:20 AM**. The player has 100 minutes of slack: collecting every notebook page (+45) is safe, but pages plus several wrong answers plus one capture will make Luna late. This makes the clock deterministic, easy to balance, and easy to test.

### 5.2 Attention (replaces HP)

Attention is a whole number from **0 to 6**, shown only as the eye icon (closed → wide open). No numbers on screen.

| Raises Attention | Amount |
| --- | --- |
| Knocking twice on the CR stall | +2 |
| Peeking at a forbidden door / drawer / restricted shelf | +1 each |
| Wrong quiz answer | +1 |
| Running in a hallway while the Watcher is visible (Stamp 3+) | +1 per incident |
| Asking an NPC *"Nasaan po yung ibang estudyante?"* | +1 (once) |

| Lowers Attention | Amount |
| --- | --- |
| Earning a stamp | −1 |
| Hiding when the Watcher passes | −1 |

At **6**, a chase starts (Stamp 3 onward). Before Stamp 3 Attention is capped at 5 — the school notices, but doesn't act yet.

**Curiosity is punished and rewarded:** every notebook page costs Attention or time, but all 4 can still be collected with the good ending if the player makes no other mistakes.

### 5.3 Sprint

Unlocked after Stamp 2. Sprint is faster than the Watcher; walking is slower. Sprint is silent before Stamp 3 and noisy after.

### 5.4 Hiding, Chase & Shadow Echoes

- Hide spots: CR stalls, under Faculty Room desks, Janitor's closet. While hidden, the view narrows to a vignette; moving while hidden reveals you.
- **Chase & Hiding During Chase:** the Watcher appears at the nearest off-screen spawn point and follows the player's recent path (a breadcrumb trail), so it never needs pathfinding. Luna can duck into a **Hide Spot during a chase** (if she breaks contact and stays still until he passes) or reach a Safe Zone (Faculty Room, Canteen, Guard booth) and stay still for 5 seconds to end the chase and set Attention to 3.
- **Proximity Heartbeat:** as the Watcher or a Shadow Echo closes in, the heartbeat SFX speeds up to signal danger.
- **Shadow Echoes (Stamps 3–5):** hollowed, faceless silhouettes of past trapped students patrol fixed 2-point hallway routes. **Touching a Shadow Echo is lethal** (same capture/checkpoint reload with +30 min).
- **Caught:** screen cuts to black, clipboard pen scratching, reload at the last stamp with +30 min. One NPC now greets Luna by a name Luna never told them — Juan's.

### 5.5 Dialogue Choices & Progressive Weirdness

NPC beats are 3–4 lines. A few choices permanently change a reaction (e.g., asking where the students are makes Ma'am Reyes turn around — her face is only shadow — and costs +1 Attention). Existing NPCs also remain useful after their stamp and degrade across **3 tiers on repeated talks** (polite → 1987 slips → uncanny autopilot calling Luna "Juan").

### 5.6 Mini Puzzles *(Provisional / Subject to Change)*

Three short puzzles, 30–60 seconds each. None can soft-lock the player; mistakes only cost time.

**Juan's Memory (Stamp 2) — deduction**

Juan remembers only fragments. He gives two clues when the quest starts and a third if Luna asks again or makes a wrong guess.

| # | Juan says | Meaning | Rules out |
| --- | --- | --- | --- |
| 1 | *"Nakikita ko pa yung langit nun."* | I could still see the sky | CR sinks (indoors) |
| 2 | *"May naririnig akong tubig na tumutulo."* | I heard dripping water | Balete tree (no water nearby) |
| 3 | *"Nakaupo ako, hinihintay ko yung pirma."* | I was sitting, waiting for a signature | Confirms the bench |

- Solution: **under the garden bench by the leaking faucet**.
- Search spots: balete tree, bench, CR sinks — each is an interactable. A wrong search costs +15 min; Juan says *"Hindi... hindi diyan."*
- The locked CR stall is a separate, optional interaction (Notebook Page 2, +2 Attention) and never contains the ID.

**Nabubulok o Di-nabubulok (Stamp 3) — sorting**

Seven items lie in the hallway. Luna carries one at a time (Interact to pick up, Interact at a bin to drop), so no drag-and-drop UI is needed.

| Item | Correct bin |
| --- | --- |
| Balat ng saging (banana peel) | Nabubulok |
| Tirang kanin (leftover rice) | Nabubulok |
| Tuyong dahon (dry leaves) | Nabubulok |
| Plastic cup ng palamig | Di-nabubulok |
| Styro ng lunch | Di-nabubulok |
| Balot ng kendi (candy wrapper) | Di-nabubulok |
| Old clearance slip, *"Dela Paz, J. — 1987"* | Neither |

- Wrong bin: the item bounces back out with a clatter; every 3rd wrong drop costs +15 min.
- The clearance slip rolls back out of either bin. Mang Celso: *"Hindi basura yan, iha. Itago mo."* Keeping it solves the puzzle and adds it to the notebook as a keepsake (it does not count as one of the 4 pages).
- The puzzle is complete when the six items are sorted and the slip is kept.

**Library Quiz (Stamp 4) — lookup.** Unchanged: answers are found in the books on the tables (see §3.3 Stamp 4, §5.1, §5.2).

---

## 6. Notebook Pages (optional lore)

| # | Where | Cost | Text (excerpt) |
| --- | --- | --- | --- |
| 1 | Registrar's drawer | +1 Attention, +15 min | A list of one name per semester since 1987, each the last student to clear. All marked *"Cleared — Present."* |
| 2 | Behind the CR stall | +2 Attention (knock) | A wet page: *"Sabi ni Sir hintayin ko daw hanggang ma-clear ako. Tumataas na yung tubig."* |
| 3 | Faculty Room class photo 1987 | Free (story beat) | Caption: *"Sampaguita 1987–88. Absent: Dela Paz, J."* |
| 4 | Library restricted shelf | +1 Attention, +15 min | Yearbook page: *"Regional Perfect Records Award, 1987. 100% Attendance. 100% Cleared."* |

---

## 7. Endings *(Subject to Change — Provisional)*

Computed when Luna hands the form to the Watcher.

| Ending | Condition | What happens |
| --- | --- | --- |
| **CLEARED** (Good) | Before 12:00 PM and Attention ≤ 2 | Luna doesn't answer and doesn't look up. The Watcher signs the last box, writes something on its clipboard, and turns away. The hallway is suddenly loud with real students rushing home for the break. At the gate, Mang Berto's watch is ticking; he waves Luna through. Juan's ID is pinned on the guard booth with a fresh **CLEARED** stamp. Phone signal returns: *Mama: "Nasa labas na ako ng gate."* |
| ↳ True epilogue | CLEARED + all 4 notebook pages | Final shot: the 1987 photo in the Faculty Room. The caption now reads *"Present: Dela Paz, J."* and in the corner, Juan is smiling. |
| **PRESENT** (Neutral) | Before 12:00 PM and Attention ≥ 3 | Luna answers: "Present." The Watcher signs. The clearance form now shows Luna's name crossed out and rewritten in a different hand. From the window, Luna watches Juan walk out the gate past Mang Berto, free, into the rain. Luna tries the stairs — they lead back to the Registrar, where Ma'am Luz slides over a blank form. A new class photo has Luna's face in it. **Sting #3.** |
| **LATE** (Bad) | Clock reaches 12:00 PM at any point | The noon bell. Mang Berto locks the gate from the outside. Lights out. Footsteps. A pen scratches: *"Late."* Ending card: *"See you next semester."* Option to retry from the last stamp (time restored to that checkpoint) or restart. |

---

## 8. HUD

- **Top-left — Objective:** `CLEARANCE: 2 / 5`, current signatory, one-line hint.
- **Top-right — Clock:** 7:00 AM → 12:00 PM; digits tremble when the Watcher is on screen.
- **Bottom-left — Attention eye:** 7 sprite frames (0–6). At 5+, screen edges darken and a heartbeat loops.
- **Bottom-right — Notebook:** collected pages and the Clearance Form.
- **Pause menu (Esc):** sets `Time.timeScale = 0` and `AudioListener.pause = true`; options are Resume, Notebook, Settings (master/music/SFX volume), Quit to Title. The in-game clock is event-driven, so pausing never costs time; it only freezes movement, the Watcher, animations, and audio.

---

## 9. Audio & Visual Direction

- **Palette & Lighting:** *Paper Lily*-inspired desaturated indie-horror tones with soft dark-indigo outlines (`#1b1a24`), cool overcast dawn (`Global Light 2D`) with warm interior lamp pools (`Point Light 2D`) in the house, shifting toward washed-out (stamps 3–4) and storm grey-blue (5 and finale). Same tileset, relit per stage with a 2D Global Light and per-room lights.
- **Audio layers:** per-area ambient loop (electric fans, rain, the 4-bar school hymn on the guard's radio) + dread layer that fades in with Attention + 3 stings total.
- **Effects:** light flicker, Attention vignette, small camera shake when the clock trembles.
- **Particles:** rain outside and on windows (heavier each stage), dust motes in the Library and Faculty Room light, dust puffs when sweeping trash, a small ink burst when a stamp lands, water drips in the CR.

---

## 10. Unity Implementation Notes (scope-aware)

1. **Pure C# run state, thin MonoBehaviours.** One plain C# `RunState` (stamps, clock minutes, attention, pages, flags, checkpoint snapshot) holds all rules and ending logic, and is unit-testable without a scene. A single `GameSession` MonoBehaviour owns it and forwards events to the HUD and world.
2. **Typed states, not booleans.** `QuestStage` (Prologue, Stamp1…Stamp5, Finale, Ending) and `WatcherState` (Absent, Watching, Hunting) as enums driving behavior.
3. **Watcher = scripted, not AI.** Watching is just enabling the Watcher sprite at authored vantage points per stage. Hunting is the breadcrumb follower from §5.4. No view-cone stalking.
4. **Content as data.** Dialogue, quiz questions, puzzle data (Juan's clues and search spots, trash items and their bins), and notebook pages as ScriptableObjects; interactables (NPC, Door, HideSpot, Pickup, SearchSpot, Bin) share one interaction interface.
5. **Checkpoint = snapshot.** Each stamp saves a copy of `RunState`; capture or retry restores it.
6. **Data persistence.** After every stamp, save the checkpoint `RunState` to disk as JSON (`JsonUtility`) under `Application.persistentDataPath`. The Title screen shows **Continue** when a save exists; reaching any ending deletes the run save. Volume settings are stored with `PlayerPrefs`.
7. **2D Isometric (2.5D) POV & sorting.** `Grid` uses `Isometric` layout (`1 × 0.5` cell size, `64 PPU`). `Renderer2D` sorts by `CustomAxis (0, 1, -0.26)` with `SpriteSortPoint.Pivot` at ground contact; `PlayerMotor` applies `0.5` Y foreshortening (`IsometricYScale`) so screen-space ground speed stays uniform across all 8 directions, and front perimeter walls use low cutaway sprites to keep interiors visible.
8. **Tests to write first:** clock costs and the 12:00 cut-off, Attention clamping and Stamp-3 cap, ending selection table (§7), checkpoint restore, save/load round-trip, puzzle solutions and wrong-attempt penalties.

---

## 11. Cut / Simplified From the Previous Draft

| Previous draft | CSEG2 cut | Why |
| --- | --- | --- |
| Transferee on the first day | Uncleared Grade 12 student on the last day of the semester | Clearance only happens at the end of a semester; also explains the empty campus |
| Goal: get into the classroom | Goal: get the last signature and go home before the gate closes | Matches real clearance; "you can't leave" is scarier |
| Real-time clock + per-quest +30 min | Event-driven clock | Deterministic, fair for a reading-heavy game, easy to balance |
| Attention as a continuous meter | Integer 0–6 | Readable, testable, maps directly to eye sprites |
| Watcher teleport-stalking with view cone | Scripted vantage points + one chase type | Biggest scope risk removed |
| Sanity references | Removed | Contradicted "Attention only" |
| LATE as both checkpoint and ending | Caught = checkpoint; 12:00 = LATE ending | Clear rules for the player |
| 3 endings, unclear conditions | 2 endings + LATE + true epilogue, exact conditions | Achievable and meaningful |

---

## 12. Design Intent

The game should still look like an ordinary end-of-semester errand run for the first two minutes — that is the horror. Luna collects signatures on an ordinary clearance form while the school quietly makes it clear Luna was never the first student left behind on the last day. The player can go home for the break, trade places with a boy who has waited since 1987, or never leave at all.

---

## 13. CSEG2 Syllabus Coverage

How the project demonstrates each topic of *CSEG2 — Game Programming 1 (2D Game Development)*.

| Term | Syllabus topic | Where it appears in the game |
| --- | --- | --- |
| Prelim | MonoBehaviour lifecycle, GameObjects, Components, Prefabs | `GameSession`, NPC/Door/HideSpot/Pickup prefabs |
| Prelim | Input systems, transform-based movement, direction vectors | 2.5D isometric walk and Sprint (unlocked after Stamp 2) |
| Prelim | Game events | Stamp earned, Attention changed, clock advanced events driving HUD and world |
| Prelim | 2D physics and collision | Wall and door colliders, trigger zones for rooms, Safe Zones, hide spots, Watcher catch |
| Midterm | Player actions and game interactions | Talking, carrying and sorting trash, searching spots for Juan's ID, hiding, quiz answers |
| Midterm | Object spawning and despawning | Trash items despawning when sorted, the clearance slip that rolls back out, Watcher appearing at vantage points and chase spawns |
| Midterm | Health and damage systems | **Attention (0–6)** is the health equivalent: risky actions "damage" the player, a full meter triggers the chase, being caught is the loss |
| Midterm | Obstacles and hazards | Locked doors, the Watcher, library lockdown |
| Midterm | Player feedback effects | Eye icon, vignette, heartbeat, light dimming, camera shake, stamp ink burst |
| Midterm | Level progression | 5 stamps, each unlocking the next area |
| Midterm | Game rules and challenges | Mini puzzles: Juan's Memory deduction, trash sorting, library quiz (§5.6) |
| Midterm | Basic game AI behavior | Watcher state machine (Absent, Watching, Hunting) and breadcrumb-following chase |
| Finals | Game scenes and UI navigation | Title, Gameplay, Ending scenes; dialogue and quiz UI |
| Finals | HUD | Objective, clock, Attention eye, notebook |
| Finals | Time control with pause menu | Esc pause menu with `Time.timeScale = 0` (§8) |
| Finals | Sprites management | Character and tileset sprite sheets, stage relighting on one tileset |
| Finals | Audio systems | Ambient loops per area, Attention dread layer, 3 stings, volume settings |
| Finals | Particle systems | Rain, dust motes, sweep dust, stamp ink burst, CR drips (§9) |
| Finals | Animator controller, sprite animation | Player and NPC walk/idle, Ma'am Reyes writing, Watcher idle |
| Finals | Camera animation | Camera shake, slow pan for the class-photo sting and endings |
| Finals | Game states and Game Manager | `QuestStage` and `WatcherState` enums, `GameSession` owning `RunState` |
| Finals | Data persistence | JSON save at each stamp, Continue on Title, `PlayerPrefs` settings (§10) |
