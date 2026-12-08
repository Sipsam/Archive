"""Render the Fusion review cut from its frame EDL. Pass the private teammate MP4 as an argument."""

import argparse
import csv
import runpy
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw

here = Path(__file__).resolve().parent
edit = runpy.run_path(str(here / "Render-AdvertisementReset.py"))
old, style, ff = edit["old"], edit["style"], edit["ff"]
out = edit["out"]
prefix = "AdvertisementFusion-"
master = out / "TwinEdge-GameplayAdvertisement-Fusion-1080p.mp4"
work = Path("Docs/Development/Advertisement/Fusion")
timeline = out / (prefix + "Timeline.csv")
with timeline.open(encoding="utf-8-sig") as file:
    shots = list(csv.DictReader(file))
total = int(shots[-1]["outExclusive"])
source_a_hash = "9c65c8ece45fd2f58d0c569c9591f8c3c65200d62be477ed973b649b7b1b3c18"
bindings = {s["input"]: s for s in edit["driver"].values() if "input" in s}
for shot in edit["driver"].values():
    if shot["id"] in ("R28", "R29"):
        bindings[shot["input"]] = shot


def span(s):
    return int(s["outExclusive"]) - int(s["inFrame"])


def overlay(s, index):
    plate = Image.new("RGBA", (1920, 128), edit["ink"])
    draw = ImageDraw.Draw(plate)
    draw.rectangle((0, 0, 959, 3), fill=edit["red"])
    draw.rectangle((960, 0, 1919, 3), fill=edit["blue"])
    ending = s is shots[-1]
    style["label"](plate, (56, 29), s["headline"], 70 if ending else 76, edit["light"])
    style["label"](
        plate,
        (1050 if ending else 540, 46),
        s["korean"],
        36,
        edit["secondary"],
        style["BODY"],
    )
    path = work / f"footer-{index}.png"
    plate.save(path)
    return path


def picture(s, index, teammate, preview):
    kind, src = s["class"], s["input"]
    inputs = ["-ss", s["sourceInSeconds"], "-i", teammate if src == "SOURCE_A" else src]
    graph = "[0:v]setpts=PTS-STARTPTS,fps=30"
    if kind == "RELAY_GAMEPLAY":
        graph += "," + edit["transfer"]
    if kind == "REAL_PLAYER":
        graph += (
            ","
            + edit["human_grade"]
            + ",crop=1920:990:0:30,pad=1920:1080:0:44:color=0x15171c"
        )
    graph += ",scale=1920:1080:flags=lanczos:in_color_matrix=bt709:out_color_matrix=bt709,setsar=1"
    if s.get("playback") == "paired stills":
        plate = Image.new("RGBA", (1920, 1080))
        edit["ownership_plate"](
            plate,
            ImageDraw.Draw(plate),
            dict(head=s["headline"], ko=s["korean"], start=float(s["sourceInSeconds"])),
        )
        path = work / "ownership.png"
        plate.save(path)
        inputs = ["-loop", 1, "-framerate", 30, "-i", path]
        graph = "[0:v]scale=out_color_matrix=bt709,setsar=1"
    elif s["headline"]:
        inputs += ["-i", overlay(s, index)]
        graph += "[base];[1:v]scale=out_color_matrix=bt709,format=yuva420p[type];[base][type]overlay=0:952"
        if s.get("footerFrames"):
            graph += f":enable='lt(n,{int(s['footerFrames'])})'"
        elif kind == "REAL_PLAYER":
            graph += ":enable='lt(t,2.8)'"
    if preview:
        graph += ",scale=768:432"
    path = work / f"part-{index}.mp4"
    ff(
        [
            *inputs,
            "-filter_complex_threads",
            4,
            "-filter_complex",
            graph + ",format=yuv420p[v]",
            "-map",
            "[v]",
            "-frames:v",
            span(s),
            "-an",
            "-c:v",
            "libx264",
            "-threads",
            8,
            "-preset",
            "veryfast",
            "-crf",
            22 if preview else 17,
            "-profile:v",
            "high",
            "-colorspace",
            "bt709",
            "-color_primaries",
            "bt709",
            "-color_trc",
            "bt709",
            "-color_range",
            "tv",
            "-video_track_timescale",
            30000,
            path,
        ]
    )
    return path


def soundtrack():
    mix = np.zeros((total * 1600, 2), np.float32)

    def cue(path, sample, frame, frames, gain, attack, release):
        count = frames * 1600
        raw = ff(
            [
                "-i",
                path,
                "-vn",
                "-af",
                f"aresample=48000,atrim=start_sample={sample}:end_sample={sample + count}",
                "-ac",
                2,
                "-f",
                "f32le",
                "-",
            ]
        )
        signal = np.frombuffer(raw, "<f4").reshape(count, 2).copy()
        signal[:attack] *= np.linspace(0, 1, attack)[:, None]
        signal[-release:] *= np.linspace(1, 0, release)[:, None]
        mix[frame * 1600 : (frame + frames) * 1600] += gain * signal

    # Pickup marks the move from Sunset Walk to Determined Pursuit.
    seal = next(int(s["inFrame"]) for s in shots if s["input"] == old["SEAL"])
    turn = seal + 152
    result = int(shots[-2]["inFrame"]) + 110
    cue(old["SUN"], 0, 0, turn + 9, 1.4, 9600, 58000)
    cue(old["PURSUIT"], 523200, turn, result - turn + 12, 1.05, 16000, 68000)
    cue(
        old["MUSIC"] + "SunsetPlains.ogg",
        120000,
        result,
        total - result,
        0.85,
        34000,
        54000,
    )
    # Duck the music through the two quiet PvP recordings, with ten-frame ramps.
    pvp = [
        s for s in shots if s["class"] == "RELAY_GAMEPLAY" and s["input"] != old["SEAL"]
    ]
    first, last = int(pvp[0]["inFrame"]), int(pvp[-1]["outExclusive"])
    weights = np.interp(
        np.arange((last - first + 20) * 1600),
        np.array([0, 10, last - first + 10, last - first + 20]) * 1600,
        [1, 0.4, 0.4, 1],
    )
    mix[(first - 10) * 1600 : (last + 10) * 1600] *= weights[:, None]
    for s in shots:
        src, kind = s["input"], s["class"]
        if kind == "LIVE_OBSERVATION":
            path, sample = (
                Path(src).with_name("field-trim.wav"),
                round(float(s["sourceInSeconds"]) * 48000),
            )
        elif src == old["SEAL"]:
            path, sample = old["FIELD"], 74152
        elif kind == "RELAY_GAMEPLAY":
            path, sample = bindings[src]["audio"], bindings[src]["pcmSamples"][0]
        else:
            continue
        cue(
            path,
            sample,
            int(s["inFrame"]),
            span(s),
            1.7 if src == old["SEAL"] else 5 if s in pvp else 1,
            144,
            1152,
        )
    raw = work / "mix.f32"
    mix.tofile(raw)
    ff(
        [
            "-f",
            "f32le",
            "-ar",
            48000,
            "-ac",
            2,
            "-i",
            raw,
            "-af",
            f"loudnorm=I=-16:TP=-2:LRA=10,aresample=48000,apad,atrim=end_sample={total * 1600}",
            "-c:a",
            "aac",
            "-b:a",
            "256k",
            work / "mix.m4a",
        ]
    )


def assemble(teammate, preview):
    assert old["common"]["sha"](teammate) == source_a_hash
    assert old["common"]["sha"](
        out / "TwinEdge-GameplayAdvertisement-Polished-1080p.mp4"
    ) == ("6fc613798e201f7a13e52de698a473f495eeefee77a93142bd2fa9bb616d81f9")
    work.mkdir(parents=True, exist_ok=True)
    soundtrack()
    paths = [picture(s, i, teammate, preview) for i, s in enumerate(shots)]
    listing = work / "parts.ffconcat"
    listing.write_text(
        "".join(
            f"file '{p.name}'\nduration {span(s) / 30:.9f}\n"
            for s, p in zip(shots, paths)
        ),
        "utf8",
    )
    ff(
        [
            "-f",
            "concat",
            "-safe",
            1,
            "-i",
            listing,
            "-i",
            work / "mix.m4a",
            "-map",
            "0:v",
            "-map",
            "1:a",
            "-c",
            "copy",
            "-bsf:v",
            "h264_metadata=colour_primaries=1:transfer_characteristics=1:matrix_coefficients=1:video_full_range_flag=0",
            "-color_primaries",
            "bt709",
            "-color_trc",
            "bt709",
            "-colorspace",
            "bt709",
            "-movflags",
            "+faststart",
            work / "preview.mp4" if preview else master,
        ]
    )


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("teammate", type=Path)
    parser.add_argument("--preview", action="store_true")
    args = parser.parse_args()
    assemble(args.teammate, args.preview)
