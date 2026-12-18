# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
Plan v3 (Courier, hero Sora). Slice 1 complete through T38; only T39 (Android APK + Web) is WAIT for Rahul.

## Last session
- Date: 2026-12-18
- Tool: opencode
- Task: T38
- What was done: path polish fixes + docs/PLAYTEST_SLICE1.md; cloud PASS

## Next step
T39 (WAIT, Rahul does this): run `gh workflow run android.yml` and the web workflow; AI only fixes build errors they show. Otherwise play-test Slice 1 with docs/PLAYTEST_SLICE1.md.

## Problems
- None open. Note: CiBuild.cs must keep printing 'Build succeeded!' while cliVersion is v0.1.72.

## What Rahul should play-test now
Run `tools/ai.sh fetch-linux` then `tools/ai.sh play`. Follow docs/PLAYTEST_SLICE1.md: home at 07:00, city, guild hall down to the Guild Master, job cargo, basin warnings and worm, checkpoint respawn with cargo kept, Rebel Leader Act 1 card.

## Facts about this setup (do not delete)
- Laptop: Arch Linux + Hyprland, Ryzen 5 5500U, Vega 7 integrated GPU, only 2–3 GB RAM free. The Unity editor is NOT installed here.
- All compiling, testing and building happens in the cloud: `tools/ai.sh cloud` (GitHub Actions + GameCI).
- The GitHub repository is PUBLIC. No secrets in files, ever.
- The cloud signs in to Unity with the UNITY_EMAIL + UNITY_PASSWORD secrets (one free licence seat: only one Unity cloud job runs at a time).
- Unity editor version: see `ProjectSettings/ProjectVersion.txt`. The cloud needs a GameCI image for that exact version.
- Generated scenes are not in git. The cloud makes them with `DuneTools.RebuildAll`.
- The Unity project files (Packages, ProjectSettings, template Assets) were made in the cloud by `.github/workflows/bootstrap.yml` from Unity's own Universal 3D template.
