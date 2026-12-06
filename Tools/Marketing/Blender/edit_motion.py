"""Encode the internal R3 cuts and assemble the boards after Blender rendering."""

from pathlib import Path
import subprocess
import sys

from PIL import Image, ImageDraw
from review_boards import font

ROOT = Path(__file__).resolve().parents[3]
WORK = ROOT / "Marketing/Blender/Working/Motion"
OUT = ROOT / "Marketing/Output/CinematicMotion"
OUT.mkdir(exist_ok=True)
AUDIO = ROOT / "Assets/Game/Audio"
SOURCES = [
    AUDIO / "CourseClips/Cavern.ogg",
    AUDIO / "CourseClips/WhispersInTheFog.ogg",
    AUDIO / "Clips/coin3.wav",
]
PICKS = (24, 73, 126, 161, 189, 228)
LABELS = ("Crystal", "Shared goal", "Reach", "Recognition", "Contact", "Aftermath")


def encode(mode):
    final = mode == "review"
    frames = [WORK / mode / f"f{i:04}.jpg" for i in range(0, 240, 1 if final else 2)]
    assert all(p.is_file() for p in frames)
    dest = OUT / (
        "TwinEdge-Gem-Motion-Review.mp4" if final else "TwinEdge-Gem-Animatic.mp4"
    )
    args = [
        "ffmpeg",
        "-hide_banner",
        "-loglevel",
        "error",
        "-y",
        "-f",
        "image2pipe",
        "-vcodec",
        "mjpeg",
        "-framerate",
        "30" if final else "15",
        "-i",
        "pipe:0",
    ]
    if final:
        for path in SOURCES:
            args.extend(["-i", str(path)])
        mix = (
            "[1:a]aresample=48000,atrim=duration=8,volume=0.32,afade=in:d=0.45,"
            "afade=out:st=6.95:d=0.65[a];"
            "[2:a]aresample=48000,atrim=start=9:duration=4.20,asetpts=PTS-STARTPTS,"
            "volume=0.21,afade=in:d=1.65,afade=out:st=3.9:d=0.30,adelay=96000S:all=1[b];"
            "[3:a]aresample=48000,volume=0.60,adelay=305600S:all=1[c];"
            "[a][b][c]amix=inputs=3:normalize=0,atrim=end_sample=384000[mix]"
        )
        args.extend(
            [
                "-filter_complex",
                mix,
                "-map",
                "0:v",
                "-map",
                "[mix]",
                "-c:a",
                "aac",
                "-b:a",
                "256k",
                "-ar",
                "48000",
                "-ac",
                "2",
            ]
        )
    # JPEG display values are sRGB. Convert the transfer as well as the matrix.
    vf = (
        "format=gbrp,zscale=pin=bt709:tin=iec61966-2-1:min=gbr:rin=full:"
        "p=bt709:t=bt709:m=bt709:r=limited,format=yuv420p"
    )
    args.extend(
        [
            "-vf",
            vf,
            "-c:v",
            "libx264",
            "-crf",
            "17",
            "-preset",
            "medium",
            "-colorspace",
            "bt709",
            "-color_primaries",
            "bt709",
            "-color_trc",
            "bt709",
            "-movflags",
            "+faststart",
            "-metadata",
            "title=Twin Edge - Staged gem acquisition",
            "-metadata",
            "comment=Internal staged cinematic. Offline actor performance and cinematic Foley.",
            str(dest),
        ]
    )
    with subprocess.Popen(args, stdin=subprocess.PIPE) as proc:
        for frame in frames:
            proc.stdin.write(frame.read_bytes())
        proc.stdin.close()
        if proc.wait():
            raise RuntimeError("Encode failed")


def boards():
    for paired in (False, True):
        width, height = (640, 360)
        gap = 16
        cols, rows = (2, 6) if paired else (3, 2)
        stride = height + 57
        sheet = Image.new(
            "RGB", (cols * (width + gap) + gap, 72 + rows * stride), "#10161c"
        )
        d = ImageDraw.Draw(sheet)
        d.text(
            (gap, 14),
            "Matched frames   /   EEVEE and Cycles CPU"
            if paired
            else "Twin Edge   /   Staged gem acquisition",
            font=font(30, True),
            fill="#e5e8ed",
        )
        for i, (frame, label) in enumerate(zip(PICKS, LABELS)):
            for j, mode in enumerate(("plates", "cycles") if paired else ("review",)):
                x = gap + (j if paired else i % cols) * (width + gap)
                y = 68 + (i if paired else i // cols) * stride
                with Image.open(WORK / mode / f"f{frame:04}.jpg") as im:
                    sheet.paste(
                        im.resize((width, height), Image.Resampling.LANCZOS), (x, y)
                    )
                engine = "Cycles" if mode == "cycles" else "EEVEE"
                d.text(
                    (x, y + height + 5),
                    f"G0{i + 1}   {label}   /   f{frame}   /   {engine}",
                    font=font(22),
                    fill="#cfdae5",
                )
        sheet.save(
            OUT
            / (
                "Gem-EEVEE-Cycles-Comparison.jpg"
                if paired
                else "Gem-Motion-Keyframes.jpg"
            ),
            quality=95,
        )


if __name__ == "__main__":
    if sys.argv[-1] == "boards":
        boards()
    else:
        assert sys.argv[-1] in ("animatic", "review")
        encode(sys.argv[-1])
