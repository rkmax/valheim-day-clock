"""Draws package/thunderstore/icon.png (256x256, the size Thunderstore asks for)."""
import math
from pathlib import Path

from PIL import Image, ImageDraw

S, K = 256, 4  # drawn at 4x and scaled down, for smooth edges
INK = (10, 12, 16, 255)
img = Image.new("RGBA", (S * K, S * K), (38, 44, 52, 255))
d = ImageDraw.Draw(img)


def xy(pts):
    return [(x * K, y * K) for x, y in pts]


def stroke(pts, color, w, border=10):
    """Bright line over a dark border, with round ends."""
    for c, width in ((INK, w + border), (color, w)):
        d.line(xy(pts), fill=c, width=round(width * K), joint="curve")
        for x, y in (pts[0], pts[-1]):
            r = width / 2
            d.ellipse(xy([(x - r, y - r), (x + r, y + r)]), fill=c)


def disc(cx, cy, rx, color, ry=None):
    ry = rx if ry is None else ry
    d.ellipse(xy([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=color, outline=INK, width=5 * K)


# map grid
for i in range(0, S, 32):
    d.line(xy([(i, 0), (i, S)]), fill=(52, 60, 70, 255), width=2 * K)
    d.line(xy([(0, i), (S, i)]), fill=(52, 60, 70, 255), width=2 * K)

DAY = (246, 178, 64, 255)
LEFT = (255, 222, 130, 255)
NIGHT = (58, 70, 140, 255)
WHITE = (236, 239, 244, 255)
cx, cy, R = 128, 128, 100
box = xy([(cx - R, cy - R), (cx + R, cy + R)])

# dial: day on top, night below, the stretch left before night lit
d.ellipse(xy([(cx - R - 5, cy - R - 5), (cx + R + 5, cy + R + 5)]), fill=INK)
d.pieslice(box, 180, 360, fill=DAY)
d.pieslice(box, 0, 180, fill=NIGHT)
d.pieslice(box, 310, 360, fill=LEFT)
d.line(xy([(cx - R, cy), (cx + R, cy)]), fill=INK, width=5 * K)

# sun and moon
disc(cx - 40, cy - 52, 18, (255, 240, 170, 255))
disc(cx - 40, cy + 52, 18, WHITE)
d.ellipse(xy([(cx - 32, cy + 36), (cx - 4, cy + 64)]), fill=NIGHT)

# hand
a = math.radians(310)
stroke([(cx, cy), (cx + math.cos(a) * 82, cy + math.sin(a) * 82)], WHITE, 12)
disc(cx, cy, 12, WHITE)

out = Path(__file__).resolve().parent.parent / "package" / "thunderstore" / "icon.png"
out.parent.mkdir(parents=True, exist_ok=True)
img.resize((S, S), Image.LANCZOS).save(out)
print(out)
