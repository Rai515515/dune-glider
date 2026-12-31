#!/usr/bin/env bash
# T85: runs a Linux build through the story bot (-playtest), the reload bot (-savetest) and the restart
# stages (-restarttest 1-5, one program start each) on a virtual screen.
# Use: tools/runtime-test.sh <build folder> <results folder> [playtest|savetest|restart|accept|clip ...]. Fails if any run fails.
# On GitHub each report is also posted as a note on the run, so it can be read without downloading the files.
set -u
build="$1"; out="$(mkdir -p "$2" && cd "$2" && pwd)"; shift 2
data="$(find "$build" -maxdepth 3 -type d -name '*_Data' | head -n 1)"
[ -n "$data" ] || { echo "No Unity build found in $build"; exit 1; }
exe="${data%_Data}"; [ -f "$exe" ] || exe="$exe.x86_64"
[ -f "$exe" ] || { echo "No program next to $data"; exit 1; }
chmod +x "$exe"

status=0
# note <name> <notice|error> <file>: the file's text as annotations (GitHub wants new lines as %0A, and cuts
# one message at about 4000 characters, so long files are posted in parts).
note() {
  [ -n "${GITHUB_ACTIONS:-}" ] && [ -s "$3" ] || return 0
  local parts part n=0
  parts="$(mktemp -d)"
  sed 's/\r//g' "$3" | split -C 3000 - "$parts/p"
  for part in "$parts"/p*; do
    n=$((n + 1)); [ "$n" -le 6 ] || break
    echo "::$2 title=$1 $n::$(sed 's/%/%25/g' "$part" | awk '{printf "%s%%0A", $0}')"
  done
  rm -rf "$parts"
}

# run <result folder name> <time limit> <bot arguments...>. The report decides, so a planned kill still passes.
run() {
  local name="$1" limit="$2"; shift 2
  mkdir -p "$out/$name"
  timeout "$limit" xvfb-run -a -s "-screen 0 1280x720x24" "$exe" -force-glcore \
    -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
    "$@" -playtest-out "$out/$name" -logFile "$out/$name/player.log"
  local code=$?
  echo "== $name: exit code $code =="
  # A passing report is not enough: the program must also end cleanly. 137 = the planned kill in a restart stage.
  if [ "$code" != 0 ] && ! { [[ "$name" == restart* ]] && [ "$code" = 137 ]; }; then
    status=1
    [ -n "${GITHUB_ACTIONS:-}" ] && echo "::error title=$name::unexpected exit code $code"
  fi
  if [ -f "$out/$name/report.txt" ]; then
    cat "$out/$name/report.txt"
    grep -q "^PLAYTEST RESULT: PASS" "$out/$name/report.txt" || status=1
  else
    echo "No report (crash or time limit). Results so far:"; cat "$out/$name/progress.txt" 2>/dev/null
    status=1
  fi
  local result="$out/$name/report.txt"
  [ -f "$result" ] || result="$out/$name/progress.txt"
  note "$name report" notice "$result"
  grep -A6 -E "Exception|^Crash" "$out/$name/player.log" 2>/dev/null | head -n 60 > "$out/$name/errors.txt"
  note "$name errors" error "$out/$name/errors.txt"
}

# P4: the same stretch filmed without and with the new feel, then put side by side.
film() {
  run clip 40m -clip
  command -v ffmpeg >/dev/null || sudo apt-get install -y -q ffmpeg >/dev/null || return 0
  local n
  for n in before after; do
    ffmpeg -loglevel error -y -framerate 15 -i "$out/clip/frames_$n/%04d.jpg" -pix_fmt yuv420p "$out/clip/$n.mp4" &&
      rm -rf "$out/clip/frames_$n"
  done
  ffmpeg -loglevel error -y -i "$out/clip/before.mp4" -i "$out/clip/after.mp4" \
    -filter_complex "[0:v]scale=640:-2[a];[1:v]scale=640:-2[b];[a][b]hstack" -pix_fmt yuv420p "$out/clip/before_after.mp4" || true
}

for set in "${@:-playtest savetest restart}"; do
  for what in $set; do
    case "$what" in
      playtest) run playtest 50m -playtest ;;
      savetest) run savetest 20m -savetest ;;
      accept) run accept 105m -accept; film ;;
      clip) film ;;
      restart) for stage in 1 2 3 4 5; do run "restart$stage" 12m -restarttest "$stage"; done ;;
    esac
  done
done
exit $status
