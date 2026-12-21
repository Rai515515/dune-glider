#!/usr/bin/env bash
# T40/T43: run the fetched Linux build with -phototour: 13 fixed photos + 5 material shots (tex_A..E)
# + 36 sequence frames (54 PNGs at 1600x900) + report.txt; exits FAIL if a sequence is frozen
# (frame 1 vs frame 4: mean difference + share of changed pixels).
# The game log goes to the usual Linux player log: ~/.config/unity3d/<company>/<product>/Player.log
# Usage: tools/phototour.sh
set -u
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
EXE="$(find "$ROOT/Builds/ci-linux" -maxdepth 1 -type f -name 'DuneGlider.x86_64' 2>/dev/null | head -1)"
if [ -z "$EXE" ]; then
  echo "RESULT: FAIL phototour - no Linux build. Run: tools/ai.sh fetch-linux"
  exit 1
fi
chmod +x "$EXE"
mkdir -p "$ROOT/Logs"
OUTLOG="$ROOT/Logs/phototour-stdout.log"
DIR="$ROOT/Builds/phototour"
mkdir -p "$DIR"
rm -f "$OUTLOG" "$DIR"/*.png "$DIR"/report.txt
echo "Starting photo tour: $EXE"
if [ -z "${DISPLAY:-}" ] && command -v xvfb-run >/dev/null 2>&1; then
  timeout 240 xvfb-run -a -s "-screen 0 1280x720x24" "$EXE" \
    -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -phototour > "$OUTLOG" 2>&1
else
  timeout 240 "$EXE" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
    -phototour > "$OUTLOG" 2>&1
fi
CODE=$?
PLAYER_LOG="$(find "$HOME/.config/unity3d" -maxdepth 3 -type f -name 'Player.log' -printf '%T@ %p\n' 2>/dev/null | sort -nr | head -1 | cut -d' ' -f2-)"
if [ -n "$PLAYER_LOG" ]; then echo "Player log: $PLAYER_LOG"; fi
COUNT=$(find "$DIR" -maxdepth 1 -type f -name '*.png' 2>/dev/null | wc -l)
if [ "$CODE" -eq 0 ] && [ -f "$DIR/report.txt" ] && [ "$COUNT" -ge 54 ]; then
  echo "RESULT: PASS phototour - $COUNT PNGs + report.txt in $DIR"
  ls -1 "$DIR"
  exit 0
fi
echo "RESULT: FAIL phototour - exit=$CODE, pngs=$COUNT"
echo "Stdout tail:"
tail -20 "$OUTLOG" 2>/dev/null
if [ -n "$PLAYER_LOG" ]; then echo "Player log tail:"; tail -30 "$PLAYER_LOG" 2>/dev/null; fi
exit 1
