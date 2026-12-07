"""Check the final encoded program and export private review materials."""

import argparse
import json
import runpy
from fractions import Fraction
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

here = Path(__file__).resolve().parent
edit = runpy.run_path(str(here / "Render-AdvertisementReset.py"))
test = runpy.run_path(str(here / "Validate-AdvertisementMotionTests.py"))
old, master, out = (edit[k] for k in ("old", "master", "out"))
style, common, probe = old["style"], old["common"], test["probe"]
prefix = "AdvertisementReset-"


def contact_sheet():
    frames = []
    a = 0
    for shot in edit["shots"]:
        frames.append((a + shot["frames"] // 2, shot["slot"]))
        if shot["slot"] in (19, 21, 22):
            frames.append((a + shot["frames"] - 15, shot["slot"]))
        a += shot["frames"]
    sheet = Image.new("RGB", (4 * 448, ((len(frames) + 3) // 4) * 284), edit["ink"])
    draw = ImageDraw.Draw(sheet)
    for i, (frame, slot) in enumerate(frames):
        x, y = i % 4 * 448, i // 4 * 284
        image = style["frame"](master, (frame - 0.01) / 30)
        sheet.paste(image.resize((448, 252), Image.Resampling.LANCZOS), (x, y))
        draw.text(
            (x + 10, y + 258),
            f"{frame / 30:06.2f} s      /      BOARD {slot:02}",
            fill=edit["light"],
            font_size=16,
        )
    sheet.save(out / (prefix + "ContactSheet.jpg"), quality=94)


def compare():
    sheet = Image.new("RGB", (1920, 1160), edit["ink"])
    draw = ImageDraw.Draw(sheet)
    for row, (name, offset, frame) in enumerate(
        [("Opening", 0, 44), ("TurningPoint", 38, 177)]
    ):
        for col, (source, t, caption) in enumerate(
            [
                (old["master"](name), 0, "02A    /    224 px"),
                (master, offset, "02B    /    128 px"),
            ]
        ):
            pic = style["frame"](source, t + (frame - 0.01) / 30)
            x, y = col * 960, row * 580
            sheet.paste(pic.resize((960, 540), Image.Resampling.LANCZOS), (x, y))
            draw.text(
                (x + 24, y + 548),
                f"{caption}     {name}   +{frame / 30:.2f} s",
                fill=edit["light"],
                font_size=21,
            )
    sheet.save(out / (prefix + "BannerComparison.jpg"), quality=95, subsampling=0)


def compare_polished():
    rows = [
        ("Human gameplay", 18),
        ("Player aliases", 84.9),
        ("Castle room", 28),
        ("Castle receiver", 30.5),
        ("Seal / return", 46),
        ("Individual rafts", 52),
        ("Ownership before and after", 88),
        ("Match result", 100),
    ]
    sheet = Image.new("RGB", (1920, 580 * len(rows)), edit["ink"])
    draw = ImageDraw.Draw(sheet)
    for row, (caption, seconds) in enumerate(rows):
        for col, (name, path) in enumerate(
            [("02B", edit["reset_master"]), ("02C", master)]
        ):
            y = row * 580
            pic = style["frame"](path, seconds)
            if caption == "Player aliases":
                pic = pic.crop((600, 238, 1400, 688))
            sheet.paste(
                pic.resize((960, 540), Image.Resampling.LANCZOS), (col * 960, y)
            )
            draw.text(
                (col * 960 + 16, y + 549),
                f"{name}     {seconds:.1f} s     {caption}",
                fill=edit["light"],
                font_size=20,
            )
    sheet.save(out / (prefix + "Comparison.jpg"), quality=95, subsampling=0)


def check_restored_names():
    def luma(path, time, filters):
        raw = old["ff"](
            [
                "-ss",
                time,
                "-i",
                path,
                "-an",
                "-vf",
                filters + ",extractplanes=y",
                "-frames:v",
                1,
                "-f",
                "rawvideo",
                "-",
            ]
        )
        return np.frombuffer(raw, np.uint8).astype(float)

    measurements = []
    for name, time, source_time, region in [
        ("floating alias", 84.9, 1874.9, "crop=78:32:926:402"),
        ("victory name", 100, 3610, "crop=140:60:888:288"),
    ]:
        placement = edit["human_grade"] + ",crop=1920:990:0:30,pad=1920:1080:0:44,"
        ref = luma(edit["human"], source_time, placement + region)
        before, after = [
            float(np.abs(luma(path, time, region) - ref).mean())
            for path in (edit["reset_master"], master)
        ]
        assert after < 4 and after < before / 2, (name, before, after)
        measurements.append(
            dict(
                region=name,
                masterSeconds=time,
                sourceSeconds=source_time,
                resetLumaMAE=round(before, 3),
                polishedLumaMAE=round(after, 3),
            )
        )
    return measurements


def audio_hash(path):
    return (
        old["ff"](
            [
                "-i",
                path,
                "-map",
                "0:a",
                "-c",
                "copy",
                "-f",
                "streamhash",
                "-hash",
                "sha256",
                "-",
            ]
        )
        .decode()
        .strip()
    )


def picture_sync(polished):
    results = []
    for dst, src, t, spatial, window in [
        (
            168,
            old["opening"][2]["source"],
            0.6,
            "crop=1920:952:0:64",
            "crop=1920:952:0:0",
        ),
        *[
            (
                1140 + n,
                old["SEAL"],
                t,
                edit["transfer"]
                + (
                    ",scale=1920:1080"
                    if polished
                    else ",crop=1600:878:0:0,scale=-2:952"
                ),
                "null" if polished else "crop=1734:952:92:0",
            )
            for n, t in [(150, 3.600), (224, 6.068), (230, 6.268)]
        ],
    ]:

        def pixels(path, time, filters):
            data = old["ff"](
                [
                    "-ss",
                    time,
                    "-i",
                    path,
                    "-an",
                    "-frames:v",
                    1,
                    "-vf",
                    filters + ",scale=256:144,format=yuv420p,extractplanes=y",
                    "-f",
                    "rawvideo",
                    "-",
                ]
            )
            return np.frombuffer(data, np.uint8).astype(float)

        mae = np.abs(
            pixels(src, t, spatial) - pixels(master, (dst - 0.01) / 30, window)
        ).mean()
        assert mae < 3, (dst, mae)
        results.append(dict(masterFrame=dst, sourceSeconds=t, lumaMAE=round(mae, 3)))
    return results


def inputs():
    expected = dict(edit["bindings"]["sourceSHA256"])
    for s in edit["driver"].values():
        if s.get("input") in {shot["source"] for shot in edit["shots"]}:
            expected.update({s["input"]: s["sha256"], s["audio"]: s["pcmSHA256"]})
    expected[edit["human"]] = json.loads(
        (here / "GameplayAdvertisementManifest.json").read_text("utf8")
    )["sha256"]
    expected[old["MUSIC"] + "SunsetPlains.ogg"] = (
        "5271e5dcbe82861fc7fff8f08bb630dedce80852dd243a371d7a3ca52c134c50"
    )
    for path, digest in expected.items():
        assert common["sha"](path) == digest, path
    return expected


def validate(polished=False):
    v, a = probe(master, "-show_streams")["streams"]
    expected = dict(
        codec_name="h264",
        profile="High",
        width=1920,
        height=1080,
        pix_fmt="yuv420p",
        color_space="bt709",
        color_transfer="bt709",
        color_primaries="bt709",
        color_range="tv",
        r_frame_rate="30/1",
        avg_frame_rate="30/1",
        sample_aspect_ratio="1:1",
    )
    assert all(v[k] == value for k, value in expected.items()), v
    assert (a["codec_name"], a["sample_rate"], a["channel_layout"]) == (
        "aac",
        "48000",
        "stereo",
    )
    assert all(
        Fraction(s["duration"]) == 110 and Fraction(s["start_time"]) == 0
        for s in (v, a)
    )
    pts = probe(master, "-select_streams", "v", "-show_entries", "frame=pts")["frames"]
    assert len(pts) == 3300 and all(
        f["pts"] * Fraction(v["time_base"]) == Fraction(i, 30)
        for i, f in enumerate(pts)
    )
    pk = probe(master, "-select_streams", "a", "-show_entries", "packet=pts,duration")[
        "packets"
    ]
    assert all(p["pts"] + p["duration"] == q["pts"] for p, q in zip(pk, pk[1:]))
    imgs = common["pictures"](master)
    black = int(((imgs < 16).mean(axis=1) > 0.98).sum())
    samples = len(common["audio"](master)) // 6
    assert len(imgs) == 3300 and black == 0 and samples == 5280000, (black, samples)
    levels = common["levels"](master)
    assert -17 <= levels["lufs"] <= -16 and levels["truePeak"] <= -1, levels
    strike = Path(old["opening"][2]["source"]).with_name("field-trim.wav")
    anchors = [test["sync"](master, strike, 0.5, 5.5)]
    anchors.extend(
        test["sync"](master, old["FIELD"], sample / 48000, 38 + frame / 30)
        for sample, frame in [(194152, 149), (314152, 224)]
    )
    box = {}
    for key, font, size in [("head", "HEAD", 76), ("ko", "BODY", 36)]:
        face = ImageFont.truetype(str(style[font]), size)
        box[key] = {
            s[key]: list(face.getbbox(s[key], anchor="lt"))
            for s in edit["shots"]
            if s["layout"] in ("footer", "altar", "brand", "split")
            and not (polished and s["layout"] == "altar")
        }
    samples_text = {
        "HEAD": " ".join(s["head"] for s in edit["shots"])
        + " RED BLUE 31:07 31:15 COOPERATE. COMPETE. CONQUER.",
        "BODY": " ".join(s["ko"] for s in edit["shots"])
        + " 나중, 산에서 같은 경기 · 탈취 전과 후",
    }
    for key, words in samples_text.items():
        font = ImageFont.truetype(str(style[key]), 48)
        missing = bytes(font.getmask(chr(0x10FFFF)))
        assert all(bytes(font.getmask(c)) != missing for c in set(words) if c.strip())
    return dict(
        glyphCheck="Rendered English and Korean copy checked against missing-glyph bitmaps",
        file=master.as_posix(),
        bytes=master.stat().st_size,
        sha256=common["sha"](master),
        duration=110,
        frames=len(imgs),
        video=expected,
        audio="AAC stereo 48 kHz",
        samplesPerChannel=samples,
        blackFrames=black,
        fullDecodeErrors=0,
        videoPTS="all 3300 frames on 30 Hz clock",
        audioPTS="contiguous",
        **levels,
        sourceAudioAlignment=anchors,
        sourcePictureAlignment=picture_sync(polished),
        sourcesSHA256=inputs(),
        footerInkBounds=box,
        privacy=(
            "Original game aliases and result. Window title removed. Human mix muted."
            if polished
            else "Human mix muted. Title bar removed. Per-frame alias detection, blur, fixed result mask. Sampled visual review."
        ),
        pending="Continuous human playback, listening and participant/asset permissions for submission or publication.",
    )


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--polished", action="store_true")
    polished = parser.parse_args().polished
    if polished:
        master = edit["select_polished"]()
        prefix = "AdvertisementPolished-"
    result = validate(polished)
    if polished:
        donor = edit["reset_master"]
        digest = audio_hash(master)
        assert digest == audio_hash(donor)
        result.update(
            resetSHA256=common["sha"](donor),
            copiedAAC=digest,
            humanGrade=edit["human_grade"],
            restoredNameChecks=check_restored_names(),
            castle="Room lead at 27.5s, original A approval and B receipt PTS; full source frames",
            altar="Full native field of view without editorial footer",
            split="Two uniform views of the same source frame at 1811s, 8px gutter",
            ownership="Separate stills at 1867s and 1875s labelled before and after",
            victory="Original human match ending at displayed match time 01:02:31",
        )
    contact_sheet()
    if polished:
        compare_polished()
    else:
        compare()
    old["write_json"](out / (prefix + "Validation.json"), result)
