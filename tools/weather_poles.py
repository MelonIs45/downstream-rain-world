"""Adds small bumps of rust and growth to the sides of poles, straight onto the finished pictures. build_rooms.sh does it to every room it draws.
Usage, from the project folder: python tools/weather_poles.py [room ...]     (no rooms means all of them)
The shapes and spacing were measured on the poles of 11 of the game's own regions. Theirs always have a solid, straight middle 4 pixels wide, and only ever have things added to the sides.
The same room always gets the same bumps, so doing it twice changes nothing.
"""
import glob, os, random, sys
from concurrent.futures import ProcessPoolExecutor
import numpy as np
from PIL import Image

# Pixels from the end of one bump to the start of the next, on each side of a pole. Measured the same way as the game's, this comes to 29 in the Gutterlands and 37 in the Canopy.
# The game has 27 in the Drainage System, 36 in Industrial, 45 in the Outskirts and 376 in Five Pebbles.
DAMP, OUTSIDE, INSIDE = 24, 34, 130
GAPS = {"dgut": DAMP, "dslu": DAMP, "drot": DAMP, "dcan": OUTSIDE, "dmid": OUTSIDE}
# In the walls and the spires, a pole with a wall behind it is out of the weather.
# How far out a bump sticks on each row, and how many of the 2,000 or so measured were like that.
SHAPES = {(1, 1): 545, (1, 1, 1, 1): 179, (1, 2, 2, 1): 163, (1, 1, 1): 133, (1, 1, 1, 1, 1): 74, (1,): 47, (1, 1, 1, 1, 1, 1): 42, (1, 2, 2, 2, 1): 37, (1, 1, 1, 1, 1, 1, 1): 24,
          (1, 2, 2, 2, 2, 1): 22, (2, 2): 20, (1, 1, 1, 2, 2, 1): 12, (1, 2, 2, 2, 2, 2, 1): 11, (1, 1, 1, 1, 1, 1, 1, 1): 9, (1, 2, 2, 2, 2, 2, 2, 1): 9, (1, 1, 2, 2, 1): 8,
          (1, 2, 2, 1, 1): 8, (1, 2, 2): 8, (1, 2, 3, 3): 6, (1, 2, 2, 3, 3): 3, (2, 3, 3, 2): 5, (4, 3, 2): 3}
FRONT = 4  # The layer poles are on, of 30.


def depths(picture):
    red = picture[..., 0].astype(int)
    depth = (np.where(red > 90, red - 90, red) - 1) % 30
    return np.where(picture.min(2) == 255, 30, depth)


def weather(path):
    """Returns the room's name and how many bumps it has."""
    name = os.path.basename(path)[:-4]
    lines = open(path, encoding="utf-8", errors="replace").read().replace("\r", "").split("\n")
    width, height = map(int, lines[1].split("|")[0].split("*"))
    cameras = [tuple(int(float(c)) for c in pair.split(",")) for pair in lines[3].split("|") if pair]
    tiles = [t.split(",") for t in max(lines, key=lambda l: l.count("|")).strip().strip("|").split("|")]
    at = lambda x, y: tiles[x * height + height - 1 - y]  # y counts up from the bottom
    region = name.split("_")[0]
    bumps = []  # (x, y from the top, which way out, upright, how far out), all in pixels of the room
    for upright, mark in ((True, "1"), (False, "2")):
        across, along = (width, height) if upright else (height, width)
        tile = (lambda a, b: at(a, b)) if upright else (lambda a, b: at(b, a))
        for a in range(across):
            b = 0
            while b < along:
                start = b
                while b < along and tile(a, b)[0] != "1" and mark in tile(a, b)[1:]: b += 1
                if b == start: b += 1; continue
                walled = sum("6" in tile(a, i)[1:] for i in range(start, b)) * 2 > b - start
                gap = GAPS.get(region) or (INSIDE if walled else OUTSIDE)
                for side in (-1, 1):
                    dice = random.Random(f"{name} {upright} {a} {start} {side}")
                    spot = start * 20 + dice.expovariate(1 / gap)
                    while spot < b * 20:
                        shape = dice.choices(list(SHAPES), SHAPES.values())[0]
                        if dice.random() < 0.5: shape = shape[::-1]
                        further = dice.random() < 0.45
                        for i, out in enumerate(shape):
                            if spot + i >= b * 20: break
                            # The pole is pixels 8 to 11 of its tile.
                            edge = a * 20 + (8 if side < 0 else 11)
                            for step in range(1, out + 1): bumps.append((edge, int(spot) + i, side * step, upright, further))
                        spot += len(shape) + 2 + dice.expovariate(1 / gap)
    done = 0
    for number, (left, top) in enumerate(cameras, 1):
        file = f"{path[:-4]}_{number}.png"
        if not os.path.exists(file): continue
        picture = np.array(Image.open(file).convert("RGB")); depth = depths(picture); changed = False
        for edge, along, step, upright, further in bumps:
            if upright: px, py, tx, ty = edge - left, height * 20 - 1 - along - top, edge + step - left, height * 20 - 1 - along - top
            else: px, py, tx, ty = along - left, height * 20 - 1 - edge - top, along - left, height * 20 - 1 - edge - step - top
            if not (0 <= px < picture.shape[1] and 0 <= tx < picture.shape[1] and 0 <= py < picture.shape[0] and 0 <= ty < picture.shape[0]): continue
            # Only on a pole that can be seen, and never over something in front of it.
            if depth[py, px] != FRONT or depth[ty, tx] <= FRONT + 1: continue
            picture[ty, tx] = picture[py, px]
            if further: picture[ty, tx, 0] += 1
            changed = True; done += 1
        if changed: Image.fromarray(picture).save(file)
    return name, done


if __name__ == "__main__":
    wanted = {r.lower() for r in sys.argv[1:]}
    folder = os.environ.get("DOWNSTREAM_MOD", "mod")
    rooms = [f for f in glob.glob(folder + "/world/*-rooms/*.txt") + glob.glob(folder + "/world/gates/*.txt") if "_settings" not in f and os.path.exists(f[:-4] + "_1.png")]
    rooms = [f for f in rooms if not wanted or os.path.basename(f)[:-4].lower() in wanted]
    with ProcessPoolExecutor(4) as pool: results = list(pool.map(weather, rooms, chunksize=2))
    print(f"{sum(n > 0 for _, n in results)} of {len(results)} rooms have bumps on their poles")
