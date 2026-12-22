# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
Plan v3 (Courier, hero Sora). T44 city, T45 light, T46 surroundings, T47 feel, T48 playtest bot all DONE (cloud PASS 50953097031). T49 performance + Android sanity is last.

## Last session
- Date: 2026-12-22
- Tool: opencode
- Task: T46/T47/T48
- What was done: T46 dressed oasis/rocks/scatter/home yard/camp + blue pool surface + cliff camera fix, phototour PASS 69 PNGs; T47 MovementMath accel/turn, animation blends, speed FOV, look-while-moving PASS, board gap 0.000m PASS, crest air/slide spray, motion sequences PASS; T48 `tools/playtest.sh` ran real game 10/10 PASS in 437s with report.txt + 10 PNGs. T49 work started: ArtLod fallback + EnsureLods, PlatformQuality runtime, ProjectSetup mobile values, PhotoTour FPS at every spot + LOD/quality report.

## Next step
Run cloud for T49 (FPS log + LODs + mobile quality + Android workflow), confirm all photo spots ≥30 FPS and Android PASS, update docs and send Rahul final summary + 10 photos.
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
