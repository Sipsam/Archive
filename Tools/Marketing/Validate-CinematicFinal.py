"""Full decode both private masters against the edit clock and encoded shot boundaries."""

from fractions import Fraction
from functools import cache
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess

import numpy as np

os.chdir(Path(__file__).resolve().parents[2])
WORK = Path("Marketing/Working/CinematicFinal")
OUT = Path("Marketing/Output")
EDIT = json.loads(
    Path("Tools/Marketing/CinematicFinalEditManifest.json").read_text("utf8")
)
COUNT = EDIT["frames"]
SAMPLES = COUNT * 1600


def capture(args):
    return subprocess.check_output(list(map(str, args)))


def sha(path):
    with open(path, "rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def levels(path):
    report = subprocess.run(
        [
            "ffmpeg",
            "-hide_banner",
            "-v",
            "info",
            "-nostats",
            "-xerror",
            "-i",
            path,
            "-vn",
            "-af",
            "loudnorm=I=-16:LRA=12:TP=-1.5:print_format=json",
            "-f",
            "null",
            "-",
        ],
        check=True,
        stderr=subprocess.PIPE,
    )
    meter = json.loads(re.findall(rb'\{[^{}]*"input_i"[^{}]*\}', report.stderr)[-1])
    return dict(lufs=float(meter["input_i"]), truePeak=float(meter["input_tp"]))


def audio(path):
    return capture(
        [
            "ffmpeg",
            "-v",
            "error",
            "-xerror",
            "-i",
            path,
            "-vn",
            "-c:a",
            "pcm_s24le",
            "-f",
            "s24le",
            "-",
        ]
    )


def pictures(path):
    # Fixed-size luminance rasters for every decoded presentation frame, in order.
    data = capture(
        [
            "ffmpeg",
            "-v",
            "error",
            "-xerror",
            "-threads",
            2,
            "-reinit_filter",
            0,
            "-i",
            path,
            "-an",
            "-filter_threads",
            2,
            "-vf",
            "scale=96:54,format=gray",
            "-fps_mode",
            "passthrough",
            "-f",
            "rawvideo",
            "-",
        ]
    )
    return np.frombuffer(data, np.uint8).reshape(-1, 96 * 54)


@cache
def reference(path):
    return pictures(path)


def validate(path, clean):
    data = json.loads(
        capture(["ffprobe", "-v", "error", "-show_streams", "-of", "json", path])
    )
    video, sound = data["streams"]
    assert video["width"] == 1920 and video["height"] == 1080
    assert video["codec_name"] == "h264" and video["profile"] == "High"
    assert video["pix_fmt"] == "yuv420p" and video["sample_aspect_ratio"] == "1:1"
    assert video["color_range"] == "tv"
    assert all(
        video[k] == "bt709"
        for k in ("color_space", "color_transfer", "color_primaries")
    )
    assert video["r_frame_rate"] == video["avg_frame_rate"] == "30/1"
    assert (
        sound["codec_name"] == "aac"
        and sound["channels"] == 2
        and sound["sample_rate"] == "48000"
    )
    assert int(sound["duration_ts"]) * Fraction(sound["time_base"]) == Fraction(
        COUNT, 30
    )
    timebase = Fraction(video["time_base"])
    frames = json.loads(
        capture(
            [
                "ffprobe",
                "-v",
                "error",
                "-select_streams",
                "v",
                "-show_entries",
                "frame=pts",
                "-of",
                "json",
                path,
            ]
        )
    )["frames"]
    assert len(frames) == COUNT and all(
        f["pts"] * timebase == Fraction(i, 30) for i, f in enumerate(frames)
    )
    images = pictures(path)
    assert len(images) == COUNT
    low = np.flatnonzero((images < 16).mean(axis=1) > 0.98).tolist()
    assert not low, low
    repeats = (np.flatnonzero((images[1:] == images[:-1]).all(axis=1)) + 1).tolist()
    for shot in EDIT["shots"]:
        a, b = shot["masterFrames"]
        key = shot["id"]
        text = key in EDIT["copy"] or key == "TE-title"
        ref = reference(
            WORK / "master" / (key + ("-clean" if clean and text else "") + ".mp4")
        )
        assert np.array_equal(images[a:b], ref), (key, "assembled images differ")
    pcm = audio(path)
    assert len(pcm) == SAMPLES * 6
    meter = levels(path)
    assert -17 <= meter["lufs"] <= -15 and meter["truePeak"] <= -1
    return dict(
        path=path.as_posix(),
        bytes=path.stat().st_size,
        sha256=sha(path),
        frames=len(images),
        samples=len(pcm) // 6,
        pcmSHA256=hashlib.sha256(pcm).hexdigest(),
        lowFrames=low,
        repeatedThumbnailFrames=repeats,
        **meter,
    )


if __name__ == "__main__":
    mix = WORK / "Cinematic-Final-Mix.wav"
    assert len(audio(mix)) == SAMPLES * 6
    pre = levels(mix)
    assert -17 <= pre["lufs"] <= -15 and pre["truePeak"] <= -1.5
    results = [
        validate(
            OUT / ("TwinEdge-Cinematic-Trailer-" + name + "Review-1080p.mp4"),
            bool(name),
        )
        for name in ("", "Clean-")
    ]
    assert results[0]["pcmSHA256"] == results[1]["pcmSHA256"]
    report = dict(preEncode=pre, masters=results)
    (WORK / "Validation.json").write_text(json.dumps(report, indent=2) + "\n", "utf8")
    print(json.dumps(report, indent=2))
