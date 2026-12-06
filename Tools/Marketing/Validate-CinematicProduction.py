"""Check original hashes, decoded edit trims, PCM and sequence reel receipts."""

from functools import cache
from fractions import Fraction
from pathlib import Path
import hashlib
import json
import subprocess

ROOT = Path(__file__).resolve().parents[2]


@cache
def sha(path):
    with (ROOT / path).open("rb") as file:
        return hashlib.file_digest(file, "sha256").hexdigest()


@cache
def inspect(path):
    media = ROOT / path
    archive = ROOT / "Marketing/Working/CinematicProduction/Decoded"
    archive.mkdir(parents=True, exist_ok=True)
    receipt = archive / (sha(path) + ".json")
    recipe = sha(__file__)
    if receipt.is_file():
        saved = json.loads(receipt.read_text("utf8"))
        if saved["recipe"] == recipe:
            return saved["result"]
    probe = json.loads(
        subprocess.check_output(
            [
                "ffprobe",
                "-v",
                "error",
                "-select_streams",
                "v:0",
                "-show_frames",
                "-show_entries",
                "frame=pts:stream=codec_name,width,height,time_base,color_space,color_transfer,color_primaries",
                "-of",
                "json",
                media,
            ]
        )
    )
    stream = probe["streams"][0]
    ticks = Fraction(stream["time_base"])
    pts = [int(f["pts"]) for f in probe["frames"]]
    if not all(b > a for a, b in zip(pts, pts[1:])):
        raise ValueError(f"Nonmonotonic PTS in {path}")
    scan = subprocess.run(
        [
            "ffmpeg",
            "-v",
            "info",
            "-xerror",
            "-threads",
            "2",
            "-i",
            media,
            "-map",
            "0:v:0",
            "-filter_threads",
            "1",
            "-vf",
            "scale=240:136,blackframe=amount=98:threshold=32",
            "-fps_mode",
            "passthrough",
            "-f",
            "framemd5",
            "-",
        ],
        stdout=subprocess.PIPE,
        stderr=subprocess.PIPE,
        check=True,
    )
    hashes = [
        line.rsplit(b",", 1)[-1].strip()
        for line in scan.stdout.splitlines()
        if line and not line.startswith(b"#")
    ]
    if len(hashes) != len(pts):
        raise ValueError(f"Decoded frame count differs in {path}")
    black = [
        int(line.split(b"frame:")[1].split()[0])
        for line in scan.stderr.splitlines()
        if b"pblack:" in line
    ]
    result = dict(
        stream=stream,
        frames=len(pts),
        cfr30=all((p - pts[0]) * ticks == Fraction(i, 30) for i, p in enumerate(pts)),
        black=black,
        repeats=[i for i in range(1, len(hashes)) if hashes[i - 1] == hashes[i]],
    )
    temporary = receipt.with_suffix(".partial")
    temporary.write_text(json.dumps(dict(recipe=recipe, result=result)), "utf8")
    temporary.replace(receipt)
    return result


def validate(shot):
    src = shot["source"]
    raw = src.get("path") or src["media"]
    if sha(raw) != src["sha256"]:
        raise ValueError(f"Source checksum changed for {raw}")
    inspect(raw)
    if src.get("pcm") and sha(src["pcm"]) != (
        src.get("pcmSha256") or src["audioSha256"]
    ):
        raise ValueError(f"Field recording changed for {raw}")
    if src.get("scene") and sha(src["scene"]) != src["sceneSha256"]:
        raise ValueError(f"Blender scene changed for {raw}")
    view = src.get("reviewConform", {})
    path = src.get("conformPath") or view.get("path") or raw
    trim = src.get("conformTrim") or view.get("trim") or src["trim"]
    expected = src.get("conformSha256") or view.get("sha256") or src["sha256"]
    if sha(path) != expected:
        raise ValueError(f"Edit source changed for {path}")
    info = inspect(path)
    a, b = trim
    stream = info["stream"]
    if not (
        0 <= a < b <= info["frames"]
        and info["cfr30"]
        and (stream["width"], stream["height"]) == (1920, 1080)
    ):
        raise ValueError(f"Incompatible edit input {path} {trim}")
    audio = src.get("conformPcm") or view.get("pcm")
    if audio:
        start = 0 if view else a
        if sha(audio) != (src.get("conformPcmSha256") or view["pcmSha256"]):
            raise ValueError(f"Conformed PCM changed for {audio}")
        stream = json.loads(
            subprocess.check_output(
                [
                    "ffprobe",
                    "-v",
                    "error",
                    "-select_streams",
                    "a:0",
                    "-show_streams",
                    "-of",
                    "json",
                    ROOT / audio,
                ]
            )
        )["streams"][0]
        assert (
            stream["codec_name"].startswith("pcm_")
            and int(stream["sample_rate"]) == 48000
        )
        assert stream["channels"] == 2
        assert int(stream["duration_ts"]) * Fraction(stream["time_base"]) >= Fraction(
            start + b - a, 30
        )
    return dict(
        path=path,
        trim=trim,
        frames=b - a,
        sha256=sha(path),
        black=[i for i in info["black"] if a <= i < b],
        adjacentRepeats=[i for i in info["repeats"] if a < i < b],
    )


if __name__ == "__main__":
    manifest = json.loads(
        (ROOT / "Tools/Marketing/CinematicProductionManifest.json").read_text("utf8")
    )
    cuts = {shot["id"]: validate(shot) for shot in manifest["shots"]}
    receipts = ROOT / "Marketing/Working/CinematicProduction/Reels"
    reels = []
    for file in sorted(receipts.glob("Act*.json")):
        row = json.loads(file.read_text("utf8"))
        info = inspect(row["path"])
        if row["missing"] or sha(row["path"]) != row["sha256"] or not info["cfr30"]:
            raise ValueError(f"Incomplete reel or changing source at {file}")
        assert (
            info["frames"]
            == row["frames"]
            == sum(cuts[c["shot"]]["frames"] for c in row["cuts"])
        )
        reels.append(row)
    ids = [c["shot"] for reel in reels for c in reel["cuts"]]
    assert len(reels) == 5 and ids == list(cuts)
    result = dict(
        cuts=cuts,
        reels=[r["path"] for r in reels],
        total=sum(r["frames"] for r in reels),
    )
    (receipts.parent / "Validation.json").write_text(
        json.dumps(result, indent=2) + "\n", "utf8"
    )
