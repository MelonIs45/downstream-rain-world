"""Turns the full-size drawings in art/scavenger-graffiti into the pictures the game puts on walls.
Usage, from the project folder: python tools/make_graffiti.py
One pixel of the result is one pixel of the game, with hard edges and two flat colours, like the level art around it. Change SIZE here and in src/Futures/Settlement.cs together.
"""
import os
import numpy as np
from PIL import Image, ImageOps
SIZE = 120
BLUE, RED = (43, 77, 115), (166, 41, 31)
SOURCES = [("original1", False), ("original2", False), ("original3", False), ("original1", True)]
os.makedirs("mod/decals", exist_ok=True)
for number, (name, turned) in enumerate(SOURCES, 1):
    image = Image.open(f"art/scavenger-graffiti/{name}.png").convert("RGBA")
    if turned: image = ImageOps.mirror(image)
    pixels = np.asarray(image).astype(float)
    solid = pixels[..., 3] > 127
    ys, xs = np.nonzero(solid)
    # Stray specks near the edges don't count towards its size.
    left, right = np.percentile(xs, (0.05, 99.95)); top, bottom = np.percentile(ys, (0.05, 99.95))
    red = solid & (pixels[..., 0] > pixels[..., 2])
    box = (int(left) - 4, int(top) - 4, int(right) + 5, int(bottom) + 5)
    scale = SIZE / max(box[2] - box[0], box[3] - box[1])
    size = (max(1, round((box[2] - box[0]) * scale)), max(1, round((box[3] - box[1]) * scale)))
    shrink = lambda mask: np.asarray(Image.fromarray((mask * 255).astype("uint8")).crop(box).resize(size, Image.BOX)).astype(float) / 255
    covered, reds = shrink(solid), shrink(red)
    art = np.zeros((size[1], size[0], 4), "uint8")
    art[covered >= 0.5] = BLUE + (255,)
    art[(covered >= 0.5) & (reds * 2 >= covered)] = RED + (255,)
    # Middle of the bottom edge, which is where the mod stands it.
    sheet = Image.new("RGBA", (SIZE, SIZE)); sheet.paste(Image.fromarray(art), ((SIZE - size[0]) // 2, SIZE - size[1]))
    sheet.save(f"mod/decals/downstream_outcast{number}.png"); print(number, name, size)
