"""Brand PNGs and Windows app icon for My VLC: docs/brand/*.png and Pylon/Assets/myvlc.ico.

Source mark: docs/brand/myvlc-icon.png (1024 x 1024 transparent PNG exported from docs/brand/myvlc-icon.svg).
  myvlc.png           1024 x 1024  Discord Rich Presence large image / app icon
  myvlc-512.png        512 x 512   app avatar for Last.fm, AcoustID, OpenSubtitles if they ask
  play.png, pause.png  512 x 512   Discord small images "play" / "pause"
  social-preview.png  1280 x 640   GitHub social preview (repo Settings) and posts
  Pylon/Assets/myvlc.ico           multi-size Windows icon (16-256 px)
Usage: python Pylon/tools/make-brand.py      (needs Pillow)
"""
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(os.path.dirname(ROOT), "docs", "brand")
SRC_PNG = os.path.join(OUT, "myvlc-icon.png")
ICO_OUT = os.path.join(ROOT, "Assets", "myvlc.ico")
BG, LIGHT = (0x1B, 0x1B, 0x1B), (0xF5, 0xF5, 0xF7)
ORANGE = ((0xFF, 0x8E, 0x00), (0xE5, 0x4D, 0x00))
FONT = r"C:\Windows\Fonts\segoeuib.ttf"
FONT_TEXT = r"C:\Windows\Fonts\segoeui.ttf"
ICO_SIZES = [256, 128, 64, 48, 40, 32, 24, 20, 16]


def gradient(size, box, top, bottom):
    w, h = size
    g = Image.new("RGBA", (w, h))
    x0, y0, x1, y1 = box
    px = g.load()
    for y in range(h):
        t = min(1, max(0, (y - y0) / max(1, y1 - y0)))
        row = tuple(round(top[i] + (bottom[i] - top[i]) * t) for i in range(3)) + (255,)
        for x in range(w):
            px[x, y] = row
    return g


def load_icon():
    return Image.open(SRC_PNG).convert("RGBA")


def app_icon(icon, size):
    return icon.resize((size, size), Image.LANCZOS)


def badge(kind, size):
    """Discord's small image: an orange disc with a light play / pause glyph (shown about 20 px wide)."""
    S = size * 4
    img = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    disc = Image.new("L", (S, S), 0)
    ImageDraw.Draw(disc).ellipse((0, 0, S - 1, S - 1), fill=255)
    img.paste(gradient((S, S), (0, 0, 0, S), *ORANGE), (0, 0), disc)
    d = ImageDraw.Draw(img)
    if kind == "play":
        tri = [(S * 0.38, S * 0.27), (S * 0.76, S * 0.5), (S * 0.38, S * 0.73)]
        r = S * 0.03
        d.polygon(tri, fill=LIGHT)
        for i, (x, y) in enumerate(tri):
            d.ellipse((x - r, y - r, x + r, y + r), fill=LIGHT)
            d.line([tri[i], tri[(i + 1) % 3]], fill=LIGHT, width=int(2 * r))
    else:
        for x in (0.33, 0.56):
            d.rounded_rectangle((S * x, S * 0.28, S * (x + 0.11), S * 0.72), radius=S * 0.03, fill=LIGHT)
    return img.resize((size, size), Image.LANCZOS)


def social(icon, w=1280, h=640):
    S = 2
    img = Image.new("RGBA", (w * S, h * S), BG + (255,))
    mark_size = 340 * S
    mark = icon.resize((mark_size, mark_size), Image.LANCZOS)
    img.alpha_composite(mark, (130 * S, (h * S - mark_size) // 2))
    d = ImageDraw.Draw(img)
    d.text((510 * S, 250 * S), "My VLC", font=ImageFont.truetype(FONT, 120 * S), fill=LIGHT, anchor="ls")
    sub = ImageFont.truetype(FONT_TEXT, 34 * S)
    d.text((514 * S, 330 * S), "A media player for Windows, built on libVLC", font=sub, fill=(0xA0, 0xA0, 0xA0), anchor="ls")
    d.text((514 * S, 382 * S), "Synced lyrics · effects · streaming · open source", font=sub, fill=(0x80, 0x80, 0x80), anchor="ls")
    return img.resize((w, h), Image.LANCZOS)


def write_ico(icon):
    frames = [icon.resize((s, s), Image.LANCZOS) for s in ICO_SIZES]
    frames[0].save(ICO_OUT, format="ICO", sizes=[(s, s) for s in ICO_SIZES], append_images=frames[1:])


def main():
    os.makedirs(OUT, exist_ok=True)
    icon = load_icon()
    app_icon(icon, 1024).save(os.path.join(OUT, "myvlc.png"))
    app_icon(icon, 512).save(os.path.join(OUT, "myvlc-512.png"))
    badge("play", 512).save(os.path.join(OUT, "play.png"))
    badge("pause", 512).save(os.path.join(OUT, "pause.png"))
    social(icon).convert("RGB").save(os.path.join(OUT, "social-preview.png"))
    write_ico(icon)
    print("written to", OUT, "and", ICO_OUT)


if __name__ == "__main__":
    main()
