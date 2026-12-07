"""Decode both RESET-02A masters, check their source events and export the review sheet."""

import json
import runpy
import subprocess
from fractions import Fraction
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw
from scipy.signal import correlate

edit = runpy.run_path(str(Path(__file__).with_name("Render-AdvertisementMotionTests.py")))
ff, common = edit["ff"], edit["common"]
OUT, PREFIX = edit["OUT"], edit["PREFIX"]


def probe(path, *args):
    return json.loads(
        subprocess.check_output(["ffprobe", "-v", "error", *args, "-of", "json", path])
    )


def mono(path, start, length):
    return np.frombuffer(
        ff(
            [
                "-ss",
                start,
                "-i",
                path,
                "-vn",
                "-t",
                length,
                "-ar",
                12000,
                "-ac",
                1,
                "-f",
                "f32le",
                "-",
            ]
        ),
        "<f4",
    )


def sync(path, source, src, dst):
    ref = mono(source, src, 0.20)
    output = mono(path, dst - 0.07, 0.34)
    at = int(np.argmax(correlate(output, ref, mode="valid")))
    corr = np.corrcoef(ref, output[at : at + len(ref)])[0, 1]
    lag = (at - 840) / 12
    assert abs(lag) < 33.34 and corr > 0.50, (dst, lag, corr)
    return dict(
        masterSeconds=dst, sourceSeconds=src, lagMs=round(lag, 3), correlation=round(corr, 4)
    )


def event_image(path, name, frame, source_pts):
    """Compare the active gameplay window only, excluding editorial art."""
    is_altar = name == "TurningPoint"
    source = edit["SEAL"] if is_altar else edit["opening"][2]["source"]
    src_filter = (
        "zscale=transferin=iec61966-2-1:transfer=709:primariesin=709:primaries=709:"
        "matrixin=709:matrix=709,crop=1600:878:0:0,scale=1560:856"
        if is_altar
        else "scale=1920:1080,crop=1920:856:0:108"
    )
    dst_filter = "crop=1560:856:180:0" if is_altar else "crop=1920:856:0:0"

    def luma(file, seconds, spatial):
        return np.frombuffer(
            ff(
                [
                    "-ss",
                    seconds,
                    "-i",
                    file,
                    "-frames:v",
                    1,
                    "-vf",
                    spatial + ",scale=256:144,format=yuv420p,extractplanes=y",
                    "-an",
                    "-f",
                    "rawvideo",
                    "-",
                ]
            ),
            np.uint8,
        ).astype(float)

    # Seek just before the exact CFR timestamp to avoid rounding up one frame.
    error = np.abs(
        luma(source, source_pts, src_filter) - luma(path, (frame - 0.01) / 30, dst_filter)
    ).mean()
    assert error < 3.0, (frame, error)
    return dict(masterFrame=frame, sourceSeconds=source_pts, lumaMAE=round(error, 3))


def validate(name):
    path = edit["master"](name)
    v, a = probe(path, "-show_streams")["streams"]
    expected = dict(
        codec_name="h264",
        width=1920,
        height=1080,
        color_space="bt709",
        pix_fmt="yuv420p",
        color_transfer="bt709",
        color_primaries="bt709",
        color_range="tv",
        r_frame_rate="30/1",
        avg_frame_rate="30/1",
    )
    assert all(v[k] == value for k, value in expected.items())
    assert (a["codec_name"], a["sample_rate"], a["channel_layout"]) == ("aac", "48000", "stereo")
    assert all(Fraction(s["duration"]) == 10 and Fraction(s["start_time"]) == 0 for s in (v, a))
    frames = probe(path, "-select_streams", "v", "-show_entries", "frame=pts")["frames"]
    assert len(frames) == 300 and all(
        f["pts"] * Fraction(v["time_base"]) == Fraction(i, 30) for i, f in enumerate(frames)
    )
    packets = probe(path, "-select_streams", "a", "-show_entries", "packet=pts,duration")["packets"]
    assert all(p["pts"] + p["duration"] == q["pts"] for p, q in zip(packets, packets[1:]))
    images = common["pictures"](path)
    black = int(((images < 16).mean(axis=1) > 0.98).sum())
    assert len(images) == 300 and black == 0
    samples = len(common["audio"](path)) // 6
    assert samples == 480000
    if name == "Opening":
        field = Path(edit["opening"][2]["source"]).with_name("field-trim.wav")
        audio = [sync(path, field, 0.5, 5.5)]
        picture = [event_image(path, name, 168, 0.6)]
    else:
        # Real seal and pickup, measured against field.wav, at the bound PCM offsets.
        audio = [
            sync(path, edit["FIELD"], src / 48000, f / 30)
            for src, f in [(194152, 149), (314152, 224)]
        ]
        picture = [
            event_image(path, name, f, t) for f, t in [(150, 3.600), (224, 6.068), (230, 6.268)]
        ]
    return dict(
        sha256=common["sha"](path),
        durationSeconds=10,
        video=expected,
        frames=300,
        audio="AAC stereo 48 kHz",
        decodedSamplesPerChannel=samples,
        blackFrames=black,
        pts="all CFR frames and contiguous audio packets verified",
        decodeErrors=0,
        audioEventChecks=audio,
        pictureEventChecks=picture,
        **common["levels"](path),
    )


def main():
    sheet = Image.new("RGB", (4 * 448, 4 * 294), edit["INK"])
    draw = ImageDraw.Draw(sheet)
    result = {}
    for row, (name, frames) in enumerate(
        [
            ("Opening", [0, 44, 90, 136, 168, 209, 240, 299]),
            ("TurningPoint", [33, 73, 110, 150, 177, 224, 235, 288]),
        ]
    ):
        result[name] = validate(name)
        for i, f in enumerate(frames):
            src = edit["style"]["frame"](edit["master"](name), max(0, (f - 0.01) / 30))
            x, y = 448 * (i % 4), 294 * (2 * row + i // 4)
            sheet.paste(src.resize((448, 252), Image.Resampling.LANCZOS), (x, y))
            draw.text(
                (x + 12, y + 261),
                f"{name.upper()}    {f / 30:05.2f} s    /    {f:03d}",
                fill=edit["PAPER"],
                font_size=17,
            )
    sheet.save(OUT / (PREFIX + "ContactSheet.jpg"), quality=93, subsampling=0)
    result["humanContinuousPlaybackAndListening"] = "pending"
    edit["write_json"](OUT / (PREFIX + "Validation.json"), result)


if __name__ == "__main__":
    main()
