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

os.makedirs(out, exist_ok=True)
for number, (first, second, amount) in PALETTES.items():
    images = [Image.open(os.path.join(game, f"palette{n}.png")).convert("RGB") for n in (first, second)]
    Image.blend(*images, amount).save(os.path.join(out, f"palette{number}.png"))
