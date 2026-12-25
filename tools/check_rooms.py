"""Checks that Rained drew the same tiles the game will load, and that every room is reachable and correctly connected.
Usage: check_rooms.py <work folder used by build_rooms.sh> [region ...]     (no regions means all of them)"""
import glob, os, re, struct, sys
from collections import deque
from concurrent.futures import ProcessPoolExecutor

root = os.path.join(os.path.dirname(__file__), "..", "mod", "world")
work, problems, rooms = sys.argv[1], [], {}
regions = [r.lower() for r in sys.argv[2:]] or ["dcan", "dewl", "dgut", "dmid", "drot", "dslu", "dspr", "dwwl", "walltest"]

# On the open wall: rooms with a long way to fall, rooms that can only be climbed with gear, and the first ones built, which are checked by playing them. The pit in dmid_e01 is deep, but its rim is a shelf too wide to jump off without seeing down.
OPEN_WALLS = {"dmid_e01", "dcan_a02", "dcan_a04", "dcan_b01", "dcan_b02", "dcan_b04", "dcan_b05", "dcan_x01", "dcan_c01", "dcan_c02", "dcan_c03", "dcan_c04", "dcan_d01", "dcan_d02", "dcan_d03", "dcan_d04", "dcan_e02",
              "dspr_w01", "dspr_w04", "dspr_t01", "dspr_e01", "dspr_e04", "dspr_t02", "dewl_b01", "dewl_c01", "dewl_c05", "dewl_c06", "dewl_d01", "dewl_e02", "dwwl_c01", "dwwl_c05", "dwwl_c06", "dwwl_d01", "dwwl_d04"}
GEAR = {"dcan_e01", "dspr_w02", "dspr_w05", "dspr_e02", "dspr_e05", "dewl_c02", "dewl_d02", "dewl_e01", "dwwl_c02", "dwwl_d02", "dwwl_e01"}
# The last room is one long slow fall to the ending, on purpose. The Ending code sets how fast.
LAST = "drot_e01"
# Climbs only in the Heir's time, when the way across on foot has fallen. There has to be another way round.
LATER_GEAR = {"dewl_a02down"}
OLD_WALLS = {"dewl_a02", "dwwl_a01", "dwwl_b01"}

def load(path):
    lines = open(path, encoding="utf-8").read().replace("\r\n", "\n").replace("\r", "\n").split("\n")
    size = next(l for l in lines if re.match(r"^\d+\*\d+", l))
    width, height = map(int, size.split("|")[0].split("*"))
    tiles = [t.split(",") for t in max(lines, key=lambda l: l.count("|")).strip().rstrip("|").split("|")]
    return width, height, tiles

def simple(tile): return tile[0], frozenset(a for a in tile[1:] if a not in ("6", "8"))

files = [f for f in glob.glob(root + "/*/*.txt") if re.search("|".join(regions), os.path.basename(f)) and re.search(r"rooms|gates", os.path.dirname(f)) and "_settings" not in f]
def check(path):
    """Everything that can be checked in one room alone. Returns its name, what is wrong with it, and its pipes."""
    problems = []
    name = os.path.basename(path)[:-4]
    width, height, tiles = load(path)
    if len(tiles) != width * height: problems.append(f"{name}: {len(tiles)} tiles, not {width * height}")
    at = lambda x, y: tiles[x * height + height - 1 - y] if 0 <= x < width and 0 <= y < height else ["1"]

    # A floor level with the join between two rows of screens leaves whoever stands on it half out of the picture.
    header = open(path, encoding="utf8").read().replace("\r\n", "\n").split("\n")[3]
    bottoms = sorted({height * 20 - 800 - float(camera.split(",")[1]) for camera in header.split("|")})[1:]
    for feet in {int(bottom // 20) for bottom in bottoms if bottom % 20 == 0}:
        level = "".join("x" if at(x, feet - 1)[0] in ("1", "3") and at(x, feet)[0] not in ("1", "2") and at(x, feet + 1)[0] not in ("1", "2") else " " for x in range(1, width - 1))
        for run in re.finditer("x{3,}", level): problems.append(f"{name}: the floor at x={run.start() + 1} to {run.end()}, y={feet - 1} is level with the join between two screens")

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
    # Could a slugcat get from every pipe to every other with no gear? Deliberately a poor jumper: 3 tiles up or 6 across, and less of one with the other.
    # The climbs are meant to need ropes or sails, so there he has as many of both as he likes. The oldest wall rooms are left out.
    before = name.removesuffix("down")
    climb_room = before in GEAR or name in LATER_GEAR
    if name.startswith(("dcan", "dewl", "dgut", "dmid", "drot", "dslu", "dspr", "dwwl")) and name not in OLD_WALLS:
        water = int(open(path).read().split("\n")[1].split("|")[1])
        free = lambda x, y: at(x, y)[0] not in "1"
        # Touching a live coil kills: the top and bottom of a wide one, or the sides of a tall one.
        flat, upright = set(), set()
        for l, b, w, h in re.findall(r"ZapCoil><([\d.]+)><([\d.]+)><(\d+)~(\d+)", open(path[:-4] + "_settings.txt").read()):
            xs, ys = range(int(float(l)) // 20, (int(float(l)) + int(w)) // 20 + 1), range(int(float(b)) // 20, (int(float(b)) + int(h)) // 20 + 1)
            (flat if len(xs) > len(ys) else upright).update((x, y) for x in xs for y in ys)
        def holds(x, y):
            if (x, y-1) in flat or (x-1, y) in upright or (x+1, y) in upright: return False
            tile = at(x, y)
            if not free(x, y): return False
            tight = (not free(x-1, y) and not free(x+1, y)) or (not free(x, y-1) and not free(x, y+1))
            # Below the bottom of the room there is nothing to stand on.
            return tile[0] == "4" or "1" in tile[1:] or "2" in tile[1:] or (y > 0 and not free(x, y-1)) or at(x, y-1)[0] == "3" or y <= water or tight
        def moves(start):
            """Where he can get to in one go. A spot with a third number is a wall he has jumped at, on his left (-1) or his right (1)."""
            x0, y0 = start[:2]
            wall = start[2] if len(start) == 3 else 0
            if y0 + 3 <= water:
                # Everything within reach is under water too, so swimming one tile at a time gets to all of it, and much sooner.
                for s in ((x0+1,y0),(x0-1,y0),(x0,y0+1),(x0,y0-1)):
                    if free(*s): yield s
                return
            # From the side of a pole he jumps lower and less far than from the ground or from the tip of one.
            pole = not wall and "1" in at(x0, y0)[1:] and free(x0, y0-1) and at(x0, y0-1)[0] != "3" and "1" in at(x0, y0+1)[1:]
            seen_air, air = {(x0, y0)}, deque([(x0, y0)])
            while air:
                x, y = air.popleft()
                if (x, y) != (x0, y0) and holds(x, y): yield (x, y)
                # A wall jump only goes away from the wall, and gains less. So he can go up between two walls, but not up one. And he has to have been going towards the wall to touch it.
                for side in (1, -1):
                    if side != wall and side * (x - x0) >= 0 and not free(x + side, y) and (x + side, y) not in upright: yield (x, y, side)
                for nx, ny in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
                    if (nx, ny) in seen_air or not free(nx, ny): continue
                    # The higher he has to land, the less far he gets. Once off a wall he can't curl back over a lip above it.
                    if ny > y0 + (2 if wall or pole else 3) or abs(nx - x0) > ({2: 3, 1: 4}.get(ny - y0, 5) if pole else {3: 4, 2: 5}.get(ny - y0, 6)) + max(0, y0 - ny) // 2 or (nx - x) * wall > 0: continue
                    seen_air.add((nx, ny)); air.append((nx, ny))
            if climb_room and not wall: yield from climbs(x0, y0)
        drafts = [(int(float(l)) // 20, int(float(b)) // 20, (int(float(l)) + int(w)) // 20, (int(float(b)) + int(h)) // 20)
                  for l, b, w, h in re.findall(r"DownstreamUpdraft><([\d.]+)><([\d.]+)><(\d+)~(\d+)", open(path[:-4] + "_settings.txt").read())] if climb_room else []
        def climbs(x0, y0):
            """Where a rope or a sail could take him from here."""
            if free(x0, y0-1): return
            # A rope thrown straight up has to bite something within 38 tiles. He can step off it 3 tiles to either side.
            top = y0
            while top < height and free(x0, top): top += 1
            if top < height and top - y0 <= 38:
                for y in range(y0, top):
                    for side in (1, -1):
                        for i in range(1, 4):
                            if not free(x0 + side * i, y): break
                            if holds(x0 + side * i, y): yield (x0 + side * i, y)
            # A sail falls 1 tile for every 2 across, and an updraft it passes through carries it to the top of that one.
            starts, used = [(x0, y0 + 2)], set()
            while starts:
                sx, sy = starts.pop()
                air, seen_glide = deque([(sx, sy)]), {(sx, sy)}
                while air:
                    x, y = air.popleft()
                    if holds(x, y): yield (x, y)
                    for i, (l, b, r, t) in enumerate(drafts):
                        if i not in used and l <= x <= r and b <= y <= t: used.add(i); starts.append(((l + r) // 2, t))
                    for nx, ny in ((x+1,y),(x-1,y),(x,y-1)):
                        if (nx, ny) in seen_glide or not free(nx, ny) or abs(nx - sx) > 2 * (sy - ny) + 3: continue
                        seen_glide.add((nx, ny)); air.append((nx, ny))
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
            # Where screens overlap, as the game's own do, there are always 8 tiles in view past the place it moves on. So only the side of a screen with no overlap matters.
            across = sorted({int(c.split(",")[0]) for c in cameras if c})
            edges = [68 * i for i in range(1, width // 68)] if any(b - a > 1200 for a, b in zip(across, across[1:])) else []
            hidden = set()
            for edge in range(38, height, 38):
                for x in range(width):
                    crawl = not free(x-1, edge) and not free(x+1, edge)
                    if free(x, edge) and free(x, edge-1) and at(x, edge)[0] != "3" and not crawl and fall(x, edge-1) > 6: hidden.add((x, edge))
            for edge in edges:
                for near, step in ((edge-1, 1), (edge, -1)):
                    for y in range(1, height):
                        if not free(near, y) or (free(near, y-1) and at(near, y-1)[0] != "3"): continue
                        for i in range(1, 6):
                            x = near + step * i
                            if not free(x, y): break
                            if fall(x, y) - 1 > 6: hidden.add((x, y))
            # A hole in the ground just past the side of a screen can't be seen from it, so people walk on without knowing it is there.
            for edge in edges:
                for x in range(edge - 5, edge + 5):
                    for y in range(2, height - 1):
                        if free(x, y) and free(x, y-1) and all(free(x+i, y+1) and not free(x+i, y) and not free(x+i, y-1) for i in (-1, 1)): problems.append(f"{name}: the hole at {x},{y} is just out of sight of the screen beside it")
            # Out on the open wall there is always a long way to fall. In weak gravity falls are slow enough to see where they end and steer.
            floaty = "ZeroG-" in open(path[:-4] + "_settings.txt").read()
            if hidden and before not in OPEN_WALLS and not climb_room and not floaty and name != LAST: problems.append(f"{name}: {len(hidden)} places to fall out of sight, such as {sorted(hidden)[:4]}")
        cache = {}
        def reach(m):
            done, queue = {m}, deque([m])
            while queue:
                spot = queue.popleft()
                if spot not in cache: cache[spot] = list(moves(spot))
                for s in cache[spot]:
                    if s not in done: done.add(s); queue.append(s)
            return done
        # Creatures mostly don't jump, so what they stand on or climb has to touch all the way from their hole to a pipe. What lives on the climbs can walk up walls.
        for m in mouths:
            if climb_room or "4" in at(*ends[m])[1:] or m[1] <= water or at(m[0], m[1]-1)[0] != "1": continue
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
                    if other not in got: problems.append(f"{name}: no way {"even with gear" if climb_room else "on foot"} from pipe {m} to pipe {other}{depth}")
            # Anywhere he can fall into, he should be able to climb out of. Follow the moves backwards from one pipe.
            everywhere, back = reach(ways[0]), {}
            for spot in everywhere:
                for s in cache[spot]: back.setdefault(s, []).append(spot)
            out, queue = {ways[0]}, deque([ways[0]])
            while queue:
                for s in back.get(queue.popleft(), []):
                    if s not in out: out.add(s); queue.append(s)
            # One slope sticking out over a drop, with nothing beside it, isn't somewhere to be stuck: he slips off it.
            lone = lambda x, y: at(x, y)[0] == "2" and not any((x+i, y+j) in everywhere and (i or j) for i in (-1, 0, 1) for j in (-1, 0, 1))
            trapped = sorted(s for s in everywhere - out if len(s) == 2 and not lone(*s))
            if name == LAST:
                l, b, w, h = map(float, re.search(r"DownstreamEnding><([\d.]+)><([\d.]+)><(\d+)~(\d+)", open(path[:-4] + "_settings.txt").read()).groups())
                ends_at = lambda s: l <= s[0] * 20 + 10 <= l + w + 20 and b <= s[1] * 20 + 10 <= b + h + 20
                short = [s for s in everywhere if len(s) == 2 and not any(ends_at(t) for t in reach(s))][:4]
                if short: problems.append(f"{name}: the ending can't be reached from {short}")
            elif trapped: problems.append(f"{name}: {len(trapped)} spots with no way out{depth}, such as {trapped[:4]}")
    # Every era has settings of its own, and the Heir's can hold more.
    placed, weak = set(), []
    for settings in glob.glob(path[:-4] + "_settings*.txt"):
        text = open(settings).read()
        placed.update(re.findall(r"(\w+)><([\d.]+)><([\d.]+)><", text.split("PlacedObjects:")[1].split("\n")[0]))
        # Rain can't kill anyone in the open at 0.5 or less, and the game's own rooms use 1.
        rain = float(re.search(r"RainIntensity: ([\d.]+)", text).group(1))
        if rain <= 0.5: weak.append(os.path.basename(settings)[len(name) + 9:-4] or "the Forebear's era")
    if weak: problems.append(f"{name}: the rain is too light to kill anyone in {', '.join(weak)}")
    # Paintings are drawn on the back wall, so rock in front of one hides it. The key is five symbols wide.
    for kind, px, py in sorted(placed):
        if not kind.endswith("Painting") and "WornPainting" not in kind: continue
        cx, cy, big = int(float(px)) // 20, int(float(py)) // 20, "Scavenger" in kind
        # The scavengers' ones are 6 tiles each way, and placed by their foot. A corner or two may be covered.
        spots = [at(cx + i, cy + j) for i in (range(-3, 4) if big else range(-5, 6)) for j in (range(6) if big else (-1, 0, 1))]
        # The game shows 1366 x 768 of each 1400 x 800 picture.
        views = [tuple(float(v) for v in c.split(",")) for c in open(path, encoding="utf-8").read().replace("\r", "").split("\n")[3].split("|") if c]
        left, foot = float(px) - 60, height * 20 - float(py)
        if big and not any(vx + 17 <= left and left + 120 <= vx + 1383 and vy + 16 <= foot - 120 and foot <= vy + 784 for vx, vy in views): problems.append(f"{name}: the {kind} at {(cx, cy)} is cut off by the edge of the screen")
        if sum(t[0] == "1" or "6" not in t[1:] for t in spots) > (2 if big else 0): problems.append(f"{name}: the {kind} at {(cx, cy)} is hidden by rock, or has no wall behind it")
    for kind, px, py in sorted(placed):
        x, y = int(float(px)) // 20, int(float(py)) // 20
        if kind == "DownstreamScavengerPainting": continue
        if kind not in ("ZapCoil", "DownstreamUpdraft", "DownstreamSluiceWater", "DownstreamCold") and (at(x, y)[0] == "1" or (x, y) not in seen): problems.append(f"{name}: {kind} at {x},{y} is stuck")
        if kind.startswith("DownstreamS") or kind.startswith("DownstreamT") or kind in ("DownstreamBeacon", "DownstreamClingResin", "DownstreamDriftCell"):
            if at(x, y-1)[0] not in "12": problems.append(f"{name}: {kind} at {x},{y} is floating")
        if kind == "DownstreamHearth" and at(x, y-3)[0] not in "12": problems.append(f"{name}: the lantern at {x},{y} has nothing to stand on")
        if kind == "DangleFruit" and not any(at(x, y+i)[0] != "0" for i in range(1, 30)): problems.append(f"{name}: fruit at {x},{y} hangs from nothing")
    # The game drops a new player at this tile. It must be open, with ground somewhere below.
    if name in ("dgut_a01", "dspr_t01", "dspr_t02") and (at(15, 25)[0] != "0" or (15, 25) not in seen): problems.append(f"{name}: a new player would start inside a wall")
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
        # The game moves the whole map so its lowest corner is at the edge of the picture, and counts the den for things off screen, which is at 0,0 with no size.
        # If the picture doesn't reach as far as the rooms then do, they are looked up in the wrong place and the map stays empty.
        spots = re.findall(r"^(\w+): (-?[\d.]+)><(-?[\d.]+)><", open(f"{root}/{region}/map_{region}.txt").read(), re.M)
        picture = struct.unpack(">II", open(f"{root}/{region}/map_{region}.png", "rb").read(24)[16:])
        for axis, size in enumerate((picture[0], picture[1] / 3)):
            edges = [(float(spot[1 + axis]) / 3, rooms[spot[0]]["ends"][axis] / 2) for spot in spots]
            reach = max(at + half for at, half in edges) - min([0] + [at - half for at, half in edges]) + 20
            if abs(reach - size) > 1.5: problems.append(f"{region}: the map is {size:.0f} {'high' if axis else 'wide'}, but the game looks for rooms up to {reach:.0f}")
    # The game's list of gates says which karma is for which side, and the map has to be told when the region named first is on the right.
    locks = dict(re.findall(r"\[ADD\](\w+) : (.*)", open(f"{root}/../modify/world/gates/locks.txt").read()))
    for (region, name), exits in links.items():
        if name.startswith("GATE_") and ((exits[0] == "DISCONNECTED") == (name.split("_")[1].lower() == region)) != ("SWAPMAPSYMBOL" in locks[name]):
            problems.append(f"{name}: the map would show the karma for the wrong side")
        for other in exits:
            if other != "DISCONNECTED" and name not in links.get((region, other), []): problems.append(f"{name} leads to {other}, but not back")
        # Go up into a pipe, and you should come up out of the floor of the next room. Gates and shelters have doors in their sides, so they can't always match.
        for i, other in enumerate(exits):
            if other == "DISCONNECTED" or name > other or {name, other} & shelters or "GATE_" in name + other or name not in links.get((region, other), []): continue
            mine, theirs = rooms[name]["headings"][i], rooms[other]["headings"][links[(region, other)].index(name)]
            if mine != (-theirs[0], -theirs[1]): problems.append(f"{name}: its pipe to {other} comes out facing another way than it went in")
        # Go into a pipe heading right, and you should come out of the shelter's pipe heading right too.
        if name in shelters and name in links.get((region, exits[0]), []):
            towards = rooms[exits[0]]["headings"][links[(region, exits[0])].index(name)]
            if towards == rooms[name]["headings"][0]: problems.append(f"{name}: its door is on the wrong side for the pipe from {exits[0]}")

    print(f"{len(files)} rooms checked, {len(problems)} problems")
    for p in problems: print(" ", p)
    sys.exit(bool(problems))
