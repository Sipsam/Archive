"""Compose the approved trailer still. Run from the project root with FFmpeg and Pillow."""

import hashlib
import io
import subprocess
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont, PngImagePlugin


def require_hash(path, expected):
    with path.open("rb") as stream:
        if hashlib.file_digest(stream, "sha256").hexdigest() != expected:
            raise ValueError(f"Unexpected source: {path}")


def main():
    delivery = Path("Marketing/Output/Final")
    source = delivery / "TwinEdge-Trailer-NoText-1080p.mp4"
    font = Path("Assets/Game/UI/Fonts/NotoSansKR-Regular.otf")
    require_hash(source, "8653b8f86444e1771a1bc9f92a46015f535e0f53297ee8b5feff761a902afc08")
    require_hash(font, "69975a0ac8472717870aefeab0a4d52739308d90856b9955313b2ad5e0148d68")

    # At 30 CFR, 56.8 s selects master frame 1704 (owner03.mp4 frame 25).
    data = subprocess.check_output([
        "ffmpeg", "-v", "error", "-ss", "56.800", "-i", str(source),
        "-frames:v", "1", "-vf", "zscale=t=iec61966-2-1:m=gbr:r=full,format=gbrp,format=rgb24",
        "-c:v", "png", "-f", "image2pipe", "-",
    ])
    with Image.open(io.BytesIO(data)) as still:
        draw = ImageDraw.Draw(still)
        draw.text((960, 92), "TWIN EDGE", anchor="mt", font=ImageFont.truetype(str(font), 154),
                  fill="#f5efdf", stroke_width=2, stroke_fill="#272827")
        draw.rectangle((844, 242, 1076, 247), fill="#c3a469")
        profile = PngImagePlugin.PngInfo()
        profile.add(b"sRGB", bytes([0]))
        still.save(delivery / "TwinEdge-Trailer-Thumbnail.png", pnginfo=profile)


if __name__ == "__main__":
    main()
