#!/usr/bin/env bash
# Rebuilds the mod's rooms: layouts, world files and maps with RoomBuilder, then the pictures with Rained.
# Usage: tools/build_rooms.sh <Rained folder> <work folder> [room ...]     (no rooms means all of them)
set -euo pipefail
cd "$(dirname "$0")/.."
rained="$1"; work="$(cygpath -m "$2")"; shift 2

dotnet build tools/RoomBuilder -v quiet -nologo
mkdir -p "$work/scene" "$work/levels"
tools/RoomBuilder/bin/Debug/net48/RoomBuilder.exe mod "$work/scene" > "$work/rooms.txt"
[ $# -gt 0 ] || set -- $(cut -d: -f1 "$work/rooms.txt")

"$rained/Rained.Console.exe" --no-autoloads --script "$(cygpath -m "$PWD/tools/rained/build_levels.lua")" \
    --param from="$work/scene" --param to="$work/levels" --param rooms="$(IFS=,; echo "$*")"
levels=()
for room in "$@"; do
    # Rained reports success even when it fails, so look for what it should have made.
    [ "$work/levels/$room.txt" -nt "$work/rooms.txt" ] || { echo "No level was built for $room" >&2; exit 1; }
    # Rained's scripts can't set the sunlight, so put it in the finished level. The angle is the one most of the game's rooms are near.
    sed -i 's/#lightAngle: 180/#lightAngle: 150/; s/#flatness: 1\b/#flatness: 8/' "$work/levels/$room.txt"
    cp "$work/scene/$room.light.png" "$work/levels/$room.png"
    levels+=("$work/levels/$room.txt")
done
"$rained/Rained.Console.exe" --no-autoloads --threads ${THREADS:-6} --render "${levels[@]}" > "$work/render.txt" 2>&1 || true
# One room ends with "Render finished", several with a count.
grep -q "^0 failed\|^Render finished" "$work/render.txt" || { tail -20 "$work/render.txt" >&2; exit 1; }

# Only the pictures are used. The tiles come from RoomBuilder, and check_rooms.py makes sure the two agree.
for room in "$@"; do
    case "$room" in gate_*) folder=mod/world/gates ;; *) folder="mod/world/${room%%_*}-rooms" ;; esac
    # A room can have ten screens or more. Clear the old ones first, in case it has fewer now.
    for screen in "$folder/$room"_*.png; do [[ "$screen" =~ _[0-9]+\.png$ ]] && rm -f "$screen"; done
    for screen in "$rained/Data/Levels/$room"_*.png; do
        number="${screen##*_}"
        [[ "$screen" -nt "$work/rooms.txt" && "${number%.png}" =~ ^[0-9]+$ ]] && cp "$screen" "$folder/"
    done
    cp "$rained/Data/Levels/$room.txt" "$work/$room.rendered.txt"
done
# Rust and growth on the sides of the poles, which Rained can only put on by eating into them.
python tools/weather_poles.py "$@"
echo "Rendered: $*"
