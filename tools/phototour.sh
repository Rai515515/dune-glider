#!/usr/bin/env bash
# T40/T43-T46: run the fetched Linux build with -phototour: 33 fixed photos (incl. material
# tex_A..E, T44 city, T45 light times and T46 surroundings) + 36 sequence frames (69 PNGs) + report.txt;
# exits FAIL if a sequence is frozen (frame 1 vs frame 4 inside the character screen crop:
# mean difference + changed pixels; a stopped-animator frozen baseline must be rejected).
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
# Always run on a private virtual display when possible: on the desktop an unfocused
# window can pause the player loop and freeze the tour mid-way.
if command -v xvfb-run >/dev/null 2>&1; then
  timeout 420 xvfb-run -a -s "-screen 0 1280x720x24" "$EXE" \
    -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -phototour > "$OUTLOG" 2>&1
else
  timeout 420 "$EXE" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
    -phototour > "$OUTLOG" 2>&1
fi
CODE=$?
PLAYER_LOG="$(find "$HOME/.config/unity3d" -maxdepth 3 -type f -name 'Player.log' -printf '%T@ %p\n' 2>/dev/null | sort -nr | head -1 | cut -d' ' -f2-)"
if [ -n "$PLAYER_LOG" ]; then echo "Player log: $PLAYER_LOG"; fi
COUNT=$(find "$DIR" -maxdepth 1 -type f -name '*.png' 2>/dev/null | wc -l)
if [ "$CODE" -eq 0 ] && [ -f "$DIR/report.txt" ] && [ "$COUNT" -ge 69 ]; then
  echo "RESULT: PASS phototour - $COUNT PNGs + report.txt in $DIR"
  ls -1 "$DIR"
  exit 0
fi
echo "RESULT: FAIL phototour - exit=$CODE, pngs=$COUNT"
echo "Stdout tail:"
tail -20 "$OUTLOG" 2>/dev/null
if [ -n "$PLAYER_LOG" ]; then echo "Player log tail:"; tail -30 "$PLAYER_LOG" 2>/dev/null; fi
exit 1
