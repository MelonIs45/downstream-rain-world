"""Makes the mod's own palettes by mixing the game's. Run from the project folder, with STEAMAPPS set if Steam isn't in its usual place."""
import os
from PIL import Image

steam = os.environ.get("STEAMAPPS", r"C:\Program Files (x86)\Steam\steamapps")
game = os.path.join(steam, "common", "Rain World", "RainWorld_Data", "StreamingAssets", "palettes")
out = os.path.join(os.path.dirname(__file__), "..", "mod", "palettes")

# Number: the two palettes to mix, and how much of the second. The numbers are high so that they don't clash with the game or other mods.
PALETTES = {
    74101: (9, 8, 0.22),  # the brown most Garbage Wastes rooms have. A room can only mix two palettes, so this leaves space for the second
}

# Number: the palette to copy with its water dimmed. The Darkness effect leaves water alone, so in the Rootdeep it would glow.
DARK_WATER = {74102: 74101, 74103: 29, 74104: 13, 74105: 14}
WATER = {4: 0.8, 6: 0.42, 7: 0.42, 8: 0.42}  # the columns its colours are in, on the top row of both halves, and how much is left. The first is seen from under water, and has to be readable

# Rooms with the VoidMelt shimmer ignore the Darkness effect altogether, so these are dark all over.
DARK_ALL = {74106: 74101, 74107: 29, 74108: 13, 74109: 14}
LEFT = 0.4
# The top row also holds the fog, the pipes' colours and how dark the room counts as, and the last two columns the plants' colours. Those stay.
KEEP = {(x, y) for x in (9, 10, 11, 12, 13) for y in (0, 8)} | {(x, y) for x in (30, 31) for y in range(16)}

os.makedirs(out, exist_ok=True)
for number, (first, second, amount) in PALETTES.items():
    images = [Image.open(os.path.join(game, f"palette{n}.png")).convert("RGB") for n in (first, second)]
    Image.blend(*images, amount).save(os.path.join(out, f"palette{number}.png"))
def source_of(number):
    folder = out if number in PALETTES else game
    return Image.open(os.path.join(folder, f"palette{number}.png")).convert("RGB")


def dim(image, x, y, left):
    image.putpixel((x, y), tuple(round(c * left) for c in image.getpixel((x, y))))


for number, source in DARK_WATER.items():
    image = source_of(source)
    for x, left in WATER.items():
        for y in (0, 8):
            dim(image, x, y, left)
    image.save(os.path.join(out, f"palette{number}.png"))
for number, source in DARK_ALL.items():
    image = source_of(source)
    for x in range(32):
        for y in range(16):
            if (x, y) not in KEEP:
                dim(image, x, y, LEFT)
    image.save(os.path.join(out, f"palette{number}.png"))
