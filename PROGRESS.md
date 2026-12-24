# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
T64-T81 DONE. Engine board, visible worm, trip events, engines to buy, sound, about 100 Duet packs placed. T49 still open: FPS list on the laptop.

## Last session
- Date: 2026-12-24
- Tool: claude (cloud chat; the laptop was off)
- Task: T74-T81
- What was done: see TASKS.md. Checked by playing the web build: ride, boost, backflip, wind gate, coins, parcel, sandstorm, worm leap + hunt + death, first job with the fast bonus, one board job taken, engine bought, traveller talk, phone layout, day and night looks. Not checked: feel, sound, real phone speed, dust-devil lift. The whole story was replayed to the ending on 2026-12-24 (jumping between places).
- Test trap: in the headless test browser the frame rate halves after the first key press (pointer lock with fake mouse moves). Run document.exitPointerLock() before measuring.

- Interface (T81): colours, letters and icons live in Assets/Scripts/UI/Ui.cs; title and pause in GameMenu.cs; art and licences in Assets/Art/Ui. The icon credit must stay in the game. Test page with title: ?dunetest&dunetitle.

## Next step
Rahul plays it on his phone and says what is boring, too hard or slow. Then tune SlideController (speed), TripMath (events), JobBook.cs, ItemBook.cs, TerritoryMath (worm). Then T49.
Automatic test: open the web page with ?dunetest in the address and call SendMessage("TestBridge", "Run", "state") (see UI/TestBridge.cs).
New art: join + sha256-check the zips, then `tools/install_art.sh <ready folder> <pack>`. Skip dune_old_* packs.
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
