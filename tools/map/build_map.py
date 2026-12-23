"""Makes the zoomable map of every Downstream region, in the folder map/. Open map/index.html to see it.

    python tools/map/build_map.py [Steam library's steamapps folder]

It starts Rain World, which visits every room by itself and closes again, so close the game first. The map shows the
installed mod, so install before running this. With --pages, it only writes the page again from the last run's tiles.
"""
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import time

from PIL import Image

here = os.path.dirname(os.path.abspath(__file__))
project = os.path.normpath(os.path.join(here, "..", ".."))
out = os.path.join(project, "map")
ERAS = {"downstreamforebear": "The Forebear", "downstreamheirwest": "The Heir, west", "downstreamheireast": "The Heir, east"}
LIMIT = 15 * 60  # seconds before giving up on the game


def running():
    return "RainWorld.exe" in subprocess.run(["tasklist", "/FI", "IMAGENAME eq RainWorld.exe"], capture_output=True, text=True).stdout


def capture(steamapps, shots):
    game = os.path.join(steamapps, "common", "Rain World")
    if running(): sys.exit("Rain World is open. Close it first.")
    installed = os.path.join(game, "RainWorld_Data", "StreamingAssets", "mods", "downstream")
    regions = re.findall(r"\[ADD\](\w+)", open(os.path.join(installed, "modify", "world", "regions.txt")).read())
    version = json.load(open(os.path.join(installed, "modinfo.json"), encoding="utf-8-sig"))["version"]
    print(f"Mapping the installed version, {version}: {', '.join(regions)}", flush=True)
    subprocess.run(["dotnet", "build", os.path.join(here, "exporter"), "-nologo", "-v", "quiet", f"-p:SteamApps={steamapps}"], check=True)

    # The mod loader takes any folder on its list, so the exporter gets a line there for this run only. The game's own mod settings don't change.
    listed = os.path.join(game, "RainWorld_Data", "StreamingAssets", "enabledMods.txt")
    with open(listed, "rb") as file: before = file.read()
    process = None
    with tempfile.TemporaryDirectory(prefix="downstream-exporter-") as folder:
        os.mkdir(os.path.join(folder, "plugins"))
        shutil.copy(os.path.join(here, "exporter", "bin", "Debug", "MapExporter.dll"), os.path.join(folder, "plugins"))
        try:
            with open(listed, "wb") as file: file.write(before.rstrip() + b"\r\n[WORKSHOP]" + folder.encode())
            process = subprocess.Popen([os.path.join(game, "RainWorld.exe"), "-screen-fullscreen", "0"], cwd=game,
                                       env={**os.environ, "DOWNSTREAM_MAP": shots, "DOWNSTREAM_REGIONS": ",".join(regions)})
            end = time.time() + LIMIT
            while process.poll() is None and time.time() < end:
                time.sleep(1)
                # If the exporter didn't start, the game just sits at its menu.
                if time.time() > end - LIMIT + 120 and not os.listdir(shots): break
            if process.poll() is None: print("The export got stuck, so the game was closed.")
        finally:
            if process and process.poll() is None:
                process.kill()
                process.wait()
            with open(listed, "wb") as file: file.write(before)
    if not os.path.exists(os.path.join(shots, "slugcats.json")):
        error = os.path.join(shots, "error.txt")
        sys.exit("The export did not finish.\n" + (open(error).read() if os.path.exists(error) else f"See {game}\\BepInEx\\LogOutput.log"))
    return version


def boxes(region, at, gap=0):
    for room in region["room_features"]:
        (left, bottom), _, (right, top) = room["geometry"]["coordinates"][0][:3]
        yield left + at[0] - gap, bottom + at[1] - gap, right + at[0] + gap, top + at[1] + gap


def middle(region, at):
    edges = [y for box in boxes(region, at) for y in (box[1], box[3])]
    return (min(edges) + max(edges)) / 2


def clear(region, at, beside, placed):
    """The nearest place straight up or down where no rooms overlap. A region goes up if it lies above its neighbour, and down if it lies below."""
    there = [box for other, spot in placed for box in boxes(other, spot)]
    way = 1 if middle(region, at) >= middle(*beside) else -1
    for step in range(400):
        spot = (at[0], at[1] + way * step * 200)
        if not any(a[0] < b[2] and b[0] < a[2] and a[1] < b[3] and b[1] < a[3] for a in boxes(region, spot, 200) for b in there): return spot
    raise RuntimeError("no room for a region")


def pages(version):
    """Puts the regions side by side, starting each at the gate it shares, then writes the page and one small picture of each era."""
    eras = json.load(open(os.path.join(out, "slugcats.json")))
    data = {}
    for era, about in eras.items():
        regions = {code.lower(): json.load(open(os.path.join(out, era, code.lower(), "region.json"))) for code in about["regions"]}
        first = next(iter(regions))
        at, queue = {first: (0, 0)}, [first]
        while queue:
            code = queue.pop(0)
            for other, region in regions.items():
                shared = regions[code]["gates"].keys() & region["gates"].keys()
                if other in at or not shared: continue
                gate = shared.pop()
                spot = tuple(at[code][i] + regions[code]["gates"][gate][i] - region["gates"][gate][i] for i in (0, 1))
                # Both regions draw the gate, so there is always something to move clear of.
                at[other] = clear(region, spot, (regions[code], at[code]), [(regions[c], at[c]) for c in at])
                queue.append(other)
        assert len(at) == len(regions), "a region has no gate to the others"
        for code, region in regions.items():
            region.update(at=at[code], title=about["regions"][code.upper()], tiles={
                level: sorted(name[:-4] for name in os.listdir(os.path.join(out, era, code, str(-level)))) for level in range(8)})
        data[era] = {"title": ERAS.get(era, era), "version": version, "regions": regions}
        picture(era, regions)
    with open(os.path.join(out, "data.js"), "w") as file: file.write("const MAP = " + json.dumps(data, separators=(",", ":")) + ";\n")
    shutil.copy(os.path.join(here, "viewer.html"), os.path.join(out, "index.html"))


def picture(era, regions):
    level = 3
    spots = []
    for code, region in regions.items():
        for name in region["tiles"][level]:
            x, y = map(int, name.split("_"))
            spots.append((os.path.join(out, era, code, str(-level), name + ".png"), x * 256 + (region["at"][0] >> level), y * 256 - (region["at"][1] >> level)))
    left, top = min(s[1] for s in spots), min(s[2] for s in spots)
    whole = Image.new("RGBA", (max(s[1] for s in spots) - left + 256, max(s[2] for s in spots) - top + 256))
    for path, x, y in spots:
        with Image.open(path) as tile: whole.alpha_composite(tile, (x - left, y - top))
    whole = whole.crop(whole.getbbox())
    plain = Image.new("RGB", (whole.width + 80, whole.height + 80), (18, 17, 20))
    plain.paste(whole, (40, 40), whole)
    plain.save(os.path.join(out, era + ".png"))


if __name__ == "__main__":
    options = [a for a in sys.argv[1:] if a.startswith("--")]
    places = [a for a in sys.argv[1:] if not a.startswith("--")]
    steamapps = places[0] if places else os.environ.get("STEAMAPPS", r"C:\Program Files (x86)\Steam\steamapps")
    if "--pages" not in options:
        with tempfile.TemporaryDirectory(prefix="downstream-map-") as shots:
            version = capture(steamapps, shots)
            for era in ERAS: shutil.rmtree(os.path.join(out, era), ignore_errors=True)  # old tiles, made by this script
            subprocess.run([sys.executable, os.path.join(here, "stitch.py"), shots, out], check=True)
    else:
        version = re.search(r'"version":"([^"]*)"', open(os.path.join(out, "data.js")).read())[1]
    pages(version)
    print("Open", os.path.join(out, "index.html"))
