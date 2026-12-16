# PROMPT (v2) — Next task (use for every session after T00)

**How:** `cd ~/games/dune-glider`, start OpenCode or Freebuff, paste the box below.
Change `T__` to the task number you want (see the table at the top of `TASKS.md`),
or leave it as `T__` to let the AI take the next `TODO` task.

```text
You are working on a Unity game in ~/games/dune-glider. Other AIs worked here before you.
The files are the only memory. This laptop cannot run Unity: the cloud compiles and tests everything.
Do this exactly:

1. cd ~/games/dune-glider
2. Read AGENTS.md completely. Obey every rule in it for this whole session.
3. Read PROGRESS.md and GAME_PLAN.md.
4. Read the section for task T__ in TASKS.md. (If it says T__ literally, take the first task with status TODO.)
5. Run: git status --short && git log --oneline -5 && tools/ai.sh cloud-status
   If the cloud result is FAIL, fixing it is your task now (AGENTS.md RULE 0 step 6).
   If it says NONE, run: tools/ai.sh bg cloud, then tools/ai.sh status every 60 s until done.
6. Set the task status to DOING in TASKS.md.
7. Do ONLY that one task. Create/edit only the files the task names. Re-read your code carefully
   before committing: every mistake costs a long cloud round trip.
8. Commit (AGENTS.md RULE 5), then: tools/ai.sh bg cloud, then tools/ai.sh status every 60 s
   until it is not RUNNING. If FAIL: read the printed errors, fix, commit, cloud again.
9. When the cloud says PASS (or your limit is near), do the END OF SESSION steps in AGENTS.md RULE 6.
10. If the same error stays after 2 fix attempts: follow AGENTS.md RULE 7 (side branch, write it down, stop).
11. Tell me in 3–5 simple lines: what you did, the cloud result, what I should play-test (if anything),
    and the next task number.

Never: force-push, reset, rebase, amend, clean, delete history, change the git remote, edit Assets/Art/,
edit .unity/.prefab/.asset files, edit ProjectSettings, edit .github/workflows or tools/ai.sh (unless the
task says so), add packages, use sudo, run Unity, print or write any password/token/licence.
```

## Tips for Rahul
- **One task per paste.** When the AI says it's done, start a fresh session for the next task.
- **If the AI ran out of limit halfway:** start the other AI (Freebuff ↔ OpenCode), paste the same prompt with the same task number. PROGRESS.md tells it where to continue.
- **Tasks marked "Rahul play-tests"** in TASKS.md: run `tools/ai.sh fetch-linux` then `tools/ai.sh play`. Then tell the next AI (or me in the dune channel) what felt wrong, in plain words.
- **Watch the cloud yourself:** `https://github.com/<your-name>/dune-glider/actions` (green = pass, red = fail).
