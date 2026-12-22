#!/usr/bin/env bash
# T48: run the fetched Linux build with -playtest. The bot walks the real game flow
# (home -> city -> guild job -> tent A -> worm warnings 1-4 -> death/respawn -> Rebel Leader
# -> ACT 1 COMPLETE), writes PASS/FAIL + timings + one screenshot per step and report.txt
# into Builds/playtest. Usage: tools/playtest.sh
set -u
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
EXE="$(find "$ROOT/Builds/ci-linux" -maxdepth 1 -type f -name 'DuneGlider.x86_64' 2>/dev/null | head -1)"
if [ -z "$EXE" ]; then
  echo "RESULT: FAIL playtest - no Linux build. Run: tools/ai.sh fetch-linux"
  exit 1
fi
chmod +x "$EXE"
mkdir -p "$ROOT/Logs"
OUTLOG="$ROOT/Logs/playtest-stdout.log"
DIR="$ROOT/Builds/playtest"
mkdir -p "$DIR"
rm -f "$OUTLOG" "$DIR"/*.png "$DIR"/report.txt
echo "Starting playtest bot: $EXE"
if command -v xvfb-run >/dev/null 2>&1; then
  timeout 540 xvfb-run -a -s "-screen 0 1280x720x24" "$EXE" \
    -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -playtest > "$OUTLOG" 2>&1
else
  timeout 540 "$EXE" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
    -playtest > "$OUTLOG" 2>&1
fi
CODE=$?
PLAYER_LOG="$(find "$HOME/.config/unity3d" -maxdepth 3 -type f -name 'Player.log' -printf '%T@ %p\n' 2>/dev/null | sort -nr | head -1 | cut -d' ' -f2-)"
echo "Player log: ${PLAYER_LOG:-none}"
if [ -f "$DIR/report.txt" ]; then cat "$DIR/report.txt"; fi
COUNT=$(find "$DIR" -maxdepth 1 -type f -name '*.png' 2>/dev/null | wc -l)
if [ "$CODE" -eq 0 ] && [ -f "$DIR/report.txt" ] && grep -q "PLAYTEST RESULT: PASS" "$DIR/report.txt"; then
  echo "RESULT: PASS playtest - $COUNT PNGs + report.txt in $DIR"
  exit 0
fi
echo "RESULT: FAIL playtest - exit=$CODE, pngs=$COUNT"
echo "Stdout tail:"
tail -20 "$OUTLOG" 2>/dev/null
if [ -n "$PLAYER_LOG" ]; then echo "Player log tail:"; tail -30 "$PLAYER_LOG" 2>/dev/null; fi
exit 1
