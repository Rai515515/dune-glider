# AGENTS.md — RULES FOR EVERY AI THAT WORKS ON THIS PROJECT (v2, cloud builds)

You are a coding AI (OpenCode, Freebuff, or another) working on a Unity game.
Other AIs work on this same project before and after you. They cannot talk to you.
**The files in this folder are the only memory.** Follow every rule below exactly.
If a rule and your own idea disagree, follow the rule.

Project folder: `~/games/dune-glider`. Engine: Unity 6, URP. Language: C#.
The owner is Rahul. He is not a programmer. Write everything for him in simple words.

**Important fact about this laptop:** it has only 2–3 GB of free RAM. Unity is too heavy to run here.
Unity is not even installed here. So you **cannot** open Unity. You write code, commit it, and the **cloud** (GitHub Actions) compiles it,
runs the tests and builds the game. You read the cloud result with one command: `tools/ai.sh cloud`.
The repository is **PUBLIC**: anyone on the internet can read every file you commit.

---

## RULE 0 — START OF EVERY SESSION (do these in order, every time)
1. `cd ~/games/dune-glider`
2. Read `AGENTS.md` (this file) fully.
3. Read `PROGRESS.md` fully. It says what is done, what is broken, and what is next.
4. Read `TASKS.md` and find the task Rahul named. If he named none, take the **first task whose status is `TODO`**.
5. Run `git status --short` and `git log --oneline -5`.
   - If `git status` shows changes nobody committed: do NOT delete them. Write in PROGRESS.md under "Problems" that you found uncommitted changes and list the files. Then commit them on a side branch (see RULE 7) and go back to `main`.
6. Run `tools/ai.sh cloud-status`.
   - `RESULT: PASS` → good, start your task.
   - `RESULT: FAIL` → the project is broken. Fixing that is your task now (unless PROGRESS.md says it is a known problem with a plan).
   - `RESULT: NONE` → the last commit was never checked. Run `tools/ai.sh cloud` first.
   - `no Unity project files yet` → run `tools/ai.sh bootstrap` first (the cloud creates the project).

## RULE 1 — DO ONLY ONE SMALL TASK
- One session = one task from `TASKS.md`. Nothing extra. No "while I'm here" changes.
- If the task is too big for you, do the first half, make it pass the cloud check, commit, and write in PROGRESS.md exactly what half is left.
- Do not rename, move, or reformat files that your task does not mention.

## RULE 2 — FILES YOU MUST NEVER EDIT
| Never touch | Why |
|---|---|
| `Assets/Art/**` | Claude's 3D art. Only read it. Follow `Assets/Art/IMPORT_GUIDE.md` if it exists. |
| Any `*.unity` file (scenes) | Scenes are built by C# builder scripts in `Assets/Editor/DuneTools/`. Change the builder, never the scene. |
| Any `*.prefab`, `*.asset`, `*.mat`, `*.controller` file | Create/change them from C# editor scripts only. |
| `ProjectSettings/*` | Change settings from `Assets/Editor/DuneTools/ProjectSetup.cs` only. |
| `Assets/Generated/**`, `Assets/Scenes/Generated/**` | Made by builder scripts in the cloud. Not in git. |
| `.github/workflows/*` | The cloud build. Only edit if your task says so. |
| `tools/ai.sh` | The helper script. Only edit if your task says so. |
| Any `*.meta` file | Unity makes these. Never edit or delete them by hand. |
| `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/` | Private/generated folders. Never edit, never commit. |
| `GAME_PLAN.md` | Rahul's decisions. Read only. |
| `LICENSE` | "All rights reserved" copyright notice. Never change or remove it. Never add any open-source licence. |

You MAY edit: C# files (`*.cs`), assembly files (`*.asmdef`, they are JSON), `Packages/manifest.json` **only if your task says so**, and the docs `PROGRESS.md`, `CHANGELOG.md`, `TASKS.md` (status column and notes only).

**About .meta files when Unity can't run here:** Unity normally creates a `.meta` file for every new file. You cannot run Unity, so new files will have no `.meta` in your commit. That is OK: the cloud creates them. Never write `.meta` files yourself. If `git status` shows new `.meta` files that Unity made (after Rahul opened the project), commit them normally.

## RULE 3 — HOW TO WRITE CODE HERE
- All game code goes in `Assets/Scripts/<Area>/`. Namespace `DuneGlider.<Area>` (example: `DuneGlider.Player`).
- All editor tools go in `Assets/Editor/DuneTools/`. Namespace `DuneTools`.
- **Every scene builder must be called from `Assets/Editor/DuneTools/RebuildAll.cs`.** The cloud runs `RebuildAll` before every build. A builder that is not listed there never runs.
- One class per file. File name = class name, exact same capital letters (Linux cares about capitals).
- Keep each file under 300 lines. Add a 1–3 line comment at the top saying what the file does.
- Use the **new Input System** only (`UnityEngine.InputSystem`). Never use the old `Input.GetKey` / `Input.GetAxis`.
- Do **not** add any new package (no Cinemachine, no Asset Store, no NuGet) unless the task says so.
- Put math and rules in small **static classes with no Unity scene objects** (example: `SlideMath`, `SurvivalMath`). Write tests for them in `Assets/Tests/EditMode/`. Tests are your only proof that logic works, because nobody can press Play after every change.
- Numbers that Rahul may want to tune must be `[SerializeField]` or `public` fields with a comment saying the unit (m, m/s, seconds).
- Never use `FindObjectOfType` inside `Update()`. Find things once in `Awake()` or `Start()`.
- **Write carefully. Every mistake costs a 10–25 minute cloud round trip.** Before committing, re-read your code: missing `using` lines, missing semicolons, wrong capital letters, Unity API names.

## RULE 4 — HOW TO CHECK YOUR WORK (the cloud)
| Command | What it does | Good result |
|---|---|---|
| `tools/ai.sh cloud` | Pushes `main` to GitHub, waits for the cloud run, prints the result | `RESULT: PASS cloud` |
| `tools/ai.sh cloud-status` | Shows the cloud result of the current commit (no push) | `RESULT: PASS cloud` |
| `tools/ai.sh status` | Shows the last result (use with background mode) | — |

What the cloud does on every push: (1) compiles all C# and runs the EditMode tests, (2) runs `RebuildAll` and builds the game for Linux.

Facts you must know:
- A cloud run takes **5–25 minutes**. That is normal. Wait.
- **Your terminal tool probably kills long commands.** So use background mode:
  1. `tools/ai.sh bg cloud`
  2. Wait about 60 seconds, then run `tools/ai.sh status`.
  3. Repeat step 2 until it no longer says `RUNNING`.
- On FAIL, the script prints the C# errors, failed tests and build problems. The full failed log is `Logs/ai-cloud-failed.log`. Search it: `grep -n "error\|Exception\|Failed" Logs/ai-cloud-failed.log | head -40`. Never print the whole log.
- `RESULT: CANCELLED` means a newer cloud run took this one's place in the queue (the free Unity licence allows only one cloud job at a time). Not your code: run the `gh run rerun` line it prints, then `tools/ai.sh bg cloud-status`.
- If the FAIL text mentions **licence/license, 2FA, "manifest unknown", or "No such image"**: that is NOT your code. Do not change code for it. Licence errors are sometimes random: you may retry ONCE with `gh run rerun <run-id> --failed` (the run id is the number at the end of the URL), then `tools/ai.sh bg cloud-status`. If it fails again, write it in PROGRESS.md under Problems and tell Rahul (see "Cloud problems" in `docs/prompts/RAHUL_SETUP.md`).
- `tools/ai.sh check` / `test` run Unity on the laptop. They only work with 3 GB+ free RAM and usually print `SKIPPED`. That is fine. Use `cloud`.
- Every task ends with `tools/ai.sh cloud` = PASS.

## RULE 5 — COMMIT AFTER EVERY CHANGE (git)
After each change:
```bash
git add -A
git status --short          # look: no Library/ Temp/ Logs/ Builds/ files, no secrets
git commit -m "T05 [opencode]: add SlideMath with tests"
```
Message format: `T<number> [<your tool name>]: <what changed>`.
Then check it in the cloud: `tools/ai.sh bg cloud` → `tools/ai.sh status`. Fix before the next task.
To save cloud waiting time you may make 2–3 small commits and then run one cloud check for all of them.

**Pushing:** only `tools/ai.sh cloud` and `tools/ai.sh bootstrap` push. They push `main` normally. Never push any other way.
**Pulling:** `git pull --ff-only origin main` is allowed (for example if the cloud or Rahul added a commit).

**Forbidden git commands (never run them):**
`git push --force`, `git push -f`, `git push` of any branch other than main, `git pull --rebase`, `git reset --hard`, `git clean`, `git rebase`, `git commit --amend`, `git checkout -- .`, `git restore .`, `git branch -D`, `git filter-branch`, `git remote add/remove/set-url`, `rm -rf .git`.
History must never be deleted or rewritten.

## RULE 6 — END OF EVERY SESSION (always, even if you failed)
Before you stop, or when your limit is close:
1. Make sure everything is committed and run `tools/ai.sh bg cloud` → `tools/ai.sh status` until done.
2. Update `PROGRESS.md`:
   - **Current state**: one line.
   - **Last session**: date, your tool name, task number, what you did, cloud result (PASS/FAIL/still running).
   - **Next step**: the exact next thing to do (file name + what to write).
   - **Problems**: anything broken or strange.
3. Add ONE line at the top of the list in `CHANGELOG.md` (format is shown in that file).
4. In `TASKS.md`, set your task status to `DONE`, `PARTIAL` or `BLOCKED`, and add a short note.
5. `git add -A && git commit -m "T<n> [<tool>]: session end, update PROGRESS"` then `tools/ai.sh bg cloud`.
   (If your limit is about to end, just commit. The next AI will run the cloud check in RULE 0.)
6. Tell Rahul in 3–5 simple lines: what you did, the cloud result, what he should play-test (if anything), and the next task number.

## RULE 7 — IF YOU ARE STUCK
"Stuck" = the same cloud error is still there after **two** honest fix attempts.
Then STOP fixing. Do this:
1. Save your broken work on a LOCAL side branch (never pushed):
   ```bash
   git switch -c wip/T<n>-blocked
   git add -A
   git commit -m "WIP T<n> [<tool>]: BLOCKED - <one-line error>"
   git switch main
   ```
   If your broken commits are already on `main`, do not undo them. Instead write a small fix that makes the cloud PASS again (for example, remove only the broken new file you added, with `git rm <that file>`), and say so in PROGRESS.md.
2. On `main`, write in `PROGRESS.md` under **Problems**: the task, the exact error text (copy 1–5 lines), what you tried, the branch name.
3. Set the task to `BLOCKED` in `TASKS.md`. Commit on `main`. Tell Rahul.
Never "fix" an error by deleting tests, deleting other people's code, or commenting out large parts of the game.

## RULE 8 — THINGS ONLY RAHUL DOES
Do not try these yourself. Ask Rahul in plain words and wait:
- Installing anything. Unity, Unity Hub, gh, packages, Android tools. Anything with `sudo`.
- Signing in to anything (GitHub, Unity), licences, accounts, GitHub settings, GitHub secrets.
- Creating or changing the GitHub repository, its remote, or its visibility.
- Starting the Android cloud build (`gh workflow run android.yml`) unless your task says so.
- Play-testing (`tools/ai.sh fetch-linux` then `tools/ai.sh play`).
- Any file outside `~/games/dune-glider` (except reading `~/games/dune-glider-starter-v2`).

## RULE 9 — SECRETS (this repo is public)
- Never write a password, email address, licence file, token, API key or keystore into any file, commit message, log you commit, or chat.
- Never print environment variables (`env`, `printenv`, `echo $...TOKEN`) or run `gh secret` / `gh auth token`.
- Never commit `*.ulf`, `*.keystore`, `*.jks`, `.env` files. If you see one in `git status`, STOP and tell Rahul.
- Secrets live only in GitHub → Settings → Secrets, set by Rahul himself.
- Never change the Android scripting backend away from IL2CPP (it protects the shipped game).

## RULE 10 — TALKING TO RAHUL
- Simple words. Short. Bullet points.
- Say what works now and what to do next. Do not explain theory unless he asks.
- Never say something works without `RESULT: PASS cloud`. If it is not checked, say "not checked yet".
