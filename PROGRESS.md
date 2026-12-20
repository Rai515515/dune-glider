# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
Plan v3 (Courier, hero Sora). Slice 1 complete; T39 Android/Web builds PASS; T40 photo tour + T41 art pipeline fix DONE.

## Last session
- Date: 2026-12-20
- Tool: claude
- Task: T40 + T41
- What was done: added PhotoTour.cs (`-phototour` only; 13 fixed 1600x900 shots + report.txt) and tools/phototour.sh. Fixed art pipeline: direct batch material setup (no Selection/menu), M_ materials assigned to every renderer at spawn, all 7 character FBX reimported Humanoid with avatar. Before photos in `Builds/phototour_before`, after photos in `Builds/phototour`; cloud PASS (runs 50586340913, 50587240513).

## Next step
Rahul sends `Builds/phototour` and `Builds/phototour_before` photos to Claude to review. Also play-test with docs/PLAYTEST_SLICE1.md (phone APK or web page). Fix what they report.
- APK: artifact `Build-Android` of run 50580564998 (kept 14 days from 2026-12-20).
- Web: https://rai515515.github.io/dune-glider/
- Photo tour rerun: `tools/phototour.sh` (needs a fetched Linux build; default log `~/.config/unity3d/RahulGames/DuneGlider/Player.log`).

## Problems
- None open. Note: CiBuild.cs must keep printing 'Build succeeded!' while cliVersion is v0.1.72.

## What Rahul should play-test now
Open https://rai515515.github.io/dune-glider/ or install the APK on the phone. Follow docs/PLAYTEST_SLICE1.md.

## Facts about this setup (do not delete)
- Laptop: Arch Linux + Hyprland, Ryzen 5 5500U, Vega 7 integrated GPU, only 2–3 GB RAM free. The Unity editor is NOT installed here.
- All compiling, testing and building happens in the cloud: `tools/ai.sh cloud` (GitHub Actions + GameCI).
- The GitHub repository is PUBLIC. No secrets in files, ever.
- The cloud signs in to Unity with the UNITY_EMAIL + UNITY_PASSWORD secrets (one free licence seat: only one Unity cloud job runs at a time).
- Unity editor version: see `ProjectSettings/ProjectVersion.txt`. The cloud needs a GameCI image for that exact version.
- Generated scenes are not in git. The cloud makes them with `DuneTools.RebuildAll`.
- The Unity project files (Packages, ProjectSettings, template Assets) were made in the cloud by `.github/workflows/bootstrap.yml` from Unity's own Universal 3D template.
