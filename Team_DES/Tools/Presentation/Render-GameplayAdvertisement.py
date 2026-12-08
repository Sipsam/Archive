"""Render AD-02 from its local match. Run with --preview first, then without it."""

import argparse
import csv
import io
import json
from pathlib import Path
import runpy
import wave

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
common = runpy.run_path(str(ROOT / "Tools/Marketing/Validate-CinematicFinal.py"))
sha = common["sha"]
capture = common["capture"]
manifest = json.loads(
    (Path(__file__).with_name("GameplayAdvertisementManifest.json")).read_text("utf8")
)
source = Path(manifest["source"])
shots = manifest["shots"]
work = Path("Docs/Development/Advertisement/V2")
out = Path("Presentation/Output")
master = out / "TwinEdge-GameplayAdvertisement-1080p.mp4"
prefix = "GameplayAdvertisement-"
work.mkdir(exist_ok=True, parents=True)


def ff(args):
    return capture(
        [
            "ffmpeg",
            "-nostdin",
            "-hide_banner",
            "-loglevel",
            "error",
            "-xerror",
            "-y",
            *args,
        ]
    )


def artwork(shot):
    card = shot["id"] == "CARD"
    im = Image.new("RGBA", (1920, 1080), "#14242b" if card else (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    cream, gold = "#fff8e9", "#ffd179"

    def label(x, y, words, size, color, anchor="lm"):
        draw.text(
            (x, y),
            words,
            font=ImageFont.truetype(manifest["font"], size),
            anchor=anchor,
            fill=color,
            stroke_width=1,
            stroke_fill=color,
        )

    if card:
        title, question = shot["copy"].split("|")
        label(960, 454, title, 150, cream, "mm")
        draw.line((904, 580, 1016, 580), fill=gold, width=5)
        label(960, 671, question, 65, gold, "mm")
    elif shot["id"] == "H01":
        marker, title = shot["copy"].split("|")
        draw.rounded_rectangle((82, 111, 538, 302), radius=12, fill=(17, 30, 37, 226))
        label(108, 161, marker, 37, gold)
        label(107, 238, title, 70, cream)
    else:
        draw.rounded_rectangle((82, 129, 551, 248), radius=12, fill=(17, 30, 37, 226))
        draw.line((105, 158, 105, 219), fill=gold, width=5)
        label(132, 184, shot["copy"], 62, cream)
    path = work / (shot["id"] + ".png")
    im.save(path)
    return path


def render_picture(preview):
    files = []
    for shot in shots:
        id_ = shot["id"]
        frames = shot["masterFrames"][1] - shot["masterFrames"][0]
        if id_ == "CARD":
            args = ["-loop", "1", "-framerate", "30", "-i", artwork(shot)]
            graph = "[0:v]scale=out_color_matrix=bt709,format=yuv420p"
        else:
            args = ["-threads", "4", "-ss", shot["sourceSeconds"][0], "-i", source]
            graph = "[0:v]setparams=range=limited:colorspace=bt709:color_primaries=bt709:color_trc=bt709,drawbox=x=0:y=0:w=iw:h=30:t=fill:c=0x14242b,pad=1920:1080:0:30:color=0x14242b"
            if id_ == "H18":
                graph += ",drawbox=x=895:y=302:w=130:h=65:t=fill:c=0x292420:enable='gte(t,4.8)'"
            if shot["copy"]:
                args += ["-loop", "1", "-framerate", "30", "-i", artwork(shot)]
                a, b = shot["copyFrames"]
                graph += f"[base];[1:v]format=rgba,fade=in:s={a}:n=6:alpha=1,fade=out:s={b - 6}:n=6:alpha=1[ink];[base][ink]overlay"
        path = work / (id_ + ("-preview.mp4" if preview else ".mp4"))
        scale = ",scale=854:480" if preview else ""
        ff(
            [
                *args,
                "-filter_complex_threads",
                3,
                "-filter_complex",
                graph + scale + ",setsar=1[v]",
                "-map",
                "[v]",
                "-frames:v",
                frames,
                "-c:v",
                "libx264",
                "-threads",
                6,
                "-preset",
                "veryfast",
                "-crf",
                27 if preview else 17,
                "-profile:v",
                "high",
                "-pix_fmt",
                "yuv420p",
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
        files.append(path)
    listing = work / "picture.ffconcat"
    listing.write_text("\n".join(f"file '{p.name}'" for p in files) + "\n", "utf8")
    return listing


def render_sound():
    pcm = work / "assembly.wav"
    with wave.open(str(pcm), "wb") as wav:
        wav.setparams((2, 2, 48000, 0, "NONE", "not compressed"))
        for shot in shots:
            frames = shot["masterFrames"][1] - shot["masterFrames"][0]
            duration = frames / 30
            tail = 2.4 if shot["id"] == "CARD" else 0.012
            af = f"afade=in:d=0.012,afade=out:st={duration - tail}:d={tail}"
            data = ff(
                [
                    "-ss",
                    shot["audioStartSeconds"],
                    "-i",
                    source,
                    "-vn",
                    "-t",
                    duration,
                    "-af",
                    af,
                    "-ar",
                    48000,
                    "-ac",
                    2,
                    "-f",
                    "s16le",
                    "-",
                ]
            )
            assert len(data) == frames * 1600 * 4
            wav.writeframes(data)
    audio = work / "mix.m4a"
    ff(
        [
            "-i",
            pcm,
            "-af",
            "loudnorm=I=-16:TP=-2:LRA=11,aresample=48000",
            "-c:a",
            "aac",
            "-b:a",
            "256k",
            audio,
        ]
    )
    return audio


def sheet(video, path, boundaries=False):
    samples = []
    for s in shots:
        a, b = s["masterFrames"]
        points = [a, b - 1] if boundaries else [a + (b - a) // 2]
        if not boundaries and s["id"] in {"H16", "H08", "H12", "H18"}:
            points = [a + 30, b - 20]
        if not boundaries and s["id"] == "H11":
            points = [a + 330]
        if not boundaries and s["id"] == "H08":
            points = [a + 150, a + 216]
        if not boundaries and s["id"] == "H12":
            points = [a + 90, a + 144, a + 330]
        for f in points:
            data = ff(
                [
                    "-ss",
                    f"{f / 30:.6f}",
                    "-i",
                    video,
                    "-frames:v",
                    1,
                    "-vf",
                    "scale=384:216",
                    "-f",
                    "image2pipe",
                    "-c:v",
                    "mjpeg",
                    "-",
                ]
            )
            samples.append((Image.open(io.BytesIO(data)).convert("RGB"), f, s["id"]))
    im = Image.new("RGB", (384 * 4, 244 * ((len(samples) + 3) // 4)), "#14242b")
    draw = ImageDraw.Draw(im)
    for i, (pic, f, id_) in enumerate(samples):
        x, y = i % 4 * 384, i // 4 * 244
        im.paste(pic, (x, y))
        draw.text(
            (x + 9, y + 219),
            f"{int(f / 1800):02}:{(f / 30) % 60:05.2f}    {id_}",
            fill="white",
        )
    im.save(path, quality=90)


def main(preview):
    assert (
        sha(source) == manifest["sha256"]
        and sha(manifest["font"]) == manifest["fontSHA256"]
    )
    out.mkdir(exist_ok=True, parents=True)
    listing = render_picture(preview)
    sound = render_sound()
    video = work / "preview.mp4" if preview else master
    ff(
        [
            "-f",
            "concat",
            "-safe",
            0,
            "-i",
            listing,
            "-i",
            sound,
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
            "+faststart+write_colr",
            video,
        ]
    )
    if preview:
        sheet(video, work / "cuts.jpg", True)
        sheet(video, work / "preview.jpg")
    else:
        sheet(video, out / (prefix + "ContactSheet.jpg"))
        with (out / (prefix + "Timeline.csv")).open(
            "w", encoding="utf-8-sig", newline=""
        ) as stream:
            writer = csv.writer(stream)
            writer.writerow(
                [
                    "id",
                    "master in frame",
                    "master out exclusive",
                    "source in s",
                    "source out s",
                    "audio in s",
                    "event",
                    "copy",
                    "local copy in frame",
                    "local copy out exclusive",
                ]
            )
            for s in shots:
                writer.writerow(
                    [
                        s["id"],
                        *s["masterFrames"],
                        *(s["sourceSeconds"] or ["", ""]),
                        s["audioStartSeconds"],
                        s["event"],
                        s["copy"],
                        *s["copyFrames"],
                    ]
                )


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--preview", action="store_true")
    main(parser.parse_args().preview)
