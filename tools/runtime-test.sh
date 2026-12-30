#!/usr/bin/env bash
# T85: runs a Linux build through the story bot (-playtest), the reload bot (-savetest) and the restart
# stages (-restarttest 1-5, one program start each) on a virtual screen.
# Use: tools/runtime-test.sh <folder with the build> <folder for the results>. Fails if either run fails.
set -u
build="$1"; out="$(mkdir -p "$2" && cd "$2" && pwd)"
data="$(find "$build" -maxdepth 3 -type d -name '*_Data' | head -n 1)"
[ -n "$data" ] || { echo "No Unity build found in $build"; exit 1; }
exe="${data%_Data}"; [ -f "$exe" ] || exe="$exe.x86_64"
[ -f "$exe" ] || { echo "No program next to $data"; exit 1; }
chmod +x "$exe"

status=0
# run <result folder name> <time limit> <bot arguments...>. The report decides, so a planned kill still passes.
run() {
  local name="$1" limit="$2"; shift 2
  mkdir -p "$out/$name"
  timeout "$limit" xvfb-run -a -s "-screen 0 1280x720x24" "$exe" -force-glcore \
    -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
    "$@" -playtest-out "$out/$name" -logFile "$out/$name/player.log"
  echo "== $name: exit code $? =="
  if [ -f "$out/$name/report.txt" ]; then
    cat "$out/$name/report.txt"
    grep -q "^PLAYTEST RESULT: PASS" "$out/$name/report.txt" || status=1
  else
    echo "No report (crash or time limit). Results so far:"; cat "$out/$name/progress.txt" 2>/dev/null
    status=1
  fi
}

run playtest 50m -playtest
run savetest 20m -savetest
for stage in 1 2 3 4 5; do run "restart$stage" 12m -restarttest "$stage"; done
exit $status
