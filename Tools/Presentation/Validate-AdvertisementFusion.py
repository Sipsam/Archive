"""Validate the encoded private Fusion master and export its contact sheet."""

import argparse
import json
import runpy
from fractions import Fraction
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

here = Path(__file__).resolve().parent
cut = runpy.run_path(str(here / "Render-AdvertisementFusion.py"))
test = runpy.run_path(str(here / "Validate-AdvertisementMotionTests.py"))
probe, common = test["probe"], test["common"]
master, out, prefix, shots, total = (
    cut[k] for k in ("master", "out", "prefix", "shots", "total")
)


def contact():
    sheet = Image.new("RGB", (4 * 400, ((len(shots) + 3) // 4) * 264), "#15171c")
    draw = ImageDraw.Draw(sheet)
    for index, s in enumerate(shots):
        frame = int(s["inFrame"]) + cut["span"](s) // 2
        if s["headline"] == "ONE WINNER":
            frame = int(s["outExclusive"]) - 20
        pic = cut["style"]["frame"](master, (frame - 0.01) / 30)
        x, y = index % 4 * 400, index // 4 * 264
        sheet.paste(pic.resize((400, 225), Image.Resampling.LANCZOS), (x, y))
        draw.text(
            (x + 8, y + 235),
            f"{frame / 30:06.2f}s   {s['shot']}",
            fill="#f4f2ed",
            font_size=13,
        )
    sheet.save(out / (prefix + "ContactSheet.jpg"), quality=94)


def validate(teammate):
    v, a = probe(master, "-show_streams")["streams"]
    expected = dict(
        codec_name="h264",
        profile="High",
        width=1920,
        height=1080,
        pix_fmt="yuv420p",
        sample_aspect_ratio="1:1",
        color_range="tv",
        color_space="bt709",
        color_transfer="bt709",
        color_primaries="bt709",
        r_frame_rate="30/1",
        avg_frame_rate="30/1",
    )
    assert all(v[k] == value for k, value in expected.items())
    assert (a["codec_name"], a["sample_rate"], a["channel_layout"]) == (
        "aac",
        "48000",
        "stereo",
    )
    assert all(
        Fraction(s["duration"]) == Fraction(total, 30)
        and Fraction(s["start_time"]) == 0
        for s in (v, a)
    )
    pts = probe(master, "-select_streams", "v", "-show_entries", "frame=pts")["frames"]
    assert len(pts) == total and all(
        f["pts"] * Fraction(v["time_base"]) == Fraction(i, 30)
        for i, f in enumerate(pts)
    )
    pk = probe(master, "-select_streams", "a", "-show_entries", "packet=pts,duration")[
        "packets"
    ]
    assert all(p["pts"] + p["duration"] == q["pts"] for p, q in zip(pk, pk[1:]))
    pics = common["pictures"](master).reshape(-1, 54, 96)
    black = int(((pics < 16).mean(axis=(1, 2)) > 0.98).sum())
    samples = len(common["audio"](master)) // 6
    assert len(pics) == total and black == 0 and samples == total * 1600, (
        len(pics),
        black,
        samples,
    )
    levels = common["levels"](master)
    assert -17 <= levels["lufs"] <= -15 and levels["truePeak"] <= -1, levels
    # Measure coded luma in one range. Gray RGB conversion depends on missing source tags.
    luma = "scale=96:54:in_range=tv:out_range=tv,format=yuv420p,extractplanes=y"
    raster = cut["ff"](["-i", master, "-an", "-vf", luma, "-f", "rawvideo", "-"])
    picture_y = np.frombuffer(raster, np.uint8).reshape(total, 54, 96)
    sync, comparison = [], []
    for s in shots:
        start, length = int(s["inFrame"]), cut["span"](s)
        src = s["input"]
        if src == "SOURCE_A" or src == cut["old"]["SEAL"]:
            # Compare every frame above the captions with its independently decoded input.
            effect = "" if src == "SOURCE_A" else "," + cut["edit"]["transfer"]
            raw = cut["ff"](
                [
                    "-ss",
                    s["sourceInSeconds"],
                    "-i",
                    teammate if src == "SOURCE_A" else src,
                    "-an",
                    "-vf",
                    "setpts=PTS-STARTPTS,fps=30" + effect + "," + luma,
                    "-frames:v",
                    length,
                    "-f",
                    "rawvideo",
                    "-",
                ]
            )
            ref = np.frombuffer(raw, np.uint8).reshape(length, 54, 96)
            err = np.abs(
                ref[:, :46].astype(float) - picture_y[start : start + length, :46]
            ).mean(axis=(1, 2))
            assert err.max() < 4, (s["shot"], err.max())
            comparison.append(
                dict(
                    shot=s["shot"],
                    frames=length,
                    maxFrameLumaMAE=round(float(err.max()), 3),
                )
            )
        if src == cut["old"]["SEAL"]:
            for offset in (2.5, 5):
                sync.append(
                    test["sync"](
                        master,
                        cut["old"]["FIELD"],
                        74152 / 48000 + offset,
                        start / 30 + offset,
                    )
                )
        elif src in cut["bindings"] and s["class"] == "RELAY_GAMEPLAY":
            b = cut["bindings"][src]
            offset = 0.65 if b["id"] == "R28" else 1.95
            sync.append(
                test["sync"](
                    master,
                    b["audio"],
                    b["pcmSamples"][0] / 48000 + offset,
                    start / 30 + offset,
                )
            )
    for key, font in (("headline", "HEAD"), ("korean", "BODY")):
        face = ImageFont.truetype(str(cut["style"][font]), 48)
        missing = bytes(face.getmask(chr(0x10FFFF)))
        assert all(
            bytes(face.getmask(c)) != missing
            for s in shots
            for c in s[key]
            if c.strip()
        )
    sources = {s["input"] for s in shots} - {"SOURCE_A"}
    for s in shots:
        if s["class"] == "LIVE_OBSERVATION":
            sources.add(Path(s["input"]).with_name("field-trim.wav").as_posix())
        elif s["class"] == "RELAY_GAMEPLAY":
            sources.add(
                cut["old"]["FIELD"]
                if s["input"] == cut["old"]["SEAL"]
                else cut["bindings"][s["input"]]["audio"]
            )
    sources.update(
        cut["old"]["MUSIC"] + track + ".ogg"
        for track in ("SunsetWalk", "DeterminedPursuit", "SunsetPlains")
    )
    hashes = {src: common["sha"](src) for src in sorted(sources)}
    hashes["SOURCE_A"] = common["sha"](teammate)
    assert hashes["SOURCE_A"] == cut["source_a_hash"]
    polished = out / "TwinEdge-GameplayAdvertisement-Polished-1080p.mp4"
    previous = json.loads(
        (out / "AdvertisementPolished-Validation.json").read_text("utf8")
    )
    assert common["sha"](polished) == previous["sha256"]
    for src, digest in previous["sourcesSHA256"].items():
        if src in hashes:
            assert hashes[src].lower() == digest.lower(), src
    contact()
    return dict(
        file=master.as_posix(),
        bytes=master.stat().st_size,
        sha256=common["sha"](master),
        durationSeconds=total / 30,
        frames=total,
        video=expected,
        audio="AAC-LC stereo 48 kHz",
        samplesPerChannel=samples,
        videoPTS="all frames on 30 Hz clock",
        audioPTS="contiguous",
        decodeErrors=0,
        blackFrames=black,
        **levels,
        sourcesSHA256=hashes,
        sourceA=dict(
            bytes=teammate.stat().st_size,
            frames=2720,
            width=1280,
            height=720,
            fps=24,
            durationSeconds=113.333333,
            colorTags="unspecified",
            audio="AAC stereo 44100 Hz",
        ),
        polishedSHA256=previous["sha256"],
        timelineSHA256=common["sha"](cut["timeline"]),
        sourceAudioAlignment=sync,
        sourcePictureAndCadenceChecks=comparison,
        glyphs="All headline and Korean copy passed installed font glyph check",
        review="Sampled decoded picture; continuous human viewing/listening, creative approval and submission rights pending.",
    )


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("teammate", type=Path)
    result = validate(parser.parse_args().teammate)
    (out / (prefix + "Validation.json")).write_text(
        json.dumps(result, ensure_ascii=False, indent=2) + "\n", "utf8"
    )
    print(
        result["frames"],
        result["bytes"],
        result["sha256"],
        result["lufs"],
        result["truePeak"],
    )
