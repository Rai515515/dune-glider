# TASKS.md — the work queue v3 (Courier). Do them in order.

Rules: AGENTS.md. Plan: GAME_PLAN.md (v3). Autopilot: docs/prompts/PROMPT_AUTOPILOT.md.
Each task = a few tiny commits, then `tools/ai.sh bg cloud` → `tools/ai.sh status` = PASS.
Every builder must be called from `RebuildAll.cs`, or it never runs.
Status values: `TODO`, `DOING`, `DONE`, `PARTIAL`, `BLOCKED`, `WAIT`. Update the table AND the note.
**Local only:** never download anything, never sign in anywhere. Make placeholders in code.
**If a task is BLOCKED or WAIT, skip it and take the next TODO task** (as long as it doesn't depend on the blocked one).

## Done before v3 (old idea, kept where useful)
T00–T18 DONE: input, walk/run/jump, camera, slide, 1.5 km terrain, slice scene, day/night, meters, HUD,
oasis, (Sandbuck, spear, Burrower — parked/reworked below), respawn, quality levels. T19 Android APK → moved to T35. T20 → replaced by T24–T26.

## Status table
| # | Task | Status | Note |
|---|---|---|---|
| T21 | Install plan v3 (these docs) | DONE | opencode 2026-12-18: docs from dune_v3_docs(1).zip committed |
| T22 | Park + remove spear and hunting | DONE | opencode: branch parked/old-slice1 at d9d1b6e; 6 files deleted, uses removed; cloud PASS |
| T23 | DayClock math (25 + 6 min) + tests | DONE | opencode: DayClock + 9 tests; cloud PASS |
| T24 | Wire DayClock into DayNightCycle + clock on HUD | DONE | opencode: realSeconds clock + top-right HUD clock; cloud PASS |
| T25 | ArtLookup: load art or fall back to placeholder | DONE | opencode: Editor/DuneTools/ArtLookup.cs + guessed paths; cloud PASS |
| T26 | Copy art_v3 into Assets/Art/ArtV3 + importer | DONE | opencode: source ~/Downloads/dune_art_v3_world.zip + dune_art_v3_characters.zip; copied fbx+textures+NOTES.md (skipped .blend/renders/.fbm due to 1.3 GB free disk); ArtV3Import + material setup + ArtLookup paths; cloud PASS |
| T27 | Board slide feel: lean, carve, crouch | DONE | opencode: Lean + Carve math with tests; LeanDegrees + Crouch01; cloud PASS |
| T28 | Sora model + board on the player (local poses) | DONE | opencode: Sora visual + board via ArtLookup, BoardPose + SimpleWalkBob; cloud PASS |
| T29 | Interact system (USE key + prompt) | DONE | opencode: Interactable + PlayerInteractor + oasis drink via Used; cloud PASS |
| T30 | Dialogue box + NPC talk | DONE | opencode: DialogueBox + NpcTalk, movement blocked while open; cloud PASS |
| T31 | World builder: home, city, guild, tents, rebel camp | DONE | opencode: WorldPlacesBuilder + CheckpointTent, NPCs, safe zones; spawn at home; cloud PASS |
| T32 | Underground guild room + stair teleport | DONE | opencode: guild room 30 m under hall, warm lamps, Guild Master, Teleporter stairs; cloud PASS |
| T33 | Courier state + delivery job (math + tests) | DONE | opencode: DeliveryJob, CourierMath, CourierState + 6 tests, HUD money/cargo; cloud PASS |
| T34 | Guild Master gives job, Rebel Leader takes it, Act 1 complete | DONE | opencode: GuildJobGiver + RebelLeaderTalk + ActCard; cloud PASS |
| T35a | Worm territory math + tests | DONE | opencode: TerritoryMath (Drift/Depth01/AlertStep/WarningLevel) + 7 tests; cloud PASS |
| T35b | Worm territory in game + 4 warnings + death | DONE | opencode: territory drift/alert, sand+rumble+birds+spray, 3 s final strike+Kill, camera shake; audio module enabled; cloud PASS |
| T36 | Checkpoint respawn keeps cargo, costs time | DONE | opencode: nearest CheckpointTent.point respawn, 120 s skip, 4 s notice, cargo kept, worm calmed; cloud PASS |
| T37 | Touch controls: USE button, no combat | DONE | opencode: USE button 132 px, controls pause during dialogue, dialogue tap advances; cloud PASS |
| T38 | Slice 1 polish check + Rahul play-test notes | DONE | opencode: dialogue/teleport stop slide, spawn/checkpoint/room coordinates fixed, docs/PLAYTEST_SLICE1.md; cloud PASS |
| T39 | First Android APK + Web build | DONE | claude 2026-12-20: both cloud builds PASS. APK: https://github.com/Rai515515/dune-glider/actions/runs/50580564998 ; Web: https://github.com/Rai515515/dune-glider/actions/runs/50582635130 |
| T40 | Photo tour: fixed runtime camera shots + heights log | DONE | claude 2026-12-20: PhotoTour.cs (-phototour only) + tools/phototour.sh; 13 PNGs 1600x900 + report.txt; photos in Builds/phototour (before copy Builds/phototour_before); cloud PASS 50586340913 + 50587240513 |
| T41 | Art pipeline fix: materials + Humanoid rigs | DONE | claude 2026-12-20: 64 materials created, 59/59 art spawns got M_ materials, 7/7 character FBX Humanoid with avatar, 0 placeholders, 9/9 character instances humanoid=True; cloud PASS 50587240513 |
| T42 | Real body animation from Quaternius UAL (Sora + NPCs) | DONE | opencode 2026-12-20: UAL1/UAL2 Unity FBX Humanoid (46+43 clips, avatars True); code-built Sora/NpcIdle/NpcGuard controllers in RebuildAll; SimpleWalkBob removed; BoardPose root-only; CharacterAnimMath + 6 tests; photo tour 49 PNGs (13 shots + seq_idle/walk/run/jump/slide/guild_talk 1..6); cloud PASS 50601797212 + 50602905120 |
| T43 | Fix T42 review findings: blotches, floating, sequences, board, hearth, dunes | DONE | opencode 2026-12-21: all 10 items fixed, cloud PASS, photo tour PASS (54 PNGs, grounding 0 warnings) |
| T44 | City rebuild | DONE | opencode 2026-12-21: CityLayout data (R85 m ring, gate to home, 4 streets, 56 houses, 4 stalls, guild), plateau flat core, 60 PNG photo tour PASS, grounding 0 warnings; cloud PASS 50776573345 |
| T45 | Light and atmosphere | DONE | opencode 2026-12-22: warm sun/soft shadows, ACES + bloom + warm grade volume, PC_Renderer SSAO active, blue-sky fix + dawn/noon/dusk/night palettes, two sand layers, 33+36 photo tour PASS |
| T46 | Surroundings | DONE | opencode 2026-12-22: oasis (bank/blue pool surface/3 palms/reeds/grass/well), 30-piece rock clusters + safe edge, scatter, home yard, camp props; grounding 196 pieces 0 warnings; 69-photo tour PASS; cloud PASS 50953097031 |
| T47 | Movement, camera, animation feel | DONE | opencode 2026-12-22: MovementMath accel/decel, gentler anim blends, camera FOV 55→66, look-while-moving PASS, board gap 0.000m PASS, crest air + slide spray, motion sequences PASS; cloud PASS 50953097031 |
| T48 | Full playthrough bot | DONE | opencode 2026-12-22: tools/playtest.sh drives real game 10/10 PASS in one run (437s): wake→city→guild stairs/job→exit→tent A→warnings 1-4→death/respawn at A with cargo→Rebel Leader→Act 1 complete; report+10 PNGs; cloud PASS 50953097031 |
| T49 | Performance + Android sanity | TODO | FPS at each photo spot, art LODs, sensible code-set Android quality; no spot under 30 FPS; Android cloud PASS |
| T50 | Art import rules for the new Duet packs | DONE | cloud PASS |
| T51 | First new model in the game (HouseSmall + 6 City sets) | DONE | cloud PASS, 34 houses on the ground (log); looks in the real game not checked yet |
| T52 | SwingBones + FaceLife code | DONE | cloud PASS; cloth waits for models with Swing_ bones; mouth waits for MouthOpen shape |
| T53 | Sandworm strike/dive clips; SandBurst/SandRidge/DesertBird slots | DONE | cloud PASS; worm installed (Breach 3.7 s, Dive 3 s), SandFall sheets hidden; not seen in the game yet |
| T54 | Art slots: safe rock, guild room, house/wall variants | DONE | cloud PASS; every new file still missing, so the game is unchanged |
| T55 | Board clip blending (if Sora_BoardClips.fbx exists) | DONE | cloud PASS; file still missing, old crouch stays |
| T56 | tools/install_art.sh | DONE | tools/install_art.sh used for T51 and T53 |
| T57 | Solid walls, houses and rocks | DONE | Claude played the web build: Sora walked through the city wall and houses; light gaps between wall pieces |
| T58 | Worm strike is seen; soft sand patches, puffs and birds | DONE | Claude played the web build: screen went black 1 s after the kill (strike lasts 3.7 s); hard square patches and particles |
| T59 | Fuller city, trodden streets, trapdoor instead of the brown box, natural safe rocks | DONE | Claude played the web build: empty city, box at the guild door, cake-shaped hills |
| T60 | Real riding stance on the board + riding camera | DONE | Claude played the web build: deep squat, one foot in the air, body floated above the board |
| T61 | New dune shape: climbable ridges, sharp crests, small dunes, level ground for camps | DONE | Claude played the web build: Sora stuck behind her home on a 50+ degree sand wall |
| T62 | Models stand at their own ground level | DONE | Claude played the web build: guild hall floated 2 m above the sand |
| T63 | Guild room dressed (stone, pillars, beams, desk, shelves, lamps) | DONE | Claude played the web build: huge bare orange box; Duet's room still wins when its file exists |
| T64 | Install Duet's 7 new people | DONE | cloud PASS, played in the web build. checksums good, same 55 body bones as the old models, 24-38% fewer triangles |
| T65 | Small textures for web and Android | DONE | cloud PASS, played in the web build. web/Android half size + packed; PC unchanged; web page was 313 MB |
| T66 | Jobs, trust, chapters 2-3, ending | DONE | cloud PASS, played in the web build. Rahul 2026-12-23: start the rest of the game now. JobBook.cs = all jobs and words |
| T67 | Shops, items, bag (B) | DONE | cloud PASS, played in the web build. ItemBook.cs = prices and effects |
| T68 | Save and load | DONE | cloud PASS, played in the web build. saves by itself; "Start the game over" at the home bed |
| T69 | Sleeping + own camp | DONE | cloud PASS, played in the web build. beds at home and tents; camp kit from Tavi |
| T70 | Night cold | DONE | cloud PASS, played in the web build. cloak or shelter needed; lantern light |
| T71 | Map (M) + target marker | DONE | cloud PASS, played in the web build. worm grounds never shown |
| T72 | Test helper for the web build | DONE | TestBridge.cs, only with "dunetest" in the address |
| T73 | Fixes from playing the whole web build | DONE | played and checked in the live web build 2026-12-23: floating oasis pool, torn cape, square sand spray, outlines of sand patches, waking inside the tent, bars over menus, map names, readable text, lantern |
| T74 | Engine board, follow camera, visible worm, rock islands, trip events, engines, fast-delivery bonus, sound, tips | DONE | played and checked in the live web build 2026-12-24; feel and real speed are for Rahul |
| T75 | 33 Duet packs: board, city, palms, tent, safe rock, bird, sand burst, street props, people v2 | DONE | played and checked in the live web build 2026-12-24 |
| T76 | Night packs: engine, riding clips, worm v3, guild hall, camp, home, rocks, oasis, plants, animals, ruins, houses, stalls placed in the world | DONE | 66 packs; played and checked in the live web build 2026-12-24 |
| T77 | Street props, 7 new; street lamps and campfires lit at night; blue night sky; stronger sandstorm; pale dust; worm leaps sooner | DONE | played and checked in the live web build 2026-12-24 |
| T78 | Oasis Elder model and staff | DONE | played and checked in the live web build 2026-12-24 |
| T79 | Clearer phone buttons, worm leaps closer (60-115 m) | DONE | seen in the live web build 2026-12-24 |
| T80 | Townspeople take turns (TownA-D in) | PARTIAL | TownA seen in the web build; B, C and D not seen yet |
| T81 | New interface: title screen, pause, settings, help, credits, HUD, compass, worm meter, talking close-ups, shop, map, cards, phone buttons, loading page | DONE | all drawing goes through UI/Ui.cs; art + licences in Assets/Art/Ui; seen in the live web build on computer and phone size 2026-12-24; last small fixes in the build after it |

---

## T21 — Install plan v3
**Goal:** the v3 docs are in the repo.
- If `GAME_PLAN.md` already starts with `# GAME PLAN v3`: set T21 DONE, next task.
- Else: find the zip anywhere in the home folder (newest first), then unzip it into the repo:
  `find ~ -xdev \( -path '*/.cache' -o -path '*/.local/share/Trash' -o -path '*/node_modules' \) -prune -o -type f -iname 'dune_v3_docs*.zip' -printf '%T@ %p\n' 2>/dev/null | sort -rn | head -5`
  → `unzip -o "<newest path>" -d ~/games/dune-glider`. (Reading this file outside the repo is allowed.)
- `git add -A && git commit -m "T21 [<tool>]: install courier plan v3"`. Cloud check.

## T22 — Park + remove spear and hunting
**Goal:** no combat or hunting code on `main`; the game still builds.
1. `git branch parked/old-slice1 d9d1b6e` (local branch only; never push it; if it exists, skip).
2. `git rm` these: `Assets/Scripts/Combat/SpearWeapon.cs`, `Assets/Scripts/Combat/SpearProjectile.cs`,
   `Assets/Scripts/Animals/SandbuckAI.cs`, `Assets/Scripts/Animals/AnimalSteering.cs`,
   `Assets/Scripts/Survival/MeatPickup.cs`, `Assets/Tests/EditMode/AnimalSteeringTests.cs`
   (deleting this test is allowed ONLY in this task). Also `git rm` their `.meta` files if they are tracked.
3. Remove every use of them: `RespawnManager.cs` (spear return + `using DuneGlider.Combat`),
   `SceneCommon.cs` (held spear block + `showCombat = true`), `SliceSceneBuilder.cs` (`BuildSandbucks` + `using DuneGlider.Animals`),
   `TouchControls.cs` (remove STAB/THROW buttons and `showCombat`), `PlayerInputReader.cs` (remove Attack/Throw actions if present), `DebugHud.cs` (any spear text).
4. `grep -rn "Spear\|Sandbuck\|Meat\|DuneGlider.Combat\|DuneGlider.Animals" Assets` must print nothing.
5. Keep `BurrowerAI` and `WormMath` for now (T35 reworks them).

## T23 — DayClock math + tests
**Goal:** one pure class that turns real seconds into the game clock.
- Create `Assets/Scripts/World/DayClock.cs`, `public static class DayClock` (namespace `DuneGlider.World`).
  - Day = 06:00→20:00 game time, lasts `DaySeconds = 1500f` real seconds. Night = 20:00→06:00, lasts `NightSeconds = 360f`.
  - `public const float CycleSeconds = DaySeconds + NightSeconds;` (1860)
  - `public static float HourAt(float realSecondsSinceMidnightStart)` → 0..24 game hours. Define real time 0 = 06:00.
  - `public static float RealSecondsUntilHour(float nowReal, float targetHour)` → real seconds until that hour (next occurrence).
  - `public static bool IsNight(float hour)` → hour ≥ 20 or < 6.
  - `public static string Format(float hour)` → "07:05".
- Create `Assets/Tests/EditMode/DayClockTests.cs`: 0 s → 6.0; 1500 s → 20.0; 1860 s → 6.0; 750 s → 13.0; 1680 s → 1.0 (night halfway); IsNight(21) true; Format(7.0833f) = "07:05"; RealSecondsUntilHour(0, 20) = 1500.

## T24 — Wire DayClock into DayNightCycle + HUD clock
- `DayNightCycle.cs`: add `public float realSeconds = 107.14f; // real s since 06:00; 107.14 = game opens at 07:00`.
  Each frame `realSeconds += Time.deltaTime`. The clock never pauses: nothing in the game may set `Time.timeScale` to 0.
  Set `TimeOfDay01 = DayClock.HourAt(realSeconds) / 24f` (sun code keeps using TimeOfDay01). Remove the old `dayLengthSeconds` use (keep the field, mark `[System.Obsolete]` comment or delete if unused).
  Add `public float Hour => DayClock.HourAt(realSeconds);` and `public void SkipRealSeconds(float s)`.
- `DebugHud.cs`: top-right box: game time "07:05", and "Day ends in 23:10" (real mm:ss until 20:00) or "NIGHT" in red.
- Night must stay blue, not black (existing look).

## T25 — ArtLookup
**Goal:** builders use art if it exists, else a coloured placeholder. Art can arrive any time without breaking builds.
- Create `Assets/Editor/DuneTools/ArtLookup.cs`, `public static class ArtLookup` (namespace `DuneTools`).
  - `public static GameObject Spawn(string artPath, PrimitiveType fallback, Vector3 fallbackScale, Color colour, string name)`:
    loads `AssetDatabase.LoadAssetAtPath<GameObject>(artPath)`; if found → `PrefabUtility.InstantiatePrefab`, else a primitive (via `SceneCommon.Shape` + `SceneCommon.Lit`) scaled by `fallbackScale`. Logs which one it used: `[ArtLookup] ART <path>` or `[ArtLookup] PLACEHOLDER <path>`.
  - Constant paths, all under `Assets/Art/ArtV3/` (`Characters/Sora/Sora_full.fbx`, `Characters/Sora/Board.fbx`, `Characters/RebelLeader/...`, `World/City/...`, `World/Tent/...`, `World/Home/...`, `World/Oasis/...`, `World/Rocks/...`). Guess the file names now; T26 corrects them to the real names.
- No game behaviour change.

## T26 — Copy art_v3 into the project
**Allowed exception:** in this task only, you may READ art files anywhere in the home folder and WRITE `Assets/Art/ArtV3/`.
1. Find the art anywhere in the home folder (skip `.cache`, Trash, `node_modules`, and the repo itself), newest first:
   - folder: `find ~ -xdev \( -path '*/.cache' -o -path '*/.local/share/Trash' -o -path '*/node_modules' -o -path ~/games/dune-glider \) -prune -o -type d -iname 'art_v3*' -printf '%T@ %p\n' 2>/dev/null | sort -rn | head -5`
   - zip: same command with `-type f -iname 'art_v3*.zip'`. If only a zip exists: `mkdir -p ~/games/dune-art && unzip -o "<zip>" -d ~/games/dune-art`, then use the `art_v3` folder inside it.
   - Pick the newest match that contains `.fbx` files (`find "<path>" -iname '*.fbx' | head -3`). Write the path you used in the task note.
   - Nothing found → set T26 `WAIT` with note "Rahul: art_v3 not found anywhere in home folder", skip to T27.
2. `find "<art path>" -size +90M` must print nothing (GitHub limit). If something prints → BLOCKED, list the files, skip on.
3. Copy the folder into `Assets/Art/ArtV3/` (keep its inner structure, include every NOTES.md). Copy `<art path>/unity/ArtV3Import.cs` (or search for `ArtV3Import.cs` the same way) to `Assets/Editor/ArtV3Import.cs` (it was never tested: if the cloud shows errors in it, fix ONLY compile errors, max 2 tries, else RULE 7).
4. If ArtV3Import has a menu method, call it from `RebuildAll.Run()` BEFORE the scene builders.
5. Fix the paths in `ArtLookup.cs` to the real file names (`find Assets/Art/ArtV3 -name "*.fbx"`). Prefer the phone (lighter) versions for Android later; use full versions now.
6. Commit art in its OWN commit (`T26 [tool]: add art_v3 files`), code in a second commit.

## T27 — Board slide feel (snowboard)
Edit `SlideMath.cs` (+ tests in `SlideMathTests.cs`) and `SlideController.cs`. Keep top speed 28 m/s.
- Add `public static float Lean(float steerInput, float speed, float maxLeanDeg)` → lean angle grows with speed and steer (0 at 0 speed, max at ≥ 20 m/s). Test it.
- Carving: steering at speed bleeds a little speed (`carveDrag` field, default 0.04 per second per unit steer). Test the math.
- Crouch when speed > 15 m/s or in air (expose `public float Crouch01`).
- Expose `public float LeanDegrees` on SlideController for the visual (T28).
- Board ON while sliding: rename nothing; just keep "Slide" input = board mode.

## T28 — Sora + board on the player (local poses only)
- In `SceneCommon.PlayerAndCamera`, spawn Sora via `ArtLookup` as a child of the player (fallback = current capsule look), and the board under his feet (fallback = flat cube 1.4×0.05×0.35 m, shown only while sliding).
- Create `Assets/Scripts/Player/BoardPose.cs`: in `LateUpdate`, tilt the visual child by `SlideController.LeanDegrees` (roll) and lower it by `Crouch01 * 0.25 m`. If the model has an `Animator` with a humanoid avatar, also bend knees/hips via `Animator.GetBoneTransform` (crouch) — else skip safely (null checks).
- Create `Assets/Scripts/Player/SimpleWalkBob.cs`: when walking/running (not sliding), small up-down bob + arm/leg swing via bone transforms if humanoid, else bob only.
- No animation clips, no downloads. Real clips come later from Claude.

## T29 — Interact system
- `Assets/Scripts/World/Interactable.cs` (MonoBehaviour): `public string prompt = "Talk";`, `public float range = 3f;`, `public event System.Action<GameObject> Used;`, `public void Use(GameObject who)`.
- `Assets/Scripts/Player/PlayerInteractor.cs`: finds the nearest Interactable in range each 0.2 s (cache a list with `FindObjectsByType` once in Start + on scene change), shows `DebugHud.ShowPrompt("[E] " + prompt)`, calls `Use` on the Interact input.
- Add an `Interact` action to `PlayerInputReader` if missing (keyboard E, gamepad buttonWest). Move the oasis drink onto Interactable (WaterSource listens to `Used`).

## T30 — Dialogue box
- `Assets/Scripts/UI/DialogueBox.cs`: static `Show(string speaker, string[] lines, System.Action onDone)`. OnGUI panel at bottom, Interact/tap = next line. While open, block movement (`PlayerMotor` checks `DialogueBox.IsOpen`).
- `Assets/Scripts/World/NpcTalk.cs`: needs Interactable; `public string speaker; public string[] lines;` shows dialogue on Used.
- Lines are written in code by the builders (no .asset files).

## T31 — World builder
- Create `Assets/Editor/DuneTools/WorldPlacesBuilder.cs` with `public static void Build(Terrain terrain)`; call it from `SliceSceneBuilder.Build()` after `BuildRocks`.
- Place everything with `ArtLookup` at the GAME_PLAN.md layout coordinates, on the ground (`SliceSceneBuilder.OnGround`):
  - City: wall ring (≈ 24 wall pieces) with one gate facing the desert, 6 small houses, 3 two-storey houses, 4 market stalls, guild hall. Flatten nothing; just sit pieces on the ground (lift to highest corner).
  - Home dome + board rack at (420, 260). **Move the player spawn here** (07:00 start).
  - Checkpoint tents A (650,650) and B (1000,1000), each with a child named `CheckpointPoint`. Tag-free: add a `CheckpointTent` component (create `Assets/Scripts/World/CheckpointTent.cs`, empty marker with `public Transform point;`).
  - Rebel camp at (1250, 1250).
  - NPCs (ArtLookup, fallback capsules in distinct colours): gear seller + food/water seller at stalls, 2 city guards at the gate, 2 villagers outside the walls, all with `NpcTalk` and 2–3 short original lines. Rebel Leader at the camp (NpcTalk added in T34).
  - Add `SafeZone` (existing component) to city, home, tents, camp ground areas so worms ignore them.

## T32 — Underground guild room
- In `WorldPlacesBuilder`, build a room 30 m below the guild hall (floor, 4 walls, ceiling, warm point lights), the Guild Master NPC inside, and a way back up.
- `Assets/Scripts/World/Teleporter.cs`: Interactable with `public Transform target;` — moves the player (disable CharacterController, set position, enable). One at the guild hall stair ("Go down"), one in the room ("Go up").

## T33 — Courier state + delivery job (pure logic + tests)
- `Assets/Scripts/Courier/DeliveryJob.cs` (plain C# class, `[System.Serializable]`): `id, client, cargoName, targetName, payout, dueHour`.
- `Assets/Scripts/Courier/CourierMath.cs` static: `IsLate(float hourNow, float dueHour)` (late if hour ≥ due or it's night past due on same cycle — keep simple: late when hourNow ≥ dueHour or IsNight), `Payout(int baseMoney, bool late)` (late = half).
- `Assets/Scripts/Courier/CourierState.cs` MonoBehaviour on the player: `HasCargo`, `CurrentJob`, `Money`, `Act1Done`; `TakeJob(job)`, `CompleteJob(hourNow)` → returns money earned; event `Changed`.
- Tests `Assets/Tests/EditMode/CourierMathTests.cs`. HUD: show "Cargo: Powder of Petals → Rebel Leader, due 20:00" and money.

## T34 — Job from the Guild Master → Rebel Leader → Act 1 complete
- Guild Master `NpcTalk` lines (original) + on done: `CourierState.TakeJob(new DeliveryJob{ cargoName="Powder of Petals", targetName="Rebel Leader", payout=120, dueHour=20 })`. Only once.
- Rebel Leader: if HasCargo → lines + `CompleteJob` → `Act1Done = true` → big centred card "ACT 1 COMPLETE — the desert is yours" for 6 s, then normal play (free roam). If no cargo → "Come back when you have something for me."
- No ending scenes now.

## T35a — Worm territory math + tests
- `Assets/Scripts/Creatures/TerritoryMath.cs` static:
  - `Vector2 Drift(Vector2 centre, Vector2 dir, float speed, float dt, Rect bounds, float radius)` (bounces inside bounds shrunk by radius).
  - `float Depth01(Vector2 player, Vector2 centre, float radius)` → 0 outside, 1 at centre.
  - `float AlertStep(float alert, float noise, bool carrying, float depth01, bool onRock, float dt)`: inside → `+ (noise*0.06 + (carrying?0.12:0)) * (0.5+depth01) * dt`; outside → `-0.08*dt`; onRock → `-0.3*dt`. Clamp 0..1.
  - `int WarningLevel(float alert)` → 0 (<0.15), 1 sand (≥0.15), 2 rumble (≥0.4), 3 birds (≥0.6), 4 spray (≥0.8).
- Tests in `Assets/Tests/EditMode/TerritoryMathTests.cs` (carrying fills faster than not; rock drains; outside drains; drift stays in bounds after 10 000 steps).

## T35b — Worm territory in game
- Rework `BurrowerAI.cs` into territory behaviour (keep file name): territory centre (850,850), radius 220, drifts 0.5 m/s inside the basin, never into a SafeZone area (bounce off). Uses TerritoryMath + `WormMath.PlayerNoise`. Reads `CourierState.HasCargo`.
- Warnings, all made locally:
  1. Sand: ~40 flat dark-sand quads (procedural material, slightly darker + rippled normal via a generated texture) scattered inside the territory, moving with it. Visible always (it's a clue).
  2. Rumble: camera shake on `ThirdPersonCamera` (add `public static float Shake`) + a low rumble `AudioClip` generated in code (`AudioClip.Create`, 40 Hz noise).
  3. Birds: a ParticleSystem of small dark quads lifting off 30–60 m ahead of the player.
  4. Spray: dust bursts along a hidden path circling toward the player.
- Alert = 1 → 3 s final warning (strong shake + spray at the player) → if not on rock: worm burst (tall sand column placeholder rising from the ground) → `Health.Kill()` (or damage = max). Night: alert gain × 1.5.
- Worm is never shown on any map.

## T36 — Checkpoint respawn keeps cargo, costs time
- `RespawnManager.cs`: respawn at the nearest `CheckpointTent.point` (fallback: home). **Do not touch CourierState** (cargo kept).
  Add `public float timePenaltySeconds = 120f; // real s skipped on death` → call `DayNightCycle.SkipRealSeconds`.
  Show "You wake at the checkpoint. 2 hours lost." for 4 s. Calm the worm (alert 0).

## T37 — Touch controls
- `TouchControls.cs`: add a USE button (sends Interact), tapping the dialogue box advances it, keep stick + look + SLIDE + JUMP. Buttons sized for a 6-inch phone. No combat buttons.

## T38 — Slice polish check
- Walk the whole path in your head through the code: spawn at home 07:00 → city → guild → job → tent A → territory → tent B → rebel camp → Act 1. Fix any missing link (null checks, wrong coordinates).
- Write `docs/PLAYTEST_SLICE1.md`: 10-line checklist for Rahul (what to try, what should happen).
- Set PROGRESS.md "What Rahul should play-test now".

## T39 — Android + Web (Rahul)
Rahul runs `gh workflow run android.yml` and the web workflow. AI only fixes build errors they show.

## T40 — Photo tour (slice proof)
- Runtime script, active only with `-phototour`: ~12 fixed shots (Sora front/side/back, Sora 6 m, home dome, city from gate, city 120 m above, market stalls + sellers, guild room + Guild Master, checkpoint tent A, rebel camp + leader, oasis, wide dune at noon).
- Save 1600x900 PNGs to `Builds/phototour/NN_name.png`. Write a short text file with each shot position plus measured renderer-bounds height of Sora and every NPC; then quit.
- Add `tools/phototour.sh` (do not edit `tools/ai.sh`).

## T41 — Art pipeline fix (materials + Humanoid)
- Assign `M_` materials to every art_v3 model reliably in cloud batch mode (no `Selection`/menu dependency).
- Mark every character FBX (`sora` + all `npc_*`) Humanoid with avatar created from model.
- Fix root cause if log shows menu setup failed; rebuild, fetch, rerun photo tour, compare before/after.

## T42 — Real body animation from Quaternius UAL (Sora + NPCs)
- Copy only the Unity/FBX files + CC0 LICENSE.txt from the Quaternius Universal Animation Library 1 and 2 Standard packs into `Assets/ThirdParty/Quaternius/UAL1` and `/UAL2`.
- Import both as Humanoid in Editor code (AssetPostprocessor) so clips retarget to Sora and NPCs; log all clip names.
- Build Animator Controllers from code inside `RebuildAll` (never hand-made): Sora Idle/Walk/Jog/Sprint blended by real speed, Jump/Fall, slide board stance while sliding, idle during dialogue; NPCs standing idle (random start time, guards a different idle), talk/gesture clip while their dialogue is open.
- Remove fake arm/leg swing in SimpleWalkBob (delete if unused); keep BoardPose lean/crouch on the visual root.
- Pure speed -> animation parameter math in a static class with EditMode tests.
- Extend PhotoTour with 6-frame sequences for Sora idle/walk/run/jump/slide and Guild Master talking (`seq_<name>_N.png` in `Builds/phototour`).
- Cloud PASS, fetch Linux build, run photo tour, list PNG paths. Update docs and push via cloud.

## T43 — Fix T42 review findings (10 items)
From Claude's review of the T42 photo tour. Root causes, not redesign (city layout is T44). Each fix: cloud PASS, fetch-linux, photo tour, list PNGs.
1. Black blotches on art_v3 materials: diagnose by experiment (`tex_A..tex_E` photo-tour shots of Sora front + a city wall: A current, B no metallic, C no occlusion, D no normal, E albedo only); copy reference renders from `~/Downloads/dune_art_v3_characters.zip` and `dune_art_v3_world.zip` into `Builds/phototour/ref/`; fix the root cause in `Assets/Editor/ArtV3Import.cs` for ALL art_v3 materials.
2. Floating/sunk objects (stalls, jars, boxes, checkpoint tent): place each object with its lowest renderer-bounds point on the ground, flatten/smooth terrain under each footprint, log bottom-vs-ground and warn if > 0.2 m.
3. Flat palms/rocks (dark flat triangles): keep the model's original rotation and only add yaw; log each placed piece's up direction.
4. Frozen animation sequences: real game time (~0.12 s) between frames with animators updating; `Animator.cullingMode = AlwaysAnimate`; automatic mean pixel difference check frame 1 vs frame 4 for each sequence (FAIL if below threshold).
5. Board while sliding: attach board under Sora's feet (follows feet/hips height, tilts with slope and lean); pick the best balanced crouch/stance clip from UAL1/UAL2 and list 3 candidates with reasons in the report.
6. Jump frames look like sitting: check jump clip choice/transitions, fix if wrong.
7. Guild room: disable fog while the player is in the room, 3–4 warm point lights and simple props (crates, banners, campfire pieces); clearly readable.
8. Dune ridges look like staircases: higher heightmap resolution (1025) + smoothing pass in `DesertTerrainBuilder`, same dune shapes/places/coordinates.
9. Mouse look while moving: check `PlayerInputReader`, `TouchControls`, `ThirdPersonCamera`; fix if in the game, else report (possible touchpad disable-while-typing setting).
10. Update `tools/phototour.sh` text (no longer "13 fixed photos").

## T44 — City rebuild
**Goal:** a dense walled town that reads as a real place and can be walked gate → square → guild.
- Layout lives as **data** in C# (table/JSON in code), not scattered numbers: fixed centre (300, 300), gate facing the desert toward home (420, 260).
- One level plateau for the city with blended edges. Wall ring roughly 170 m wide, gate towers at the gate. Main street from gate to a ~35 m market square at centre. Guild hall (DomeHall) on one side of the square. 2–3 side alleys.
- 40–60 houses (HouseSmall/HouseTall) packed along streets, each facing its street, rotated/mixed, 2–4 m gaps, none blocking streets. Market stalls around square; sellers at stalls, guards at gate, villagers in square/streets.
- Reuse `PlacementHelper` so nothing floats or sinks. Proof photos from gate, square, street and alleys; compare to the quality bar: dense walled town with clear streets, street lined with houses seen from gate, nothing floating/sinking, player can walk gate → square → guild.
- Add new photo-tour shots (plus before/after city) as needed.

## T45 — Light and atmosphere
**Goal:** all from code, an intentional pretty desert look at every time of day.
- Warm sun with good shadows; tonemapping + gentle warm grade + light bloom via a code-created Volume profile; ambient occlusion via a URP renderer feature if the rules allow, else report clearly.
- Sky gradient + distance haze; break up sand texture repetition with a second tiling/detail layer; dawn/dusk/night colours follow the clock.
- Photo-tour shots at 07:00, 12:00, 18:30 and 21:00; bar: each looks intentional and pretty, no obvious sand repeat, shadows not blocky.

## T46 — Surroundings
**Goal:** place existing unused art so the world around the slice feels dressed.
- Oasis: PoolWater, PoolBank, 3 palms, reeds, grass and well arranged naturally. Rock clusters (all Rock_* pieces) across basin + rock safe-zone near worm territory edge. Sparse scatter between places. Home yard dressed. Rebel camp/tents dressed with camp props.
- Bar: wide dune and oasis shots look like a real place; every piece upright/grounded; FPS still OK.
- Add photo-tour shots as needed.

## T47 — Movement, camera, animation feel
**Goal:** the game feels smooth and grounded, and the board reads under Sora's feet.
- Smooth acceleration/stop/turn; animation blend times not snappy; feet do not slide (match animation speed to movement). Camera follows with slight lag and widens FOV as speed rises. Verify mouse-look works WHILE moving (simulate input in code if possible).
- Board in a crouched sideways stance under the feet, leans into carves, tilts with slope, small air off crests, sand spray particles while sliding.
- Bar: seq frames walk/run/slide/jump show natural poses and continuous motion; board always under feet.

## T48 — Full playthrough bot
**Goal:** `-playtest` flag runs a bot through the real game.
- Bot drives: wake at home → walk to city → guild stairs → take job from Guild Master → exit → checkpoint tent A → enter worm territory until warnings 1–4 fire → die → respawn at tent with cargo → reach Rebel Leader → "Act 1 complete".
- Log PASS/FAIL per step plus timings; screenshot each step. Fix every failing step.
- Bar: all steps PASS in one run.

## T49 — Performance + Android sanity
**Goal:** smooth on the low-power laptop and safe on Android.
- Log FPS at each photo spot on Linux; use art-provided LODs; set sensible Android quality settings from code.
- Bar: no spot below 30 FPS on this laptop; Android build still cloud PASS.

## T50-T56 — new Duet art (Rahul's brief, 2026-12-23)
In this session only, files in `Assets/Art/ArtV3` may be added, replaced or `git rm`-ed as written here. Never copy `.blend` files.
Golden rule for T52-T55: use a new file if it exists; if not, the game works exactly as before. Log `[Art2] using/missing <path>`.

- **T50** (a) FBX with shared-set meshes: PIVOT on the ground (models reach ~0.5 m below it on purpose) in `PlaceOnTerrain` and `FlattenAndGround`; old models unchanged; add a test. (b) Mesh `CityWood_HouseSmall_LOD0` gets `M_CityWood`; name picking in a small static class with tests. (c) Textures with "Hair" in the name keep mipmap coverage, alpha reference 0.4. (d) `creature_*`/`fx_*`: Generic rig, only clips ending `_Loop` or named Idle, Walk, Trot, Run loop. (e) `_Collider.fbx` becomes an invisible MeshCollider.
- **T51** Install HouseSmall + CityPlasterA/B/C, CityWood, CityCloth, CityProps. `git rm` old `env_city/textures/HouseSmall_*` (+ .meta). No other old art. No Sora, Camp, Rock or Palm yet. Cloud PASS, photo tour: houses grounded, right textures, dark windows, awning visible from below, FPS not worse.
- **T52** `SwingBones.cs`: bones `Swing_*` spring (gravity, damping, max 50 deg, LateUpdate), off beyond 20 m. `FaceLife.cs`: Blink_L+Blink_R every 2-6 s, MouthOpen while that NPC talks, head turns to Sora within 4 m, max 50 deg.
- **T53** Install `dune_fix_Sandworm` if checksum good. BurrowerAI plays strike clip then dive clip (list real clip names first) instead of the sand column; death timing unchanged. Slots for `fx_worm/fbx/SandBurst`, `SandRidge`, `creature_bird/fbx/DesertBird`.
- **T54** `env_saferock/fbx/SafeRockShelf` replaces the 3 grey boxes (SafeZone kept). `env_guild` GuildRoom, GuildStair, GuildHatch, GuildDesk, GuildChair, HangingLamp replace the box room (teleporters, collision, Guild Master kept). `env_city` HouseSmallB/C, HouseTallB/C, WallSegmentB/C mixed in a fixed pattern.
- **T55** If `sora/fbx/Sora_BoardClips.fbx` exists: blend Board_Ride_Loop, Board_CarveLeft_Loop, Board_CarveRight_Loop, Board_Tuck_Loop, Board_Air_Loop, Board_Land by lean and speed.
- **T56** `tools/install_art.sh <ready folder>`: copies checked models into `Assets/Art/ArtV3` without `.blend` files, lists files named under "DELETE OLD FILES" in NOTES.md and shows the list before anything is removed.

## T64-T71 - rest of the game, first playable pass (Rahul's go-ahead, 2026-12-23)
Rahul: do not wait for the play test of Slice 1; build the progression of the whole game first, then tune the fun everywhere at once.
- **Chapter 2:** Hessa (outside the gate), the Oasis Elder and the Rebel Leader each want 2 deliveries. First an ordinary run, then powder from the guild.
- **Chapter 3:** one last shipment (400 coins, worms notice it faster), then the rebel ending as text cards, then free roam.
- The guild board has 3 extra jobs each day. Trust pays 10% more per level, 5 levels.
- Only powder draws worms by smell. Ordinary cargo does not.
- Tune words and pay in `Courier/JobBook.cs`, prices and effects in `Courier/ItemBook.cs`, cold in `Survival/ColdMath.cs`.
- Still open: real story scenes, more side stories, animals + knife, sound pass, the Elder's own model (Duet 8.3).

## T82-T84 - Rahul's final story "The Powder of Petals" (2026-12-25)
- **T82** (DONE in code, see PROGRESS for the cloud result) New names (Victoria, Ruggerd, Elder Lincon, Gary, Maisy), Sora speaks, lines are "Name|words", scenes with several people, chapters 1-6. Order: `Courier/StoryFlow.cs`. Words: `Courier/Script*.cs`. Places and people: `Editor/DuneTools/StoryBuilder.cs`. Runs: `World/StoryTeller.cs`, `World/StoryActor.cs`.
- **T83** (DONE in code, see PROGRESS for the cloud result) All of Duet's packs of 24-26 Dec are in: 15 people with new heads (Vael and the Scout too; the Scout is the rebel soldier), better rocks, palms, bird, burst, tent, well and street props. The Royal Captain has no model yet: CityGuard stands in; `npc_royal_captain/fbx/RoyalCaptain.fbx` is used as soon as it exists.
- **T84** (DONE in code, see PROGRESS for the cloud result) Families follow Sora's lantern to the quarry gate, royal patrols on the war roads, trade/barricades/peace props and people that come with the story, ending filmed at real places, city and riding lines. Files: `World/{Families,Patrol,Walker,FilmMark,PaceMath}.cs`, `Editor/DuneTools/StoryWorldBuilder.cs`.
- **T86** (DONE in code) Sora's home has an inside: door, room under the dome, bed, stove light. `Editor/DuneTools/HomeRoomBuilder.cs`.
- **T87** (DONE in code) The camp kit pitches its own small tent with bedroll, stool and a pot over a fire. `ProgressionBuilder.BuildCampSite`, `Player/CampKit.cs`.
- **T88** (DONE in code) Sora wears what he carries: sealed parcel on his back (goods only, no letters), lantern on his belt; the guide lantern shines on the two family runs. Rules: `Courier/CargoLook.cs`. Places on the body: `Editor/DuneTools/WornArt.cs`.
- **T85** (PARTIAL 2026-12-31: bot verification passed on t85/candidate 593ee8c; review, merge and human playtest left; see docs/T85_ledger.md) Watch every step and the ending in the web build, plus T86-T88, fix what looks wrong. Then: Red Crossing hints in early talk, Hessa's son (no model yet).
- **ART, for Duet:** the finger bases are missing on Sora, GearSeller, Healer, TownC and TownD (all fingertips float beside the glove, in the old versions too).

- **P4** (PARTIAL 2026-12-31: CI passes on p4/gameplay b83149a, normal-speed run 87/87; human playtest, clip review and merge left; one delivery failure seen once, cause unknown) Gameplay quality pass: job kinds, rescue job, ride feel, threat cues, ambience, landmarks.
