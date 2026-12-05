"""Produce private editorial comparisons from the two rendered masters (no source puzzle data)."""
import argparse
import csv
import hashlib
import json
import math
from pathlib import Path
import subprocess

# Start frames for stills and paired clips are deliberately different. A still
# stops on a specific action, while a clip starts before its cause.
COMPARISONS = [
    ("Opening", 78, 18, 0, 0, 162),
    ("Mountain-pole", 410, 280, 240, 162, 288),
    ("Duo-introduction", 183, 70, 120, 42, 96),
    ("Castle-communication", 1350, 1109, 1290, 1045, 150),
    ("Keypad-and-approval", 1448, 1160, 1440, 1125, 87),
    ("Gem-turning-point", 2016, 1611, 1950, 1545, 141),
    ("Trap-corridor", 2290, 1896, 2100, 1695, 342),
    ("PvP", 2800, 2361, 2640, 2208, 222),
    ("Climax", 3090, 2681, 2940, 2436, 240),
    ("Result", 3160, 2822, 3105, 2740, 75),
    ("End-card", 3250, 2930, 3180, 2856, 120),
]


def seconds(frame):
    return f"{frame/30:.9f}"


def run(ffmpeg, *args):
    subprocess.run([ffmpeg, "-nostdin", "-v", "error", "-xerror", "-y",
                    "-filter_complex_threads", "2", *map(str, args)], check=True)


def master_input(path, first):
    return ["-ss", seconds(first), "-threads", "3", "-i", path]


def timeline(root, folder, name):
    results = json.loads((root / folder / "EditBindings.json").read_text(encoding="utf-8-sig"))
    with (root / "Trailer04R1" / "Comparison" / f"{name}-timeline.csv").open(
        "w", encoding="utf-8-sig", newline=""
    ) as stream:
        writer = csv.writer(stream)
        writer.writerow(("Shot", "Original shot", "First frame", "End exclusive", "Seconds", "Source", "Take", "Source in", "Source out"))
        for cut in results:
            for source in cut["inputs"] or [{}]:
                writer.writerow((cut["shotId"], cut.get("originalShot", cut["shotId"]), cut["startFrame"], cut["endFrameExclusive"],
                                 seconds(cut["durationFrames"]), source.get("sourceKey"), source.get("takeId"),
                                 source.get("sourceInFrame"), source.get("sourceOutFrameExclusive")))



def audio_comparison(root, folder):
    reports = {}
    for label, work in (("V1", "Trailer04"), ("R1", "Trailer04R1")):
        reports[label] = json.loads((root / work / "AudioAssembly.json").read_text(encoding="utf-8-sig"))
    with (folder / "Music-cues.csv").open("w", encoding="utf-8-sig", newline="") as stream:
        writer = csv.writer(stream)
        writer.writerow(("Revision", "Cue", "Asset", "Master in f", "Master out f", "Source in samples",
                         "Source out samples", "Passes", "Crossfade samples", "Gain dB"))
        for name, report in reports.items():
            for cue in report["music"]:
                writer.writerow((name, cue["id"], cue["asset"], cue["masterStart"], cue["masterEndExclusive"],
                                 cue["sourceStartSample48k"], cue["sourceEndSampleExclusive48k"], cue["passes"],
                                 cue["crossfadeSamples"], cue["gainDb"]))
            writer.writerow((name, "Silence", None, *(n//1600 for n in report["musicSilenceSamples"])))
    work = root / "Trailer04R1"
    cuts = json.loads((work / "EditBindings.json").read_text(encoding="utf-8-sig"))
    report = reports["R1"]
    fields = {entry["id"]: entry for entry in report["field"] if "sourceOffsetSamples" in entry}
    measured = []
    for cut in cuts:
        shot = cut["shotId"]
        if shot not in fields:
            continue
        source, = cut["inputs"]
        receipt = json.loads(Path(source["captureManifest"]).read_text(encoding="utf-8-sig"))
        events = receipt.get("localEventFrames", [])
        if not isinstance(events, list):
            continue
        for event in events:
            frame = event.get("frame")
            actual_sample = event.get("audioSample")
            if frame is None or actual_sample is None or not source["sourceInFrame"] <= frame < source["sourceOutFrameExclusive"]:
                continue
            segment = fields[shot]
            elapsed_us = source["boundPtsUs"][frame-source["sourceInFrame"]] - source["decodedGridStartUs"]
            span_us = source["outPtsUsExclusive"] - source["decodedGridStartUs"]
            elapsed_frames = elapsed_us * cut["durationFrames"] / span_us
            mapped_frame = cut["startFrame"] + math.ceil(max(0, int(elapsed_frames*1e6/30 - 2))*30/1e6)
            if shot == "SH22":
                mapped_frame = report["pickup"]["masterVisualSample"]//1600
                sample = report["pickup"]["masterAudioSample"]
            else:
                # Preceding trims may contain a synchronized cue just before this cut.
                if not segment["sourceIn"] <= actual_sample < segment["sourceOutExclusive"]:
                    neighboring = [entry for entry in fields.values()
                                   if entry["sha256"] == segment["sha256"]
                                   and entry["masterOutExclusive"] == segment["masterIn"]
                                   and entry["sourceIn"] <= actual_sample < entry["sourceOutExclusive"]]
                    if not neighboring:
                        continue
                    segment, = neighboring
                rate = round(48000*(segment["sourceOutExclusive"]-segment["sourceIn"])/segment["sampleCount"])
                sample = segment["masterIn"] + round((actual_sample-segment["sourceIn"])*48000/rate)
            measured.append((shot, event["cue"], frame, mapped_frame, sample,
                             round((sample-mapped_frame*1600)/48, 3), event["matchedSignalCorrelation"]))
    with (folder / "Event-clock-projection.csv").open("w", encoding="utf-8-sig", newline="") as stream:
        writer = csv.writer(stream)
        writer.writerow(("Shot", "Cue", "Verified source frame", "Projected master frame", "Projected master audio sample",
                         "Projected A/V residual ms incl CFR", "Source PCM correlation"))
        writer.writerows(measured)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--ffmpeg", default="ffmpeg")
    args = parser.parse_args()
    root = Path("Marketing/Working")
    folder = root / "Trailer04R1/Comparison"
    folder.mkdir(parents=True, exist_ok=True)
    old = Path("Marketing/Output/TwinEdge-Trailer-Review-1080p.mp4")
    new = Path("Marketing/Output/TwinEdge-Trailer-Review-R1-1080p.mp4")
    font = "Assets/Game/UI/Fonts/NotoSansKR-Regular.otf"
    compare = (
        f"[0:v]scale=720:405,setsar=1,pad=720:444:0:39:color=0x171614,"
        f"drawtext=fontfile={font}:text=V1:x=20:y=6:fontsize=21:fontcolor=0xF2EBDD[a];"
        f"[1:v]scale=720:405,setsar=1,pad=720:444:0:39:color=0x171614,"
        f"drawtext=fontfile={font}:text=R1:x=20:y=6:fontsize=21:fontcolor=0xE4C386[b];"
        "[a][b]hstack[v]"
    )
    for name, old_still, new_still, old_start, new_start, length in COMPARISONS:
        run(args.ffmpeg, *master_input(old, old_still), *master_input(new, new_still),
            "-filter_complex", compare, "-map", "[v]", "-frames:v", "1", "-update", 1, folder / f"{name}.png")
        run(args.ffmpeg, *master_input(old, old_start), *master_input(new, new_start),
            "-filter_complex", compare, "-map", "[v]", "-map", "0:a:0", "-map", "1:a:0",
            "-metadata:s:a:0", "handler_name=V1 mix", "-metadata:s:a:1", "handler_name=R1 mix",
            "-t", seconds(length), "-c:v", "libx264", "-preset", "fast", "-crf", 20, "-threads", 4,
            "-c:a", "aac", "-b:a", "160k", "-movflags", "+faststart", folder / f"{name}.mp4")
    for label, first, second in (("Castle-grade", 1213, 970), ("Seal-grade", 1985, 1580)):
        run(args.ffmpeg, *master_input(old, first), *master_input(new, second),
            "-filter_complex", compare, "-map", "[v]", "-frames:v", "1", "-update", 1, folder / f"{label}.png")
    for name, output in (("Trailer04", "V1"), ("Trailer04R1", "R1")):
        timeline(root, name, output)
    audio_comparison(root, folder)
    for stem in ("Gameplay", "Music"):
        wav = root / f"Trailer04R1/Trailer-{stem}-Stem.wav"
        run(args.ffmpeg, "-i", wav, "-lavfi", "showwavespic=s=1440x240", "-frames:v", 1, "-update", 1,
            folder / f"R1-{stem}-wave.png")
    artifacts = [old, new, *sorted(path for path in folder.iterdir() if path.suffix in {".png", ".mp4", ".csv"})]
    hashes = {}
    for artifact in artifacts:
        with artifact.open("rb") as stream:
            hashes[artifact.as_posix()] = hashlib.file_digest(stream, "sha256").hexdigest().upper()
    (folder / "ComparisonReceipt.json").write_text(json.dumps(hashes, indent=2)+"\n", encoding="utf-8")
    print(folder)


if __name__ == "__main__":
    main()
