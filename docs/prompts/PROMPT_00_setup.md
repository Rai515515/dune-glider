# PROMPT 00 (v2) — Project setup + first cloud run (task T00)

**Before you paste this:** finish Steps 1–6 in `RAHUL_SETUP.md` (Unity account ready, gh logged in, public repo + 2 secrets, Hub signed out, pack unzipped).
**How:** in a terminal: `mkdir -p ~/games/dune-glider && cd ~/games/dune-glider`, start OpenCode or Freebuff, copy everything inside the box below and paste it.

---

```text
You are setting up a Unity game project that is created, compiled and built in the cloud (GitHub Actions).
This laptop has very little RAM and NO Unity editor: NEVER try to install, open or run Unity.
Follow these steps EXACTLY, in order. Do not skip steps. Do not add anything extra. Do not install
anything. Do not use sudo. Never print or write any password, token, email or licence.
After each step, check the "expect" line. If the result is different, STOP and tell me the step
number and the exact output.

PATHS
- Project folder (empty for now): ~/games/dune-glider
- Starter pack (files to copy in): ~/games/dune-glider-starter-v2

STEP 1 — Read the rules.
  Run: cat ~/games/dune-glider-starter-v2/AGENTS.md
  Read all of it. You must follow it for the rest of this session.

STEP 2 — Check the project folder is empty.
  Run: mkdir -p ~/games/dune-glider && cd ~/games/dune-glider && ls -A
  Expect: nothing printed (empty folder).
  If files are there: STOP and tell me what you see. Do not delete anything.

STEP 3 — Check gh and the GitHub repo.
  Run: gh auth status >/dev/null 2>&1 && echo "gh ok" || echo "gh NOT logged in"
  Run: gh repo view "$(gh api user -q .login)/dune-glider" --json visibility -q .visibility
  Expect: "gh ok" and "PUBLIC". Otherwise STOP and tell me what you saw.
  Run: gh secret list --repo "$(gh api user -q .login)/dune-glider"
  Expect: at least these 2 names: UNITY_EMAIL, UNITY_PASSWORD (values are hidden; never try to read them).
  If one is missing: STOP and tell me "Please add the missing secret (RAHUL_SETUP Step 4)".

STEP 4 — Copy the starter files in.
  Run these commands:
    cd ~/games/dune-glider
    cp -r ~/games/dune-glider-starter-v2/unity-files/. .
    mkdir -p docs/prompts
    cp ~/games/dune-glider-starter-v2/AGENTS.md ~/games/dune-glider-starter-v2/PROGRESS.md ~/games/dune-glider-starter-v2/CHANGELOG.md ~/games/dune-glider-starter-v2/TASKS.md ~/games/dune-glider-starter-v2/GAME_PLAN.md .
    cp ~/games/dune-glider-starter-v2/PROMPT_*.md ~/games/dune-glider-starter-v2/RAHUL_SETUP.md ~/games/dune-glider-starter-v2/README.md docs/prompts/
    chmod +x tools/ai.sh
  Then run: ls .github/workflows tools Assets/Editor/DuneTools Assets/Scripts Assets/Tests/EditMode && head -1 LICENSE
  Expect: android.yml, bootstrap.yml, ci.yml, ai.sh, Ci.cs, CiBuild.cs, ProjectSetup.cs, RebuildAll.cs,
          TestSceneBuilder.cs, DuneGlider.Runtime.asmdef, Survival, DuneGlider.Tests.EditMode.asmdef,
          SurvivalMathTests.cs, and "Copyright (c) 2026 Rahul. All rights reserved."

STEP 5 — Start git, connect it to GitHub, first commit.
  Run:
    cd ~/games/dune-glider
    git init -b main
    git config user.name "dune-glider AI"
    git config user.email "ai@localhost"
    git remote add origin "https://github.com/$(gh api user -q .login)/dune-glider.git"
    git remote -v
  Expect: two lines with github.com/<name>/dune-glider.git
  (Adding origin here is the ONLY time an AI may touch the remote. AGENTS.md forbids it afterwards.)
  Run:
    git add -A
    git status --short | grep -Ei "\.ulf|\.keystore|\.jks|\.env" && echo "BAD: secret file staged" || echo "no secrets"
    git commit -m "T00 [<your tool name>]: starter pack, cloud workflows, licence"
  Expect: "no secrets" and a commit. If "BAD": STOP and tell me.

STEP 6 — Let the cloud create the Unity project files.
  Run: tools/ai.sh bg bootstrap
  Then every 60 seconds run: tools/ai.sh status   (keep waiting while it says RUNNING; 5–15 min is normal)
  Expect: "RESULT: PASS bootstrap - Unity project files created in the cloud and pulled (6000.7.0f1)."
  If FAIL: do NOT edit the workflow. STOP and tell me the exact lines it printed.
  Then run: ls Assets Packages ProjectSettings && cat ProjectSettings/ProjectVersion.txt
  Expect: folders exist and "m_EditorVersion: 6000.7.0f1".

STEP 7 — Check the needed packages are in the project.
  Run: grep -E '"com.unity.(render-pipelines.universal|inputsystem|test-framework)"' Packages/manifest.json
  Expect: 3 lines (universal, inputsystem, test-framework).
  If one is missing: STOP and tell me which one.

STEP 8 — First real cloud run (compile + tests + Linux build).
  - Edit PROGRESS.md: Current state = "Project created in the cloud. First cloud check running."
  - Run: git add -A && git commit -m "T00 [<your tool name>]: project created, first cloud check"
  - Run: tools/ai.sh bg cloud
    Then every 60 seconds run: tools/ai.sh status. The FIRST run is slow: 20–40 minutes is normal.
  Expect at the end: "RESULT: PASS cloud".
  If FAIL:
   - "CANCELLED" → run the gh run rerun line it prints, then tools/ai.sh bg cloud-status.
   - licence / 2FA / "manifest unknown" / "No such image" in the text → not a code problem. You may retry once:
     gh run rerun <run-id> --failed   (run-id = the number at the end of the URL), then: tools/ai.sh bg cloud-status
     If it fails again: STOP and tell me the exact lines.
   - C# errors (error CS....) → fix ONLY files that came from the starter pack (Assets/Editor/DuneTools/*.cs,
     Assets/Scripts/**, Assets/Tests/**). Commit, then tools/ai.sh bg cloud again. Max 2 attempts (AGENTS.md RULE 7).
   - Android-related errors in ProjectSetup.cs (for example "PlayerSettings.Android" or "AndroidArchitecture"):
     delete ONLY the exact lines the errors point to (by line number) and put this comment there:
     "// Android setting removed: not available in this build image (see TASKS.md T19)".
     Write in PROGRESS.md Problems which lines you removed. Keep the IL2CPP line unless the error is in that exact line.
     Commit, cloud again.

STEP 9 — Record and commit.
  - Edit PROGRESS.md: Current state = "Setup done. Cloud creates the project, compiles, tests pass, Linux build works."
    Last session = today's date, your tool name, T00, what you did, cloud PASS.
    Next step = "T01 — Input reader (see TASKS.md)".
    What Rahul should play-test now = "tools/ai.sh fetch-linux, then tools/ai.sh play: sunlit dunes, haze, a white capsule. Nothing moves yet."
  - Add one line at the top of the list in CHANGELOG.md (format inside that file), task T00, status DONE.
  - In TASKS.md set T00 status to DONE.
  - Run: git add -A && git commit -m "T00 [<your tool name>]: setup done, cloud PASS" && tools/ai.sh bg cloud
    (You may stop after starting it; the next AI checks it.)

STEP 10 — Report to me in 5 short lines:
  1) done or not, 2) cloud result + the URL, 3) anything that failed,
  4) what I should play-test, 5) the next task number.
```

---

## If something goes wrong
- **The AI stopped halfway** → next session paste `PROMPT_NEXT_TASK.md` with task `T00`. PROGRESS.md tells it where to continue.
- **Bootstrap failed** → the cloud couldn't copy Unity's project template. Tell me in the dune channel.
- **Licence errors twice** → see "Cloud problems" in `RAHUL_SETUP.md`.
- **Watch the cloud yourself** → `https://github.com/<your-name>/dune-glider/actions` (green = pass, red = fail).
