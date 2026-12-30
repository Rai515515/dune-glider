#!/usr/bin/env bash
# T85: runs a Linux build through the story bot (-playtest) and the save/reload bot (-savetest) on a virtual screen.
# Use: tools/runtime-test.sh <folder with the build> <folder for the results>. Fails if either run fails.
set -u
build="$1"; out="$(mkdir -p "$2" && cd "$2" && pwd)"
data="$(find "$build" -maxdepth 3 -type d -name '*_Data' | head -n 1)"
[ -n "$data" ] || { echo "No Unity build found in $build"; exit 1; }
exe="${data%_Data}"; [ -f "$exe" ] || exe="$exe.x86_64"
[ -f "$exe" ] || { echo "No program next to $data"; exit 1; }
chmod +x "$exe"

status=0
for mode in playtest savetest; do
  limit=50m; [ "$mode" = savetest ] && limit=20m
  mkdir -p "$out/$mode"
  timeout "$limit" xvfb-run -a -s "-screen 0 1280x720x24" "$exe" -force-glcore \
    -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
    "-$mode" -playtest-out "$out/$mode" -logFile "$out/$mode/player.log"
  code=$?
  echo "== $mode: exit code $code =="
  if [ -f "$out/$mode/report.txt" ]; then cat "$out/$mode/report.txt"
  else echo "No report (crash or time limit). Results so far:"; cat "$out/$mode/progress.txt" 2>/dev/null; fi
  [ "$code" -eq 0 ] || status=1
done
exit $status
