# Dune Glider — starter pack v2 (cloud builds) — read me first

**Why v2:** your laptop has only 2–3 GB RAM free, so Unity can't run on it day to day.
In v2 you never install the Unity editor. The cloud signs in to Unity with your account (email + password as hidden GitHub secrets), creates the Unity project from Unity's own template, then compiles, tests and builds the game. The AIs only write code.

```
 OpenCode / Freebuff ──commit──► tools/ai.sh cloud ──push──► GitHub Actions (free, public repo)
                                                             ├─ EditMode tests
                                                             ├─ Linux build  ──► you: fetch-linux + play
                                                             └─ Android APK (when you start it)
```

## Order to use these files
| # | File | Who | What it is |
|---|---|---|---|
| 1 | `RAHUL_SETUP.md` | **You** | One-time: Unity account ready, GitHub CLI, public repo, 2 secrets. No Unity editor. |
| 2 | `PROMPT_00_setup.md` | You paste → AI does | Copies files in, connects git to GitHub, lets the cloud create the project, first cloud run. |
| 3 | `PROMPT_NEXT_TASK.md` | You paste → AI does | Every session after that. Change the task number each time. |
| — | `GAME_PLAN.md` | Everyone reads | What we're building first (one desert basin) and what comes later. |
| — | `AGENTS.md` | AIs obey | Rules: one task, commit always, check in the cloud, no secrets, never touch art. |
| — | `TASKS.md` | AIs work through it | 20 small tasks with exact files and a "done when" check. |
| — | `PROGRESS.md` / `CHANGELOG.md` | AIs update | How one AI hands over to the next. |
| — | `unity-files/` | Copied into the project | `tools/ai.sh`, cloud workflows, `.gitignore`, first C# tools and tests. |

## Commands you'll use
| Command | What it does |
|---|---|
| `tools/ai.sh fetch-linux` | Downloads the newest working game build from the cloud |
| `tools/ai.sh play` | Plays it in a window |
| `tools/ai.sh cloud-status` | Did the last change pass in the cloud? |
| `gh workflow run android.yml` | Starts an Android APK build (from task T19) |

## A normal day
1. `cd ~/games/dune-glider` → start OpenCode or Freebuff → paste `PROMPT_NEXT_TASK.md` with a task number.
2. The AI writes code, commits, waits for the cloud (5–25 min), fixes errors.
3. When it says "Rahul play-tests": `tools/ai.sh fetch-linux` then `tools/ai.sh play`.
4. Tell the next AI (or me in the dune channel) what felt wrong, in plain words.

## Honest limits
- **Public repo:** anyone can see the code and art. The `LICENSE` file says "All rights reserved", so legally nobody may reuse or sell it, but it can't physically stop copying. Secrets (Unity login, licence) stay hidden in GitHub. The Android game is built with IL2CPP (code turned into machine code), which makes it much harder to pick apart.
- **Slow feedback:** each check is a 5–25 minute cloud trip instead of seconds. Small tasks + tests keep that bearable.
- **Licence in the cloud:** Unity's new Hub no longer makes a licence file, so the cloud signs in with email + password (GameCI's newer "personal" method, Oct–Dec 2026). It needs two-step verification off, and allows one cloud job at a time. It's new and may be flaky; the AI retries once, then asks you.
- **Unity version is pinned to 6000.7.0f1** (in `bootstrap.yml` and `ProjectVersion.txt`). The cloud needs a matching image. Never change it without asking me.
- **Not tested yet:** the C# and the cloud workflows (including the cloud project creation) were written carefully but have never run, because there's no Unity or GitHub repo of yours where I wrote them. PROMPT_00 steps 6 and 8 are the real tests. The helper script and the template-copy steps were tested with stand-ins.
- **Fallback:** if the cloud can't create the project, you'd install the Unity editor once (6000.7.0f1) and create it with the Universal 3D template.
- **Art:** capsules and grey boxes are stand-ins. My realistic hero, worm, Sandbuck and sand materials replace them in task T20.
