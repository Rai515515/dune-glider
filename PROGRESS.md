# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
Plan v3 (Courier, hero Sora). Slice 1 complete; T39 Android/Web builds PASS; T42 real body animation (Quaternius UAL) DONE.

## Last session
- Date: 2026-12-20
- Tool: opencode
- Task: T42
- What was done: copied only the Unity FBX libraries + CC0 LICENSE.txt from Quaternius UAL1 and UAL2 (43 MB) into `Assets/ThirdParty/Quaternius/UAL1` and `/UAL2` (the zips were no longer in `~/Downloads`; used the already-extracted copies under `~/borrowed-seconds-3d/assets/third_party`, verified CC0). `UalImport.cs` imports both as Humanoid with avatars (UAL1 46 clips, UAL2 43 clips; all clip names logged in the cloud log). `AnimationBuilder.cs` (called from `RebuildAll`) builds `Sora`, `NpcIdle` and `NpcGuard` controllers from code. Sora blend: Idle_Loop / Walk_Loop / Jog_Fwd_Loop / Sprint_Loop (scaled to walkSpeed/runSpeed), Jump_Start / Jump_Loop / Jump_Land, BoardStance = Slide_Loop, idle during dialogue. NPCs: Idle_Loop (random start phase), guards Idle_FoldArms_Loop, Talk = Idle_Talking_Loop while that NPC's dialogue is open. Deleted `SimpleWalkBob.cs`; `BoardPose` now only leans/crouches the visual root and shows the board. Added `CharacterAnimMath` + 6 EditMode tests. Photo tour adds 36 sequence frames (`seq_idle/walk/run/jump/slide/guild_talk_1..6.png`). Cloud PASS (runs 50601797212, 50602905120). Fetched Linux build and ran photo tour: 49 PNGs (13 shots + 36 sequence frames) + `report.txt` in `Builds/phototour`; logs show controller + avatar=True for Sora and all 8 NPCs.

## Next step
Rahul sends `Builds/phototour` (including `seq_*.png`) to Claude to judge the new motion. Next task: none queued in TASKS.md — wait for Rahul's next task.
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
