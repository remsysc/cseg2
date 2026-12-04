# Artist Deliverables — [name]

Owns: all visuals. Deliver to `01-art/w<school_week>/` on the shared drive (e.g. `01-art/w02/`). You don't need Unity — the programmer imports everything. See [00-Production-Plan.md](00-Production-Plan.md) for the semester timeline and naming rules.

## 1. Art Spec (follow closely — prevents blurry or misaligned art)

| Setting | Value |
| --- | --- |
| Style | 2D Isometric (2.5D) pixel art, 2:1 diamond floor ratio with extruded walls/props and cutaway front edges |
| Grid | 64×32 px isometric floor diamonds (`1×0.5` units); `64×128 px` (or `64×144 px`) full modular NW/NE/corner interior walls with base-diamond pivot `16 px` from bottom (`Y = 0.125`) and low cutaway front edges (`64` pixels = 1 Unity unit) |
| Screen | Game renders at 640×360, scaled up — `64` PPU Pixel Perfect Camera |
| Characters | 48×64 px upright frames with bottom-center foot pivot for Y-sorting (Watcher: 48×112 px — it must feel too tall); Prelim placeholders must remain clearly distinguishable by silhouette and color |
| Palette | One shared palette, max ~32 colors; deliver it as `palette.png` |
| File format | `.aseprite` preferred (Unity imports it directly with layers/tags); otherwise PNG sprite sheets on a grid, no spacing |
| Animation tags | Name tags in Aseprite exactly: `idle_down`, `walk_down`, `walk_up`, `walk_side`, etc. |
| No | Anti-aliasing, blur, soft brushes, mixed pixel sizes, scaled-up pixels |

Mood: *Paper Lily*-inspired desaturated indie psychological horror — cool overcast dawn tones, soft dark-indigo outlines (`#1b1a24`), warm interior lamp pools, painted walls with a lower color band, tiled floors, jalousie windows, electric fans, bulletin boards. Characters look slender, readable, and polite; the wrongness comes from small details (Juan's old uniform patch, faces that never quite look at you).

## 2. Asset List

Priority: **P1** = required for gameplay, **P2** = required for final look, **S** = stretch (cut first).

### Characters

| File | Animations | Priority | Target School Week |
| --- | --- | --- | --- |
| `chr_luna` | idle (4 dir, 2 frames), walk (4 dir, 4 frames) | P1 | W3 |
| `chr_mang_berto` | idle (2 frames) | P1 | W4 |
| `chr_maam_luz` | typing loop (4 frames), never looks up | P1 | W4 |
| `chr_juan` | idle (2), walk down/up/side (4 each); old-style uniform patch | P1 | W7 |
| `chr_mang_celso` | sweeping loop (4) | P1 | W8 |
| `chr_maam_reyes` | writing on board, back turned (4); turn-around with shadowed face (3) | P1 | W8 |
| `chr_ms_ofelia` | idle (2) | P1 | W9 |
| `chr_aling_nena` | idle/cooking (4) | P1 | W9 |
| `chr_bantay_balete` | idle / roots silhouette (2 frames); neutral entity by the balete tree | P1 | W7 |
| `chr_shadow_echo` | walk loop (2 frames); blackened, faceless past-student silhouette (Stamps 3–5) | P1 | W8 |
| `chr_watcher` | idle (2), walk down/up/side (4 each); 1987 Prefect uniform, clipboard, face out of frame | P1 | W9 |
| Dialogue portraits (1 neutral per NPC) | — | S | W14 |

### Tilesets

| File | Contents | Priority | Target School Week |
| --- | --- | --- | --- |
| `tile_house` | Spacious 13-area 2-story house interior (2F Luna's bedroom, Papa's empty room, Mama's bedroom, spare study, hallway, stairs; 1F foyer, parlor, sala, downstairs CR, dining, kitchen) + backyard (faucet, clothesline, rain) — **Locked** | P1 | W3 |
| `tile_exterior` | ground, concrete path, grass, gate, fence, guard booth, **balete tree**, garden bench, faucet with drip *(campus areas subject to change)* | P1 | W3 |
| `tile_interior` | floor tiles, walls (with color band), doors closed/open, windows, stairs | P1 | W3 |
| `tile_cr` | sinks, mirror, stalls (closed, open), wet floor | P1 | W7 |
| `tile_faculty` | teacher desks, chalkboard, class-photo wall | P1 | W8 |
| `tile_library` | shelves, tables, restricted shelf, frosted-glass door | P1 | W9 |
| `tile_canteen` | counter, fishball cart, menu board | P1 | W9 |
| `tile_prefect` | 2F hallway, Prefect's Office door with frosted window | P1 | W9 |

### Props and items (32×32 unless noted)

| File | Priority | Target School Week |
| --- | --- | --- |
| `prop_house_pack` | dining table + *sinangag*/egg, almost-empty fridge, red-stamped electric bill notice, medals/certificates wall, radio, *timba*, Papa's empty room props (stripped bed, keepsake box, bare wardrobe), foyer console (ID), study worktable (Clearance Form), downstairs CR fixtures — **Locked** | P1 | W3 |
| `prop_clearance_form` (tattered + clean variants), `prop_id_luna`, `prop_id_juan_1987`, `prop_canteen_coupon`, `prop_fishballs`, `prop_notebook_page` | P1 | W7 |
| Trash: `prop_banana_peel`, `prop_leftover_rice`, `prop_dry_leaves`, `prop_plastic_cup`, `prop_styro`, `prop_candy_wrapper`, `prop_clearance_slip_1987` | P1 | W8 |
| `prop_bin_nabubulok`, `prop_bin_di_nabubulok` (labeled, green/black) | P1 | W8 |
| `prop_library_books` (3 variants) | P2 | W9 |

### UI

| File | Notes | Priority | Target School Week |
| --- | --- | --- | --- |
| `ui_dialogue_box`, `ui_prompt_icon`, `ui_inventory_slot` (normal + selected), 24×24 pixel-art inventory item/note icons, pixel font (with license) | 9-slice VN dialogue box, English UI screens (Baybayin emblems kept as visual motifs), traditional 4×3 grid inventory with zero uncollected hints | P1 | W4 |
| `ui_attention_eye` | 7 frames, closed (0) → wide open (6), ~32×32 | P1 | W8 |
| `ui_objective_notepad`, `ui_ballpen_strike`, `ui_clearance_form` | Centered spiral-bound aged-paper Objectives notepad modal, wavy ballpen strikethrough, stamp marks | P1 | W13 |
| `ui_hud_frame`, `ui_pause_menu` | Event-driven clock beat toast, Pause panel (`Resume`, `Inventory [Tab]`, `Objectives [O]`, audio sliders, `Quit to Title`) | P2 | W14 |

### Full illustrations (640×360)

| File | Priority | Target School Week |
| --- | --- | --- |
| `ill_class_photo_1987` close-up + variant with Luna's face pasted in *(provisional)* | P1 | W8 |
| `ill_title` (school gate under storm clouds, title text) | P2 | W13 |
| `ill_ending_cleared`, `ill_ending_present`, `ill_ending_late` | P2 | W14 |
| `ill_epilogue_photo` (1987 photo, Juan smiling, caption "Present") | S | W14 |

### VFX textures (tiny, 8×8 to 16×16)

`vfx_raindrop`, `vfx_rain_splash`, `vfx_dust_mote`, `vfx_ink_splat`, `vfx_water_drip` — P2, W14.

## 3. Delivery Schedule

| Due | Deliver |
| --- | --- |
| **Wed Dec 2 (W2)** | Style test: Luna idle + walk down, a 6×6 patch of floor/wall tiles, `palette.png` — team approves style |
| Fri Dec 11 (W3) | `chr_luna` complete, `tile_house`, `prop_house_pack`, `tile_exterior`, `tile_interior` |
| Fri Dec 18 (W4) | `chr_mang_berto`, `chr_maam_luz`, `ui_dialogue_box`, `ui_prompt_icon`, font |
| Fri Jan 22 (W7) | `chr_juan`, `tile_cr`, Stamp 1–2 props |
| Fri Jan 29 (W8) | `chr_mang_celso`, `chr_maam_reyes`, `tile_faculty`, trash + bins, `ui_attention_eye`, `ill_class_photo_1987` |
| Fri Feb 5 (W9) | `chr_ms_ofelia`, `chr_aling_nena`, `chr_watcher`, `tile_library`, `tile_canteen`, `tile_prefect`, library books |
| Fri Mar 5 (W13) | `ui_notebook`, `ui_clearance_form`, `ill_title` |
| Fri Mar 12 (W14) | `ui_hud_frame`, `ui_pause_menu`, ending illustrations, VFX textures, stretch items if time allows |
| W15–W17 | Polish & fixes from QA feedback |

## 4. Definition of Done (per asset)

On the grid, correct size, correct palette, correct filename, animation tags named as listed, uploaded to the right week folder, and any third-party source (fonts, traced references) recorded in the credits sheet.
