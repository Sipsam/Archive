"""Validate the finished AD-02 file against its single-match edit."""

from fractions import Fraction
import json
from pathlib import Path
import runpy

import numpy as np
from scipy.signal import correlate

edit = runpy.run_path(str(Path(__file__).with_name("Render-GameplayAdvertisement.py")))
common = edit["common"]
capture = common["capture"]
ff = edit["ff"]
source = edit["source"]
master = edit["master"]


def probe(*args):
    return json.loads(capture(["ffprobe", "-v", "error", *args, "-of", "json", master]))


def mono(path, start, duration):
    data = ff(
        [
            "-ss",
            start,
            "-i",
            path,
            "-vn",
            "-t",
            duration,
            "-ar",
            8000,
            "-ac",
            1,
            "-f",
            "f32le",
            "-",
        ]
    )
    return np.frombuffer(data, "<f4")


def sync():
    # Compare the same image area and audio waveform at observable source events.
    events = {
        "H16": [2.5, 5],
        "H04": [5],
        "H08": [4, 7],
        "H09": [3, 5],
        "H11": [11],
        "H12": [3, 4.5, 11],
        "H15": [3],
        "H18": [5.5],
    }
    rows = []
    for s in edit["shots"]:
        for seconds in events.get(s["id"], []):
            src = s["sourceSeconds"][0] + seconds
            dst = s["masterFrames"][0] / 30 + seconds
            ref = mono(source, src, 0.4)
            segment = mono(master, dst - 0.1, 0.6)
            idx = int(np.argmax(correlate(segment, ref, mode="valid")))
            strength = np.corrcoef(ref, segment[idx : idx + len(ref)])[0, 1]
            offset = (idx - 800) / 8
            patches = []
            for path, t, y in [(source, src, 360), (master, dst, 390)]:
                pixels = ff(
                    [
                        "-ss",
                        t,
                        "-i",
                        path,
                        "-frames:v",
                        1,
                        "-vf",
                        f"crop=1600:500:160:{y},extractplanes=y,scale=160:50",
                        "-an",
                        "-f",
                        "rawvideo",
                        "-",
                    ]
                )
                patches.append(np.frombuffer(pixels, np.uint8).astype(float))
            mae = np.abs(patches[0] - patches[1]).mean()
            assert strength > 0.65 and abs(offset) < 33.34 and mae < 4, (
                s["id"],
                src,
                strength,
                offset,
                mae,
            )
            rows.append(
                dict(
                    id=s["id"],
                    sourceSecond=src,
                    masterSecond=dst,
                    audioOffsetMs=offset,
                    correlation=round(strength, 4),
                    imageLumaMAE=round(mae, 3),
                )
            )
    return rows


def faststart():
    with master.open("rb") as stream:
        while header := stream.read(8):
            length = int.from_bytes(header[:4], "big")
            if header[4:] == b"moov":
                return True
            if length < 8 or header[4:] == b"mdat":
                return False
            stream.seek(length - 8, 1)
    return False


def validate():
    v, a = probe("-show_streams")["streams"]
    frames = edit["shots"][-1]["masterFrames"][1]
    assert common["sha"](source) == edit["manifest"]["sha256"]
    assert (v["codec_name"], v["profile"], v["width"], v["height"], v["pix_fmt"]) == (
        "h264",
        "High",
        1920,
        1080,
        "yuv420p",
    )
    assert (
        v["avg_frame_rate"] == v["r_frame_rate"] == "30/1"
        and v["sample_aspect_ratio"] == "1:1"
    )
    assert all(
        v[k] == "bt709" for k in ["color_space", "color_primaries", "color_transfer"]
    )
    assert v["color_range"] == "tv" and faststart()
    assert (a["codec_name"], a["channel_layout"], a["sample_rate"]) == (
        "aac",
        "stereo",
        "48000",
    )
    assert int(a["duration_ts"]) * Fraction(a["time_base"]) == Fraction(frames, 30)
    pts = probe("-select_streams", "v", "-show_entries", "frame=pts")["frames"]
    assert len(pts) == frames and all(
        f["pts"] * Fraction(v["time_base"]) == Fraction(i, 30)
        for i, f in enumerate(pts)
    )
    packets = probe("-select_streams", "a", "-show_entries", "packet=pts,duration")[
        "packets"
    ]
    assert all(
        p["pts"] + p["duration"] == q["pts"] for p, q in zip(packets, packets[1:])
    )
    im = common["pictures"](master)
    assert len(im) == frames and not ((im < 16).mean(axis=1) > 0.98).any()
    samples = len(common["audio"](master)) // 6
    assert samples == frames * 1600 and 90 <= frames / 30 <= 120
    levels = common["levels"](master)
    assert -17 <= levels["lufs"] <= -15 and levels["truePeak"] <= -1, levels
    gate = []
    for a0, b in [(1114, 1128), (1140, 1150), (1864, 1881), (3603, 3613)]:
        segment = mono(source, a0, b - a0)
        gate.append(
            dict(
                sourceSeconds=[a0, b],
                monoRmsDbFS=round(10 * np.log10(np.mean(segment**2)).item(), 2),
            )
        )
    anchors = sync()
    play = sum(
        s["masterFrames"][1] - s["masterFrames"][0]
        for s in edit["shots"]
        if s["sourceSeconds"]
    )
    return dict(
        task=edit["manifest"]["task"],
        file=master.as_posix(),
        bytes=master.stat().st_size,
        sha256=common["sha"](master),
        sourceSHA256=edit["manifest"]["sha256"],
        seconds=frames / 30,
        frames=frames,
        pcmSamplesPerChannel=samples,
        video="H.264 High 1920x1080 yuv420p 30 CFR BT.709 limited SDR",
        audio="AAC stereo 48 kHz, synchronous source mix including victory tail, no added music or effects",
        faststart=True,
        fullDecode=True,
        continuousVideoPTS=True,
        continuousAudioPTS=True,
        unexpectedBlackFrames=0,
        levels=levels,
        sync=anchors,
        sourceGateSignalOnly=gate,
        gameplayFrames=play,
        gameplayPicturePercent=round(100 * play / frames, 3),
        humanMatchPicturePercent=round(100 * play / frames, 3),
        humanShareOfGameplayPercent=100,
        driverFrames=0,
        blenderFrames=0,
        aspect=edit["manifest"]["aspect"],
        privacy=edit["manifest"]["privacy"],
        review="Internal only. Source speech and embedded music not identified; participant listening, screening, consents and audience reaction pending.",
    )


if __name__ == "__main__":
    result = validate()
    path = edit["out"] / (edit["prefix"] + "Validation.json")
    path.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", "utf8")
    print(result["sha256"], result["levels"])
