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


def sound_r2():
    clock = np.arange(180 * FRAME)
    stems = {name: np.zeros((len(clock), 2), np.float32)
             for name in ("Music", "Launch", "Pole", "Foley", "Ambience")}
    cue = edit["music"]
    env = np.array(cue["gainEnvelopeFrames"])
    first = cue["startSample"]
    stems["Music"][:] = (read_audio(cue["path"])[first:first + len(clock)]
                         * np.interp(clock, env[:, 0] * FRAME, env[:, 1])[:, None])
    for shot in edit["shots"]:
        if "field" not in shot:
            continue
        a, b = shot["fieldSamples"]
        start, end = shot["master"]
        field = read_audio(shot["field"])[a:b].copy() * shot["fieldGain"]
        field[:96] *= np.linspace(0, 1, 96)[:, None]
        field[-192:] *= np.linspace(1, 0, 192)[:, None]
        stems[shot["stem"]][start * FRAME:end * FRAME] = field
    wind = edit["travellerWind"]
    bed = stems["Ambience"][90 * FRAME:]
    bed[:] = read_audio(wind["path"])[:len(bed)] * wind["gain"]
    bed[:1600] *= np.linspace(0, 1, 1600)[:, None]
    walk = edit["walkFoley"]
    step = read_audio(walk["path"])
    for contact in walk["contacts"]:
        pos = contact["masterFrame"] * FRAME
        dest = stems["Foley"][pos:min(pos + len(step), 150 * FRAME)]
        dest += step[:len(dest)] * (.22 if contact["actor"] == "A" else .16)
    stems["Foley"][150 * FRAME - 240:150 * FRAME] *= np.linspace(1, 0, 240)[:, None]
    for name, data in stems.items():
        # Float stems retain headroom for the linked stereo peak control below.
        ff(["-v", "error", "-f", "f32le", "-ar", 48000, "-ac", 2, "-i", "-",
            "-c:a", "pcm_f32le", work / (name + ".wav")], input=data.astype("<f4").tobytes())
    mix = sum(stems.values())
    # A soft knee only attenuates the loudest transients and preserves stereo balance.
    peak = np.max(np.abs(mix), axis=1)
    excess = np.maximum(0, peak - .58)
    mix *= ((peak - excess + .24 * np.tanh(excess / .24))
            / np.maximum(peak, 1e-12))[:, None]
    mix[:96] *= np.linspace(0, 1, 96)[:, None]
    mix[-1920:] *= np.linspace(1, 0, 1920)[:, None]
    with wave.open(str(work / "mix.wav"), "wb") as writer:
        writer.setparams((2, 2, 48000, 0, "NONE", ""))
        editor["write_pcm"](writer, mix)


def render(preview, r2=False):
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
        timing = "setpts=N/(30*TB)"
        if shot.get("nativeVfr"):
            duration = shot["master"][1] - shot["master"][0]
            timing = f"setpts=PTS-STARTPTS,fps=30,trim=end_frame={duration}"
        filters.append(f"[{i}:v]trim=start_frame={a}:end_frame={b},{timing},"
                       f"{grade},scale={size}:flags=lanczos,setsar=1,format=yuv420p[v{i}]")
    for cue in ("music", "walkFoley", "travellerWind"):
        check(edit[cue]["path"], edit[cue]["sha256"])
    if r2:
        sound_r2()
    else:
        sound()
    out.mkdir(parents=True, exist_ok=True)
    suffix = "-R2" if r2 else ""
    target = work / "Assembly.mp4" if preview else out / f"TwinEdge-OpeningHook{suffix}-6s-1080p.mp4"
    count = len(edit["shots"])
    labels = "".join(f"[v{i}]" for i in range(count))
    filters.append(f"{labels}concat=n={count}:v=1:a=0[picture]")
    ff(["-v", "error", "-xerror", *args, "-i", work / "mix.wav", "-filter_complex",
        ";".join(filters), "-map", "[picture]", "-map", f"{count}:a", "-r", 30,
        "-c:v", "libx264", "-profile:v", "high", "-crf", 18, "-preset", "medium",
        "-color_range", "tv", "-colorspace", "bt709", "-color_trc", "bt709",
        "-color_primaries", "bt709", "-c:a", "aac", "-b:a", "256k",
        "-movflags", "+faststart", target])
    if not preview:
        shutil.copyfile(binding, out / binding.name)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("stage", choices=["preview", "final"])
    parser.add_argument("--r2", action="store_true", help="Render the independent five-shot revision")
    args = parser.parse_args()
    if args.r2:
        binding = TOOLS / "OpeningHook-R2-EditBinding.json"
        edit = json.loads(binding.read_text("utf8"))
        work = Path("Marketing/Working/OpeningHook-R2")
    render(args.stage == "preview", args.r2)
