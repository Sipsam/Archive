"""Build six internal review stills from local media. Requires Pillow and FFmpeg on Windows."""
import io
import os
import subprocess
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageOps

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Presentation/Working/AdvertisementReset"
HUMAN = "Marketing/RealPlayerGameplay.mp4"
GEM = "Marketing/Output/CinematicProduction/title.mp4"
FOOTAGE = "Marketing/Footage"
INK, PAPER, RED, BLUE, CYAN, GOLD = "#141619", "#f4f1e9", "#ed5348", "#6093ff", "#89d9e5", "#edbc58"
HEAD = Path(os.environ["WINDIR"]) / "Fonts/impact.ttf"
BODY = ROOT / "Assets/Game/UI/Fonts/NotoSansKR-Regular.otf"


def frame(path, seconds):
    data = subprocess.check_output(["ffmpeg", "-v", "error", "-ss", str(seconds), "-i",
                                    str(ROOT / path), "-frames:v", "1", "-f", "image2pipe",
                                    "-vcodec", "png", "-"])
    return Image.open(io.BytesIO(data)).convert("RGB")


def label(canvas, xy, value, size, color=PAPER, font=HEAD):
    ImageDraw.Draw(canvas).text(xy, value, font=ImageFont.truetype(str(font), size),
                                fill=color, anchor="lt")


def panel(canvas, source, box, region=None):
    x, y, w, h = box
    if region:
        source = source.crop(region)
    canvas.paste(ImageOps.fit(source, (w, h), method=Image.Resampling.LANCZOS), (x, y))


def rule(canvas, box, color):
    ImageDraw.Draw(canvas).rectangle(box, fill=color)


def canvas(color=INK):
    return Image.new("RGB", (1920, 1080), color)


def identity():
    im = canvas()
    shot = frame(f"{FOOTAGE}/TE-strike/sequence-strike-01/view.mp4", 0.5)
    panel(im, shot, (705, 0, 1215, 1080))
    for y, top, bottom, color in [(95, "TWO", "PLAYERS.", PAPER), (415, "ONE", "GEM.", CYAN),
                                   (730, "ONE", "WINNER.", PAPER)]:
        label(im, (72, y), top, 100, color)
        label(im, (72, y+100), bottom, 158, color)
    return im


def cooperate():
    im = canvas(PAPER)
    shot = frame(f"{FOOTAGE}/TE-timber/sequence-timber-04/view.mp4", 0.65)
    panel(im, shot, (0, 0, 1920, 760))
    rule(im, (0, 750, 959, 764), RED)
    rule(im, (960, 750, 1919, 764), BLUE)
    label(im, (65, 810), "COOPERATE", 218, INK)
    label(im, (1280, 873), "두 끝을 잡아야", 52, INK, BODY)
    label(im, (1280, 945), "길이 열린다.", 52, INK, BODY)
    return im


def turning():
    im = canvas()
    shot = frame(HUMAN, 1122)
    alias = (928, 379, 999, 416)
    shot.paste(shot.crop(alias).filter(ImageFilter.GaussianBlur(12)), alias)
    panel(im, shot, (750, 0, 1170, 1080), (435, 60, 1485, 953))
    label(im, (70, 220), "ONE", 260)
    label(im, (70, 470), "GEM.", 270, CYAN)
    label(im, (78, 860), "하지만 보석은 하나뿐.", 49, PAPER, BODY)
    return im


def compete():
    im = canvas()
    river = frame(HUMAN, 1811)
    panel(im, river, (0, 0, 948, 803), (485, 401, 920, 782))
    panel(im, river, (972, 0, 948, 803), (875, 401, 1310, 782))
    rule(im, (0, 795, 947, 808), BLUE)
    rule(im, (972, 795, 1919, 808), RED)
    label(im, (68, 854), "COMPETE", 193)
    label(im, (1160, 910), "같은 강, 각자의 결승.", 53, PAPER, BODY)
    return im


def conquer():
    im = canvas(PAPER)
    label(im, (60, 35), "CONQUER", 164, INK)
    label(im, (1350, 95), "보석이 주인을 바꾼 순간", 40, INK, BODY)
    for x, stamp, region, caption, timecode, accent in [
        (0, 1867, (690, 393, 1300, 789), "A   /   RED", "31:07", RED),
        (980, 1875, (740, 393, 1350, 789), "B   /   BLUE", "31:15", BLUE),
    ]:
        panel(im, frame(HUMAN, stamp), (x, 242, 940, 610), region)
        rule(im, (x, 840, x+939, 852), accent)
        label(im, (x+58, 902), caption, 99, INK)
        label(im, (x+680, 938), timecode, 50, INK)
    ImageDraw.Draw(im).polygon([(930, 524), (984, 552), (930, 580)], fill=GOLD)
    return im


def brand():
    im = canvas()
    shot = frame(GEM, 1)
    panel(im, shot, (0, 0, 1920, 1080))
    label(im, (65, 449), "TWIN EDGE", 287)
    label(im, (70, 906), "COOPERATE. COMPETE. CONQUER.", 76, CYAN)
    label(im, (70, 1010), "함께 시작하고, 혼자 승리하라.", 39, PAPER, BODY)
    return im


def main():
    folder = OUT / "StyleFrames"
    folder.mkdir(parents=True, exist_ok=True)
    board = Image.new("RGB", (2320, 2110), INK)
    label(board, (52, 38), "TWIN EDGE", 86)
    label(board, (1510, 71), "ADVERTISEMENT   /   STYLE FRAMES", 48)
    for i, (name, build, tc) in enumerate([
        ("Game-Identity", identity, "00:03"), ("Cooperate", cooperate, "00:11"),
        ("Turning-Point", turning, "00:45"), ("Compete", compete, "00:51"),
        ("Conquer", conquer, "01:28"), ("Final-Brand", brand, "01:46"),
    ]):
        im = build()
        im.save(folder / f"{i+1:02d}-{name}.jpg", quality=95, subsampling=0)
        x, y = 52 + i%2*1125, 168 + i//2*643
        board.paste(im.resize((1096, 616), Image.Resampling.LANCZOS), (x, y))
        label(board, (x, y+618), tc, 23)
    board.save(OUT / "Advertisement-StyleBoard.jpg", quality=94, subsampling=0)


if __name__ == "__main__":
    main()
