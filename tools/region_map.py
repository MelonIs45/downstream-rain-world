"""Draws docs/region-map.svg: where the regions sit and what connects to what. Run from the project folder."""
import math
import random

random.seed(11)
W, H = 1400, 1560

# Name: colour, label position, number of rooms, how far rooms stray from the path, room size, and the path itself.
REGIONS = {
    "Twin Spires: West": ("#d9c27a", (455, 84), 11, 20, 17, [(330, 60), (352, 140), (318, 215), (345, 270)]),
    "Twin Spires: East": ("#d9c27a", (1168, 70), 11, 20, 17, [(1015, 45), (1045, 120), (1012, 190), (1050, 262)]),
    "Still Water": ("#8fb7cf", (118, 262), 30, 62, 21, [(110, 330), (165, 400), (95, 480), (170, 560), (120, 640)]),
    "West Wall": ("#b9795d", (420, 612), 30, 30, 20, [(330, 340), (385, 430), (315, 530), (290, 640), (370, 740), (315, 840), (375, 940)]),
    "Cable Canopy": ("#a58fc9", (690, 640), 27, 30, 18, [(475, 700), (560, 775), (655, 740), (735, 830), (835, 755), (905, 700)]),
    "East Wall": ("#6fa886", (868, 560), 30, 30, 20, [(1035, 335), (960, 420), (1020, 520), (1000, 640), (1065, 745), (1010, 850), (1090, 950)]),
    "Lantern": ("#e2a65a", (1262, 372), 30, 60, 21, [(1235, 440), (1290, 520), (1215, 600), (1280, 690)]),
    "The Middens": ("#a99a64", (150, 1010), 46, 58, 20, [(110, 1080), (215, 1060), (330, 1085), (400, 1150), (280, 1190), (150, 1200)]),
    "Gutterlands": ("#7dab58", (648, 1010), 46, 52, 20, [(560, 1090), (680, 1070), (765, 1120), (640, 1185), (735, 1235), (560, 1230)]),
    "Sluiceworks": ("#5f9fb0", (1215, 1040), 38, 48, 20, [(950, 1110), (1060, 1100), (1180, 1125), (1255, 1190), (1120, 1220), (980, 1215)]),
    "The Rootdeep": ("#b05f78", (700, 1522), 26, 34, 20, [(350, 1385), (470, 1430), (600, 1390), (720, 1455), (860, 1400), (1000, 1440), (1100, 1390)]),
}

# Each pair appears once. A link is used in both directions.
LINKS = [
    ("Still Water", "Twin Spires: West"), ("West Wall", "Twin Spires: West"),
    ("East Wall", "Twin Spires: East"), ("Lantern", "Twin Spires: East"),
    ("Still Water", "West Wall"), ("East Wall", "Lantern"),
    ("West Wall", "Cable Canopy"), ("Cable Canopy", "East Wall"),
    ("The Middens", "West Wall"), ("Gutterlands", "Cable Canopy"), ("Sluiceworks", "East Wall"),
    ("The Middens", "Gutterlands"), ("Gutterlands", "Sluiceworks"),
    ("The Middens", "The Rootdeep"), ("Gutterlands", "The Rootdeep"), ("Sluiceworks", "The Rootdeep"),
    ("The Middens", "Cable Canopy"),
]
# Ideas that are not in the plan yet. Drawn dashed.
SUGGESTED = []
assert len({frozenset(pair) for pair in LINKS + SUGGESTED}) == len(LINKS + SUGGESTED)


def along(path, t):
    lengths = [math.dist(a, b) for a, b in zip(path, path[1:])]
    left = t * sum(lengths)
    for (a, b), length in zip(zip(path, path[1:]), lengths):
        if left <= length:
            return a[0] + (b[0] - a[0]) * left / length, a[1] + (b[1] - a[1]) * left / length
        left -= length
    return path[-1]


def touching(a, b, gap):
    return abs(a[0] - b[0]) < (a[2] + b[2]) / 2 + gap and abs(a[1] - b[1]) < (a[3] + b[3]) / 2 + gap


rooms = {}
for name, (_, _, count, stray, size, path) in REGIONS.items():
    placed = []
    for attempt in range(count * 60):
        if len(placed) == count:
            break
        x, y = along(path, len(placed) / count if attempt < count * 20 else random.random())
        width, height = size * random.uniform(0.7, 2.1), size * random.uniform(0.6, 1.4)
        if random.random() < 0.3:
            width, height = height, width
        room = (x + random.gauss(0, stray * 0.6), y + random.gauss(0, stray * 0.6), width, height)
        others = [r for other, group in rooms.items() for r in group]
        if not any(touching(room, r, 6) for r in placed) and not any(touching(room, r, 44) for r in others):
            placed.append(room)
    rooms[name] = placed


def pipes(group):
    """The shortest set of pipes that joins every room, plus a few extra for loops."""
    joined, found = {0}, []
    while len(joined) < len(group):
        a, b = min(((i, j) for i in joined for j in range(len(group)) if j not in joined),
                   key=lambda p: math.dist(group[p[0]][:2], group[p[1]][:2]))
        joined.add(b)
        found.append((a, b))
    near = sorted(((i, j) for i in range(len(group)) for j in range(i) if (i, j) not in found and (j, i) not in found),
                  key=lambda p: math.dist(group[p[0]][:2], group[p[1]][:2]))
    return found + near[:len(group) // 4]


def bend(a, b, amount):
    mx, my = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
    cx, cy = mx - (b[1] - a[1]) * amount, my + (b[0] - a[0]) * amount
    middle = (a[0] + 2 * cx + b[0]) / 4, (a[1] + 2 * cy + b[1]) / 4
    return f"M{a[0]:.0f} {a[1]:.0f}Q{cx:.0f} {cy:.0f} {b[0]:.0f} {b[1]:.0f}", middle


out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {H}" width="{W}" height="{H}" font-family="Segoe UI, sans-serif">',
       '<defs><linearGradient id="sky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#3b4356"/><stop offset=".26" stop-color="#2a2f3c"/>'
       '<stop offset=".7" stop-color="#1b1d24"/><stop offset="1" stop-color="#120e14"/></linearGradient></defs>',
       f'<rect width="{W}" height="{H}" fill="url(#sky)"/>']

for i, shade in enumerate((0.10, 0.07)):
    wave = " ".join(f"L{x} {375 + i * 26 + 13 * math.sin(x / 90 + i * 2) + 8 * math.sin(x / 37 + i):.0f}" for x in range(0, W + 1, 20))
    out.append(f'<path d="M0 {400 + i * 26}{wave}L{W} {450 + i * 26}L0 {450 + i * 26}Z" fill="#dfe6f2" opacity="{shade}"/>')
out.append('<text x="700" y="418" fill="#c9d2e2" font-size="17" text-anchor="middle" opacity=".85">cloud line: no rain above here</text>')

for name, group in rooms.items():
    colour = REGIONS[name][0]
    joins = "".join(f"M{group[a][0]:.0f} {group[a][1]:.0f}L{group[b][0]:.0f} {group[b][1]:.0f}" for a, b in pipes(group))
    boxes = lambda extra: "".join(f'<rect x="{x - w / 2 - extra:.1f}" y="{y - h / 2 - extra:.1f}" width="{w + extra * 2:.1f}" height="{h + extra * 2:.1f}" rx="{3 + extra}"/>'
                                  for x, y, w, h in group)
    out.append(f'<g opacity=".2" fill="{colour}" stroke="{colour}">{boxes(17)}<path d="{joins}" stroke-width="34" stroke-linecap="round" fill="none"/></g>')
    out.append(f'<path d="{joins}" stroke="{colour}" stroke-width="2" opacity=".55" fill="none"/><g fill="{colour}">{boxes(0)}</g>')


def link(first, second, suggested):
    a, b = min(((p, q) for p in rooms[first] for q in rooms[second]), key=lambda pair: math.dist(pair[0][:2], pair[1][:2]))
    curve, (x, y) = bend(a, b, random.choice((-0.22, 0.22)))
    deep = "The Rootdeep" in (first, second)
    colour = "#ff7f9f" if deep else "#ffffff"
    dash = ' stroke-dasharray="3 9"' if suggested else ""
    out.append(f'<path d="{curve}" stroke="#0e0f13" stroke-width="9" fill="none" stroke-linecap="round"/>'
               f'<path d="{curve}" stroke="{colour}" stroke-width="4" fill="none" stroke-linecap="round"{dash}/>')
    if not suggested:
        out.append(f'<circle cx="{x:.0f}" cy="{y:.0f}" r="8" fill="#0e0f13" stroke="{colour}" stroke-width="3"/>')


for pair in LINKS:
    link(*pair, False)
for pair in SUGGESTED:
    link(*pair, True)

out.append('<path d="M385 120Q690 215 975 105" stroke="#ffe9a8" stroke-width="2" stroke-dasharray="2 8" stroke-linecap="round" fill="none"/>'
           '<text x="690" y="198" fill="#ffe9a8" font-size="16" text-anchor="middle">signals between the towers, not a path</text>')

for name, (colour, (x, y), *_) in REGIONS.items():
    out.append(f'<text x="{x}" y="{y}" fill="#fff" font-size="25" font-weight="600" text-anchor="middle" stroke="#0e0f13" stroke-width="6" paint-order="stroke">{name}</text>')

key = [('<circle cx="0" cy="0" r="7" fill="#0e0f13" stroke="#fff" stroke-width="3"/>', "Gate, used both ways"),
       ('<circle cx="0" cy="0" r="7" fill="#0e0f13" stroke="#ff7f9f" stroke-width="3"/>', "Way into the Rootdeep")]
if SUGGESTED:
    key.append(('<path d="M-13 0H13" stroke="#fff" stroke-width="4" stroke-dasharray="3 9" stroke-linecap="round"/>', "Suggested, not in the plan yet"))
for i, (mark, text) in enumerate(key):
    out.append(f'<g transform="translate(40 {1440 + i * 32})">{mark}<text x="24" y="6" fill="#dfe3ea" font-size="17">{text}</text></g>')
out.append("</svg>")

with open("docs/region-map.svg", "w", encoding="utf-8", newline="\n") as file:
    file.write("\n".join(out))
print({name: len(group) for name, group in rooms.items()})
