import math
import os
from PIL import Image, ImageDraw

base_dir = r"c:\Users\Public\My project (1)\Assets\Sprites"
tiles_dir = os.path.join(base_dir, "Tiles")
entities_dir = os.path.join(base_dir, "Entities")
ui_dir = os.path.join(base_dir, "UI")

os.makedirs(tiles_dir, exist_ok=True)
os.makedirs(entities_dir, exist_ok=True)
os.makedirs(ui_dir, exist_ok=True)

C_BLACK = (15, 12, 18, 255)
C_DARK_GRAY = (34, 30, 38, 255)
C_MID_GRAY = (58, 54, 66, 255)
C_LIGHT_GRAY = (130, 125, 140, 255)
C_WHITE = (248, 244, 238, 255)
C_CRIMSON = (185, 20, 35, 255)
C_DEEP_RED = (95, 10, 20, 255)
C_BRIGHT_RED = (245, 45, 55, 255)
C_GOLD = (245, 190, 45, 255)
C_BRIGHT_GOLD = (255, 225, 80, 255)
C_MUD = (55, 40, 25, 255)
C_BONE = (235, 228, 215, 255)

# 1. 2D Floor Tile (256x256)
def make_2d_floor():
    img = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # Dark bevel border
    d.rectangle([2, 2, 253, 253], fill=C_DARK_GRAY, outline=C_BLACK, width=5)
    # Checkered stone pattern
    d.rectangle([8, 8, 124, 124], fill=(42, 38, 48, 255), outline=C_BLACK, width=3)
    d.rectangle([130, 8, 247, 124], fill=(28, 25, 33, 255), outline=C_BLACK, width=3)
    d.rectangle([8, 130, 124, 247], fill=(28, 25, 33, 255), outline=C_BLACK, width=3)
    d.rectangle([130, 130, 247, 247], fill=(42, 38, 48, 255), outline=C_BLACK, width=3)
    # Center crimson diamond
    pts = [(128, 100), (156, 128), (128, 156), (100, 128)]
    d.polygon(pts, fill=C_CRIMSON, outline=C_BLACK)
    d.polygon([(128, 110), (146, 128), (128, 146), (110, 128)], fill=C_BRIGHT_RED)
    img.save(os.path.join(tiles_dir, "tile_floor_2d.png"))

# 2. 2D Wall Block (256x256) - Gothic stone block
def make_2d_wall():
    img = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # Outer dark stone block
    d.rectangle([4, 4, 251, 251], fill=(20, 18, 24, 255), outline=C_BLACK, width=7)
    # Top highlight
    d.rectangle([10, 10, 245, 45], fill=(45, 40, 52, 255))
    # Carved skull / demon relief
    cx, cy = 128, 145
    # Skull shape
    d.ellipse([cx - 50, cy - 60, cx + 50, cy + 20], fill=C_MID_GRAY, outline=C_BLACK, width=5)
    d.rectangle([cx - 30, cy + 5, cx + 30, cy + 45], fill=C_MID_GRAY, outline=C_BLACK, width=5)
    # Curved Horns
    d.polygon([(cx - 40, cy - 40), (cx - 85, cy - 85), (cx - 45, cy - 65)], fill=C_BLACK)
    d.polygon([(cx + 40, cy - 40), (cx + 85, cy - 85), (cx + 45, cy - 65)], fill=C_BLACK)
    # Crimson glowing eyes
    d.ellipse([cx - 32, cy - 30, cx - 10, cy - 10], fill=C_BLACK)
    d.ellipse([cx - 24, cy - 24, cx - 14, cy - 14], fill=C_BRIGHT_RED)
    d.ellipse([cx + 10, cy - 30, cx + 32, cy - 10], fill=C_BLACK)
    d.ellipse([cx + 14, cy - 24, cx + 24, cy - 14], fill=C_BRIGHT_RED)
    # Teeth slits
    d.line([cx - 15, cy + 25, cx - 15, cy + 42], fill=C_BLACK, width=3)
    d.line([cx, cy + 25, cx, cy + 42], fill=C_BLACK, width=3)
    d.line([cx + 15, cy + 25, cx + 15, cy + 42], fill=C_BLACK, width=3)
    img.save(os.path.join(tiles_dir, "tile_wall_2d.png"))

# 3. Spikes Up & Spikes Down (256x256)
def make_spikes():
    # Spikes UP (Lethal)
    img_up = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    d_up = ImageDraw.Draw(img_up)
    # Floor grate
    d_up.rectangle([8, 8, 247, 247], fill=(28, 25, 33, 255), outline=C_BLACK, width=6)
    for x in range(35, 230, 48):
        for y in range(35, 230, 48):
            d_up.ellipse([x - 12, y - 12, x + 12, y + 12], fill=C_BLACK)
            # Sharp steel spike pointing up
            spike = [(x, y - 35), (x - 14, y + 12), (x + 14, y + 12)]
            d_up.polygon(spike, fill=C_LIGHT_GRAY, outline=C_BLACK, width=2)
            d_up.polygon([(x, y - 35), (x, y + 12), (x + 14, y + 12)], fill=(190, 185, 200, 255))
            # Blood tip
            d_up.polygon([(x, y - 35), (x - 6, y - 18), (x + 6, y - 18)], fill=C_BRIGHT_RED)
    img_up.save(os.path.join(tiles_dir, "obstacle_spikes_up.png"))

    # Spikes DOWN (Safe)
    img_down = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    d_down = ImageDraw.Draw(img_down)
    d_down.rectangle([8, 8, 247, 247], fill=(28, 25, 33, 255), outline=C_BLACK, width=6)
    for x in range(35, 230, 48):
        for y in range(35, 230, 48):
            d_down.ellipse([x - 14, y - 14, x + 14, y + 14], fill=C_BLACK)
            d_down.ellipse([x - 8, y - 8, x + 8, y + 8], fill=(50, 45, 55, 255))
    img_down.save(os.path.join(tiles_dir, "obstacle_spikes_down.png"))

# 4. Pushable Boulder (256x256)
def make_2d_boulder():
    img = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # Heavy stone block
    d.rectangle([10, 10, 245, 245], fill=(50, 48, 58, 255), outline=C_BLACK, width=8)
    d.rectangle([18, 18, 237, 65], fill=(75, 70, 85, 255))
    # Cracks
    d.line([30, 45, 75, 110], fill=C_BLACK, width=5)
    d.line([75, 110, 55, 175], fill=C_BLACK, width=4)
    d.line([210, 50, 170, 120], fill=C_BLACK, width=5)
    d.line([170, 120, 200, 200], fill=C_BLACK, width=4)
    # Sacred rope
    d.rectangle([10, 115, 245, 145], fill=(225, 205, 160, 255), outline=C_BLACK, width=5)
    for x in range(25, 240, 25):
        d.line([x, 115, x + 12, 145], fill=(160, 140, 95, 255), width=3)
    # Yellow paper talisman with vermilion rune
    tx, ty, tw, th = 85, 80, 86, 145
    d.rectangle([tx, ty, tx + tw, ty + th], fill=(250, 240, 180, 255), outline=C_BLACK, width=5)
    d.line([tx + tw//2, ty + 15, tx + tw//2, ty + th - 20], fill=C_CRIMSON, width=8)
    d.rectangle([tx + 18, ty + 38, tx + tw - 18, ty + 52], fill=C_CRIMSON)
    d.ellipse([tx + tw//2 - 14, ty + 68, tx + tw//2 + 14, ty + 96], fill=C_CRIMSON)
    d.line([tx + 20, ty + 115, tx + tw - 20, ty + 115], fill=C_CRIMSON, width=7)
    img.save(os.path.join(entities_dir, "obstacle_boulder_2d.png"))

# 5. Golden Key (256x256)
def make_key():
    img = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # Key bow (ring)
    d.ellipse([70, 30, 186, 130], fill=C_GOLD, outline=C_BLACK, width=8)
    d.ellipse([98, 55, 158, 105], fill=(0, 0, 0, 0), outline=C_BLACK, width=7)
    # Key shaft
    d.rectangle([114, 120, 142, 230], fill=C_GOLD, outline=C_BLACK, width=8)
    # Key bit (teeth)
    d.rectangle([138, 160, 185, 185], fill=C_GOLD, outline=C_BLACK, width=7)
    d.rectangle([138, 200, 175, 225], fill=C_GOLD, outline=C_BLACK, width=7)
    # Highlights
    d.line([120, 125, 120, 225], fill=C_BRIGHT_GOLD, width=4)
    img.save(os.path.join(entities_dir, "item_key_2d.png"))

# 6. Spiked Iron Gate (256x256)
def make_gate():
    img = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # Outer frame
    d.rectangle([10, 10, 245, 245], fill=(30, 28, 35, 255), outline=C_BLACK, width=8)
    # Vertical bars with spikes at top
    for x in range(35, 230, 36):
        d.rectangle([x - 8, 35, x + 8, 240], fill=C_LIGHT_GRAY, outline=C_BLACK, width=4)
        # Spike top
        d.polygon([(x, 15), (x - 12, 40), (x + 12, 40)], fill=C_WHITE, outline=C_BLACK, width=3)
    # Horizontal iron bands
    d.rectangle([15, 80, 240, 105], fill=(70, 65, 78, 255), outline=C_BLACK, width=4)
    d.rectangle([15, 170, 240, 195], fill=(70, 65, 78, 255), outline=C_BLACK, width=4)
    # Red lock
    d.rectangle([110, 115, 146, 160], fill=C_CRIMSON, outline=C_BLACK, width=5)
    d.ellipse([122, 130, 134, 145], fill=C_GOLD)
    img.save(os.path.join(entities_dir, "obstacle_gate_2d.png"))

make_2d_floor()
make_2d_wall()
make_spikes()
make_2d_boulder()
make_key()
make_gate()
print("All 2D Helltaker sprites created successfully!")
