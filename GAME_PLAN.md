# GAME PLAN v3 — Courier — Dune Glider (working name)

> v3 (2026-12-18) replaces the old "lone hunter" plan. The old Slice 1 code is parked
> at commit `d9d1b6e` (local branch `parked/old-slice1`). Do not bring spear/hunting back.
> Working name only. Never use names or ideas from the Dune books or films (no "spice", "Arrakis",
> "Fremen", "Shai-Hulud", "stillsuit", "thumper", no look-alike worms). Everything here is original.
> AIs: this file is Rahul's decisions. READ ONLY.

## One line
Open-world 3D desert. You are **Sora**, a courier who secretly smuggles a banned healing powder
across a desert full of sandworms, sliding over the dunes on a **sand board** like a snowboarder.
**Beauty of the desert comes first.**

## Story (only what the code needs)
- Cargo: **Powder of Petals**. Heals major injuries. Banned by the royals. **Draws sandworms when carried inside their territory.**
- Sora smuggles for money, to travel and explore.
- Clients: city-outskirts folk, rebels (far dunes), tribals (oasis). Pay in money, trust, allies, rare items, side stories. (Only the rebel client is in Slice 1.)
- **Act 1 ends** when Sora sells the Powder of Petals to the **Rebel Leader**. Then free roam.
- One ending for now: rebel ending (war shown only in story scenes, later).

## Core loop
1. Start at Sora's **home**: a mud dome on a dune outside the city.
2. Go into the **city**: gear, food, water, upgrades (shops come AFTER Slice 1).
3. **Underground guild**: take a delivery job.
4. Leave the city, deliver across the desert. Free exploring allowed.
5. Go home, or camp in the desert (camping comes after Slice 1).

## Fixed decisions (do not change without Rahul)
| Thing | Decision |
|---|---|
| Engine | Unity 6 (6000.7.0f1), URP. Targets: Android, PC (Linux), Web |
| Look | Realistic, aesthetics first |
| Camera | Third person, behind Sora |
| Movement | Walk, run, and **board sliding** on sand (carve, lean, air off crests — snowboard feel) |
| Fighting | **None.** A pocket knife only, later, for small animals. Never kill large animals or humans |
| Clock | **Day = 25 real minutes, night = 6 real minutes.** Never pauses. Clock + timer at screen edge |
| Night | Very dangerous without good gear (danger rules come after Slice 1; Slice 1 = darker + worms more alert) |
| Deliveries | Due the **same day** (before night starts, 20:00) |
| Death | Wake at the **nearest checkpoint tent**, **keep the cargo**. Lost time is the cost |
| Hunger/thirst | Matter only when severe (keep the gentle meters already built) |
| Worms | Territories are huge, **move**, are **not on the map**, **can't be outrun**. Rock = safe |
| Worm warnings | Different sand, rumbling, birds flying off, sand spraying where a worm moves |
| Items | Genshin-style item/equipment system (after Slice 1) |
| Map | Terrain map with markers + regions, worm territories never shown (after Slice 1) |
| Coding | Free terminal AIs (OpenCode first, then others), tiny steps, commit every step |
| Accounts | AIs have NO account access. Everything they make is made **locally in code** (no Mixamo, no Asset Store, no downloads) |
| 3D art | Claude only (art_v3). Coders never edit art files, only copy them in when TASKS.md says so |
| Builds | Cloud (GitHub Actions + GameCI). Never change `cliVersion v0.1.72` or the `Build succeeded!` line in CiBuild.cs |

## World layout (Slice 1, on the existing 1.5 km basin)
| Place | Where (terrain x, z in metres) | Notes |
|---|---|---|
| City (walls, gate, houses, market, guild hall) | around (300, 300), ~120 m wide | gate faces the desert |
| Underground guild room | below the guild hall | stair down = teleport into a room built under the terrain |
| Sora's home dome + board rack | dune at (420, 260) | game starts here, morning 07:00 |
| Checkpoint tent A | (650, 650) | tall orange flag |
| Checkpoint tent B | (1000, 1000) | tall orange flag |
| Rebel camp + Rebel Leader | (1250, 1250) | delivery target |
| Worm territory #1 | starts centred (850, 850), radius 220 m, drifts | sits across the direct route |
| Oasis (already built) | keep where it is | drink water |

## Worm territory rules (Slice 1)
- A hidden circle that drifts slowly (about 0.5 m/s) and stays inside the basin, never over the city or the rebel camp.
- Inside it, **alert** builds: from noise (slide loud, run medium, walk quiet, still silent) and **much faster while carrying cargo**.
- Warnings get stronger as alert rises: 1) darker/rippled sand patches inside the territory, 2) rumble (camera shake + low sound), 3) birds lift off, 4) sand sprays along the worm's hidden path.
- Alert full → short final warning (≈3 s) → the worm bursts up under Sora → death, unless Sora is on rock.
- Leaving the territory lowers alert. On rock alert drops fast.

## Slice 1 is DONE when
- [ ] Start at the home dome in the morning, board sliding feels like snowboarding.
- [ ] Walk into the city, go down to the guild, take the job from the Guild Master.
- [ ] Clock runs 25 + 6 min, never pauses; the job shows "due 20:00".
- [ ] Cross the desert; the worm territory warns, and can kill.
- [ ] Death → nearest checkpoint tent, cargo kept, time lost.
- [ ] Hand the cargo to the Rebel Leader → "Act 1 complete" → free roam.
- [ ] Touch controls work on phone; Linux + Web builds run.
- [ ] art_v3 characters and world pieces are in (with simple local poses until real animations exist).

## After Slice 1 (do not start)
Shops + money, Genshin-style items/equipment, camping, night danger + gear, map screen, more clients
(outskirts, tribals), trust/allies, side stories, healer/scout/tribal art, animals + knife, real worm model,
sound pass, save/load, Play Store.
