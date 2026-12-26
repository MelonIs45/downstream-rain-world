"""Makes a light copy of the zoomable map for a website, from the one in map/.

    python tools/map/web_copy.py <folder to put it in>

The map has about 54,000 small pictures, over 1 GB in all, which is too much for a free web host. This joins them into
bigger ones, 4 by 4, and saves them as WebP. Run tools/map/build_map.py first if the mod has changed. The folder is emptied first.
"""
import json, os, re, shutil, sys
from collections import defaultdict
from concurrent.futures import ProcessPoolExecutor
from PIL import Image

SIDE, JOIN, QUALITY = 256, 4, 88
source = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "map")

def joined(job):
    """One big picture. The small ones are counted across and down from the same corner."""
    folder, tx, ty, parts, target = job
    sheet = Image.new("RGBA", (SIDE * JOIN, SIDE * JOIN))
    for x, y in parts:
        with Image.open(f"{folder}/{x}_{y}.png") as part: sheet.paste(part.convert("RGBA"), ((x - tx * JOIN) * SIDE, (y - ty * JOIN) * SIDE))
    sheet.save(f"{target}/{tx}_{ty}.webp", quality=QUALITY, method=4)

if __name__ == "__main__":
    out = os.path.abspath(sys.argv[1])
    if os.path.isdir(out) and os.listdir(out) and not os.path.exists(out + "/data.js"): sys.exit(f"{out} has something else in it")
    shutil.rmtree(out, ignore_errors=True)
    text = open(source + "/data.js", encoding="utf-8").read()
    data = json.loads(text[text.index("{"):text.rindex("}") + 1])
    jobs = []
    for era, world in data.items():
        for code, region in world["regions"].items():
            for level, names in region["tiles"].items() if isinstance(region["tiles"], dict) else enumerate(region["tiles"]):
                level, big = abs(int(level)), defaultdict(list)
                for name in names:
                    x, y = map(int, name.split("_"))
                    big[x // JOIN, y // JOIN].append((x, y))
                target = f"{out}/{era}/{code}/{-level}"
                os.makedirs(target)
                jobs += [(f"{source}/{era}/{code}/{-level}", tx, ty, parts, target) for (tx, ty), parts in big.items()]
                region["tiles"][str(level) if isinstance(region["tiles"], dict) and str(level) in region["tiles"] else str(-level) if isinstance(region["tiles"], dict) else level] = [f"{tx}_{ty}" for tx, ty in big]
    with ProcessPoolExecutor(max(1, (os.cpu_count() or 2) // 2)) as pool: list(pool.map(joined, jobs, chunksize=8))
    open(out + "/data.js", "w", encoding="utf-8").write("const MAP = " + json.dumps(data, separators=(",", ":"), ensure_ascii=False) + ";\n")
    page = open(source + "/index.html", encoding="utf-8").read()
    for old, new in ((f"size = {SIDE} * 2", f"size = {SIDE * JOIN} * 2"), ("${ty}.png`", "${ty}.webp`")):
        if page.count(old) != 1: sys.exit(f"The page has changed: {old} isn't in it once")
        page = page.replace(old, new)
    open(out + "/index.html", "w", encoding="utf-8").write(page)
    print(f"{len(jobs)} pictures, {sum(os.path.getsize(os.path.join(d, f)) for d, _, fs in os.walk(out) for f in fs) / 2**20:.0f} MB")
