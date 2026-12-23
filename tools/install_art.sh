#!/usr/bin/env bash
# T56: copies checked Duet art packs into Assets/Art/ArtV3 (never .blend files), then lists the
# files named under "DELETE OLD FILES" in the packs' NOTES.md and asks before removing any.
# Usage: tools/install_art.sh <ready folder> [pack name ...]   (no pack names = every pack)
set -u
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
ART="$ROOT/Assets/Art/ArtV3"
READY="${1:-}"
if [ -z "$READY" ] || [ ! -d "$READY" ]; then
  echo "RESULT: FAIL install - give the folder of unzipped packs: tools/install_art.sh <ready folder> [pack ...]"
  exit 2
fi
shift
if [ "$#" -gt 0 ]; then PACKS=("$@"); else
  PACKS=(); for d in "$READY"/*/; do PACKS+=("$(basename "$d")"); done
fi

copied=0
notes=()
for pack in "${PACKS[@]}"; do
  src="$READY/$pack"
  if [ ! -d "$src" ]; then echo "RESULT: FAIL install - no pack folder: $src"; exit 2; fi
  # Phase packs start at Assets/Art/ArtV3/, fix packs start at the model folder.
  [ -d "$src/Assets/Art/ArtV3" ] && src="$src/Assets/Art/ArtV3"
  while IFS= read -r -d '' file; do
    rel="${file#"$src"/}"
    case "$rel" in *.blend|*.blend1) continue ;; esac
    mkdir -p "$ART/$(dirname "$rel")"
    cp "$file" "$ART/$rel" || { echo "RESULT: FAIL install - could not copy $rel"; exit 1; }
    echo "copied $rel"
    copied=$((copied + 1))
    [ "$(basename "$rel")" = "NOTES.md" ] && notes+=("$file")
  done < <(find "$src" -type f -print0 | sort -z)
done

# "DELETE OLD FILES: dir/a.png, b.png" - a name without a folder is in the same folder as the one before.
doomed=()
for note in "${notes[@]:-}"; do
  [ -n "$note" ] || continue
  while IFS= read -r line; do
    dir=""
    for name in $(printf '%s' "${line#*DELETE OLD FILES}" | grep -oE '[A-Za-z0-9_./*-]+\.(png|jpg|fbx|mat)'); do
      case "$name" in */*) dir="$(dirname "$name")" ;; *) name="$dir/$name" ;; esac
      case "$name" in *..*|/*) continue ;; esac
      for hit in "$ART"/$name; do [ -f "$hit" ] && doomed+=("$hit"); done
    done
  done < <(grep "DELETE OLD FILES" "$note")
done

if [ "${#doomed[@]}" -eq 0 ]; then
  echo "RESULT: PASS install - $copied files copied, nothing to delete"
  exit 0
fi
echo
echo "The packs ask to DELETE these old files:"
printf '  %s\n' "${doomed[@]#"$ROOT"/}"
answer=""
if [ -t 0 ]; then read -r -p "Remove them (and their .meta files)? [y/N] " answer; fi
if [ "$answer" != "y" ] && [ "$answer" != "Y" ]; then
  echo "RESULT: PASS install - $copied files copied, ${#doomed[@]} old files KEPT (run in a terminal and answer y to remove)"
  exit 0
fi
for file in "${doomed[@]}"; do
  for f in "$file" "$file.meta"; do
    [ -f "$f" ] || continue
    if git -C "$ROOT" ls-files --error-unmatch "${f#"$ROOT"/}" >/dev/null 2>&1; then
      git -C "$ROOT" rm -q "${f#"$ROOT"/}"
    else
      rm "$f"
    fi
  done
done
echo "RESULT: PASS install - $copied files copied, ${#doomed[@]} old files removed"
