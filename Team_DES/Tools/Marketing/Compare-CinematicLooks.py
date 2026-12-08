"""Build labeled internal look-development boards from a completed Unity take."""
import argparse
import json
from pathlib import Path
from shutil import copyfile

from PIL import Image, ImageDraw, ImageFont

SCENES = ("L01-Travellers", "L02-Gem", "L03-Corridor")
STYLES = ("Baseline", "A", "B", "C")
FONT = "Assets/Game/UI/Fonts/NotoSansKR-Regular.otf"


def tile(board, image, x, y, width, label):
    height = width * 9 // 16
    board.paste(image.resize((width, height), Image.Resampling.LANCZOS), (x, y + 40))
    ImageDraw.Draw(board).text((x + 12, y + 3), label, fill="ivory", font=ImageFont.truetype(FONT, 23))


def publish(take, output):
    output.mkdir(parents=True, exist_ok=True)
    overview = Image.new("RGB", (2560, 1200), "#20242a")
    for row, scene in enumerate(SCENES):
        board = Image.new("RGB", (1920, 1160), "#20242a")
        reference = None
        for col, style in enumerate(STYLES):
            path = take / f"{scene}-{style}.png"
            receipt = json.loads(path.with_suffix(".json").read_text())
            lock = [receipt[k] for k in ("poses", "feet", "hazard", "gem")]
            lock.append({k: v for k, v in receipt["camera"].items() if k != "allowHDR"})
            if reference is None:
                reference = lock
            if reference != lock:
                raise ValueError(f"Shot changed in {path}")
            with Image.open(path) as frame:
                frame.load()
                if frame.size != (1920, 1080):
                    raise ValueError(path)
                tile(board, frame, col % 2 * 960, col // 2 * 580, 960, style)
                tile(overview, frame, col * 640, row * 400, 640, f"{scene}  /  {style}")
            copyfile(path, output / path.name)
        board.save(output / f"Compare-{scene.split('-')[1]}.png")
    overview.save(output / "Compare-All-Styles.jpg", quality=94, subsampling=0)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("take", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    publish(args.take, args.output)
