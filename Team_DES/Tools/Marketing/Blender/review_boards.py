"""Assemble the internal 1080p delivery boards. Run with Windows Python and Pillow."""
import os
from pathlib import Path
from shutil import copyfile

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[3]
WORK = Path(os.environ.get("TWIN_EDGE_GEM_WORK", ROOT / "Marketing/Blender/Working"))
OUTPUT = Path(os.environ.get("TWIN_EDGE_GEM_OUTPUT", ROOT / "Marketing/Output/CinematicEngineComparison"))
EARLIER = ROOT / "Marketing/Output/LookDevelopment"


def font(size, bold=False):
    return ImageFont.truetype(str(Path(os.environ["WINDIR"]) / "Fonts" /
                                  ("segoeuib.ttf" if bold else "segoeui.ttf")), size)


def board(title):
    image = Image.new("RGB", (1920, 1080), "#11171c")
    ImageDraw.Draw(image).text((48, 28), title, font=font(43, True), fill="#e7eced")
    return image


def plate(board_image, source, x, y, width, caption):
    with Image.open(source) as src:
        tile = src.convert("RGB").resize((width, round(width*9/16)), Image.Resampling.LANCZOS)
    board_image.paste(tile, (x, y))
    ImageDraw.Draw(board_image).text((x, y+tile.height+8), caption, font=font(25), fill="#dbe5e8")


def assemble():
    OUTPUT.mkdir(exist_ok=True, parents=True)
    copyfile(WORK / "Unity-D02-final.png", OUTPUT / "Gem-Unity-D.png")
    image = board("The Gem   /   Renderer comparison")
    draw = ImageDraw.Draw(image)
    draw.text((48, 106), "Matched D02   /   same camera, capture pose and geometry", font=font(28), fill="#9eb6c0")
    for index, (name, caption) in enumerate([
        ("Gem-Unity-D", "Unity URP  /  Style D"),
        ("Gem-Blender-EEVEE", "Blender EEVEE  /  Style D"),
        ("Gem-Blender-Cycles", "Blender Cycles CPU  /  Style D"),
    ]):
        plate(image, OUTPUT / (name+".png"), 48+615*index, 160, 594, caption)
    draw.text((48, 582), "R1 references   /   earlier camera and actor poses", font=font(28), fill="#9eb6c0")
    for index, label in enumerate(["Baseline", "A"]):
        plate(image, EARLIER / ("L02-Gem-"+label+".png"), 48+615*index, 637, 594, "Unity  /  "+label)
    image.save(OUTPUT / "Compare-Engines.jpg", quality=95)
    image = board("The Gem   /   Unity composition studies")
    plate(image, WORK / "Unity-D02.png", 48, 145, 1136, "D02   /   Character confrontation     ·     selected for the matched renders")
    plate(image, WORK / "Unity-D01.png", 1220, 113, 650, "D01   /   Gem close-up")
    plate(image, WORK / "Unity-D03.png", 1220, 593, 650, "D03   /   Low angle")
    image.save(OUTPUT / "Compare-Composition.jpg", quality=95)


if __name__ == "__main__":
    assemble()
