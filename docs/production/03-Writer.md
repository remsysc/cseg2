# Writer / Narrative Deliverables — [name]

Owns: every word in the game, the house & campus map layouts, and the player guide. Deliver to `03-writing/` on the shared drive. Story and rules come from the concept doc §3, §5.6, §6, §7 — expand them, don't change them without telling the team.

> **Current Lock Status:** **House & Backyard Prologue** (Luna's inner monologue, Mama's parting words, house environmental text, tattered clearance anomaly, brownout/*timba*, radio flood warning) and **Luna / Mama / Core Lore** are **locked**. Campus **Stamps 1–5 and campus map layout** are **provisional / subject to change**.

## 1. Script Spreadsheet (the main deliverable)

One shared spreadsheet (Google Sheets), one tab per stamp. The programmer exports each tab as CSV and imports it straight into the game, so **keep the columns exactly like this**:

| Column | What goes in it | Example |
| --- | --- | --- |
| `id` | `S<stamp>_<SPEAKER>_<2-digit number>` | `S2_JUAN_03` |
| `speaker` | `LUNA`, `MAMA`, `BERTO`, `LUZ`, `JUAN`, `CELSO`, `REYES`, `OFELIA`, `NENA`, `BANTAY`, `WATCHER`, `NARRATION`, `PHONE`, `RADIO` | `JUAN` |
| `line` | The line in Taglish, **max 90 characters** (fits the dialogue box) | `Uy, salamat! Akala ko ako na lang ulit ang matitira ngayong sem.` |
| `next` | id of the next line, or blank if the conversation ends | `S2_JUAN_04` |
| `choices` | For Luna's choices: `choice text -> id` separated by `|` | `Saan mo huling nakita? -> S2_JUAN_05 | Sige, hahanapin ko. -> S2_JUAN_08` |
| `condition` | When this line can appear (blank = always) | `caught_once`, `has_page_2`, `attention>=3` |
| `effect` | What happens after the line (blank = nothing) | `attention+1`, `time+15`, `stamp`, `give:coupon`, `set:asked_students` |
| `notes` | Direction for art/audio/programmer | `Juan avoids eye contact` |

Rules:
- 3–4 lines per NPC beat; horror lives in politeness and small slips, never lore dumps.
- Existing NPCs have **3-tier repeated-talk degradation** (polite → 1987 slips → uncanny autopilot calling Luna "Juan").
- Luna is female: NPCs address her as **"iha"**.
- Every line that changes time or Attention must match the concept doc tables (§5.1, §5.2).

## 2. Content Checklist & Schedule

| Content | Details | Due |
| --- | --- | --- |
| **Campus map layout v1** | See §3 below (needed first so programmer can greybox) | **Wed Dec 2 (W2)** |
| Prologue (House + Gate) + Stamp 1 | **House (locked):** inner monologue, Mama's voice, medals/table/fridge/bill, tattered form, brownout + *timba*, radio flood warning. **Campus (subject to change):** Gate, Mang Berto, Ma'am Luz | Fri Dec 11 (W3) |
| Stamp 2 *(Subject to Change)* | Juan intro, the 3 memory clues + wrong-search replies (§5.6), balete tree + *Ang Bantay sa Balete* neutral encounter, Sprint tutorial, coupon handoff, CR stall knock | Fri Dec 11 (W3) |
| Stamp 3 | Ma'am Reyes cleaning request, Mang Celso sorting instructions, wrong-bin reactions (3 variants), clearance-slip line, class-photo reaction, Reyes signing | Fri Jan 22 (W7) |
| Stamp 4 | Ms. Ofelia overdue-book setup; **5 quiz questions** (3 choices each, 1 correct) and **5 short book texts** on the tables containing the answers; wrong-answer reactions; lockdown moment | Fri Jan 29 (W8) |
| Stamp 5 + finale | Aling Nena utang, Juan reunion, fishball line, the Watcher's "...Present?" | Fri Jan 29 (W8) |
| Notebook pages | Full text of all 4 pages (50–120 words each) + the clearance-slip keepsake text | Fri Jan 29 (W8) |
| Item descriptions & variants | One line per item/trash piece; lines after being caught (NPC greets Luna by Juan's name); repeated-talk degradation lines (3 tiers); locked-door & chase/hide barks | Fri Feb 12 (W10) |
| Endings | CLEARED, PRESENT, LATE, true epilogue: shot-by-shot text | Fri Mar 5 (W13) |
| Player guide | Controls, goal, "how to play" in under 150 words (also used in pause menu) | Fri Mar 5 (W13) |
| Proofread pass | Play the Beta build, fix typos and lines that overflow the dialogue box | Fri Mar 19 (W15) |
| Final report / presentation | Only if the instructor requires one; reuse concept doc + syllabus table §13 | Thu Apr 1 (W17) |

## 3. House & Campus Map Layouts (2D Isometric 2.5D) — due **Wed Dec 2 (W2)**

The programmer builds the 2.5D isometric greyboxes (`1 × 0.5` diamond grid, cutaway front walls) from these layouts:

### House + Backyard Greybox (Locked — 2-Story `House.unity`, 13 Enterable Areas)

**Locked Prologue Rules:**
- **Papa's Empty Room (2F):** Replaces the old upstairs bathroom; Papa is deceased in this timeline (wood floor, cool window light, stripped bed, stopped wristwatch on nightstand, bare wardrobe with plastic-wrapped *barong*, sealed *"Papa's Things"* keepsake box). The downstairs CR is the house's single bathroom.
- **Separated Pickups:** **Clearance Form** (`2F Spare Study Room` worktable) and **San Isidro ID** (`1F Entry Foyer` console) must never share a prop or location.
- **Clearance-Gated Water Saving:** Backyard `Faucet & Timba` refuses water saving until Luna picks up the **Clearance Form** first.

```
  2ND FLOOR (Upstairs) — 6 Areas (NW Back Walls + Windows)
  ┌──────────────────┬────────────────────────┬──────────────────┐
  │                  │   Papa's Empty Room    │                  │
  │  Luna's Bedroom  │   (deceased; dim,      │  Mama's Master   │
  │  [Bed][Desk]     │    bed/wardrobe/box)   │  Bedroom         │
  │  [Wardrobe][Bag] │         (Door)         │  [Bed][Note]     │
  │       (Door)     ├────────────────────────┤  (Door)          │
  ├──────────────────┤ Upstairs Hall & Gallery├──────────────────┘
  │ Spare Study Room │ [Medals] [Cabinet]     │
  │ [Clearance Form] │        │               │
  │ [Bookshelf]      │        │ [Stairs Down] │
  └──────────────────┴────────┴───────────────┘

  1ST FLOOR + BACKYARD — 7 Areas (NW Back Walls + Cutaway Front)
  ┌──────────────┬────────────────────┬──────────────────┬──────────────────┐
  │ Family Parlor│   Downstairs CR    │ Kitchen & Pantry │                  │
  │ [Settee]     │  [Sink][Toilet]    │ [Stove][Sink]    │    Backyard      │
  │    (Door)    │       (Door)       │ [Fridge]  (Door) │  [Faucet/Timba]* │
  ├──────────────┼────────────────────┼──────────────────┤  (*after         │
  │ Entry Foyer  │ Living Room / Sala │   Dining Room    │   Clearance)     │
  │ [Front Door] │ [Sofa][TV][Photos] │ [Sinangag+Bill]  │  [Clothesline]   │
  │ [School ID]  │ [Stairs Up]        │ [Radio]   (Door) │                  │
  └──────────────┴────────────────────┴──────────────────┴──────────────────┘
```

### Campus Map Layout v1 (Provisional / Subject to Change — `Campus.unity`)

Draw it on grid paper or in any drawing app (1 square = 1 isometric diamond tile). Must show:

- Every area: **House + Backyard (locked)**; **Campus (provisional / subject to change):** Gate + guard booth, Registrar, Garden (balete tree, bench by leaking faucet), CR (sinks, 3 stalls, one locked), ground hallway, Janitor's closet, Faculty Room, Library (restricted shelf), Canteen, stairs, 2F hallway, Prefect's Office.
- Which stamp unlocks each door: Garden/CR after S1, Hallway/Faculty after S2, Library after S3, Canteen after S4, Stairs after S5.
- Markers: NPC positions, the 3 Juan search spots, the 7 trash items and 2 bins, the 4 notebook page spots, hide spots (CR stalls, faculty desks, Janitor's closet), safe zones (Faculty Room, Canteen, guard booth), 4–6 Watcher window/hallway-end vantage points.
- Size: walking from the gate to the Prefect's Office should take about 40 seconds (~120 tiles of path). Rooms roughly 10×8 to 16×12 tiles; hallways 3 tiles wide.

Starting sketch (change it freely):

```
            [ 2F Hallway ─────────────── Prefect's Office ]
                        │ stairs (S5)
[Library (S3)]──[ Ground Hallway (S2) ]──[Faculty Room (S2)]
                   │            │
            [Canteen (S4)]  [Janitor's closet]
                   │
[CR (S1)]──[ Garden (S1): balete, bench + faucet ]
                   │
[Registrar]──[ Gate + guard booth ]
```

## 4. Definition of Done

Spreadsheet columns exact, every line ≤ 90 characters, every `effect` matches the concept doc, map shows every marker listed in §3, and the programmer has confirmed the CSV imports without errors.
