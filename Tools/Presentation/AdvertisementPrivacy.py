"""Prepare the selected human takes. OpenCV template detection runs on the native timeline."""

import subprocess

import cv2
import numpy as np

HUMAN = "Marketing/RealPlayerGameplay.mp4"
TAKES = [
    (322, 180),
    (392, 180),
    (609, 135),
    (1808, 210),
    (1143, 180),
    (1865, 360),
    (2366, 150),
    (3605, 210),
]


def gray(start, count):
    data = subprocess.check_output(
        [
            "ffmpeg",
            "-v",
            "error",
            "-xerror",
            "-ss",
            str(start),
            "-i",
            HUMAN,
            "-an",
            "-vf",
            "fps=30,scale=960:510,format=gray",
            "-frames:v",
            str(count),
            "-f",
            "rawvideo",
            "-",
        ]
    )
    return np.frombuffer(data, np.uint8).reshape(count, 510, 960)


def prepare(folder):
    sample = gray(1875, 1)[0]
    templates = [sample[183:197, 465:496], sample[179:197, 559:600]]
    for start, count in TAKES:
        # Encode the trimmed cleaned source once for both sizes and the two comparison stills.
        dest = folder / f"human-{start}.mp4"
        masks = []
        for n, frame in enumerate(gray(start, count)):
            boxes = []
            for template in templates:
                variants = [
                    cv2.resize(template, None, fx=k, fy=k) for k in (0.68, 0.84, 1.0)
                ]
                confidence, (x, y), template = max(
                    (
                        (
                            *cv2.minMaxLoc(
                                cv2.matchTemplate(frame[15:], v, cv2.TM_CCOEFF_NORMED)
                            )[1::2],
                            v,
                        )
                        for v in variants
                    ),
                    key=lambda result: result[0],
                )
                if confidence > 0.49:
                    h, w = template.shape
                    boxes.append((2 * x - 6, 2 * y + 24, 2 * w + 12, 2 * h + 12))
            if start == 3605 and n >= 108:
                boxes.append((888, 274, 144, 60))
            masks.append(boxes)
        # Each overlay is present only on its matched frame(s). At this resolution
        # the floating aliases have constant pixel size but their positions can jump.
        spans = {}
        for n, boxes in enumerate(masks):
            for box in boxes:
                events = spans.setdefault(box, [])
                if events and events[-1][1] == n - 1:
                    events[-1][1] = n
                else:
                    events.append([n, n])

        def timestamp(n):
            cs = n * 100 // 30
            return f"0:00:{cs // 100:02}.{cs % 100:02}"

        header = """[Script Info]
ScriptType: v4.00+
PlayResX: 1920
PlayResY: 1020
[V4+ Styles]
Format: Name,Fontname,Fontsize,PrimaryColour,SecondaryColour,OutlineColour,BackColour,Bold,Italic,Underline,StrikeOut,ScaleX,ScaleY,Spacing,Angle,BorderStyle,Outline,Shadow,Alignment,MarginL,MarginR,MarginV,Encoding
Style: Mask,Arial,20,&H00FFFFFF,&H0,&H0,&H0,0,0,0,0,100,100,0,0,1,0,0,7,0,0,0,1
[Events]
Format: Layer,Start,End,Style,Name,MarginL,MarginR,MarginV,Effect,Text
"""
        lines = []
        for (x, y, w, h), events in spans.items():
            for a, b in events:
                shape = rf"{chr(123)}\an7\pos({x},{y})\p1{chr(125)}m 0 0 l {w} 0 {w} {h} 0 {h}"
                lines.append(
                    f"Dialogue: 0,{timestamp(a)},{timestamp(b + 1)},Mask,,0,0,0,,{shape}"
                )
        ass = folder / f"mask-{start}.ass"
        ass.write_text(header + "\n".join(lines) + "\n", "utf8")
        encode(start, count, ass, dest)


def encode(start, count, ass, dest):
    temp = dest.with_suffix(".writing.mp4")
    subprocess.run(
        [
            "ffmpeg",
            "-v",
            "error",
            "-xerror",
            "-y",
            "-ss",
            str(start),
            "-i",
            HUMAN,
            "-an",
            "-filter_complex_threads",
            "4",
            "-filter_complex",
            f"[0:v]fps=30,split=3[v][soft][mask];[soft]gblur=sigma=17[b];[mask]lutyuv=y=0:u=128:v=128,ass={ass.as_posix()},format=gray,lut=y='if(gt(val,128),255,0)'[m];[b][m]alphamerge[patch];[v][patch]overlay,crop=1920:990:0:30,"
            "eq=saturation=0.97,pad=1920:1080:0:44:color=0x15171c",
            "-frames:v",
            str(count),
            "-c:v",
            "libx264",
            "-threads",
            "6",
            "-preset",
            "veryfast",
            "-crf",
            "13",
            "-pix_fmt",
            "yuv420p",
            str(temp),
        ],
        check=True,
    )
    temp.replace(dest)
