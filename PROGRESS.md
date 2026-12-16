# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
T01-T18 done (plus touch controls). Cloud PASS at d9d1b6e; web version published. Nobody has play-tested it yet.

## Last session
- Date: 2026-12-16
- Tool: claude-code
- Task: T01-T18 + touch controls
- What was done: full Slice 1 with placeholder shapes. T09-T18 were checked in one cloud run. Linux build ran 25 s without a window and logged no errors.
- Cloud result: PASS; web build run 49814335299 PASS

## Next step
Rahul play-tests, then fix what he reports. T19 (Android) and T20 (art) are not done.

## Problems
- Art pack art_pack_v1.zip was not in ~/Downloads, so no art is imported.
- Frame rate (30 fps goal), controls feel and worm difficulty are untested.
- TestSceneBuilder still builds its own player (TestDesert is only a second test scene).

## What Rahul should play-test now
Laptop: tools/ai.sh fetch-linux then tools/ai.sh play. Phone: https://rai515515.github.io/dune-glider/ sideways. Walk, run, slide, drink at the oasis, hunt a Sandbuck, escape the worm on rock. Web updates only with: gh workflow run web.yml

## Facts about this setup (do not delete)
- Laptop: Arch Linux + Hyprland, Ryzen 5 5500U, Vega 7 integrated GPU, only 2–3 GB RAM free. The Unity editor is NOT installed here.
- All compiling, testing and building happens in the cloud: `tools/ai.sh cloud` (GitHub Actions + GameCI).
- The GitHub repository is PUBLIC. No secrets in files, ever.
- The cloud signs in to Unity with the UNITY_EMAIL + UNITY_PASSWORD secrets (one free licence seat: only one Unity cloud job runs at a time).
- Unity editor version: see `ProjectSettings/ProjectVersion.txt`. The cloud needs a GameCI image for that exact version.
- Generated scenes are not in git. The cloud makes them with `DuneTools.RebuildAll`.
- The Unity project files (Packages, ProjectSettings, template Assets) were made in the cloud by `.github/workflows/bootstrap.yml` from Unity's own Universal 3D template.
