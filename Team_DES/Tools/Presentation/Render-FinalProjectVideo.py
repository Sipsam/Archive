"""Render the entire course submission as Assembly.mp4 for review before delivery."""

import hashlib
import importlib.util
import json
import os
from pathlib import Path
import sys
import wave

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
os.chdir(ROOT)
spec = importlib.util.spec_from_file_location(
    "trailer", "Tools/Marketing/Render-CinematicFinal.py"
)
trailer = importlib.util.module_from_spec(spec)
sys.dont_write_bytecode = True
spec.loader.exec_module(trailer)
R1 = "--r1" in sys.argv
MANIFEST = (
    "FinalProjectVideo-R1-Manifest.json" if R1 else "FinalProjectVideoManifest.json"
)
EDIT = json.loads((Path("Tools/Presentation") / MANIFEST).read_text("utf8"))
WORK = Path("Docs/Development/Presentation") / ("V2" if R1 else "V1")
WORK.mkdir(parents=True, exist_ok=True)
SHOTS = EDIT["shots"]


def verify_inputs():
    files = {EDIT["font"]: EDIT["fontSHA256"]}
    for shot in SHOTS:
        if "input" in shot:
            files[shot["input"]] = shot["sha256"]
            files[shot["audio"]] = shot["pcmSHA256"]
    files.update({m["path"]: m["sha256"] for m in EDIT["music"]})
    for path, digest in files.items():
        with open(path, "rb") as stream:
            if hashlib.file_digest(stream, "sha256").hexdigest() != digest.lower():
                raise ValueError(f"Changed input: {path}")


def graphic(shot, words, index):
    card = shot["captureClass"] == "card"
    im = Image.new("RGBA", (1920, 1080), "#15242E" if card else (0, 0, 0, 0))
    d = ImageDraw.Draw(im)

    def label(x, y, string, size, color, anchor="lm"):
        d.text(
            (x, y),
            string,
            font=ImageFont.truetype(EDIT["font"], size),
            fill=color,
            anchor=anchor,
        )

    if card:
        label(960, 388, "양날의검", 45, "#ECC784", "mm")
        label(960, 517, "TWIN EDGE", 156, "#FAF8F1", "mm")
        d.line((900, 633, 1020, 633), fill="#ECC784", width=4)
        label(960, 716, words, 56, "#FAF8F1", "mm")
        if shot["id"] == "P03":
            label(
                960,
                807,
                "둘이서 보석을 찾고, 한 명만 들고 돌아온다",
                43,
                "#CEE0E4",
                "mm",
            )
    elif words and R1:
        # Keep the bottom inventory and top-centre event banners readable.
        inset = shot.get("layout") == "inset"
        title = shot["category"] == "TWIN EDGE"
        lower = shot.get("captionPosition") == "lowerRight"
        x = 720 if lower else 96
        y = 449 if inset else 85
        if lower:
            y = 854
            horizontal = np.clip((np.arange(1920) - 480) / 240, 0, 1)
            vertical = np.minimum(
                np.clip((np.arange(1080) - 690) / 154, 0, 1),
                np.clip((1040 - np.arange(1080)) / 72, 0, 1),
            )
            im.putalpha(
                Image.fromarray((202 * vertical[:, None] * horizontal).astype("uint8"))
            )
        elif not inset:
            horizontal = np.clip((1460 - np.arange(1920)) / 480, 0, 1)
            vertical = np.clip((355 - np.arange(1080)) / 180, 0, 1)
            im.putalpha(
                Image.fromarray((216 * vertical[:, None] * horizontal).astype("uint8"))
            )
        accent = "#FFCF81" if shot["masterFrames"][0] < 1545 else "#A7EAF1"
        d.line((x, y + 1, x + 45, y + 1), fill=accent, width=5)
        label(x + 64, y, shot["category"], 64 if title else 36, accent)
        d.text(
            (x, y + 86),
            words,
            font=ImageFont.truetype(EDIT["font"], 56 if inset else 60),
            anchor="lm",
            fill="#FFFFFF",
            stroke_width=1,
            stroke_fill="#FFFFFF",
        )
    elif words:
        font = ImageFont.truetype(EDIT["font"], 46)
        w = max(260, round(d.textlength(words, font=font)) + 74)
        x = (1920 - w) // 2
        d.rounded_rectangle((x, 803, x + w, 929), radius=12, fill=(12, 23, 31, 225))
        label(x + 36, 834, shot["category"], 28, "#FFDA92")
        label(x + 36, 886, words, 46, "#FFFFFF")
    path = WORK / f"{shot['id']}-{index}.png"
    im.save(path)
    return path


def render(shot):
    start, end = shot["masterFrames"]
    frames = end - start
    args = []
    if shot["captureClass"] == "card":
        args = ["-loop", "1", "-framerate", "30", "-i", graphic(shot, shot["text"], 0)]
        graph = "[0:v]scale=out_color_matrix=bt709,format=yuv420p"
    else:
        args = ["-copyts", "-threads", "3", "-i", shot["input"]]
        pts = shot["sourcePts"][0]
        graph = f"[0:v]trim=start_pts={pts},setpts=PTS-STARTPTS,fps=30"
        if shot["sourceKey"] == "SH14_B" and not R1:
            # The last receiver frames pan right. Limit the sharp region to the
            # approved center by then, keeping surrounding wall context defocused.
            graph += (
                ",split[base][soft];[soft]gblur=sigma=25,split=3[l][r][move];"
                "[l]crop=268:210:0:93[left];[r]crop=210:210:430:93[right];"
                "[move]crop=52:210:268:93[margin];"
                "[base][left]overlay=0:93[vl];[vl][right]overlay=430:93[vr];"
                "[vr][margin]overlay=268:93:enable='gte(n,35)',fillborders=bottom=24:mode=smear"
            )
        elif shot["crop"]:
            graph += ",crop=" + shot["crop"]
        elif shot["captureClass"] == "player":
            graph += ",fillborders=bottom=22:mode=smear"
        if shot["transfer"] == "iec61966-2-1":
            graph += ",zscale=transferin=iec61966-2-1:transfer=709:primariesin=709:primaries=709:matrixin=709:matrix=709"
        if shot.get("layout") == "inset":
            width = 456 if shot["sourceKey"] == "SH14_B" else 1000
            graph += (
                f",scale={width}:-2,pad=1920:1080:1324-iw/2:(oh-ih)/2:"
                "color=0x15242E,setsar=1"
            )
        else:
            graph += ",scale=1920:1080,setsar=1"
        for index, (a, b, words) in enumerate(
            shot.get("cues", [[0, frames, shot["text"]]])
        ):
            if words:
                args += ["-i", graphic(shot, words, index)]
                graph += f"[layer{index}];[layer{index}][{index + 1}:v]overlay=enable='between(n,{a},{b - 1})'"
    target = WORK / (shot["id"] + ".mp4")
    trailer.ff(
        [
            "-v",
            "error",
            *args,
            "-filter_complex_threads",
            3,
            "-filter_complex",
            graph + ",setsar=1,format=yuv420p[out]",
            "-map",
            "[out]",
            "-an",
            "-frames:v",
            frames,
            "-c:v",
            "libx264",
            "-preset",
            "veryfast",
            "-crf",
            18,
            "-profile:v",
            "high",
            "-bf",
            0,
            "-threads",
            5,
            "-color_range",
            "tv",
            "-colorspace",
            "bt709",
            "-color_trc",
            "bt709",
            "-color_primaries",
            "bt709",
            "-video_track_timescale",
            30000,
            target,
        ]
    )
    print(shot["id"], flush=True)


def mix():
    samples = EDIT["frames"] * 1600
    field = np.zeros((samples, 2), np.float32)
    for s in SHOTS:
        if "audio" in s:
            a, b = s["pcmSamples"]
            first, last = s["masterFrames"]
            clip = trailer.read_audio(s["audio"])[a:b].copy()
            clip[:160] *= np.linspace(0, 1, 160)[:, None]
            clip[-160:] *= np.linspace(1, 0, 160)[:, None]
            field[first * 1600 : last * 1600] = 0.85 * clip
    for m in EDIT["music"]:
        a, b = (f * 1600 for f in m["masterFrames"])
        first = round(m["startSeconds"] * 48000)
        music = trailer.read_audio(m["path"])[first : first + b - a].copy() * m["gain"]
        music[:24000] *= np.linspace(0, 1, 24000)[:, None]
        music[-48000:] *= np.linspace(1, 0, 48000)[:, None]
        for duck in m.get("ducks", []):
            lo, hi = (f * 1600 - a for f in duck["frames"])
            ramp = 9600
            gain = duck["gain"]
            music[lo - ramp : lo] *= np.linspace(1, gain, ramp)[:, None]
            music[lo:hi] *= gain
            music[hi : hi + ramp] *= np.linspace(gain, 1, ramp)[:, None]
        field[a:b] += music
    with wave.open(str(WORK / "mix.wav"), "wb") as out:
        out.setparams((2, 2, 48000, 0, "NONE", ""))
        trailer.write_pcm(out, field)


def assemble():
    listing = WORK / "cuts.ffconcat"
    listing.write_text(
        "ffconcat version 1.0\n"
        + "".join(
            f"file '{s['id']}.mp4'\nduration {(s['masterFrames'][1] - s['masterFrames'][0]) / 30:.9f}\n"
            for s in SHOTS
        ),
        "utf8",
    )
    trailer.ff(
        [
            "-v",
            "error",
            "-f",
            "concat",
            "-safe",
            0,
            "-i",
            listing,
            "-i",
            WORK / "mix.wav",
            "-map",
            "0:v",
            "-map",
            "1:a",
            "-af",
            "loudnorm=I=-16:LRA=11:TP=-2.2,aresample=48000,volume=-1.24dB",
            "-c:v",
            "copy",
            "-c:a",
            "aac",
            "-b:a",
            "256k",
            "-ar",
            48000,
            "-movflags",
            "+faststart",
            WORK / "Assembly.mp4",
        ]
    )


if __name__ == "__main__":
    verify_inputs()
    mix()
    for shot in SHOTS:
        render(shot)
    assemble()
