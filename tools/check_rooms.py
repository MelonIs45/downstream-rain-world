"""Checks that Rained drew the same tiles the game will load, and that every room is reachable and correctly connected.
Usage: check_rooms.py <work folder used by build_rooms.sh> [region ...]     (no regions means all of them)"""
import glob, os, re, struct, sys
from collections import deque
from concurrent.futures import ProcessPoolExecutor

root = os.path.join(os.path.dirname(__file__), "..", "mod", "world")
work, problems, rooms = sys.argv[1], [], {}
regions = [r.lower() for r in sys.argv[2:]] or ["dewl", "dgut", "dmid", "drot", "dslu", "dwwl", "walltest"]

def load(path):
    lines = open(path, encoding="utf-8").read().replace("\r\n", "\n").replace("\r", "\n").split("\n")
    size = next(l for l in lines if re.match(r"^\d+\*\d+", l))
    width, height = map(int, size.split("|")[0].split("*"))
    tiles = [t.split(",") for t in max(lines, key=lambda l: l.count("|")).strip().rstrip("|").split("|")]
    return width, height, tiles

def simple(tile): return tile[0], frozenset(a for a in tile[1:] if a != "6")

files = [f for f in glob.glob(root + "/*/*.txt") if re.search("|".join(regions), os.path.basename(f)) and re.search(r"rooms|gates", os.path.dirname(f)) and "_settings" not in f]
def check(path):
    """Everything that can be checked in one room alone. Returns its name, what is wrong with it, and its pipes."""
    problems = []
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
    ends, heading = {}, {}
    for m in mouths:
        here, seen = m, {m}
        while True:
            step = [(here[0]+dx, here[1]+dy) for dx, dy in ((1,0),(-1,0),(0,1),(0,-1))]
            step = [s for s in step if s not in seen and "3" in at(*s)[1:]]
            if len(step) != 1: break
            here = step[0]; seen.add(here)
        ends[m] = here
        heading[here] = ((here[0] > m[0]) - (here[0] < m[0]), (here[1] > m[1]) - (here[1] < m[1]))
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
    # Could a slugcat get from every pipe to every other with no gear? Deliberately a poor jumper: 3 tiles up and 6 across.
    # The wall rooms are left out, because they are meant to need ropes or sails.
    if name.startswith(("dewl", "dgut", "dmid", "drot", "dslu")) and name != "dewl_a02":
        water = int(open(path).read().split("\n")[1].split("|")[1])
        free = lambda x, y: at(x, y)[0] not in "1"
        def holds(x, y):
            tile = at(x, y)
            if not free(x, y): return False
            tight = (not free(x-1, y) and not free(x+1, y)) or (not free(x, y-1) and not free(x, y+1))
            return tile[0] in "24" or "1" in tile[1:] or "2" in tile[1:] or not free(x, y-1) or at(x, y-1)[0] == "3" or y <= water or tight
        def moves(start):
            x0, y0 = start
            if y0 + 3 <= water:
                # Everything within reach is under water too, so swimming one tile at a time gets to all of it, and much sooner.
                for s in ((x0+1,y0),(x0-1,y0),(x0,y0+1),(x0,y0-1)):
                    if free(*s): yield s
                return
            seen_air, air = {start}, deque([start])
            while air:
                x, y = air.popleft()
                if (x, y) != start and holds(x, y): yield (x, y)
                for nx, ny in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
                    if (nx, ny) in seen_air or not free(nx, ny): continue
                    if ny > y0 + 3 or abs(nx - x0) > 6 + max(0, y0 - ny) // 2: continue
                    seen_air.add((nx, ny)); air.append((nx, ny))
        if not re.search(r"_s\d", name):
            # Pipes to other rooms open near the edge of the screen, so it is clear they lead off it.
            for m in mouths:
                if "4" in at(*ends[m])[1:] and min(m[0], width - 1 - m[0], m[1], height - 1 - m[1]) > 3: problems.append(f"{name}: the way out at {m} is more than 3 tiles from the edge")
            # Nobody should fall further than they can see. A screen is 68 by 38 tiles.
            climb = lambda x, y: "1" in at(x, y)[1:]
            # The great sluice can lower the water, and then the fall is longer.
            low = re.search(r"DownstreamSluiceWater><0><0><(-?\d+)~(-?\d+)", open(path[:-4] + "_settings.txt").read())
            lowest = min([water] + [int(l) for l in (low.groups() if low else ())])
            def fall(x, y):
                """How far down it is to anything that would stop a fall, crawlways included, or 0 if there is a pole to catch."""
                far = 0
                while free(x, y) and at(x, y)[0] not in "234" and y > lowest and (free(x-1, y) or free(x+1, y)):
                    if climb(x, y): return 0
                    y -= 1; far += 1
                return far
            hidden = set()
            for edge in range(38, height, 38):
                for x in range(width):
                    crawl = not free(x-1, edge) and not free(x+1, edge)
                    if free(x, edge) and free(x, edge-1) and at(x, edge)[0] != "3" and not crawl and fall(x, edge-1) > 6: hidden.add((x, edge))
            for edge in range(68, width, 68):
                for near, step in ((edge-1, 1), (edge, -1)):
                    for y in range(1, height):
                        if not free(near, y) or (free(near, y-1) and at(near, y-1)[0] != "3"): continue
                        for i in range(1, 6):
                            x = near + step * i
                            if not free(x, y): break
                            if fall(x, y) - 1 > 6: hidden.add((x, y))
            # A hole in the ground just past the side of a screen can't be seen from it, so people walk on without knowing it is there.
            for edge in range(68, width, 68):
                for x in range(edge - 5, edge + 5):
                    for y in range(2, height - 1):
                        if free(x, y) and free(x, y-1) and all(free(x+i, y+1) and not free(x+i, y) and not free(x+i, y-1) for i in (-1, 1)): problems.append(f"{name}: the hole at {x},{y} is just out of sight of the screen beside it")
            # Out on the open wall there is always a long way to fall.
            if hidden and name != "dewl_b01": problems.append(f"{name}: {len(hidden)} places to fall out of sight, such as {sorted(hidden)[:4]}")
        cache = {}
        def reach(m):
            done, queue = {m}, deque([m])
            while queue:
                spot = queue.popleft()
                if spot not in cache: cache[spot] = list(moves(spot))
                for s in cache[spot]:
                    if s not in done: done.add(s); queue.append(s)
            return done
        # Creatures mostly don't jump, so what they stand on or climb has to touch all the way from their hole to a pipe.
        for m in mouths:
            if "4" in at(*ends[m])[1:] or m[1] <= water or at(m[0], m[1]-1)[0] != "1": continue
            joined, queue = {m}, deque([m])
            while queue:
                x, y = queue.popleft()
                for dx in (-1, 0, 1):
                    for dy in (-1, 0, 1):
                        s = (x+dx, y+dy)
                        if s not in joined and holds(*s): joined.add(s); queue.append(s)
            if not any(o in joined for o in mouths if o != m and "4" in at(*ends[o])[1:]): problems.append(f"{name}: the creatures at {m} can't walk or climb to any pipe")
        ways = [m for m in mouths if "4" in at(*ends[m])[1:]]
        # The great sluice can leave some rooms drier or wetter, and there has to be a way through whichever it is.
        levels = re.search(r"DownstreamSluiceWater><0><0><(-?\d+)~(-?\d+)", open(path[:-4] + "_settings.txt").read())
        for water in [water] + sorted({int(l) for l in (levels.groups() if levels else ())} - {water}):
            cache.clear()
            depth = f" with water at {water}" if levels else ""
            for m in ways:
                got = reach(m)
                for other in ways:
                    if other not in got: problems.append(f"{name}: no way on foot from pipe {m} to pipe {other}{depth}")
            # Anywhere he can fall into, he should be able to climb out of. Follow the moves backwards from one pipe.
            everywhere, back = reach(ways[0]), {}
            for spot in everywhere:
                for s in cache[spot]: back.setdefault(s, []).append(spot)
            out, queue = {ways[0]}, deque([ways[0]])
            while queue:
                for s in back.get(queue.popleft(), []):
                    if s not in out: out.add(s); queue.append(s)
            trapped = sorted(everywhere - out)
            if trapped: problems.append(f"{name}: {len(trapped)} spots with no way out{depth}, such as {trapped[:4]}")
    # Every era has settings of its own, and the Heir's can hold more.
    placed, weak = set(), []
    for settings in glob.glob(path[:-4] + "_settings*.txt"):
        text = open(settings).read()
        placed.update(re.findall(r"(\w+)><([\d.]+)><([\d.]+)><", text.split("PlacedObjects:")[1].split("\n")[0]))
        # Rain can't kill anyone in the open at 0.5 or less, and the game's own rooms use 1.
        rain = float(re.search(r"RainIntensity: ([\d.]+)", text).group(1))
        if rain <= 0.5: weak.append(os.path.basename(settings)[len(name) + 9:-4] or "the Forebear's era")
    if weak: problems.append(f"{name}: the rain is too light to kill anyone in {', '.join(weak)}")
    for kind, px, py in sorted(placed):
        x, y = int(float(px)) // 20, int(float(py)) // 20
        if kind == "DownstreamScavengerPainting":
            if at(x, y)[0] != "1": problems.append(f"{name}: a painting at {x},{y} hangs in the air")
            continue
        if kind not in ("DownstreamUpdraft", "DownstreamSluiceWater", "DownstreamCold") and (at(x, y)[0] == "1" or (x, y) not in seen): problems.append(f"{name}: {kind} at {x},{y} is stuck")
        if kind.startswith("DownstreamS") or kind.startswith("DownstreamT") or kind in ("DownstreamBeacon", "DownstreamClingResin"):
            if at(x, y-1)[0] not in "12": problems.append(f"{name}: {kind} at {x},{y} is floating")
        if kind == "DownstreamHearth" and at(x, y-3)[0] not in "12": problems.append(f"{name}: the lantern at {x},{y} has nothing to stand on")
        if kind == "DangleFruit" and not any(at(x, y+i)[0] != "0" for i in range(1, 30)): problems.append(f"{name}: fruit at {x},{y} hangs from nothing")
    # The game drops a new player at this tile. It must be open, with ground somewhere below.
    if name in ("dgut_a01", "dwwl_t01", "dewl_t01") and (at(15, 25)[0] != "0" or (15, 25) not in seen): problems.append(f"{name}: a new player would start inside a wall")
    order = lambda kind: sorted((e for e in ends.values() if kind in at(*e)[1:]), key=lambda e: (-e[1], e[0]))
    return name.upper(), problems, {"exits": len(order("4")), "dens": len(order("5")), "all": len(ends), "headings": [heading[e] for e in order("4")], "ends": (width, height, order("4"), order("5"))}

if __name__ == "__main__":
    # Rooms don't depend on each other, so check several at once, but leave most of the computer free.
    with ProcessPoolExecutor(max(1, min(8, (os.cpu_count() or 2) // 2))) as pool:
        for name, found, pipes in pool.map(check, files):
            problems += found
            rooms[name] = pipes

    links, shelters = {}, set()
    for region in (r for r in regions if r != "walltest"):
        text = open(f"{root}/{region}/world_{region}.txt").read()
        for line in re.search(r"ROOMS\n(.*?)\nEND ROOMS", text, re.S).group(1).split("\n"):
            name, exits = [p.strip() for p in line.split(" : ")][:2]
            exits = exits.split(", ")
            if line.endswith(": SHELTER"): shelters.add(name)
            if len(exits) != rooms[name]["exits"]: problems.append(f"{name}: {len(exits)} connections for {rooms[name]['exits']} exits")
            links[(region, name)] = exits
        # A room that changes shape in one era has to keep its pipes, because the map and the creatures' dens are shared.
        for name, instead in re.findall(r" : REPLACEROOM : (\w+) : (\w+)", text):
            if rooms[name]["ends"] != rooms[instead]["ends"]: problems.append(f"{instead}: its size or pipes differ from {name}")
        for name, spawner in re.findall(r"\)(\w+) : (\d+)-", text):
            if name == "OFFSCREEN": continue
            first = rooms[name]["exits"]
            if not first <= int(spawner) < first + rooms[name]["dens"]: problems.append(f"{name}: creature in node {spawner}, which isn't a den")
    # The game's list of gates says which karma is for which side, and the map has to be told when the region named first is on the right.
    locks = dict(re.findall(r"\[ADD\](\w+) : (.*)", open(f"{root}/../modify/world/gates/locks.txt").read()))
    for (region, name), exits in links.items():
        if name.startswith("GATE_") and ((exits[0] == "DISCONNECTED") == (name.split("_")[1].lower() == region)) != ("SWAPMAPSYMBOL" in locks[name]):
            problems.append(f"{name}: the map would show the karma for the wrong side")
        for other in exits:
            if other != "DISCONNECTED" and name not in links.get((region, other), []): problems.append(f"{name} leads to {other}, but not back")
        # Go into a pipe heading right, and you should come out of the shelter's pipe heading right too.
        if name in shelters and name in links.get((region, exits[0]), []):
            towards = rooms[exits[0]]["headings"][links[(region, exits[0])].index(name)]
            if towards == rooms[name]["headings"][0]: problems.append(f"{name}: its door is on the wrong side for the pipe from {exits[0]}")

    print(f"{len(files)} rooms checked, {len(problems)} problems")
    for p in problems: print(" ", p)
    sys.exit(bool(problems))
