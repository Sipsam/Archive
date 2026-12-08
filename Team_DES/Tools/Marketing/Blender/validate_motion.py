"""Decode both deliveries and record stream, timing, motion, sync and file evidence."""

import hashlib
import json
import subprocess

import numpy as np
from PIL import Image

from edit_motion import OUT, PICKS, ROOT, SOURCES, WORK


def sha(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()


def ff(*args):
    return subprocess.check_output(
        ["ffmpeg", "-v", "error", "-xerror", *map(str, args)]
    )


def audio(path):
    pcm = ff("-i", path, "-map", "0:a", "-ac", 2, "-ar", 48000, "-f", "f32le", "-")
    return np.frombuffer(pcm, "<f4").reshape(-1, 2)


report = {}
for end, fps, width, height in (
    ("Animatic", 15, 960, 540),
    ("Motion-Review", 30, 1920, 1080),
):
    path = OUT / f"TwinEdge-Gem-{end}.mp4"
    info = json.loads(
        subprocess.check_output(
            [
                "ffprobe",
                "-v",
                "error",
                "-show_streams",
                "-show_format",
                "-of",
                "json",
                str(path),
            ]
        )
    )
    v = info["streams"][0]
    assert (v["codec_name"], v["pix_fmt"], v["width"], v["height"]) == (
        "h264",
        "yuv420p",
        width,
        height,
    )
    assert all(
        v[k] == "bt709" for k in ("color_space", "color_transfer", "color_primaries")
    )
    assert float(info["format"]["duration"]) == 8 and v["color_range"] == "tv"
    probe = json.loads(
        subprocess.check_output(
            [
                "ffprobe",
                "-v",
                "error",
                "-select_streams",
                "v",
                "-show_entries",
                "frame=best_effort_timestamp_time",
                "-of",
                "json",
                str(path),
            ]
        )
    )
    times = np.array([float(f["best_effort_timestamp_time"]) for f in probe["frames"]])
    assert (
        len(times) == 8 * fps
        and np.max(np.abs(times - np.arange(8 * fps) / fps)) < 0.000001
    )
    raw = ff(
        "-i",
        path,
        "-map",
        "0:v",
        "-vf",
        "scale=160:90,format=gray",
        "-f",
        "rawvideo",
        "-",
    )
    images = np.frombuffer(raw, np.uint8).reshape(8 * fps, 90, 160)
    delta = np.abs(np.diff(images.astype("int16"), axis=0)).mean(axis=(1, 2))
    assert np.all(images.max(axis=(1, 2)) > 48) and np.all(delta > 0)
    report[end] = {
        "stream": v,
        "duration": 8,
        "frames": len(times),
        "minAdjacentDifference": float(delta.min()),
        "darkestFrameMean": float(images.mean(axis=(1, 2)).min()),
    }
    if fps == 30:
        means = images.mean(axis=(1, 2))
        changes = np.abs(np.diff(means))
        expected_events = np.array([45, 90, 135, 180, 191, 210])
        report[end]["maxMeanLumaStepOutsideCutsAndPickup"] = float(
            changes[~np.isin(np.arange(1, len(means)), expected_events)].max()
        )
        a = info["streams"][1]
        assert (a["codec_name"], a["channels"], a["sample_rate"]) == ("aac", 2, "48000")
        pcm = audio(path)
        assert len(pcm) == 384000
        peak = float(np.abs(pcm).max())
        assert peak < 1
        contact = 191 * 1600
        cue = audio(SOURCES[2]).mean(axis=1)[:9600]
        region = pcm[contact - 1200 : contact + len(cue) + 1200].mean(axis=1)
        corr = np.correlate(region, cue, "valid")
        lag = int(corr.argmax()) - 1200
        score = float(
            corr.max()
            / np.linalg.norm(cue)
            / np.linalg.norm(region[1200 + lag : 1200 + lag + len(cue)])
        )
        assert abs(lag) < 16 and score > 0.8
        report[end].update(
            audioSamples=len(pcm),
            decodedPeak=peak,
            contactOffsetSamples=lag,
            cueCorrelation=score,
            audioStream=a,
        )
manifest = json.loads((ROOT / "Tools/Marketing/Blender/GemStudy.json").read_text())
matched = {}
for frame in PICKS:
    tiles = {}
    for mode in ("review", "plates", "cycles"):
        with Image.open(WORK / mode / f"f{frame:04}.jpg") as im:
            assert im.size == ((1920, 1080) if mode == "review" else (1280, 720))
            tiles[mode] = np.asarray(
                im.resize((160, 90), Image.Resampling.LANCZOS), dtype=float
            )
    # Same EEVEE pose at two resolutions. Catch a stale shot after camera revisions.
    difference = np.abs(tiles["plates"] - tiles["review"]).mean()
    assert difference < 3, (frame, difference)
    matched[frame] = float(difference)
for name in ("Gem-EEVEE-Cycles-Comparison.jpg", "Gem-Motion-Keyframes.jpg"):
    with Image.open(OUT / name) as board:
        board.load()
report["matchedEEVEEMeanByteDifference"] = matched
files = list(OUT.glob("*")) + [
    ROOT / "Marketing/Blender/Scenes/TwinEdge-Gem-Motion.blend",
    ROOT / "Marketing/Blender/Scenes/TwinEdge-Gem-Cinematic.blend",
    *SOURCES,
]
report["sha256"] = {p.relative_to(ROOT).as_posix(): sha(p) for p in files}
report["unityInputs"] = manifest["filesSHA256"]
(WORK / "delivery.json").write_text(json.dumps(report, indent=2))
print(
    json.dumps(
        {
            k: {p: v for p, v in row.items() if "stream" not in p.lower()}
            for k, row in report.items()
            if k in ("Animatic", "Motion-Review")
        },
        indent=2,
    )
)
