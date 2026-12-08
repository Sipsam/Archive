"""Reproduce one production observer take from its native video and field PCM."""

import argparse
import hashlib
import json
from pathlib import Path
import subprocess


def digest(path):
    with path.open("rb") as handle:
        return hashlib.file_digest(handle, "sha256").hexdigest()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("shot", help="Production shot ID, for example TE-carry")
    parser.add_argument(
        "directory", type=Path, help="New directory for the regenerated media"
    )
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    manifest = json.loads(
        (root / "Tools/Marketing/CinematicProductionManifest.json").read_text("utf8")
    )
    shots = {s["id"]: s["source"] for s in manifest["shots"]}
    src = shots[args.shot]
    if not src.get("take", "").startswith("sequence-"):
        parser.error("Select a newly recorded observer take")
    raw, field = root / src["path"], root / src["pcm"]
    if (digest(raw), digest(field)) != (src["sha256"], src["pcmSha256"]):
        raise ValueError("Native video or field PCM changed")
    first, end = src["originalFrames"]
    sample, stop = src["audioInOut"]
    destination = args.directory.resolve()
    destination.mkdir(parents=True, exist_ok=False)
    video, audio = destination / "view.mp4", destination / "field-trim.wav"
    vf = (
        f"trim=start_frame={first}:end_frame={end},setpts=PTS-STARTPTS,crop={src['crop']},"
        f"scale=1920:1080:flags=lanczos,fps=30,tpad=stop_mode=clone:stop=1,"
        f"trim=end_frame={src['conformFrames']},setsar=1"
    )
    subprocess.run(
        [
            "ffmpeg",
            "-v",
            "error",
            "-nostdin",
            "-n",
            "-threads",
            "2",
            "-i",
            raw,
            "-i",
            field,
            "-map",
            "0:v",
            "-vf",
            vf,
            "-filter_threads",
            "2",
            "-c:v",
            "libx264",
            "-threads",
            "2",
            "-preset",
            "fast",
            "-crf",
            "17",
            "-colorspace",
            "bt709",
            "-color_primaries",
            "bt709",
            "-color_trc",
            "bt709",
            video,
            "-map",
            "1:a",
            "-af",
            f"atrim=start_sample={sample}:end_sample={stop},asetpts=N/SR/TB",
            "-c:a",
            "pcm_s16le",
            *([] if src["pcmEncoderTag"] else ["-fflags", "+bitexact"]),
            audio,
        ],
        check=True,
    )
    for path, key in [(video, "conformSha256"), (audio, "conformPcmSha256")]:
        if digest(path) != src[key]:
            raise ValueError(f"Reproduction checksum differs for {path}")
