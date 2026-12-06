"""Build the private CINEMATIC-04 edit. Run audio, preview, then final after viewing preview."""

import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import wave

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
os.chdir(ROOT)
WORK = Path("Marketing/Working/CinematicFinal")
OUT = Path("Marketing/Output")
WORK.mkdir(parents=True, exist_ok=True)
EDIT = json.loads(
    Path("Tools/Marketing/CinematicFinalEditManifest.json").read_text("utf8")
)
SHOTS = EDIT["shots"]
CLIPS = Path("Assets/Game/Audio/CourseClips")
FONT = "Assets/Game/UI/Fonts/NotoSansKR-Regular.otf"
STEM = WORK / "Cinematic-Final-Mix.wav"


def check_inputs():
    files = {
        EDIT["productionManifest"]: EDIT["productionSHA256"],
        FONT: EDIT["brand"]["fontSHA256"],
    }
    for shot in SHOTS:
        files[shot["input"]] = shot["inputSHA256"]
        if shot["fieldPcm"]:
            files[shot["fieldPcm"]] = shot["pcmSHA256"]
    for cue in [EDIT["walkFoley"], EDIT["pickup"], *EDIT["music"]]:
        path = cue.get("path") or CLIPS / cue["file"]
        files[path] = cue["sha256"]
    for path, expected in files.items():
        with open(path, "rb") as stream:
            if hashlib.file_digest(stream, "sha256").hexdigest() != expected.lower():
                raise ValueError(f"Edit input changed: {path}")


def ff(args, **kwargs):
    return subprocess.run(
        ["ffmpeg", "-hide_banner", "-nostdin", "-y", *map(str, args)],
        check=True,
        **kwargs,
    )


def read_audio(path):
    result = ff(
        ["-v", "error", "-i", path, "-vn", "-ar", 48000, "-ac", 2, "-f", "f32le", "-"],
        stdout=subprocess.PIPE,
    )
    return np.frombuffer(result.stdout, "<f4").reshape(-1, 2)


def write_pcm(writer, data):
    writer.writeframes(np.rint(np.clip(data, -1, 1) * 32767).astype("<i2").tobytes())


def audio():
    count = EDIT["frames"] * 1600
    score = np.zeros((count, 2), np.float32)
    for cue in EDIT["music"]:
        first, last = cue["start"] * 1600, cue["end"] * 1600
        offset = round(cue["sourceSeconds"] * 48000)
        clip = read_audio(CLIPS / cue["file"])[offset : offset + last - first].copy()
        attack, release = cue["fadeIn"] * 1600, cue["fadeOut"] * 1600
        clip[:attack] *= np.linspace(0, 1, attack)[:, None]
        clip[-release:] *= np.linspace(1, 0, release)[:, None]
        score[first : first + len(clip)] += clip * cue["gain"]
    # A short smooth dip around actual physical accents, including sustained release.
    for shot in SHOTS:
        for event in shot["events"]:
            if event["event"] in (
                "Hit",
                "GemSteal",
                "LaunchFire",
                "TimberInstall",
                "BridgeCollapse",
                "Collapse",
                "GemDrop",
            ):
                peak = event["masterFrame"] * 1600
                a, b = peak - 4800, peak + 14400
                score[a:b] *= np.interp(
                    np.arange(a, b), [a, peak, peak + 4800, b], [1, 0.49, 0.49, 1]
                )[:, None]
    foley = np.zeros_like(score)
    walk = EDIT["walkFoley"]
    step = read_audio(walk["path"])
    for contact in walk["contacts"]:
        pos = contact["masterFrame"] * 1600
        gain = 0.17 if contact["actor"] == "A" else 0.12
        foley[pos : pos + len(step)] += step * gain
    pickup = EDIT["pickup"]
    clip = read_audio(pickup["path"])
    pos = pickup["sample"]
    foley[pos : pos + len(clip)] += clip * 0.65
    # Preserve take continuity across the timber and strike subranges.
    field = np.zeros_like(score)
    last_path, last_end = None, 0
    for shot in SHOTS:
        first, last = (f * 1600 for f in shot["masterFrames"])
        length = last - first
        if shot["fieldPcm"]:
            path = shot["fieldPcm"]
            a, b = shot["pcmSamples"]
            field[first:last] = read_audio(path)[a:b] * 0.82
        else:
            path = str(CLIPS / shot["ambience"])
            bed = read_audio(path)
            a = last_end if last_path == path else 0
            b = a + length
            # Separately placed editorial room tone is carried on the Foley stem.
            foley[first:last] += bed[np.arange(a, b) % len(bed)] * 0.15
        if last_path != path and first:
            for stem in [field, foley]:
                stem[first - 200 : first] *= np.linspace(1, 0, 200)[:, None]
                stem[first : first + 200] *= np.linspace(0, 1, 200)[:, None]
        last_path, last_end = path, b
    for name, data in [("Field", field), ("Foley", foley), ("Music", score)]:
        with wave.open(str(WORK / f"Cinematic-{name}-Stem.wav"), "wb") as writer:
            writer.setparams((2, 2, 48000, 0, "NONE", ""))
            write_pcm(writer, data)
    args = ["-v", "info"]
    for name in ["Field", "Foley", "Music"]:
        args.extend(["-i", WORK / f"Cinematic-{name}-Stem.wav"])
    mix = "amix=inputs=3:normalize=0,loudnorm=I=-16:LRA=12:TP=-2.2"
    measurement = ff(
        [*args, "-filter_complex", mix + ":print_format=json", "-f", "null", "-"],
        stderr=subprocess.PIPE,
    )
    values = json.loads(
        re.findall(rb'\{[^{}]*"input_i"[^{}]*\}', measurement.stderr)[-1]
    )
    calibrated = (
        mix
        + ":linear=true"
        + "".join(
            f":{key}={values[source]}"
            for key, source in [
                ("measured_I", "input_i"),
                ("measured_TP", "input_tp"),
                ("measured_LRA", "input_lra"),
                ("measured_thresh", "input_thresh"),
                ("offset", "target_offset"),
            ]
        )
    )
    ff(
        [
            *args,
            "-filter_complex",
            calibrated + ",aresample=48000",
            "-c:a",
            "pcm_s24le",
            STEM,
        ],
        stderr=subprocess.PIPE,
    )
    ff(["-v", "error", "-i", STEM, "-c:a", "aac", "-b:a", "256k", WORK / "score.m4a"])


def lettering(shot, clean):
    key = shot["id"]
    title = key == "TE-title"
    if not title and (clean or key not in EDIT["copy"]):
        return None
    im = Image.new("RGBA", (1920, 1080))
    draw = ImageDraw.Draw(im)
    if title:
        # Dim the photographed set, retaining the real crystal facets behind the type.
        draw.rectangle((0, 0, 1919, 1079), fill=(11, 16, 23, 188))
        brand = EDIT["brand"]
        draw.text(
            (960, 500),
            brand["name"],
            font=ImageFont.truetype(FONT, 192),
            fill="#FAF3E3",
            anchor="mm",
            stroke_width=2,
            stroke_fill="#FAF3E3",
        )
        draw.line((893, 661, 1027, 661), fill="#D8B776", width=3)
        draw.text(
            (960, 730),
            brand["team"],
            font=ImageFont.truetype(FONT, 47),
            fill="#E5CAA0",
            anchor="mm",
        )
        if not clean:
            draw.text(
                (960, 872),
                brand["tagline"],
                font=ImageFont.truetype(FONT, 39),
                fill="#EDEAE3",
                anchor="mm",
            )
    else:
        draw.text(
            (116, 923),
            EDIT["copy"][key],
            font=ImageFont.truetype(FONT, 60),
            stroke_width=2,
            stroke_fill="#282A2C",
            fill="#FAF5E9",
            anchor="ls",
        )
    path = WORK / (key + ("-clean" if clean else "-copy") + ".png")
    im.save(path)
    return path


def pictures(preview):
    width, height = (800, 450) if preview else (1920, 1080)
    directory = WORK / ("preview" if preview else "master")
    directory.mkdir(exist_ok=True)
    for clean in [False] if preview else [False, True]:
        files = []
        for shot in SHOTS:
            overlay = lettering(shot, clean)
            file = directory / (
                shot["id"]
                + (
                    "-clean"
                    if clean
                    and (shot["id"] in EDIT["copy"] or shot["id"] == "TE-title")
                    else ""
                )
                + ".mp4"
            )
            shared = clean and file.stem == shot["id"]
            if not shared:
                a, b = shot["sourceFrames"]
                filters = [f"trim=start_frame={a}:end_frame={b}", "setpts=PTS-STARTPTS"]
                if shot["crop"]:
                    filters.extend(["crop=" + shot["crop"], "scale=1920:1080"])
                if shot["grade"]:
                    filters.append(shot["grade"])
                base = "[0:v]" + ",".join(filters)
                args = ["-threads", 2, "-i", shot["input"]]
                if overlay:
                    args += ["-i", overlay]
                    base += "[v];[v][1:v]overlay"
                ff(
                    [
                        "-v",
                        "error",
                        *args,
                        "-filter_complex_threads",
                        2,
                        "-filter_complex",
                        base + f",scale={width}:{height},setsar=1,format=yuv420p[out]",
                        "-map",
                        "[out]",
                        "-an",
                        "-c:v",
                        "libx264",
                        "-profile:v",
                        "high",
                        "-preset",
                        "veryfast",
                        "-bf",
                        0,
                        "-threads",
                        3,
                        "-crf",
                        22 if preview else 18,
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
                        file,
                    ]
                )
            files.append(file)
        listing = directory / "cuts.ffconcat"
        listing.write_text(
            "ffconcat version 1.0\n"
            + "".join(
                f"file '{p.name}'\nduration {(s['masterFrames'][1] - s['masterFrames'][0]) / 30:.9f}\n"
                for p, s in zip(files, SHOTS, strict=True)
            ),
            "utf8",
        )
        output = (
            WORK / "Assembly.mp4"
            if preview
            else OUT
            / (
                "TwinEdge-Cinematic-Trailer-"
                + ("Clean-" if clean else "")
                + "Review-1080p.mp4"
            )
        )
        ff(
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
                WORK / "score.m4a",
                "-map",
                "0:v",
                "-map",
                "1:a",
                "-c",
                "copy",
                "-bsf:v",
                "setts=pts=N*1000:dts=N*1000:duration=1000",
                "-video_track_timescale",
                30000,
                "-movflags",
                "+faststart",
                output.with_suffix(".partial.mp4"),
            ]
        )
        output.with_suffix(".partial.mp4").replace(output)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("stage", choices=["audio", "preview", "final"])
    stage = parser.parse_args().stage
    check_inputs()
    if stage == "audio":
        audio()
    else:
        pictures(stage == "preview")
