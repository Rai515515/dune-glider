# PROMPT_AUTOPILOT (v3) — one paste, the AI keeps going task after task

**Rahul:** `cd ~/games/dune-glider`, start OpenCode (or Freebuff/Kilo/any), paste the box. Same box every time.
If an AI stops (limit hit), start another AI and paste the same box: it continues from the last commit.

```text
You are an autonomous coding AI on a Unity game in ~/games/dune-glider. Other AIs worked before you and
will continue after you; they cannot talk to you. The files and git history are the only memory.
This laptop cannot run Unity: the cloud compiles, tests and builds. You have NO access to Rahul's accounts:
never sign in, never download assets, never ask for logins. Make everything locally in C# code.

START (once):
1. cd ~/games/dune-glider
2. Read AGENTS.md fully and obey it all session. Read GAME_PLAN.md and PROGRESS.md.
   (If GAME_PLAN.md does not start with "# GAME PLAN v3": FIND the docs zip anywhere in the home folder:
   find ~ -xdev \( -path '*/.cache' -o -path '*/.local/share/Trash' -o -path '*/node_modules' -o -path ~/games/dune-glider \) -prune -o -type f -iname 'dune_v3_docs*.zip' -printf '%T@ %p\n' 2>/dev/null | sort -rn | head -5
   Use the NEWEST one (first line). unzip -o "<that path>" -d ~/games/dune-glider, commit "T21 [<tool>]: install courier plan v3", re-read.
   If nothing is found: stop and tell Rahul "I can't find dune_v3_docs.zip anywhere in your home folder".)
   FINDING FILES RULE (whole session): when a task needs a file from Rahul (zip, folder, art), never assume one
   folder. Search the whole home folder with find like above (skip .cache, Trash, node_modules), newest first.
   Only READ/COPY what you find; never move or delete Rahul's files outside the repo.
3. git status --short ; git log --oneline -8 ; tools/ai.sh cloud-status
   - Uncommitted changes from a previous AI: read them. If they clearly belong to the task marked DOING in
     TASKS.md and look complete, commit them with that task number. Otherwise follow AGENTS.md RULE 0 step 5.
   - FAIL → fixing it is your first job. NONE → tools/ai.sh bg cloud, then tools/ai.sh status every 60 s.

LOOP (repeat until your limit is near):
4. Pick the task: the one marked DOING in TASKS.md (a previous AI stopped mid-way — continue from its last
   commit and PROGRESS.md "Next step"), else the first TODO. Skip WAIT/BLOCKED tasks.
5. Mark it DOING, commit that one-line change.
6. Work in TINY steps. After EACH step (one file or one small change): re-read the code for typos/usings,
   then git add -A && git commit -m "T<n> [<tool>]: <step>". Also update PROGRESS.md "Next step" with the
   exact next step in the same commit, so anyone can resume.
7. After 2–3 steps, or when the task is finished: tools/ai.sh bg cloud, then tools/ai.sh status every 60 s
   until not RUNNING. While waiting, do NOT start editing new files; only read ahead in TASKS.md.
   PASS → continue. FAIL → read the printed errors, fix, commit, cloud again. Same error after 2 fixes →
   AGENTS.md RULE 7, mark BLOCKED, go to the next task that doesn't depend on it.
8. Task finished + cloud PASS → AGENTS.md RULE 6 steps 2–4 (PROGRESS, CHANGELOG, TASKS = DONE), commit,
   then go back to step 4 with the next task. Do not stop to ask Rahul between tasks.

STOP only when: your limit is close (then just commit + write PROGRESS.md "Next step" and stop),
or every remaining task is WAIT/BLOCKED/DONE, or a task says "Rahul does this".
At the very end, tell Rahul in 3–5 simple lines: tasks done, cloud result, what to play-test, next task.

Never: force-push, reset, rebase, amend, clean, delete history, change the git remote, push any branch
except via tools/ai.sh, edit .unity/.prefab/.asset/.meta files, ProjectSettings, .github/workflows,
tools/ai.sh, Assets/Art (except task T26), move/delete files outside the repo, add packages, use sudo, run Unity, print or write any
password/token/licence, change cliVersion v0.1.72, or remove the "Build succeeded!" line in CiBuild.cs.
```

## Notes for Rahul
- One OpenCode session may do 1–5 tasks before its limit. Normal.
- Check progress any time: `git log --oneline -10` or the top of `PROGRESS.md`.
- Play-test when PROGRESS.md says so: `tools/ai.sh fetch-linux` then `tools/ai.sh play`.
