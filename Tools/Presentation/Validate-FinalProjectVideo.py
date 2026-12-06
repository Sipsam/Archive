"""Validate the specified assembly or submitted file against its presentation edit."""

from fractions import Fraction
import json
import os
from pathlib import Path
import runpy
import sys

import numpy as np
from scipy.signal import correlate

ROOT = Path(__file__).resolve().parents[2]
os.chdir(ROOT)
common = runpy.run_path("Tools/Marketing/Validate-CinematicFinal.py")
capture = common["capture"]
R1 = "--r1" in sys.argv
MANIFEST = (
    "FinalProjectVideo-R1-Manifest.json" if R1 else "FinalProjectVideoManifest.json"
)
EDIT = json.loads((Path("Tools/Presentation") / MANIFEST).read_text("utf8"))
OUT = Path("Presentation/Output")
SUFFIX = "-R1" if R1 else ""
MASTER = OUT / f"TwinEdge-FinalProject-Gameplay{SUFFIX}-1080p.mp4"


def probe(path, *args):
    return json.loads(capture(["ffprobe", "-v", "error", *args, "-of", "json", path]))


def mono(path):
    data = capture(
        [
            "ffmpeg",
            "-v",
            "error",
            "-xerror",
            "-i",
            path,
            "-vn",
            "-ac",
            1,
            "-ar",
            8000,
            "-f",
            "f32le",
            "-",
        ]
    )
    return np.frombuffer(data, "<f4")


def sync(path):
    decoded = mono(path)
    anchors = []
    keys = {"SH20_MAIN", "SH22_MAIN", "SH32_MAIN", "SH39_MAIN"}
    if R1:
        keys.update(
            {
                "SH08_MAIN",
                "SH15_MAIN",
                "SH17_MAIN",
                "SH28_MAIN",
                "SH33_MAIN",
                "SH34_MAIN",
            }
        )
    for s in EDIT["shots"]:
        if s["sourceKey"] not in keys:
            continue
        master = s["masterFrames"][0] / 30
        start, end = s["pcmSamples"]
        field = mono(s["audio"])
        binding = json.loads(Path(s["binding"]).read_text("utf-8-sig"))
        pts = sorted(
            int(p["pts"])
            for p in probe(
                s["input"], "-select_streams", "v:0", "-show_entries", "packet=pts"
            )["packets"]
        )
        for event in binding["localEventFrames"]:
            sample = event["audioSample"]
            if not start <= sample < end:
                continue
            # Use the sound after its attack so even a pickup exactly on a cut
            # has the same waveform in both the field PCM and decoded AAC.
            pos = sample // 6
            ref = field[pos : pos + 640]
            expected = round((master + (sample - start) / 48000) * 8000)
            haystack = decoded[expected - 400 : expected + len(ref) + 400]
            peak = int(np.argmax(correlate(haystack, ref, mode="valid")))
            match = haystack[peak : peak + len(ref)]
            strength = float(np.corrcoef(match, ref)[0, 1])
            observed = (expected + peak - 400) / 8000
            v = master + float(
                (pts[event["frame"]] - s["sourcePts"][0]) * Fraction(s["timeBase"])
            )
            delta = round((observed - v) * 1000, 2)
            assert strength > 0.45 and abs(delta) <= 40, (
                s["id"],
                event["cue"],
                strength,
                delta,
            )
            anchors.append(
                dict(
                    shot=s["id"],
                    cue=event["cue"],
                    correlation=round(strength, 3),
                    audioMinusSourceVisualMs=delta,
                )
            )
    assert len(anchors) == (14 if R1 else 5)
    return anchors


def validate(path):
    frames = EDIT["frames"]
    v, a = probe(path, "-show_streams")["streams"]
    assert (v["codec_name"], v["profile"], v["width"], v["height"], v["pix_fmt"]) == (
        "h264",
        "High",
        1920,
        1080,
        "yuv420p",
    )
    assert (v["sample_aspect_ratio"], v["color_range"]) == ("1:1", "tv")
    assert all(
        v[k] == "bt709" for k in ["color_transfer", "color_space", "color_primaries"]
    )
    assert v["avg_frame_rate"] == v["r_frame_rate"] == "30/1"
    assert (a["codec_name"], a["channels"], a["sample_rate"]) == ("aac", 2, "48000")
    assert int(a["duration_ts"]) * Fraction(a["time_base"]) == Fraction(frames, 30)
    assert 90 <= float(v["duration"]) <= 120
    clock = probe(path, "-select_streams", "v", "-show_entries", "frame=pts")["frames"]
    assert len(clock) == frames and all(
        f["pts"] * Fraction(v["time_base"]) == Fraction(i, 30)
        for i, f in enumerate(clock)
    )
    images = common["pictures"](path)
    assert len(images) == frames and not np.any((images < 16).mean(axis=1) > 0.98)
    samples = len(common["audio"](path)) // 6
    assert samples == frames * 1600
    levels = common["levels"](path)
    assert -17 <= levels["lufs"] <= -15 and levels["truePeak"] <= -1, levels
    report = dict(
        path=path.as_posix(),
        sha256=common["sha"](path),
        bytes=path.stat().st_size,
        duration=float(v["duration"]),
        frames=frames,
        samplesPerChannel=samples,
        cfr=True,
        fullDecode=True,
        unexpectedBlackFrames=0,
        **levels,
        sync=sync(path),
    )
    if R1:
        report.update(
            video={
                key: v[key]
                for key in (
                    "codec_name",
                    "profile",
                    "width",
                    "height",
                    "pix_fmt",
                    "avg_frame_rate",
                    "color_space",
                    "color_transfer",
                    "color_primaries",
                )
            },
            audio={
                key: a[key] for key in ("codec_name", "sample_rate", "channel_layout")
            },
            gameplayFrames=sum(
                end - start
                for shot in EDIT["shots"]
                if shot["captureClass"] != "card"
                for start, end in [shot["masterFrames"]]
            ),
        )
    print(json.dumps(report, indent=2))
    if path.resolve() == MASTER.resolve():
        (OUT / f"FinalProjectVideo{SUFFIX}-Validation.json").write_text(
            json.dumps(report, indent=2) + "\n", "utf8"
        )


if __name__ == "__main__":
    paths = [arg for arg in sys.argv[1:] if arg != "--r1"]
    validate(Path(paths[0]) if paths else MASTER)
