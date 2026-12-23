"""Joins the exporter's pictures into map tiles, and lists rooms, connections, shapes and creatures. build_map.py runs this.

Adapted from generateGeoJSON.py by the Rain World Interactive Map (github.com/rain-world-map/generation, CC0). What differs:
region codes can be any length, rooms sit where the in-game map puts them, tiles are clear where there is no room,
each region is drawn once and shrunk instead of being drawn again for every tile, and regions are done in parallel.
"""
import colorsys
import json
import os
import statistics
import sys
from concurrent.futures import ProcessPoolExecutor

import numpy as np
from PIL import Image

Image.MAX_IMAGE_PIXELS = None  # whole regions are bigger than Pillow expects

def feature(kind, coordinates, properties):
    return {"type": "Feature", "geometry": {"type": kind, "coordinates": coordinates}, "properties": properties}

def collinear(p0, p1, p2):
    x1, y1 = p1[0] - p0[0], p1[1] - p0[1]
    x2, y2 = p2[0] - p0[0], p2[1] - p0[1]
    return abs(x1 * y2 - x2 * y1) < 1e-12

## Constants
camsize = np.array([1366,768])
camoffset = np.array([17, 18])
four_directions = [np.array([-1,0]),np.array([0,-1]),np.array([1,0]),np.array([0,1])]
center_of_tile = np.array([10,10])

screenshots_root, output_folder = sys.argv[1:3] if len(sys.argv) > 2 else (None, None)

tile_size = 256
zoom_levels = 8


def export_tiles(folder, target, rooms):
    """Tiles named x_y, with y counting down from 0 the way Leaflet does it, in a folder for each zoom level from 0 to -7."""
    shots = [(name, i, at) for name, room in rooms.items() for i, at in enumerate(room['camcoords'])]
    step = 2 ** (zoom_levels - 1)  # so that every level starts on a whole pixel
    low = np.floor(np.min([at for _, _, at in shots], 0) / step).astype(int) * step
    high = np.ceil((np.max([at for _, _, at in shots], 0) + camsize) / step).astype(int) * step
    whole = Image.new('RGBA', tuple((high - low).tolist()))
    for name, i, at in shots:
        with Image.open(os.path.join(folder, f"{name.lower()}_{i}.png")) as shot:
            assert shot.size == tuple(camsize), (name, i, shot.size)
            left, bottom = (np.round(at).astype(int) - low).tolist()
            whole.paste(shot.convert('RGBA'), (left, whole.height - bottom - shot.height))

    whole = whole.convert('RGBa')  # keeps clear edges from darkening as it shrinks
    left, top = int(low[0]), -int(high[1])
    for level in range(zoom_levels):
        if level:
            whole = whole.reduce(2)
            left, top = left // 2, top // 2
        os.makedirs(os.path.join(target, str(-level)), exist_ok=True)
        for x in range(left // tile_size, -(-(left + whole.width) // tile_size)):
            for y in range(top // tile_size, -(-(top + whole.height) // tile_size)):
                corner = (x * tile_size - left, y * tile_size - top)
                tile = whole.crop((*corner, corner[0] + tile_size, corner[1] + tile_size))
                if tile.getbbox():
                    tile.convert('RGBA').save(os.path.join(target, str(-level), f"{x}_{y}.png"))


def do_region(slugcat, region):
    folder = os.path.join(screenshots_root, slugcat, region)
    with open(os.path.join(folder, "metadata.json")) as metadata:
        regiondata = json.load(metadata)
    assert region == str(regiondata['acronym']).lower()
    connections = regiondata['connections']
    rooms = {name: room for name, room in regiondata['rooms'].items() if room['cameras']}

    for room in rooms.values():
        # Map positions are room centres, in thirds of a tile.
        room['roomcoords'] = (np.round(np.array(room['canPos']) / 3).astype(int) - np.array(room['size']) // 2) * 20
        room['camcoords'] = [room['roomcoords'] + (camoffset + np.array(camera)) for camera in room['cameras']]
        room['tiles'] = [[room['tiles'][x * room['size'][1] + y] for x in range(room['size'][0])] for y in range(room['size'][1])]
    # Creatures that live off the map are shown above its top left corner.
    offscreen = np.array([min(r['roomcoords'][0] for r in rooms.values()), max(r['roomcoords'][1] + r['size'][1] * 20 for r in rooms.values()) + 200])

    fg_col, bg_col, sc_col = (tuple((np.array(statistics.mode(tuple(tuple(col) for col in regiondata[key]))) * 255).astype(int).tolist())
                              for key in ('fgcolors', 'bgcolors', 'sccolors'))

    target = os.path.join(output_folder, slugcat, region)
    export_tiles(folder, target, rooms)

    features = {}
    ## Colors
    features["highlightcolor"] = bg_col
    features["bgcolor"] = fg_col
    features["shortcutcolor"] = sc_col

    bh,bs,bv = colorsys.rgb_to_hsv(bg_col[0]/255.0,bg_col[1]/255.0,bg_col[2]/255.0)
    fh,fs,fv = colorsys.rgb_to_hsv(fg_col[0]/255.0,fg_col[1]/255.0,fg_col[2]/255.0)
    # find good contrastign color
    if abs(bh - fh) < 0.5:
        if bh < fh:
            bh += 1
        else:
            fh += 1
    if bs == 0 and fs == 0:
        sh = 0.5
    else:
        #sh = (bh*bs + fh*fs)**2/4/(bs*fs)
        sh = (bh*fs + fh*bs)/(bs+fs)
    while sh > 1:
        sh -= 1
    while sh < 0:
        sh += 1
    ss = ((bs**2 + fs**2)/2.0)**0.5
    sv = ((bv**2 + fv**2)/2.0)**0.5
    if ss < 0.2:
        ss = 0.3 - ss/2.0
    if sv < 0.3:
        sv = 0.45 - sv/2.0
    sr,sg,sb = colorsys.hsv_to_rgb(sh,ss,sv)
    features["geocolor"] = (int(sr*255),int(sg*255),int(sb*255))


    ## Rooms
    room_features = []
    features["room_features"] = room_features
    for roomname, room in rooms.items():
        roomcoords = room['roomcoords']

        roomcam_min = room['camcoords'][0]
        roomcam_max = room['camcoords'][0]
        for camcoords in room['camcoords']:
            roomcam_min = np.min([roomcam_min, camcoords],0)
            roomcam_max = np.max([roomcam_max, camcoords + camsize],0)
        coords = np.array([roomcam_min, (roomcam_min[0], roomcam_max[1]), roomcam_max, (roomcam_max[0], roomcam_min[1]), roomcam_min]).round(3).tolist()
        popupcoords = (roomcam_max - np.array([((roomcam_max[0] - roomcam_min[0]), 0)])/2).round().tolist()[0] # single coord
        room_features.append(feature("Polygon", [coords,], {
                "name":roomname,
                "popupcoords":popupcoords
            }))

    ## Connections
    connection_features = []
    done = []
    features["connection_features"] = connection_features
    for conn in connections:
        if not conn["roomA"] in rooms or not conn["roomB"] in rooms:
            print("connection for missing rooms: " + conn["roomA"] + " " + conn["roomB"])
            continue
        if (conn["roomA"],conn["roomB"]) in done or (conn["roomB"],conn["roomA"]) in done:
            print("connection repeated for rooms: " + conn["roomA"] + " " + conn["roomB"])
            continue

        coordsA = rooms[conn["roomA"]]["roomcoords"] + np.array(conn["posA"])*20 + center_of_tile
        coordsB = rooms[conn["roomB"]]["roomcoords"] + np.array(conn["posB"])*20 + center_of_tile
        dist = np.linalg.norm(coordsA - coordsB)*0.25
        handleA = coordsA - four_directions[conn["dirA"]] * dist
        handleB = coordsB - four_directions[conn["dirB"]] * dist
        connection_features.append(feature("LineString", np.array([coordsA,handleA,handleB,coordsB]).round().tolist(), {

            }))
        done.append((conn["roomA"],conn["roomB"]))

    ## Geometry
    geo_features = []
    features["geo_features"] = geo_features
    for roomname, room in rooms.items():
        alllines = []
        currentrow = []
        previousrow = []
        size_x = room['size'][0]
        size_y = room['size'][1]
        tiles = room['tiles']
        roomcoords = room['roomcoords']
        for y in range(size_y):
            for x in range(size_x):
                ## self imposed pragma! (good for optimizing later)
                # lines must be so that its points are declared in order of increasing X and Y
                # slopes though just need a consistent behavior all across
                lines = [] # line buffer
                # check right, check up
                if tiles[y][x][0] == 0: # Air tile
                    if (0 <= x+1 < size_x) and (tiles[y][x+1][0] == 1):
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x+0.5, y-0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y+0.5])]))
                    if (0 <= y+1 < size_y) and (tiles[y+1][x][0] == 1):
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y+0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y+0.5])]))
                if tiles[y][x][0] == 1: # Solid tile
                    if (0 <= x+1 < size_x) and (tiles[y][x+1][0] == 0):
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x+0.5, y-0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y+0.5])]))
                    if (0 <= y+1 < size_y) and (tiles[y+1][x][0] == 0):
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y+0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y+0.5])]))

                # For slopes you need to find their orientation considering nearby tiles
                if tiles[y][x][0] == 2: # Slope tile
                    if (0 <= x-1 < size_x)  and tiles[y][x-1][0] == 1:
                        if (0 <= y-1 < size_y)  and tiles[y-1][x][0] == 1:
                            lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y+0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y-0.5])]))
                        elif (0 <= y+1 < size_y)  and tiles[y+1][x][0] == 1:
                            lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y-0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y+0.5])]))
                    elif (0 <= x+1 < size_x)  and tiles[y][x+1][0] == 1:
                        if (0 <= y-1 < size_y)  and tiles[y-1][x][0] == 1:
                            lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y-0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y+0.5])]))
                        elif (0 <= y+1 < size_y)  and tiles[y+1][x][0] == 1:
                            lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y+0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y-0.5])]))

                # Half floors are a pair of lines and possibly more lines to the sides
                if tiles[y][x][0] == 3: # Half-floor
                    if (0 <= x-1 < size_x) and tiles[y][x-1][0] == 0: # Air to the left
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y]),roomcoords + center_of_tile + 20*np.array([x-0.5, y+0.5])]))
                    elif (0 <= x-1 < size_x) and tiles[y][x-1][0] == 1: # solid to the left
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y-0.5]),roomcoords + center_of_tile + 20*np.array([x-0.5, y])]))
                    if not (tiles[y][x][1] & 1): # gotcha, avoid duplicated line
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y]),roomcoords + center_of_tile + 20*np.array([x+0.5, y])]))
                    lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y+0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y+0.5])]))
                    if (0 <= x+1 < size_x) and tiles[y][x+1][0] == 0: # Air to the right
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x+0.5, y]),roomcoords + center_of_tile + 20*np.array([x+0.5, y+0.5])]))
                    elif (0 <= x+1 < size_x) and tiles[y][x+1][0] == 1: # solid to the right
                        lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x+0.5, y-0.5]),roomcoords + center_of_tile + 20*np.array([x+0.5, y])]))
                # Poles
                if tiles[y][x][1] & 2: # vertical
                    lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x, y-0.5]),roomcoords + center_of_tile + 20*np.array([x, y+0.5])]))

                if tiles[y][x][1] & 1: # Horizontal
                    lines.append(np.array([roomcoords + center_of_tile + 20*np.array([x-0.5, y]),roomcoords + center_of_tile + 20*np.array([x+0.5, y])]))

                ## reduce considering recent elements
                for line in lines:
                    cand = None
                    candFrom = None
                    for part in currentrow:
                        if np.array_equal(part[-1], line[0]):
                            if collinear(part[-2], line[0], line[1]):
                                part[-1] = line[1]
                                line = None
                                break
                            elif cand is None:
                                cand = part
                                candFrom = currentrow
                    if line is None:
                        continue
                    for part in previousrow:
                        if np.array_equal(part[-1], line[0]):
                            if collinear(part[-2], line[0], line[1]):
                                part[-1] = line[1]
                                line = None
                                previousrow = [p for p in previousrow if p is not part]
                                currentrow.append(part)
                                break
                            elif cand is None:
                                cand = part
                                candFrom = previousrow;
                    if line is None:
                        continue
                    if cand is None:
                        currentrow.append(line)
                        continue

                    newcand = np.append(cand, [line[1]],0)
                    if candFrom is currentrow:
                        currentrow = [p for p in currentrow if p is not cand]
                    else:
                        previousrow = [p for p in previousrow if p is not cand]
                    currentrow.append(newcand)

            alllines.extend([p.round().tolist() for p in previousrow])
            previousrow = currentrow
            currentrow = []
        alllines.extend([p.round().tolist() for p in previousrow])
        ## reduce considering all elements
        alreadychecked = []
        for _ in range(len(alllines)): # max iterations
            touched = False
            for lineA in alllines:
                for lineB in alllines:
                    if lineA is lineB:
                        continue # my my I didn't recall being this dumb
                    if np.array_equal(lineA[-1], lineB[0]):
                        lineA.extend(lineB[1:])
                        touched = True
                        alllines.remove(lineB)
                        break
                    if np.array_equal(lineA[0], lineB[-1]):
                        lineB.extend(lineA[1:])
                        touched = True
                        alllines.remove(lineA)
                        break
                    if np.array_equal(lineA[0], lineB[0]):
                        lineA.reverse()
                        lineA.extend(lineB[1:])
                        touched = True
                        alllines.remove(lineB)
                        break
                    if np.array_equal(lineA[-1], lineB[-1]):
                        lineA.extend(list(reversed(lineB))[1:])
                        touched = True
                        alllines.remove(lineB)
                        break
                if touched:
                    break
                alllines.remove(lineA)
                alreadychecked.append(lineA)

            if not touched:
                break
        alllines += alreadychecked
        geo_features.append(feature("MultiLineString", alllines, {
                "room":roomname
            }))

    ## Spawns
    spawn_features = []
    features["spawn_features"] = spawn_features
    # read spawns, group spawns into dens (dens have a position)
    dens = {}
    for spawnentry in regiondata["spawns"]:
        spawnentry = spawnentry.strip()
        if not spawnentry:
            continue

        if spawnentry.startswith("(X-"):
            # X- means the creature spawns for every slugcat EXCEPT the listed ones. skip if current slugcat is one of those
            slugcats_without_creature = [str(s.strip()).lower() for s in spawnentry[3:spawnentry.index(")")].split(",") if s.strip()]
            if len(slugcats_without_creature) > 0 and slugcat.lower() in slugcats_without_creature:
                continue
            spawnentry = spawnentry[spawnentry.index(")")+1:]
        # creature spawns for listed slugcats. skip if current slugcat isn't one of those
        elif spawnentry.startswith("("):
            slugcats_with_creature = [str(s.strip()).lower() for s in spawnentry[1:spawnentry.index(")")].split(",") if s.strip()]
            if len(slugcats_with_creature) > 0 and slugcat.lower() not in slugcats_with_creature:
                continue
            spawnentry = spawnentry[spawnentry.index(")")+1:]

        arr = spawnentry.split(" : ")
        if arr[0] == "LINEAGE":
            if len(arr) < 3:
                print("faulty spawn! missing stuff: " + spawnentry)
                continue
            room_name = arr[1]
            den_index = arr[2]
            if room_name != "OFFSCREEN" and room_name not in rooms:
                # creature is in a room that doesn't exist for this region
                continue
            if room_name != "OFFSCREEN" and len(rooms[room_name]["nodes"]) <= int(den_index):
                print("faulty spawn! den index over room nodes: " + spawnentry)
                continue
            if room_name != "OFFSCREEN":
                node = rooms[room_name]["nodes"][int(den_index)]
                tiles = rooms[room_name]["tiles"]
                if tiles[node[1]][node[0]][2] != 3:
                    print("faulty spawn! not a den: " + spawnentry)
                    continue

            spawn = {}
            spawn["is_lineage"] = True
            creature_arr = arr[3].split(", ")
            spawn["lineage"] = [creature.split("-")[0] for creature in creature_arr]
            # TODO read creature attributes
            spawn["lineage_probs"] = [creature.split("-")[-1] for creature in creature_arr]
            spawn["creature"] = spawn["lineage"][0]
            spawn["amount"] = 1
            spawn["pre_cycle"] = "{PreCycle}" in arr[3]
            spawn["night"] = "{Night}" in arr[3]

            denkey = arr[1]+ ":" +arr[2] # room:den
            if denkey in dens:
                dens[denkey]["spawns"].append(spawn)
            else:
                dens[denkey] = {"room":arr[1],"den":int(arr[2]),"spawns":[spawn]}
        else:
            creature_arr = arr[1].split(", ")
            room_name = arr[0]
            for creature_desc in creature_arr:
                spawn = {}
                spawn["is_lineage"] = False
                spawn["pre_cycle"] = False
                spawn["night"] = False
                den_index,spawn["creature"], *attr = creature_desc.split("-")

                if room_name  != "OFFSCREEN" and room_name not in rooms:
                    # creature is in a room that doesn't exist for this region
                    continue
                if room_name  != "OFFSCREEN" and len(rooms[room_name]["nodes"]) <= int(den_index):
                    print("faulty spawn! den index over room nodes: " + room_name + " : " + creature_desc)
                    continue
                if room_name != "OFFSCREEN":
                    node = rooms[room_name]["nodes"][int(den_index)]
                    tiles = rooms[room_name]["tiles"]
                    if tiles[node[1]][node[0]][2] != 3:
                        print("faulty spawn! not a den: " + spawnentry)
                        continue

                spawn["amount"] = 1
                if attr:
                    # TODO read creature attributes
                    if not attr[-1].endswith("}"):
                        try:
                            spawn["amount"] = int(attr[-1])
                        except:
                            print("amount not specified. first attribute is \"" + attr[-1] + "\" in \"" + room_name + " : " + creature_desc + "\"")
                    if "{PreCycle}" in attr:
                        spawn["pre_cycle"] = True
                    if "{Night}" in attr:
                        spawn["night"] = True

                if spawn["creature"] == "Spider 10": ## Bruh...
                    print("faulty spawn! stupid spiders: " + room_name + " : " + creature_desc)
                    continue ## Game doesnt parse it, so wont I
                denkey = room_name+ ":" +den_index # room:den
                if denkey in dens:
                    dens[denkey]["spawns"].append(spawn)
                else:
                    dens[denkey] = {"room":room_name,"den":int(den_index),"spawns":[spawn]}
    ## process dens into features
    for _,den in dens.items():
        if den["room"] == "OFFSCREEN":
            dencoords = offscreen
        else:
            room = rooms[den["room"]]
            dencoords = room['roomcoords'] + center_of_tile + 20* np.array(room['nodes'][den["den"]])
        spawn_features.append(feature("Point", np.array(dencoords).round().tolist(), den))

    features["gates"] = {name: room['roomcoords'].tolist() for name, room in rooms.items() if name.upper().startswith("GATE_")}
    with open(os.path.join(target, "region.json"), 'w') as myout:
        json.dump(features, myout)
    return f"{slugcat}/{region}: {len(rooms)} rooms, {sum(len(r['cameras']) for r in rooms.values())} screens, {len(connection_features)} connections, {len(spawn_features)} dens"


if __name__ == "__main__":
    with open(os.path.join(screenshots_root, "slugcats.json")) as file:
        slugcats = json.load(file)
    os.makedirs(output_folder, exist_ok=True)
    with open(os.path.join(output_folder, "slugcats.json"), "w") as file:
        json.dump(slugcats, file)
    # Each region holds a picture of several hundred megabytes while it works, so not too many at once.
    with ProcessPoolExecutor(5) as pool:
        for job in [pool.submit(do_region, slugcat, region.lower()) for slugcat, about in slugcats.items() for region in about["regions"]]:
            print(job.result(), flush=True)
