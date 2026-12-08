"""Build the private full advertisement. Run from root with --prepare, --preview, then --final."""

import argparse
import csv
import json
import runpy
from fractions import Fraction
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageOps

HERE = Path(__file__).resolve().parent
old = runpy.run_path(str(HERE / "Render-AdvertisementMotionTests.py"))
style, ff = old["style"], old["ff"]
bindings = json.loads(
    (old["OUT"] / "Advertisement-MotionTests-Bindings.json").read_text("utf8")
)
driver = {
    s["id"]: s
    for s in json.loads(
        (HERE / "FinalProjectVideo-R1-Manifest.json").read_text("utf8")
    )["shots"]
}
work = Path("Docs/Development/Advertisement/Reset02B")
out = Path("Presentation/Output")
master = out / "TwinEdge-GameplayAdvertisement-Reset-1080p.mp4"
ink, light, secondary = "#15171C", "#F4F2ED", "#C8CCD2"
red, blue, cyan, gold = "#D95757", "#5089D9", "#79CDDF", "#D4B477"
gem, human, label = (style[k] for k in ("GEM", "HUMAN", "label"))
obs = old["observation"]
transfer = "zscale=transferin=iec61966-2-1:transfer=709:primariesin=709:primaries=709:matrixin=709:matrix=709"
reset_master = master
polished = False
# The same grade is applied before any reframing, including the two stills.
human_grade = "eq=gamma=1.035:saturation=1.0"
shots = []


def add(slot, source, start, frames, layout="full", head="", ko=""):
    shots.append(
        dict(
            slot=slot,
            source=source,
            start=start,
            frames=frames,
            layout=layout,
            head=head,
            ko=ko,
        )
    )


def reel(name, slots):
    for slot, s in zip(slots, bindings["reels"][name]["picture"], strict=True):
        add(
            slot,
            s["source"],
            s["sourceSeconds"],
            s["frames"],
            s["layout"],
            s["headline"],
            s["korean"],
        )


def relay(slot, key, frames):
    s = driver[key]
    add(
        slot,
        s["input"],
        float(s["sourcePts"][0] * Fraction(s["timeBase"])),
        frames,
        key,
    )


reel("Opening", [1, 1, 2, 3])
add(4, obs("timber-04"), 0.3, 105, "footer", "COOPERATE", "두 끝을 잡아야 길이 열린다.")
add(5, obs("pivot-01"), 0, 90)
add(6, human, 322, 180)
add(7, human, 392, 180)
relay(8, "R13", 36)
relay(9, "R14", 54)
add(10, human, 609, 135)
add(11, gem, 2.5, 60)
reel("TurningPoint", [12] * 4)
add(13, human, 1808, 90)
add(13, human, 1811, 60, "split", "COMPETE", "갈 때는 한 배. 올 때는 각자.")
add(13, human, 1813, 60)
add(14, obs("corridor-01"), 0, 105)
relay(15, "R28", 120)
relay(16, "R29", 120)
add(17, obs("collapse-02"), 0, 75)
add(18, human, 1143, 180)
add(19, human, 1865, 360)
add(20, human, 1867, 90, "comparison", "CONQUER", "보석의 주인이 바뀐 순간")
add(21, human, 2366, 150, "later")
add(22, human, 3605, 210)
add(23, gem, 0, 240, "end", "TWIN EDGE", "함께 시작하고, 혼자 승리하라.")
assert sum(s["frames"] for s in shots) == 3300


def select_polished():
    global polished, work, master
    if polished:
        return master
    polished = True
    work = Path("Docs/Development/Advertisement/Polished02C")
    master = out / "TwinEdge-GameplayAdvertisement-Polished-1080p.mp4"
    # Use the last second of the silent bridge shot to establish the sender's room.
    idx = next(i for i, s in enumerate(shots) if s["layout"] == "R13")
    shots[idx - 1]["frames"] -= 30
    shots.insert(idx, dict(shots[idx], layout="castle-room", start=4.6, frames=30))
    for shot in shots:
        if shot["layout"] == "comparison":
            shot["ko"] = "보석의 주인이 바뀌는 순간."
    return master


def ownership_plate(im, draw, s):
    # Both portraits include the original carrier, gem and nearby opponent.
    draw.rectangle((0, 0, 1919, 1079), fill=ink)
    label(im, (56, 23), s["head"], 94, light)
    label(im, (1350, 60), s["ko"], 36, secondary, style["BODY"])
    for x, left, sec, text, accent in [
        (0, 505, s["start"], "RED", red),
        (964, 550, 1875, "BLUE", blue),
    ]:
        raw = ff(
            [
                "-ss",
                sec,
                "-i",
                human,
                "-vf",
                f"{human_grade},crop=956:790:{left}:76,scale=in_color_matrix=bt709,format=rgb24",
                "-frames:v",
                1,
                "-f",
                "rawvideo",
                "-",
            ]
        )
        im.paste(Image.frombytes("RGB", (956, 790), raw), (x, 136))
        draw.rectangle((x, 926, x + 955, 929), fill=accent)
        label(im, (x + 56, 959), text, 78, light)
        label(
            im,
            (x + 265, 986),
            "탈취 전" if x == 0 else "탈취 후",
            36,
            secondary,
            style["BODY"],
        )


def cleaned(start):
    return work / f"human-{start}.mp4"


def design(s, index):
    im = Image.new("RGBA", (1920, 1080))
    draw = ImageDraw.Draw(im)
    layout, head, ko = s["layout"], s["head"], s["ko"]

    def korean(x, y, value, size=36):
        label(im, (x, y), value, size, secondary, style["BODY"])

    if layout in ("footer", "brand", "altar", "split"):
        draw.rectangle((0, 952, 1919, 1079), fill=ink)
        if layout != "brand":
            gap = 40 if head in ("ONE WINNER", "COMPETE") else 0
            a, b = (blue, red) if layout == "split" else (red, blue)
            draw.rectangle((0, 952, 959 - gap, 955), fill=a)
            draw.rectangle((960 + gap, 952, 1919, 955), fill=b)
        label(im, (56, 981), head, 76, light)
        korean(540, 1000, ko)
    elif layout in ("gem", "detail"):
        draw.rectangle((0, 0, 639, 1079), fill=ink)
        label(im, (56, 288), "ONE", 155, light)
        label(im, (52, 454), "GEM", 206, cyan)
        draw.rectangle((56, 754, 148, 757), fill=gold)
        korean(56, 801, ko)
    elif polished and layout == "comparison":
        ownership_plate(im, draw, s)
    elif layout == "comparison":
        im = Image.new("RGBA", (1920, 1080), ink)
        draw = ImageDraw.Draw(im)
        label(im, (56, 50), head, 110, light)
        korean(1260, 100, ko)
        for x, t, region, stamp, color in [
            (0, 2, (690, 407, 1300, 803), "RED    /    31:07", red),
            (972, 10, (740, 407, 1350, 803), "BLUE    /    31:15", blue),
        ]:
            img = style["frame"](cleaned(1865), t)
            im.paste(ImageOps.fit(img.crop(region), (948, 614)), (x, 228))
            draw.rectangle((x, 842, x + 947, 845), fill=color)
            label(im, (x + 56, 891), stamp, 78, light)
        korean(56, 1009, "같은 경기 · 탈취 전과 후")
    elif layout == "later":
        draw.rectangle((52, 90, 358, 165), fill=ink)
        korean(73, 108, "나중, 산에서")
    elif layout == "end":
        label(im, (56, 417), head, 254, light)
        label(im, (58, 843), "COOPERATE. COMPETE. CONQUER.", 74, cyan)
        korean(60, 961, ko, 42)
    else:
        return None
    path = work / f"art-{index}.png"
    im.save(path)
    return path


def picture(s, i, preview):
    src, t, n, layout = (s[k] for k in ("source", "start", "frames", "layout"))
    inputs = []
    graph = "[0:v]setpts=PTS-STARTPTS,fps=30"
    if polished and layout == "castle-room":
        inputs = ["-ss", t, "-i", src]
        if driver["R13"]["transfer"] == "iec61966-2-1":
            graph += "," + transfer
        graph += ",scale=1920:1080"
    elif layout in driver:
        d = driver[layout]
        inputs = ["-copyts", "-i", src]
        graph = f"[0:v]trim=start_pts={d['sourcePts'][0]},setpts=PTS-STARTPTS,fps=30"
        if d["transfer"] == "iec61966-2-1":
            graph += "," + transfer
        if polished and layout in ("R13", "R14"):
            graph += ",scale=1920:1080"
        else:
            graph += ",crop=" + (d["crop"] or "1600:878:0:0")
            if layout == "R14":
                graph += (
                    ",scale=1160:-2,pad=1920:1080:(ow-iw)/2:(oh-ih)/2:color=0x15171c"
                )
            else:
                graph += ",scale=1920:-2,pad=1920:1080:0:(oh-ih)/2:color=0x15171c"
    elif polished and src == human:
        inputs = ["-ss", t, "-i", src]
        graph += "," + human_grade
        if layout == "split":
            # Keep both complete hulls and the edge HUD at a common scale.
            graph += (
                ",trim=end_frame=1,tpad=stop_mode=clone:stop_duration=2,"
                "crop=1920:990:0:30,scale=-2:952,split[a][b];"
                "[a]crop=788:952:0:0,pad=1920:1080:32:0:color=0x15171c[l];"
                "[b]crop=iw-788:952:788:0[r];[l][r]overlay=828:0"
            )
        else:
            graph += ",crop=1920:990:0:30,pad=1920:1080:0:44:color=0x15171c"
    elif src == human:
        origin = 1808 if 1808 <= t <= 1813 else 1865 if layout == "comparison" else t
        inputs = ["-ss", t - origin, "-i", cleaned(origin)]
        if s["slot"] == 22:
            graph += (
                ",drawbox=x=888:y=288:w=144:h=60:c=0x292420:t=fill:enable='gte(n,108)'"
            )
        if layout == "split":
            graph += (
                ",trim=end_frame=1,tpad=stop_mode=clone:stop_duration=2,split[a][b];[a]crop=474:476:435:375,scale=948:952[left];"
                "[b]crop=474:476:770:375,scale=948:952[right];"
                "[left]pad=1920:1080:0:0:color=0x15171c[l];[l][right]overlay=972:0"
            )
    else:
        inputs = ["-ss", t, "-i", src]
        if src == old["SEAL"]:
            graph += "," + transfer
        if polished and layout == "altar":
            graph += ",scale=1920:1080"
        elif layout == "altar":
            graph += ",crop=1600:878:0:0,scale=-2:952,pad=1920:1080:(ow-iw)/2:0:color=0x15171c"
        elif layout == "detail":
            graph += ",crop=350:298:1030:332,scale=-2:1080,pad=1920:1080:640:0"
        elif layout in ("footer", "brand"):
            graph += ",crop=1920:952:0:64,pad=1920:1080:0:0"
        if layout == "end":
            graph += ",tpad=stop_mode=clone:stop_duration=3"
        if layout == "detail":
            graph += ",trim=end_frame=1,tpad=stop_mode=clone:stop_duration=8"
    art = None if polished and layout == "altar" else design(s, i)
    if art:
        inputs += ["-loop", "1", "-framerate", "30", "-i", art]
        graph += "[plate];[1:v]scale=out_color_matrix=bt709,format=yuva420p"
        if layout == "end":
            graph += ",fade=in:s=0:n=20:alpha=1"
        if layout == "end":
            graph += (
                "[all];[all]split=3[logo][verbs][tag];[logo]crop=1920:800:0:0[top];"
                "[verbs]crop=1920:126:0:800,fade=in:s=26:n=15:alpha=1[mid];"
                "[tag]crop=1920:154:0:926,fade=in:s=61:n=15:alpha=1[bottom];"
                "[plate][top]overlay=0:0[p1];[p1][mid]overlay=0:800[p2];[p2][bottom]overlay=0:926"
            )
        else:
            motion = (
                "'max(0,12-60*t)'" if layout in ("footer", "brand", "altar") else "0"
            )
            graph += f"[type];[plate][type]overlay=0:{motion}"
        if layout == "later":
            graph += ":enable='lt(t,2)'"
        if layout == "altar" and s["head"] == "COMPETE":
            graph += (
                "[base];color=c=0xd95757:s=960x4:r=30[l];color=c=0x5089d9:s=960x4:r=30[r];"
                "[base][l]overlay=x='-min(40,140*t)':y=952[b];[b][r]overlay=x='960+min(40,140*t)':y=952"
            )
    if preview:
        graph += ",scale=768:432"
    path = work / f"part-{i}.mp4"
    ff(
        [
            *inputs,
            "-filter_complex_threads",
            3,
            "-filter_complex",
            graph + ",setsar=1,format=yuv420p[v]",
            "-map",
            "[v]",
            "-frames:v",
            n,
            "-an",
            "-c:v",
            "libx264",
            "-threads",
            6,
            "-preset",
            "veryfast",
            "-crf",
            24 if preview else 17,
            "-profile:v",
            "high",
            "-colorspace",
            "bt709",
            "-color_trc",
            "bt709",
            "-color_primaries",
            "bt709",
            "-color_range",
            "tv",
            "-video_track_timescale",
            30000,
            path,
        ]
    )
    return path


def sound():
    cues = []

    def addcue(path, sample, a, b, gain, attack=5, release=24, envelope=None):
        cues.append((path, sample, a, b, gain, attack, release, envelope))

    for name, offset in [("Opening", 0), ("TurningPoint", 1140)]:
        for c in bindings["reels"][name]["audio"]:
            a, b = c["masterFrames"]
            addcue(
                c["path"],
                c["sourceSample"],
                a + offset,
                b + offset,
                c["gain"],
                c["fadeInMs"],
                c["fadeOutMs"],
                c.get("gainEnvelopeFrames"),
            )
    addcue(old["SUN"], round(15.32 * 48000), 300, 1140, 1.65, 5, 380)
    addcue(
        old["PURSUIT"],
        round((10.90 + 70 / 30) * 48000),
        1440,
        3060,
        1.05,
        5,
        1800,
        [
            (0, 1),
            (310, 1),
            (318, 0.46),
            (542, 0.46),
            (553, 1),
            (625, 1),
            (642, 0.6),
            (670, 1),
            (884, 1),
            (898, 0.45),
            (970, 0.45),
            (990, 1),
            (1500, 1),
            (1540, 0.55),
            (1620, 0.3),
        ],
    )
    addcue(old["MUSIC"] + "SunsetPlains.ogg", 120000, 3060, 3300, 0.64, 45, 950)
    a = 0
    for s in shots:
        b = a + s["frames"]
        if 4 <= s["slot"] <= 18 and s["source"].endswith("/view.mp4"):
            addcue(
                str(Path(s["source"]).with_name("field-trim.wav")),
                round(s["start"] * 48000),
                a,
                b,
                1,
            )
        if s["layout"] in driver:
            d = driver[s["layout"]]
            addcue(d["audio"], d["pcmSamples"][0], a, b, 1)
        a = b
    mix = np.zeros((5280000, 2), dtype="<f4")
    for path, sample, a, b, gain, attack, release, envelope in cues:
        count = (b - a) * 1600
        data = ff(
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
        audio = np.frombuffer(data, "<f4").reshape(count, 2).copy()
        for ms, view in [(attack, audio), (release, audio[::-1])]:
            view[: ms * 48] *= np.linspace(0, 1, ms * 48)[:, None]
        if envelope:
            positions, values = np.array(envelope).T
            audio *= np.interp(np.arange(len(audio)), positions * 1600, values)[:, None]
        mix[a * 1600 : b * 1600] += audio * gain
    mix.tofile(work / "assembly.f32")
    ff(
        [
            "-f",
            "f32le",
            "-ar",
            48000,
            "-ac",
            2,
            "-i",
            work / "assembly.f32",
            "-af",
            "loudnorm=I=-16.5:TP=-2.2:LRA=10,aresample=48000",
            "-c:a",
            "aac",
            "-b:a",
            "256k",
            work / "audio.m4a",
        ]
    )


def assemble(preview):
    paths = [picture(s, i, preview) for i, s in enumerate(shots)]
    listing = work / "parts.ffconcat"
    # Explicit durations keep fractional-millisecond concat rounding off the frame clock.
    listing.write_text(
        "".join(
            f"file '{p.name}'\nduration {s['frames'] / 30:.9f}\n"
            for p, s in zip(paths, shots)
        ),
        "utf8",
    )
    target = work / "preview.mp4" if preview else master
    ff(
        [
            "-f",
            "concat",
            "-safe",
            1,
            "-i",
            listing,
            "-i",
            reset_master if polished else work / "audio.m4a",
            "-map",
            "0:v",
            "-map",
            "1:a",
            "-c",
            "copy",
            "-movflags",
            "+faststart",
            target,
        ]
    )
    if not preview and not polished:
        with (out / "AdvertisementReset-Timeline.csv").open(
            "w", encoding="utf-8-sig", newline=""
        ) as f:
            writer = csv.writer(f)
            writer.writerow(
                [
                    "board slot",
                    "in frame",
                    "out exclusive",
                    "source",
                    "source seconds",
                    "layout",
                    "copy",
                    "support",
                    "second still seconds",
                ]
            )
            a = 0
            for s in shots:
                writer.writerow(
                    [
                        s["slot"],
                        a,
                        a + s["frames"],
                        s["source"],
                        s["start"],
                        s["layout"],
                        s["head"],
                        s["ko"],
                        1875 if s["layout"] == "comparison" else "",
                    ]
                )
                a += s["frames"]


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    mode = parser.add_mutually_exclusive_group(required=True)
    for arg in ("prepare", "preview", "final", "polished"):
        mode.add_argument("--" + arg, action="store_true")
    args = parser.parse_args()
    if args.polished:
        select_polished()
        digest = old["common"]["sha"](reset_master)
        if digest != "0e02ec179fe7df152fafccad20de51f10efb6dbc1ef6195793abc39bdbddb60c":
            raise ValueError("Unexpected Reset audio donor")
    work.mkdir(parents=True, exist_ok=True)
    if args.prepare:
        from AdvertisementPrivacy import prepare

        prepare(work)
    else:
        if args.preview:
            sound()
        assemble(args.preview)
