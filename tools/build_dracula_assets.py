from pathlib import Path
from PIL import Image, ImageEnhance, ImageFilter, ImageOps

ROOT = Path(__file__).resolve().parents[1]
source_path = ROOT / "Dracula/images/character/dracula_source.png"
cover_path = ROOT / "marketing/dracula-nexus-cover.png"
charui = ROOT / "Dracula/images/charui"

source = Image.open(source_path).convert("RGBA")


def contain_character(size: tuple[int, int], scale: float = 0.94) -> Image.Image:
    target_w, target_h = size
    bbox = source.getbbox()
    cropped = source.crop(bbox)
    max_w = int(target_w * scale)
    max_h = int(target_h * scale)
    cropped.thumbnail((max_w, max_h), Image.Resampling.LANCZOS)
    result = Image.new("RGBA", size, (0, 0, 0, 0))
    result.alpha_composite(cropped, ((target_w - cropped.width) // 2, target_h - cropped.height))
    return result


def gothic_backdrop(size: tuple[int, int]) -> Image.Image:
    w, h = size
    layer = Image.new("RGBA", size, (12, 8, 18, 255))
    glow = Image.new("RGBA", size, (0, 0, 0, 0))
    pixels = glow.load()
    for y in range(h):
        for x in range(w):
            dx = (x - w * 0.58) / max(1, w)
            dy = (y - h * 0.38) / max(1, h)
            strength = max(0.0, 1.0 - (dx * dx + dy * dy) ** 0.5 * 2.5)
            pixels[x, y] = (120, 8, 32, int(190 * strength))
    layer.alpha_composite(glow.filter(ImageFilter.GaussianBlur(max(3, w // 18))))
    return layer


# Full-resolution transparent combat sprite.
source.save(ROOT / "Dracula/images/character/dracula.png", optimize=True)

# Character-select portrait.
select = gothic_backdrop((132, 195))
select.alpha_composite(contain_character((132, 195), 0.98))
select.convert("RGB").save(charui / "char_select_char_name.png", optimize=True)

locked = ImageEnhance.Brightness(ImageOps.grayscale(select.convert("RGB")).convert("RGB")).enhance(0.42)
locked.save(charui / "char_select_char_name_locked.png", optimize=True)

# Bust icons for the top panel and map marker.
bbox = source.getbbox()
bust = source.crop((bbox[0] + int((bbox[2] - bbox[0]) * 0.24), bbox[1],
                    bbox[2] - int((bbox[2] - bbox[0]) * 0.10),
                    bbox[1] + int((bbox[3] - bbox[1]) * 0.56)))
bust.thumbnail((118, 118), Image.Resampling.LANCZOS)
icon = Image.new("RGBA", (128, 128), (0, 0, 0, 0))
icon.alpha_composite(bust, ((128 - bust.width) // 2, 128 - bust.height))
icon.save(charui / "character_icon_char_name.png", optimize=True)
icon.save(charui / "map_marker_char_name.png", optimize=True)

# Mod-menu thumbnail from the already generated launch artwork.
cover = Image.open(cover_path).convert("RGB")
side = min(cover.size)
left = max(0, cover.width - side)
cover = cover.crop((left, 0, left + side, side)).resize((420, 420), Image.Resampling.LANCZOS)
cover.save(ROOT / "Dracula/mod_image.png", optimize=True)
