# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
Setup done except the last step: tests PASS in the cloud (7/7); the Linux game builds (BUILD OK, errors=0) but the run is still marked FAIL, so no download is saved.

## Last session
- Date: 2026-12-16
- Tool: claude-code
- Task: T00 (partial)
- What was done: public repo, cloud project creation, secrets set by Rahul, 2 workflow fixes (image version 4; tests job may post results). No Unity editor on the laptop.
- Cloud result: FAIL, https://github.com/Rai515515/dune-glider/actions/runs/49784033492

## Next step
T00: fix the Linux build job (needs Rahul's OK, 2 fix attempts are used up). Then tools/ai.sh bg cloud.

## Problems
- Linux build: Unity log says '[DuneTools] BUILD OK ... errors=0', then game-ci/unity-builder@v6.0.0 reports 'There was an error building the project' (exit 1) in validateBuild; upload step is skipped.
- Likely cause (NOT confirmed): the tool expects its own success summary, which DuneTools/CiBuild.cs does not print.
- tools/ai.sh did not show this error: the failed-log download was cut off once by a network error.
- To do (Rahul): nothing to install. Say whether an AI may try one more fix.

## What Rahul should play-test now
- Nothing yet.

## Facts about this setup (do not delete)
- Laptop: Arch Linux + Hyprland, Ryzen 5 5500U, Vega 7 integrated GPU, only 2–3 GB RAM free. The Unity editor is NOT installed here.
- All compiling, testing and building happens in the cloud: `tools/ai.sh cloud` (GitHub Actions + GameCI).
- The GitHub repository is PUBLIC. No secrets in files, ever.
- The cloud signs in to Unity with the UNITY_EMAIL + UNITY_PASSWORD secrets (one free licence seat: only one Unity cloud job runs at a time).
- Unity editor version: see `ProjectSettings/ProjectVersion.txt`. The cloud needs a GameCI image for that exact version.
- Generated scenes are not in git. The cloud makes them with `DuneTools.RebuildAll`.
- The Unity project files (Packages, ProjectSettings, template Assets) were made in the cloud by `.github/workflows/bootstrap.yml` from Unity's own Universal 3D template.
