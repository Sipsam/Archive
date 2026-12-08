"""Make the R1 review sheets and frame-accurate timeline from the reviewed assembly."""

import csv
import io
import json
from pathlib import Path
import subprocess
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Presentation/Output"
EDIT = json.loads(
    (ROOT / "Tools/Presentation/FinalProjectVideo-R1-Manifest.json").read_text("utf8")
)
FONT = str(ROOT / EDIT["font"])


def still(path, frame, width):
    raster = subprocess.check_output(
        [
            "ffmpeg",
            "-v",
            "error",
            "-ss",
            f"{frame / 30:.6f}",
            "-i",
            str(path),
            "-frames:v",
            "1",
            "-vf",
            f"scale={width}:-2:flags=lanczos",
            "-f",
            "image2pipe",
            "-vcodec",
            "png",
            "-",
        ]
    )
    return Image.open(io.BytesIO(raster)).convert("RGB")


def write_review(movie):
    shots = EDIT["shots"]
    sheet = Image.new("RGB", (1440, 9 * 235), "#15242E")
    pen = ImageDraw.Draw(sheet)
    small = ImageFont.truetype(FONT, 18)
    with (OUT / "FinalProjectVideo-R1-Timeline.csv").open(
        "w", encoding="utf-8-sig", newline=""
    ) as f:
        rows = csv.writer(f)
        rows.writerow(
            [
                "shot",
                "inFrame",
                "outFrameExclusive",
                "startSeconds",
                "endSeconds",
                "view",
                "source",
                "take",
                "sourcePTS",
                "timeBase",
                "pcmSamples",
                "event",
                "category",
                "captionCuesLocalFrames",
            ]
        )
        for i, s in enumerate(shots):
            a, b = s["masterFrames"]
            cues = s.get("cues", [[0, b - a, s["text"]]] if s["text"] else [])
            rows.writerow(
                [
                    s["id"],
                    a,
                    b,
                    f"{a / 30:.3f}",
                    f"{b / 30:.3f}",
                    s["captureClass"],
                    s["sourceKey"],
                    s.get("take"),
                    s.get("sourcePts"),
                    s.get("timeBase"),
                    s.get("pcmSamples"),
                    s["event"],
                    s["category"],
                    json.dumps(cues, ensure_ascii=False),
                ]
            )
            x, y = i % 4 * 360, i // 4 * 235
            # Show both runners in the air during the bridge return.
            frame = a + 39 if s["id"] == "R27" else (a + b) // 2
            sheet.paste(still(movie, frame, 360), (x, y))
            pen.text(
                (x + 8, y + 204),
                f"{a / 30:06.2f}s   {s['id']}   {s['category']}",
                font=small,
                fill="white",
            )
    sheet.save(OUT / "FinalProjectVideo-R1-ContactSheet.jpg", quality=94)
    old = OUT / "TwinEdge-FinalProject-Gameplay-1080p.mp4"
    comparison = Image.new("RGB", (1920, 924), "#15242E")
    draw = ImageDraw.Draw(comparison)
    font = ImageFont.truetype(FONT, 26)
    for x, path, frame, title in [(0, old, 405, "기존"), (960, movie, 327, "R1")]:
        draw.text((x + 18, 8), title + "   960 × 540", font=font, fill="white")
        comparison.paste(still(path, frame, 960), (x, 52))
        draw.text((x + 18, 600), title + "   480 × 270", font=font, fill="white")
        comparison.paste(still(path, frame, 480), (x, 646))
    comparison.save(OUT / "FinalProjectVideo-R1-CaptionComparison.jpg", quality=96)


if __name__ == "__main__":
    write_review(
        Path(sys.argv[1])
        if len(sys.argv) > 1
        else OUT / "TwinEdge-FinalProject-Gameplay-R1-1080p.mp4"
    )
