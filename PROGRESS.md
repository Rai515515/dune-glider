# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
Plan v3 (Courier, hero Sora). Slice 1 complete; T39 Android/Web builds PASS; T42 real body animation (Quaternius UAL) DONE; T43 T42 review fixes DONE.

## Last session
- Date: 2026-12-21
- Tool: opencode
- Task: T43
- What was done: fixed all 10 T42 review items. Art v3: all `*_Occlusion` maps are defective, so `ArtV3Import` no longer wires `_OcclusionMap`/`_OCCLUSIONMAP` on any art_v3 material and clears leftovers (diagnosis shots `tex_A..E`). Grounding: new `PlacementHelper` flattens every placed footprint at once from the untouched dune (order-independent flat cores + blend margins, pieces on the same origin share one pad), then sets each piece's lowest renderer point on the ground and logs it; the editor build now reports 49 pieces, 0 warnings, max 0.085 m, and the runtime `Grounding check` PASS (0 warnings, 0.085 m). Sand patches are one conforming mesh re-sampled to the terrain. UAL clips force `loopTime`; `AlwaysAnimate`; sequences use 0.12 s real time and pass an automatic mean + changed-pixel motion check. Board uses `Crouch_Idle_Loop` under Sora's feet (3 candidates listed in the report). Jump uses Jump_Start -> Jump_Loop -> Jump_Land. Guild room turns fog off, has 4 warm lights and props, with a front camera. Terrain is 1025 + smoothing. Mouse-look code reviewed (desktop mouse wins, left-click re-locks) — no game bug found. Photo tour: 54 PNGs + `report.txt`, PASS.

## Next step
Rahul sends `Builds/phototour` (18 shots + `tex_A..E` + 36 `seq_*.png` + `report.txt`) to Claude to confirm the fixes. Next queued task: T44 (city layout) — wait for Rahul's go.
- APK: artifact `Build-Android` of run 50580564998 (kept 14 days from 2026-12-20).
- Web: https://rai515515.github.io/dune-glider/
- Photo tour rerun: `tools/phototour.sh` (needs a fetched Linux build; default log `~/.config/unity3d/RahulGames/DuneGlider/Player.log`).

## Problems
- None open. Note: UAL1/UAL2 source zips were missing from `~/Downloads`; copied the Unity FBX from the already-extracted Standard packs in `~/borrowed-seconds-3d/assets/third_party/quaternius_ual*` (same CC0 files, no internet download). Note: `CiBuild.cs` must keep printing 'Build succeeded!' while cliVersion is v0.1.72.

## What Rahul should play-test now
Open https://rai515515.github.io/dune-glider/ or install the APK on the phone. Follow docs/PLAYTEST_SLICE1.md, then check Sora walks/runs/jumps/slides and NPCs idle/talk with body motion.

## Facts about this setup (do not delete)
- Laptop: Arch Linux + Hyprland, Ryzen 5 5500U, Vega 7 integrated GPU, only 2–3 GB RAM free. The Unity editor is NOT installed here.
- All compiling, testing and building happens in the cloud: `tools/ai.sh cloud` (GitHub Actions + GameCI).
- The GitHub repository is PUBLIC. No secrets in files, ever.
- The cloud signs in to Unity with the UNITY_EMAIL + UNITY_PASSWORD secrets (one free licence seat: only one Unity cloud job runs at a time).
- Unity editor version: see `ProjectSettings/ProjectVersion.txt`. The cloud needs a GameCI image for that exact version.
- Generated scenes are not in git. The cloud makes them with `DuneTools.RebuildAll`.
- The Unity project files (Packages, ProjectSettings, template Assets) were made in the cloud by `.github/workflows/bootstrap.yml` from Unity's own Universal 3D template.
