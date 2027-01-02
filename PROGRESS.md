# PROGRESS.md — where the project stands right now

> Every AI: read this at the start. Update it at the end (AGENTS.md RULE 6).
> Keep it short. Replace old text; history lives in CHANGELOG.md and git.

## Current state
P5 ChatGPT candidate on local `p5/chatgpt-candidate` from reviewed P4 `b83149a`. **Not compiled or merged.** Prior P4 CI run 52968878265 passed 136 EditMode tests, 84/84 acceptance checks (32/32 story) and save/restart. Its roof probe nevertheless counted 63 cutaways and 17 close views out of 240.
T64-T84 and T86-T88 done in code. T82 = the final story (6 chapters). T49 still open: FPS list on the laptop.
Art (30 Dec): scenery polish, Sora's new face, new camel/lizard/rat/scorpion are in. Photo tour passed (test run 11). Not playtested on a phone. Known: rat/lizard toes dip into sand; faces very dark in shade; stiff stance on the board.

## Last session
- 2027-01-02 — ChatGPT, P5 partial: separate courier reward, dialogue and roof camera repairs; added regression cases and a stronger QA gate (`docs/P5_QA_GATE.md`). The code is local only, UI/lighting/audio footage is still inaccessible from Drive. Candidate Unity build/runtime checks pending.
- Earlier P4/P2 history below for context.
- Date: 2026-12-31
- Tool: claude (cloud chat)
- Task: P2 on p2/art-integration (123b851 passed CI run 52890576077: 131 EditMode, bot 50/50, save/restart pass)
- What was done: battle speakers placed; blinking drives every face mesh; checks for speakers, materials and blocked faces; CI fails on a bad exit. No art changed.
- Open: T85 and P2 not merged; normal-speed traversal and screenshot comparison not built; no human, phone or web test.
- Test: web page with ?dunetest, SendMessage("TestBridge","Run","step <id>") jumps to a story step (ids in StoryFlow.cs); "near HomeDoor" stands at the home door.
- Interface (T81): colours, letters and icons live in Assets/Scripts/UI/Ui.cs; title and pause in GameMenu.cs; art and licences in Assets/Art/Ui. The icon credit must stay in the game. Test page with title: ?dunetest&dunetitle.
- Test trap: in the headless test browser the frame rate halves after the first key press. Run document.exitPointerLock() before measuring.
- Builder trap: saving a generated material under the same name twice deletes the first one. One name per use.

## Next step
1. Obtain owner approval for an isolated remote CI candidate; do not modify `main` or deploy Pages. Run manual `ci.yml` against the exact candidate; check full results and same-scene recordings against P4.
2. Fix or revert any change not meeting the QA gate. Then prototype one real courier route choice (`war_crate`: safe detour vs exposed direct route); benchmark before changing rules. No combat for Sora, no branching-ending rewrite.
3. Investigate actual-device phone black frames, unsafe roof framing and local lighting; only then stage one war/evacuation sequence with motivated actor motion, camera and original sound. Reuse existing models; request targeted art only after a tested scene identifies a missing asset.
Merge to main only with Rahul's yes. Then a human playtest.
New art: join + sha256-check the zips, then `tools/install_art.sh <ready folder> <pack>`. Skip dune_old_* packs.
- Web: https://rai515515.github.io/dune-glider/ (publish only after Rahul says yes)
- Photo tour rerun: `tools/phototour.sh` (needs a fetched Linux build; default log `~/.config/unity3d/RahulGames/DuneGlider/Player.log`).

## Problems
- P5 compilation/runtime not checked (no Unity editor locally); no personal gameplay or phone evidence. Drive folder still unavailable to reviewer. Phone black frames reported under software rendering, unconfirmed on device. Battle presentation lacks action, interiors and sound still need QA. Delivery arrival timestamp is transient until the conversation completes; a mid-dialogue quit can require handover again.
- Earlier notes: Note: UAL1/UAL2 source zips were missing from `~/Downloads`; copied the Unity FBX from the already-extracted Standard packs in `~/borrowed-seconds-3d/assets/third_party/quaternius_ual*` (same CC0 files, no internet download). Note: `CiBuild.cs` must keep printing 'Build succeeded!' while cliVersion is v0.1.72.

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
