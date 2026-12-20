#!/usr/bin/env bash
# T40: run the fetched Linux build with -phototour (13 fixed 1600x900 photos + report.txt).
# Usage: tools/phototour.sh
set -u
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
EXE="$(find "$ROOT/Builds/ci-linux" -maxdepth 3 -type f -name 'DuneGlider*' ! -name '*.so' ! -name '*.debug' ! -name '*.dbg' 2>/dev/null | head -1)"
if [ -z "$EXE" ]; then
  echo "RESULT: FAIL phototour - no Linux build. Run: tools/ai.sh fetch-linux"
  exit 1
fi
chmod +x "$EXE"
mkdir -p "$ROOT/Logs"
LOG="$ROOT/Logs/phototour.log"
rm -f "$LOG"
echo "Starting photo tour: $EXE"
echo "Log: $LOG"
if [ -z "${DISPLAY:-}" ] && command -v xvfb-run >/dev/null 2>&1; then
  timeout 240 xvfb-run -a -s "-screen 0 1280x720x24" "$EXE" \
    -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$LOG" -phototour
else
  timeout 240 "$EXE" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
    -logFile "$LOG" -phototour
fi
CODE=$?
DIR="$ROOT/Builds/phototour"
COUNT=$(find "$DIR" -maxdepth 1 -type f -name '*.png' 2>/dev/null | wc -l)
if [ "$CODE" -eq 0 ] && [ -f "$DIR/report.txt" ] && [ "$COUNT" -ge 12 ]; then
  echo "RESULT: PASS phototour - $COUNT PNGs + report.txt in $DIR"
  ls -1 "$DIR"
  exit 0
fi
echo "RESULT: FAIL phototour - exit=$CODE, pngs=$COUNT"
echo "Log tail:"
tail -30 "$LOG" 2>/dev/null
exit 1
