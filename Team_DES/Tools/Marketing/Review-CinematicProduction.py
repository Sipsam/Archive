"""Assemble private sequence dailies from actual bound frames and field recordings.

Missing planned shots are listed in the reel receipt and omitted from playback.
All audio trims use 48 kHz stereo. Staged inserts use a separate ambience bed.
"""

import hashlib
import json
from pathlib import Path
import subprocess
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = ROOT / "Tools/Marketing/CinematicProductionManifest.json"
WORK = ROOT / "Marketing/Working/CinematicProduction/Reels"
OUT = ROOT / "Marketing/Output/CinematicProduction"
OVERLAY = OUT / "Title-Brand.png"
ACTS = {
    "Act01-Travellers": ["Two Travelers"],
    "Act02-Cooperation": [
        "Cooperative Mountain",
        "Bridge Construction",
        "Canyon and River",
        "Castle and Underground",
    ],
    "Act03-TheGem": ["The Gem"],
    "Act04-Rivals": ["Trap Corridor and Sewer", "Rivals and Gem Contest"],
    "Act05-FinalReturn": ["Final Return and Finish", "Title"],
}


def edition(shot):
    src = shot["source"]
    if "conformPath" in src:
        return (
            src["conformPath"],
            src["conformTrim"],
            src["conformPcm"],
            src["conformTrim"][0] * 1600,
            1,
        )
    if "reviewConform" in src:
        view = src["reviewConform"]
        return view["path"], view["trim"], view["pcm"], 0, 1
    bed = {
        "Two Travelers": "MountainWind",
        "Cooperative Mountain": "MountainWind",
        "Rivals and Gem Contest": "MountainWind",
        "Canyon and River": "CanyonWind",
    }.get(shot["sequence"], "Cavern")
    return (
        src["path"],
        src["trim"],
        "Assets/Game/Audio/CourseClips/" + bed + ".ogg",
        0,
        0.20,
    )


def run(args):
    subprocess.run(
        ["ffmpeg", "-nostdin", "-v", "error", "-y", *map(str, args)],
        cwd=ROOT,
        check=True,
    )


def brand_overlay(brand):
    surface = Image.new("RGBA", (1920, 1080))
    draw = ImageDraw.Draw(surface)
    font = ROOT / "Assets/Game/UI/Fonts/NotoSansKR-Regular.otf"
    for line, size, y, color in zip(
        brand["separateOverlay"],
        (114, 52, 36),
        (470, 566, 699),
        ("#FCF6E9", "#EFD9AD", "#F3F0E9"),
        strict=True,
    ):
        draw.text(
            (132, y),
            line,
            font=ImageFont.truetype(str(font), size),
            anchor="ls",
            fill=color,
            stroke_width=1,
            stroke_fill="#383532",
        )
    surface.save(OVERLAY)


def reel(name, shots):
    files, cuts, missing = [], [], []
    for shot in shots:
        if not shot["source"]:
            missing.append(shot["id"])
            continue
        video, (first, end), audio, sample, gain = edition(shot)
        count = end - first
        if (
            shot["captureClass"] == "staged_cinematic"
            and cuts
            and cuts[-1]["audio"] == audio
        ):
            sample = cuts[-1]["samples"][1]
        if count != shot.get("reviewFrames", shot["targetFrames"]):
            raise ValueError(shot["id"] + " trim length differs from timing sheet")
        file = WORK / (shot["id"] + ".mkv")
        # PCM intermediates keep consecutive cuts sample-exact across AAC priming.
        vf = f"trim=start_frame={first}:end_frame={end},setpts=N/(30*TB),scale=960:540,setsar=1"
        af = f"aresample=48000,atrim=start_sample={sample}:end_sample={sample + count * 1600},asetpts=N/SR/TB,volume={gain}"
        picture = ["-map", "0:v:0", "-vf", vf]
        if shot["id"] == "TE-title":
            picture = [
                "-i",
                OVERLAY,
                "-filter_complex_threads",
                2,
                "-filter_complex",
                f"[0:v][2:v]overlay,{vf}[title]",
                "-map",
                "[title]",
            ]
        run(
            [
                "-threads",
                2,
                "-i",
                video,
                "-i",
                audio,
                *picture,
                "-map",
                "1:a:0",
                "-filter_threads",
                2,
                "-af",
                af,
                "-c:v",
                "libx264",
                "-threads",
                2,
                "-preset",
                "veryfast",
                "-crf",
                18,
                "-pix_fmt",
                "yuv420p",
                "-c:a",
                "pcm_s16le",
                "-ar",
                48000,
                "-ac",
                2,
                file,
            ]
        )
        files.append(file)
        cuts.append(
            {
                "shot": shot["id"],
                "video": video,
                "videoFrames": [first, end],
                "audio": audio,
                "samples": [sample, sample + count * 1600],
                "gain": gain,
            }
        )
        if shot["id"] == "TE-title":
            cuts[-1]["overlay"] = OVERLAY.relative_to(ROOT).as_posix()
    if not files:
        return
    path = OUT / (name + "-Review.mp4")
    candidate = path.with_stem(path.stem + "-partial")
    # concat filter avoids millisecond container offsets at fractional-second cuts.
    args = []
    for f in files:
        args.extend(["-threads", 1, "-i", f])
    video_streams = "".join(f"[{i}:v]" for i in range(len(files)))
    audio_streams = "".join(f"[{i}:a]" for i in range(len(files)))
    samples = sum(cut["samples"][1] - cut["samples"][0] for cut in cuts)
    # Separate the clocks: joint concat pads each PCM edit to the longer rounded MKV duration.
    concat = (
        video_streams
        + f"concat=n={len(files)}:v=1:a=0,setpts=N/(30*TB)[v];"
        + audio_streams
        + f"concat=n={len(files)}:v=0:a=1,atrim=end_sample={samples},asetpts=N/SR/TB[a]"
    )
    run(
        [
            *args,
            "-filter_complex_threads",
            2,
            "-filter_complex",
            concat,
            "-map",
            "[v]",
            "-map",
            "[a]",
            "-map_chapters",
            "-1",
            "-r",
            30,
            "-c:v",
            "libx264",
            "-threads",
            2,
            "-preset",
            "veryfast",
            "-crf",
            18,
            "-colorspace",
            "bt709",
            "-color_trc",
            "bt709",
            "-color_primaries",
            "bt709",
            "-c:a",
            "aac",
            "-b:a",
            "192k",
            "-movie_timescale",
            48000,
            "-movflags",
            "+faststart",
            candidate,
        ]
    )
    run(["-xerror", "-threads", 2, "-i", candidate, "-f", "null", "-"])
    info = json.loads(
        subprocess.check_output(
            [
                "ffprobe",
                "-v",
                "error",
                "-show_entries",
                "stream=codec_type,nb_frames,sample_rate,channels,duration_ts,time_base",
                "-of",
                "json",
                candidate,
            ]
        )
    )
    assert [stream["codec_type"] for stream in info["streams"]] == ["video", "audio"]
    frames = int(info["streams"][0]["nb_frames"])
    sound = info["streams"][1]
    assert sound["time_base"] == "1/48000" and int(sound["duration_ts"]) == samples, (
        sound
    )
    assert frames == sum(b - a for a, b in (c["videoFrames"] for c in cuts)), (
        path,
        frames,
    )
    candidate.replace(path)
    receipt = dict(
        path=path.relative_to(ROOT).as_posix(),
        frames=frames,
        missing=missing,
        cuts=cuts,
        sha256=hashlib.sha256(path.read_bytes()).hexdigest(),
    )
    (WORK / (name + ".json")).write_text(
        json.dumps(receipt, indent=2) + "\n", encoding="utf8"
    )


if __name__ == "__main__":
    WORK.mkdir(parents=True, exist_ok=True)
    OUT.mkdir(parents=True, exist_ok=True)
    manifest = json.loads(MANIFEST.read_text(encoding="utf8"))
    brand_overlay(manifest["brand"])
    shots = manifest["shots"]
    for name, sequences in ACTS.items():
        reel(name, [s for s in shots if s["sequence"] in sequences])
