# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
Plan v3 (Courier, hero Sora) installed. Next: T22 (park + remove spear and hunting).

## Last session
- Date: 2026-12-18
- Tool: opencode
- Task: T21
- What was done: installed courier plan v3 docs
- Cloud result: PASS

## Next step
Start T22: create local branch parked/old-slice1 at d9d1b6e, then remove hunting/combat code.

## Problems
- None open. Note: CiBuild.cs must keep printing 'Build succeeded!' while cliVersion is v0.1.72.

## What Rahul should play-test now
tools/ai.sh fetch-linux, then tools/ai.sh play: sunlit dunes, haze, a white capsule. Nothing moves yet.

## Facts about this setup (do not delete)
- Laptop: Arch Linux + Hyprland, Ryzen 5 5500U, Vega 7 integrated GPU, only 2–3 GB RAM free. The Unity editor is NOT installed here.
- All compiling, testing and building happens in the cloud: `tools/ai.sh cloud` (GitHub Actions + GameCI).
- The GitHub repository is PUBLIC. No secrets in files, ever.
- The cloud signs in to Unity with the UNITY_EMAIL + UNITY_PASSWORD secrets (one free licence seat: only one Unity cloud job runs at a time).
- Unity editor version: see `ProjectSettings/ProjectVersion.txt`. The cloud needs a GameCI image for that exact version.
- Generated scenes are not in git. The cloud makes them with `DuneTools.RebuildAll`.
- The Unity project files (Packages, ProjectSettings, template Assets) were made in the cloud by `.github/workflows/bootstrap.yml` from Unity's own Universal 3D template.
