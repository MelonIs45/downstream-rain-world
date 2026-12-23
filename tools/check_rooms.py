"""Checks that Rained drew the same tiles the game will load, and that every room is reachable and correctly connected.
Usage: check_rooms.py <work folder used by build_rooms.sh>"""
import glob, os, re, struct, sys
from collections import deque

root = os.path.join(os.path.dirname(__file__), "..", "mod", "world")
work, problems, rooms = sys.argv[1], [], {}

def load(path):
    lines = open(path, encoding="utf-8").read().replace("\r\n", "\n").replace("\r", "\n").split("\n")
    size = next(l for l in lines if re.match(r"^\d+\*\d+", l))
    width, height = map(int, size.split("|")[0].split("*"))
    tiles = [t.split(",") for t in max(lines, key=lambda l: l.count("|")).strip().rstrip("|").split("|")]
    return width, height, tiles

def simple(tile): return tile[0], frozenset(a for a in tile[1:] if a != "6")

files = [f for f in glob.glob(root + "/*/*.txt") if re.search(r"(dgut|dwwl|walltest)", os.path.basename(f)) and re.search(r"rooms|gates", os.path.dirname(f)) and "_settings" not in f]
for path in files:
    name = os.path.basename(path)[:-4]
    width, height, tiles = load(path)
    if len(tiles) != width * height: problems.append(f"{name}: {len(tiles)} tiles, not {width * height}")
    at = lambda x, y: tiles[x * height + height - 1 - y] if 0 <= x < width and 0 <= y < height else ["1"]

    rendered = os.path.join(work, name + ".rendered.txt")
    if not os.path.exists(rendered): problems.append(f"{name}: not rendered")
    else:
        w, h, drawn = load(rendered)
        differ = [(i // height, height - 1 - i % height, a, b) for i, (a, b) in enumerate(zip(tiles, drawn)) if simple(a) != simple(b)]
        if (w, h) != (width, height) or differ: problems.append(f"{name}: picture differs in {len(differ)} tiles, first {differ[:3]}")

    cameras = open(path).read().replace("\r", "").split("\n")[3].split("|")
    for i in range(len(cameras)):
        picture = path[:-4] + f"_{i + 1}.png"
        if not os.path.exists(picture) or struct.unpack(">II", open(picture, "rb").read(24)[16:]) != (1400, 800): problems.append(f"{name}: screen {i + 1} is missing or the wrong size")

    # Slopes need solid ground on one side and above or below, or the game calls them broken.
    for x in range(width):
        for y in range(height):
            if at(x, y)[0] == "2" and not ((at(x-1, y)[0] == "1" or at(x+1, y)[0] == "1") and (at(x, y-1)[0] == "1" or at(x, y+1)[0] == "1")):
                problems.append(f"{name}: broken slope at {x},{y}")

    mouths = [(x, y) for x in range(width) for y in range(height) if at(x, y)[0] == "4"]
    ends = {}
    for m in mouths:
        here, seen = m, {m}
        while True:
            step = [(here[0]+dx, here[1]+dy) for dx, dy in ((1,0),(-1,0),(0,1),(0,-1))]
            step = [s for s in step if s not in seen and "3" in at(*s)[1:]]
            if len(step) != 1: break
            here = step[0]; seen.add(here)
        ends[m] = here
        openings = [(m[0]+dx, m[1]+dy) for dx, dy in ((1,0),(-1,0),(0,1),(0,-1)) if at(m[0]+dx, m[1]+dy)[0] != "1"]
        if len(openings) != 1: problems.append(f"{name}: pipe at {m} has {len(openings)} open sides")
    # Everything open should be one connected space.
    seen, queue = set(), deque([mouths[0]])
    while queue:
        x, y = queue.popleft()
        if (x, y) in seen: continue
        seen.add((x, y))
        for s in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
            if 0 <= s[0] < width and 0 <= s[1] < height and at(*s)[0] != "1": queue.append(s)
    for m in mouths:
        if m not in seen: problems.append(f"{name}: pipe at {m} can't be reached")
    settings = open(path[:-4] + "_settings.txt").read()
    for kind, px, py in re.findall(r"(\w+)><([\d.]+)><([\d.]+)><", settings.split("PlacedObjects:")[1].split("\n")[0]):
        x, y = int(float(px)) // 20, int(float(py)) // 20
        if kind != "DownstreamUpdraft" and (at(x, y)[0] == "1" or (x, y) not in seen): problems.append(f"{name}: {kind} at {x},{y} is stuck")
        if kind.startswith("DownstreamS") or kind.startswith("DownstreamT") or kind == "DownstreamBeacon":
            if at(x, y-1)[0] not in "12": problems.append(f"{name}: {kind} at {x},{y} is floating")
        if kind == "DangleFruit" and not any(at(x, y+i)[0] != "0" for i in range(1, 30)): problems.append(f"{name}: fruit at {x},{y} hangs from nothing")
    # The game drops a new player at this tile. It must be open, with ground somewhere below.
    if name in ("dgut_a01", "dwwl_t01") and (at(15, 25)[0] != "0" or (15, 25) not in seen): problems.append(f"{name}: a new player would start inside a wall")
    order = lambda kind: sorted((e for e in ends.values() if kind in at(*e)[1:]), key=lambda e: (-e[1], e[0]))
    rooms[name.upper()] = {"exits": len(order("4")), "dens": len(order("5")), "all": len(ends)}

links = {}
for region in ("dgut", "dwwl"):
    text = open(f"{root}/{region}/world_{region}.txt").read()
    for line in re.search(r"ROOMS\n(.*?)\nEND ROOMS", text, re.S).group(1).split("\n"):
        name, exits = [p.strip() for p in line.split(" : ")][:2]
        exits = exits.split(", ")
        if len(exits) != rooms[name]["exits"]: problems.append(f"{name}: {len(exits)} connections for {rooms[name]['exits']} exits")
        links[(region, name)] = exits
    for name, spawner in re.findall(r"\)(\w+) : (\d+)-", text):
        if name == "OFFSCREEN": continue
        first = rooms[name]["exits"]
        if not first <= int(spawner) < first + rooms[name]["dens"]: problems.append(f"{name}: creature in node {spawner}, which isn't a den")
for (region, name), exits in links.items():
    for other in exits:
        if other != "DISCONNECTED" and name not in links.get((region, other), []): problems.append(f"{name} leads to {other}, but not back")

print(f"{len(files)} rooms checked, {len(problems)} problems")
for p in problems: print(" ", p)
sys.exit(bool(problems))
