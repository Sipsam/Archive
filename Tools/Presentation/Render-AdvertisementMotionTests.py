"""Build the two RESET-02A review excerpts. Run from the project root on Windows."""

import json
import runpy
import subprocess
import tempfile
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw

style = runpy.run_path(str(Path(__file__).with_name("Build-AdvertisementStyleFrames.py")))
ROOT, INK, PAPER, CYAN, GOLD, RED, BLUE = (
    style[k] for k in ("ROOT", "INK", "PAPER", "CYAN", "GOLD", "RED", "BLUE")
)
OUT = style["OUT"] / "MotionTests"
PREFIX = "Advertisement-MotionTests-"
SEAL = "Marketing/Footage/SH20/adaptive-preview-seal-900/SH20_MAIN.mkv"
FIELD = str(Path(SEAL).with_name("field.wav").as_posix())
MUSIC = "Assets/Game/Audio/CourseClips/"
SUN, PURSUIT = (MUSIC + s + ".ogg" for s in ("SunsetWalk", "DeterminedPursuit"))
common = runpy.run_path(str(ROOT / "Tools/Marketing/Validate-CinematicFinal.py"))


def observation(take):
    scene, number = take.split("-")
    return f"Marketing/Footage/TE-{scene}/sequence-{scene}-{number}/view.mp4"


def shot(source, seconds, frames, layout, headline, korean):
    return dict(
        source=source,
        sourceSeconds=seconds,
        frames=frames,
        playback="hold" if layout == "detail" else "real time",
        layout=layout,
        headline=headline,
        korean=korean,
    )


opening = [
    shot(observation("timber-04"), 0, 75, "footer", "TWO PLAYERS", "두 사람이 함께 길을 열고"),
    shot(style["GEM"], 0, 75, "gem", "ONE GEM", "하나뿐인 보석을 노린다."),
    shot(
        observation("strike-01"),
        0,
        75,
        "footer",
        "ONE WINNER",
        "보석을 들고 결승에 선 한 명만 승리.",
    ),
    shot(observation("raft-01"), 0, 75, "brand", "TWIN EDGE", "2인 온라인 협동·경쟁 게임"),
]
turning = [
    shot(SEAL, 1.069, 75, "altar", "COOPERATE", "두 사람이 함께 봉인을 푼다."),
    shot(SEAL, 3.539, 75, "detail", "ONE GEM", "하지만 보석은 하나뿐."),
    shot(SEAL, 3.600, 75, "altar", "COOPERATE", "둘이 연 제단에서"),
    shot(SEAL, 6.100, 75, "altar", "COMPETE", "이제, 한 사람의 보석을 두고 겨룬다."),
]
REELS = {"Opening": opening, "TurningPoint": turning}


def ff(args):
    return subprocess.check_output(
        ["ffmpeg", "-nostdin", "-v", "error", "-xerror", "-y", *map(str, args)], cwd=ROOT
    )


def art(s, dest):
    im = Image.new("RGBA", (1920, 1080))
    draw = ImageDraw.Draw(im)
    layout, head = s["layout"], s["headline"]
    label = style["label"]
    if layout in ("gem", "detail"):
        edge = 770
        draw.rectangle((0, 0, edge, 1080), fill=INK)
        label(im, (76, 221), "ONE", 206, PAPER)
        label(im, (72, 435), "GEM", 260, CYAN)
        draw.rectangle((80, 807, 194, 814), fill=GOLD)
        label(im, (77, 854), s["korean"], 49, PAPER, style["BODY"])
    else:
        light = head in ("TWO PLAYERS", "COOPERATE")
        base, fg = (PAPER, INK) if light else (INK, PAPER)
        draw.rectangle((0, 856, 1920, 1080), fill=base)
        gap = 44 if head in ("COMPETE", "ONE WINNER") else 0
        if layout != "brand" and head != "COMPETE":
            draw.rectangle((0, 856, 959 - gap, 864), fill=RED)
            draw.rectangle((960 + gap, 856, 1919, 864), fill=BLUE)
        if head:
            label(im, (76, 898), head, 143, fg)
        label(im, (965 if head else 76, 939), s["korean"], 52, fg, style["BODY"])
    im.save(dest)


def picture(s, tmp, index):
    source, start, layout = s["source"], s["sourceSeconds"], s["layout"]
    design, part = tmp / "type.png", tmp / f"{index}.mp4"
    art(s, design)
    if layout == "detail":
        view = "crop=316:298:1048:332,scale=1152:1080,pad=1920:1080:768:0"
    elif layout == "altar":
        view = "crop=1600:878:0:0,scale=1560:856,pad=1920:1080:180:0:color=0x141619"
    elif layout == "gem":
        view = "scale=1920:1080"
    else:
        view = "scale=1920:1080,crop=1920:856:0:108,pad=1920:1080:0:0"
    transform = (
        "zscale=transferin=iec61966-2-1:transfer=709:matrixin=709:matrix=709:"
        "primariesin=709:primaries=709,"
        if source == SEAL
        else ""
    )
    # Slide the art up by 20 px. The picture is present from frame zero.
    motion = "max(0,20*(1-t/0.2)^2)*lt(t,0.2)"
    if layout in ("gem", "detail"):
        motion = "0"
    freeze = "trim=end_frame=1,tpad=stop_mode=clone:stop_duration=3," if layout == "detail" else ""
    graph = (
        f"[0:v]setpts=PTS-STARTPTS,{freeze}fps=30,{transform}{view},setsar=1[plate];"
        f"[1:v]scale=out_color_matrix=bt709,format=yuva420p[type];"
        f"[plate][type]overlay=0:'{motion}'"
    )
    if s["headline"] == "COMPETE":
        graph += (
            "[base];color=c=0xed5348:s=960x8:r=30[left];"
            "color=c=0x6093ff:s=960x8:r=30[right];"
            "[base][left]overlay=x='-min(64,180*t)':y=856[one];"
            "[one][right]overlay=x='960+min(64,180*t)':y=856"
        )
    ff(
        [
            "-ss",
            start,
            "-i",
            source,
            "-i",
            design,
            "-filter_complex",
            graph,
            "-an",
            "-frames:v",
            s["frames"],
            "-c:v",
            "libx264",
            "-threads",
            4,
            "-preset",
            "veryfast",
            "-crf",
            17,
            "-pix_fmt",
            "yuv420p",
            "-colorspace",
            "bt709",
            "-color_trc",
            "bt709",
            "-color_primaries",
            "bt709",
            "-color_range",
            "tv",
            part,
        ]
    )
    return part


def clip(path, sample, count):
    data = ff(
        [
            "-ss",
            sample / 48000,
            "-i",
            path,
            "-t",
            count / 48000,
            "-vn",
            "-ar",
            48000,
            "-ac",
            2,
            "-f",
            "f32le",
            "-",
        ]
    )
    return np.frombuffer(data, "<f4").reshape(count, 2)


def cue(path, source, first, last, gain, attack, release):
    return dict(
        path=path,
        sourceSample=source,
        masterFrames=[first, last],
        gain=gain,
        fadeInMs=attack,
        fadeOutMs=release,
    )


def soundtrack(name):
    if name == "Opening":
        cues = [cue(SUN, round(5.32 * 48000), 0, 300, 1.65, 5, 42)]
        for i in (0, 2, 3):
            field = Path(opening[i]["source"]).with_name("field-trim.wav").as_posix()
            cues.append(cue(field, 0, 75 * i, 75 * (i + 1), 1, 4, 30))
        cues[0]["gainEnvelopeFrames"] = [
            [0, 1],
            [147, 1],
            [153, 0.28],
            [173, 0.28],
            [190, 1],
            [300, 1],
        ]
    else:
        # Anchor sample 194152 at open, 314152 at pickup, from R20/R21.
        cues = [
            cue(SUN, round(0.88 * 48000), 0, 145, 1.5, 5, 1400),
            cue(FIELD, 74152, 0, 75, 1, 5, 22),
            cue(FIELD, 192552, 148, 300, 1.7, 3, 24),
            cue(PURSUIT, round(10.90 * 48000), 230, 300, 1.05, 14, 42),
        ]
    mix = np.zeros((480000, 2))
    for c in cues:
        a, b = (1600 * f for f in c["masterFrames"])
        x = clip(c["path"], c["sourceSample"], b - a).copy()
        for n, vec in [(48 * c["fadeInMs"], x), (48 * c["fadeOutMs"], x[::-1])]:
            if n:
                vec[:n] *= np.linspace(0, 1, n)[:, None]
        if "gainEnvelopeFrames" in c:
            frames, values = np.array(c["gainEnvelopeFrames"]).T
            x *= np.interp(np.arange(a, b), frames * 1600, values)[:, None]
        mix[a:b] += x * c["gain"]
    gain = min(1.5, 0.87 / np.abs(mix).max())
    return (mix * gain).astype("<f4"), cues, gain


def master(name):
    return OUT / f"TwinEdge-Ad-{name}-10s-1080p.mp4"


def write_json(path, value):
    path.write_text(json.dumps(value, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")


def main():
    OUT.mkdir(exist_ok=True, parents=True)
    bindings = {
        "rate": 30,
        "audioRate": 48000,
        "rangeConvention": "end exclusive",
        "sourceClasses": {
            "view.mp4": "live independent Unity observation",
            "title.mp4": "offline Blender object insert",
            "SH20_MAIN.mkv": "Relay driver player view, same match throughout B",
        },
        "reels": {},
    }
    inputs = set()
    for name, shots in REELS.items():
        with tempfile.TemporaryDirectory(dir=OUT) as folder:
            tmp = Path(folder)
            parts = [picture(s, tmp, i) for i, s in enumerate(shots)]
            listing = tmp / "parts.txt"
            listing.write_text("".join(f"file '{p.name}'\n" for p in parts))
            mix, cues, gain = soundtrack(name)
            raw = tmp / "mix.f32"
            mix.tofile(raw)
            # Match the two decoded review levels after short-program loudnorm.
            trim_db = -3.8 if name == "TurningPoint" else 0
            mastering = f"loudnorm=I=-17:TP=-1.5:LRA=10,aresample=48000,volume={trim_db}dB"
            ff(
                [
                    "-f",
                    "concat",
                    "-safe",
                    1,
                    "-i",
                    listing,
                    "-f",
                    "f32le",
                    "-ar",
                    48000,
                    "-ac",
                    2,
                    "-i",
                    raw,
                    "-c:v",
                    "copy",
                    "-c:a",
                    "aac",
                    "-b:a",
                    "256k",
                    "-af",
                    mastering,
                    "-movflags",
                    "+faststart",
                    tmp / "review.mp4",
                ]
            )
            (tmp / "review.mp4").replace(master(name))
            bindings["reels"][name] = dict(
                picture=shots, audio=cues, preNormalizeGain=gain, mastering=mastering
            )
            inputs.update(s["source"] for s in shots)
            inputs.update(c["path"] for c in cues)
    bindings["sourceSHA256"] = {p: common["sha"](ROOT / p) for p in sorted(inputs)}
    write_json(OUT / (PREFIX + "Bindings.json"), bindings)


if __name__ == "__main__":
    main()
