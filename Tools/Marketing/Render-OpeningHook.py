"""Render the isolated hook from pinned selects and their conformed field recordings."""
import argparse
import json
from pathlib import Path
import runpy
import shutil
import wave

import numpy as np

TOOLS = Path(__file__).resolve().parent
editor = runpy.run_path(str(TOOLS / "Render-CinematicFinal.py"))
concept = runpy.run_path(str(TOOLS / "Render-CinematicConcept.py"))
binding = TOOLS / "OpeningHook-EditBinding.json"
edit = json.loads(binding.read_text("utf8"))
work = Path("Marketing/Working/OpeningHook")
out = Path("Marketing/Output/OpeningHook")
ff = editor["ff"]
read_audio = editor["read_audio"]
FRAME = 1600


def check(path, digest):
    if concept["sha256"](path) != digest:
        raise ValueError(f"Source changed: {path}")


def sound():
    cue = edit["music"]
    gain = np.array(cue["gainEnvelopeFrames"])
    clock = np.arange(180 * FRAME)
    first = cue["startSample"]
    mix = read_audio(cue["path"])[first:first + len(clock)].copy()
    mix *= np.interp(clock, gain[:, 0] * FRAME, gain[:, 1])[:, None]
    for shot in edit["shots"][:2]:
        first, last = shot["fieldSamples"]
        field = read_audio(shot["field"])[first:last].copy()
        field[:96] *= np.linspace(0, 1, 96)[:, None]
        field[-192:] *= np.linspace(1, 0, 192)[:, None]
        a, b = shot["master"]
        mix[a * FRAME:b * FRAME] += field * shot["fieldGain"]
    wind = edit["travellerWind"]
    bed = read_audio(wind["path"])[:90 * FRAME].copy()
    bed[:3200] *= np.linspace(0, 1, 3200)[:, None]
    mix[90 * FRAME:] += bed * wind["gain"]
    step = read_audio(edit["walkFoley"]["path"])
    for contact in edit["walkFoley"]["contacts"]:
        pos = contact["masterFrame"] * FRAME
        dest = mix[pos:pos + len(step)]
        dest += step[:len(dest)] * (.17 if contact["actor"] == "A" else .12)
    mix[:96] *= np.linspace(0, 1, 96)[:, None]
    mix[-3600:] *= np.linspace(1, 0, 3600)[:, None]
    mix *= .80 / np.abs(mix).max()
    with wave.open(str(work / "mix.wav"), "wb") as writer:
        writer.setparams((2, 2, 48000, 0, "NONE", ""))
        editor["write_pcm"](writer, mix)


def render(preview):
    work.mkdir(exist_ok=True, parents=True)
    args = []
    filters = []
    size = "800:450" if preview else "1920:1080"
    for i, shot in enumerate(edit["shots"]):
        check(shot["media"], shot["sha256"])
        check(shot["nativeBinding"], shot["nativeBindingSHA256"])
        if "field" in shot:
            check(shot["field"], shot["fieldSHA256"])
            check(shot["nativePCM"], shot["nativePCMSHA256"])
        a, b = shot["frames"]
        args.extend(["-i", shot["media"]])
        grade = shot["filter"]
        if shot["select"] == "TE-landing":
            grade += "," + concept["LIVE_COLOR"]
        filters.append(f"[{i}:v]trim=start_frame={a}:end_frame={b},setpts=N/(30*TB),"
                       f"{grade},scale={size}:flags=lanczos,setsar=1,format=yuv420p[v{i}]")
    for cue in ("music", "walkFoley", "travellerWind"):
        check(edit[cue]["path"], edit[cue]["sha256"])
    sound()
    out.mkdir(parents=True, exist_ok=True)
    target = work / "Assembly.mp4" if preview else out / "TwinEdge-OpeningHook-6s-1080p.mp4"
    filters.append("[v0][v1][v2]concat=n=3:v=1:a=0[picture]")
    ff(["-v", "error", "-xerror", *args, "-i", work / "mix.wav", "-filter_complex",
        ";".join(filters), "-map", "[picture]", "-map", "3:a", "-r", 30,
        "-c:v", "libx264", "-profile:v", "high", "-crf", 18, "-preset", "medium",
        "-color_range", "tv", "-colorspace", "bt709", "-color_trc", "bt709",
        "-color_primaries", "bt709", "-c:a", "aac", "-b:a", "256k",
        "-movflags", "+faststart", target])
    if not preview:
        shutil.copyfile(binding, out / binding.name)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("stage", choices=["preview", "final"])
    render(parser.parse_args().stage == "preview")
