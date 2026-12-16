#!/usr/bin/env bash
# tools/ai.sh — one helper for terminal AIs and Rahul. Every command ends with a line "RESULT: ...".
#
# FIRST TIME ONLY:
#   tools/ai.sh bootstrap       push, let the cloud create the Unity project files, pull them back
#
# MAIN CHECK (use this, the laptop has little RAM):
#   tools/ai.sh cloud           push main to GitHub, wait for the cloud run, print PASS/FAIL + errors
#   tools/ai.sh cloud-status    show the cloud result for the current commit (no push)
#
# PLAY-TEST (Rahul):
#   tools/ai.sh fetch-linux     download the newest successful Linux build from the cloud
#   tools/ai.sh play            run that build in a 1280x720 window
#
# OPTIONAL LOCAL CHECKS (only when 3 GB+ RAM is free; otherwise they say SKIPPED):
#   tools/ai.sh check | test | rebuild | method Ns.Class.Method
#
# BACKGROUND (for AI tools that kill long commands):
#   tools/ai.sh bg <command>    then every 60 s:  tools/ai.sh status
#   tools/ai.sh status          show the last RESULT
#
# Optional: UNITY_PATH=/path/to/Editor/Unity   FORCE_LOCAL=1 (run local checks even with low RAM)

set -u
SELF="$(cd "$(dirname "$0")" && pwd)/$(basename "$0")"
cd "$(dirname "$SELF")/.." || exit 1
PROJECT="$PWD"
mkdir -p Logs
RESULT_FILE="Logs/ai-last-result.txt"
MIN_RAM_MB="${MIN_RAM_MB:-3000}"
ulimit -n 4096 2>/dev/null || true   # avoids Unity's "Pipe error !" on Linux

say_result() { echo "$1" | tee "$RESULT_FILE"; }

# ---------------------------------------------------------------- local Unity (optional)

free_ram_mb() { awk '/MemAvailable/ {print int($2/1024)}' /proc/meminfo; }

find_unity() {
  if [ -n "${UNITY_PATH:-}" ] && [ -x "${UNITY_PATH}" ]; then echo "$UNITY_PATH"; return 0; fi
  local ver="" base
  [ -f ProjectSettings/ProjectVersion.txt ] && ver=$(awk '/m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
  for base in "$HOME/Unity/Hub/Editor" "$HOME/Unity/Editor" "/opt/unity/Editor"; do
    if [ -n "$ver" ] && [ -x "$base/$ver/Editor/Unity" ]; then echo "$base/$ver/Editor/Unity"; return 0; fi
  done
  return 1
}

editor_is_open() { pgrep -fi -- "projectpath[ =]*$PROJECT" >/dev/null 2>&1; }

run_unity() {
  local name="$1"; shift
  local log="Logs/ai-$name.log" UNITY ram
  ram=$(free_ram_mb)
  if [ "${FORCE_LOCAL:-0}" != "1" ] && [ "$ram" -lt "$MIN_RAM_MB" ]; then
    say_result "RESULT: SKIPPED local $name - only ${ram} MB RAM free (needs ${MIN_RAM_MB}). Use the cloud check instead: tools/ai.sh cloud"
    exit 7
  fi
  UNITY="$(find_unity)" || {
    say_result "RESULT: SKIPPED local $name - Unity editor not found on this laptop. Use: tools/ai.sh cloud"
    exit 7
  }
  if editor_is_open; then
    say_result "RESULT: FAIL - UNITY EDITOR IS OPEN with this project (a window, or an earlier bg run). Wait for bg runs (tools/ai.sh status) or ask Rahul to close Unity."
    exit 8
  fi
  rm -f "$log"
  echo "RUNNING $name since $(date '+%H:%M:%S') (log: $log)" | tee "$RESULT_FILE"
  timeout 2400 "$UNITY" -batchmode -nographics -projectPath "$PROJECT" -logFile "$PROJECT/$log" "$@"
  LAST_CODE=$?
  LAST_LOG=$log
  LAST_ERRORS=$(grep -E "error CS[0-9]+" "$log" 2>/dev/null | sed 's/^.*Assets/Assets/' | sort -u | head -20)
}

fail_details() {
  echo "Unity exit code: $LAST_CODE"
  if [ -n "$LAST_ERRORS" ]; then echo "C# errors:"; echo "$LAST_ERRORS"; fi
  echo "Other problems in log (first 15):"
  grep -nE "Exception|\[DuneTools\].*(FAIL|not found)|Aborting batchmode|another Unity instance|licen[cs]e" "$LAST_LOG" 2>/dev/null | head -15
  echo "Full log: $LAST_LOG"
}

do_method() {
  local method="$1" name="$2" okword="$3"
  run_unity "$name" -quit -executeMethod "$method"
  if [ "$LAST_CODE" -eq 0 ] && [ -z "$LAST_ERRORS" ] && grep -q "$okword" "$LAST_LOG"; then
    say_result "RESULT: PASS local $name ($method)"; return 0
  fi
  { echo "RESULT: FAIL local $name ($method)"; fail_details; } | tee "$RESULT_FILE"; return 1
}

do_test() {
  local xml="$PROJECT/Logs/ai-test-results.xml" summary=""
  rm -f "$xml"
  run_unity "test" -runTests -testPlatform EditMode -testResults "$xml"
  [ -f "$xml" ] && summary=$(grep -o -m1 '<test-run[^>]*>' "$xml" | grep -oE '(total|passed|failed)="[0-9]+"' | tr '\n' ' ')
  if [ "$LAST_CODE" -eq 0 ] && [ -f "$xml" ]; then say_result "RESULT: PASS local test ($summary)"; return 0; fi
  {
    echo "RESULT: FAIL local test ($summary)"
    if [ -f "$xml" ]; then
      grep -oE '<test-case [^>]*result="Failed"[^>]*>' "$xml" | grep -oE 'fullname="[^"]+"' | head -10
      grep -A3 '<message>' "$xml" | head -20
    fi
    fail_details
  } | tee "$RESULT_FILE"
  return 1
}

# ---------------------------------------------------------------- cloud (GitHub Actions)

need_gh() {
  command -v gh >/dev/null 2>&1 || { say_result "RESULT: FAIL cloud - GitHub CLI (gh) is not installed. Ask Rahul (RAHUL_SETUP.md Step 2)."; exit 6; }
  gh auth status >/dev/null 2>&1 || { say_result "RESULT: FAIL cloud - gh is not logged in. Ask Rahul to run: gh auth login"; exit 6; }
  git remote get-url origin >/dev/null 2>&1 || { say_result "RESULT: FAIL cloud - no GitHub repo connected (no 'origin'). Ask Rahul (RAHUL_SETUP.md Step 6)."; exit 6; }
}

find_run_for() {
  # $1 = commit sha. Waits up to 5 min for the CI run of that commit to appear.
  local sha="$1" id="" i
  for i in $(seq 1 30); do
    id=$(gh run list --workflow ci.yml --commit "$sha" --limit 1 --json databaseId -q '.[0].databaseId' 2>/dev/null)
    [ -n "$id" ] && [ "$id" != "null" ] && { echo "$id"; return 0; }
    sleep 10
  done
  return 1
}

report_run() {
  # $1 = run id. Waits until it finishes, then prints PASS/FAIL with the useful error lines.
  local id="$1" url code
  url=$(gh run view "$id" --json url -q .url 2>/dev/null)
  echo "RUNNING cloud run $id (waiting; usually 5-25 min) $url" > "$RESULT_FILE"
  gh run watch "$id" --exit-status --interval 30 > Logs/ai-cloud-watch.log 2>&1
  code=$?
  if [ "$code" -eq 0 ]; then
    say_result "RESULT: PASS cloud (tests + Linux build OK) $url"
    return 0
  fi
  if [ "$(gh run view "$id" --json conclusion -q .conclusion 2>/dev/null)" = "cancelled" ]; then
    say_result "RESULT: CANCELLED cloud $url - a newer cloud run replaced this one in the queue (only one Unity licence seat). Not your code. Run: gh run rerun $id   then: tools/ai.sh bg cloud-status"
    return 1
  fi
  gh run view "$id" --log-failed > Logs/ai-cloud-failed.log 2>&1
  {
    echo "RESULT: FAIL cloud $url"
    echo "Jobs that did not pass:"
    gh run view "$id" --json jobs -q '.jobs[] | select(.conclusion != "success") | "- " + .name + ": " + (.conclusion // "unknown")' 2>/dev/null
    echo "C# errors:"
    grep -oE "Assets/[^ ]+\([0-9]+,[0-9]+\): error CS[0-9]+: .*" Logs/ai-cloud-failed.log | sort -u | head -20
    echo "Failed tests / build / licence problems:"
    grep -E "result=\"Failed\"|Test .*Failed|\[DuneTools\].*FAIL|Exception|licen[cs]e|manifest unknown|No such image" Logs/ai-cloud-failed.log | cut -c1-220 | head -20
    echo "Full failed log: Logs/ai-cloud-failed.log  (search it with grep, do not print it all)"
  } | tee "$RESULT_FILE"
  return 1
}

do_cloud() {
  need_gh
  local branch sha id
  branch=$(git rev-parse --abbrev-ref HEAD)
  [ "$branch" = "main" ] || { say_result "RESULT: FAIL cloud - you are on branch '$branch'. Only main goes to the cloud: git switch main"; exit 5; }
  [ -z "$(git status --porcelain)" ] || { say_result "RESULT: FAIL cloud - there are uncommitted changes. Commit first (AGENTS.md RULE 5), then run again."; exit 5; }
  [ -f ProjectSettings/ProjectVersion.txt ] || { say_result "RESULT: FAIL cloud - no Unity project files yet. Run first: tools/ai.sh bootstrap"; exit 5; }
  sha=$(git rev-parse HEAD)
  echo "RUNNING cloud: pushing ${sha:0:7} since $(date '+%H:%M:%S')" | tee "$RESULT_FILE"
  if ! git push origin main > Logs/ai-cloud-push.log 2>&1; then
    { echo "RESULT: FAIL cloud - git push failed:"; tail -5 Logs/ai-cloud-push.log; echo "Never force-push. Write this in PROGRESS.md and tell Rahul."; } | tee "$RESULT_FILE"
    exit 5
  fi
  id=$(find_run_for "$sha") || { say_result "RESULT: FAIL cloud - no cloud run started for ${sha:0:7} after 5 min. Is .github/workflows/ci.yml in the repo? Are Actions enabled on GitHub?"; exit 5; }
  report_run "$id"
}

do_bootstrap() {
  need_gh
  local branch sha id i
  if [ -f ProjectSettings/ProjectVersion.txt ]; then
    say_result "RESULT: PASS bootstrap - project files already exist ($(awk '/m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)). Nothing to do."; return 0
  fi
  branch=$(git rev-parse --abbrev-ref HEAD)
  [ "$branch" = "main" ] || { say_result "RESULT: FAIL bootstrap - you are on branch '$branch'. Run: git switch main"; exit 5; }
  [ -z "$(git status --porcelain)" ] || { say_result "RESULT: FAIL bootstrap - commit everything first."; exit 5; }
  sha=$(git rev-parse HEAD)
  echo "RUNNING bootstrap: pushing ${sha:0:7} since $(date '+%H:%M:%S')" | tee "$RESULT_FILE"
  if ! git push -u origin main > Logs/ai-bootstrap-push.log 2>&1; then
    { echo "RESULT: FAIL bootstrap - git push failed:"; tail -5 Logs/ai-bootstrap-push.log; } | tee "$RESULT_FILE"; exit 5
  fi
  id=""
  for i in $(seq 1 30); do
    id=$(gh run list --workflow bootstrap.yml --commit "$sha" --limit 1 --json databaseId -q '.[0].databaseId' 2>/dev/null)
    [ -n "$id" ] && [ "$id" != "null" ] && break
    id=""; sleep 10
  done
  [ -n "$id" ] || { say_result "RESULT: FAIL bootstrap - the Bootstrap cloud run did not start. Are Actions enabled on GitHub?"; exit 5; }
  echo "RUNNING bootstrap: cloud run $id (usually 5-15 min, it downloads a 5 GB Unity image)" > "$RESULT_FILE"
  if ! gh run watch "$id" --exit-status --interval 30 > Logs/ai-bootstrap-watch.log 2>&1; then
    gh run view "$id" --log-failed > Logs/ai-bootstrap-failed.log 2>&1
    { echo "RESULT: FAIL bootstrap - cloud run $id failed. Lines with ERROR/warning:"; grep -E "ERROR|warning|MISSING" Logs/ai-bootstrap-failed.log | cut -c1-200 | head -20; echo "Do not try to fix the workflow. Tell Rahul."; } | tee "$RESULT_FILE"
    exit 5
  fi
  if ! git pull --ff-only origin main > Logs/ai-bootstrap-pull.log 2>&1; then
    { echo "RESULT: FAIL bootstrap - could not pull the new files:"; tail -5 Logs/ai-bootstrap-pull.log; } | tee "$RESULT_FILE"; exit 5
  fi
  [ -f ProjectSettings/ProjectVersion.txt ] || { say_result "RESULT: FAIL bootstrap - pulled, but ProjectSettings/ProjectVersion.txt is still missing."; exit 5; }
  say_result "RESULT: PASS bootstrap - Unity project files created in the cloud and pulled ($(awk '/m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt))."
}

do_cloud_status() {
  need_gh
  local sha id
  sha=$(git rev-parse HEAD)
  id=$(gh run list --workflow ci.yml --commit "$sha" --limit 1 --json databaseId -q '.[0].databaseId' 2>/dev/null)
  if [ -z "$id" ] || [ "$id" = "null" ]; then
    say_result "RESULT: NONE - no cloud run for ${sha:0:7}. Run: tools/ai.sh cloud"; return 1
  fi
  report_run "$id"
}

do_fetch_linux() {
  need_gh
  local id dest="$PROJECT/Builds/ci-linux" exe
  id=$(gh run list --workflow ci.yml --branch main --status success --limit 1 --json databaseId -q '.[0].databaseId' 2>/dev/null)
  if [ -z "$id" ] || [ "$id" = "null" ]; then say_result "RESULT: FAIL fetch - no successful cloud run yet."; return 1; fi
  rm -rf "$dest"
  mkdir -p "$dest"
  if ! gh run download "$id" -n Build-StandaloneLinux64 -D "$dest" > Logs/ai-fetch.log 2>&1; then
    { echo "RESULT: FAIL fetch - download failed:"; tail -5 Logs/ai-fetch.log; } | tee "$RESULT_FILE"; return 1
  fi
  exe=$(find "$dest" -maxdepth 3 -type f -name 'DuneGlider*' ! -name '*.so' ! -name '*.debug' ! -name '*.dbg' | head -1)
  [ -n "$exe" ] || { say_result "RESULT: FAIL fetch - no game file found in $dest"; return 1; }
  chmod +x "$exe"
  say_result "RESULT: PASS fetch - build from cloud run $id is ready. Play it with: tools/ai.sh play"
}

do_play() {
  local exe
  exe=$(find "$PROJECT/Builds/ci-linux" -maxdepth 3 -type f -name 'DuneGlider*' ! -name '*.so' ! -name '*.debug' ! -name '*.dbg' 2>/dev/null | head -1)
  [ -n "$exe" ] || { say_result "RESULT: FAIL play - no build yet. First run: tools/ai.sh fetch-linux"; return 1; }
  chmod +x "$exe"
  echo "Starting $exe (close the game window to stop)"
  "$exe" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$PROJECT/Logs/play.log"
}

# ---------------------------------------------------------------- main

cmd="${1:-}"
case "$cmd" in
  bootstrap)    do_bootstrap ;;
  cloud)        do_cloud ;;
  cloud-status) do_cloud_status ;;
  fetch-linux)  do_fetch_linux ;;
  play)         do_play ;;
  check)        do_method "DuneTools.Ci.Ping" "check" "\[DuneTools\] COMPILE OK" ;;
  test)         do_test ;;
  rebuild)      do_method "DuneTools.RebuildAll.Run" "rebuild" "REBUILD ALL OK" ;;
  method)
    [ -n "${2:-}" ] || { echo "Usage: tools/ai.sh method Namespace.Class.Method"; exit 2; }
    do_method "$2" "method-$(echo "$2" | awk -F. '{print $NF}')" "\[DuneTools\].* OK" ;;
  bg)
    shift
    [ -n "${1:-}" ] || { echo "Usage: tools/ai.sh bg bootstrap|cloud|cloud-status|check|test|rebuild"; exit 2; }
    echo "RUNNING bg $* since $(date '+%H:%M:%S')" > "$RESULT_FILE"
    nohup "$SELF" "$@" > "Logs/ai-bg-output.txt" 2>&1 &
    echo "Started in background. Wait ~60 s, then run: tools/ai.sh status   (repeat until it is not RUNNING)" ;;
  status)       cat "$RESULT_FILE" 2>/dev/null || echo "No result yet." ;;
  *)            sed -n '2,23p' "$SELF"; exit 2 ;;
esac
