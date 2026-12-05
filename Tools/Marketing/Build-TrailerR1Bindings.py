"""Conform R1 to the accepted v1 capture bindings and probe edited source handles."""
import argparse
import copy
import hashlib
import json
from pathlib import Path
import subprocess


def read_json(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def write_json(path, value):
    path.write_text(json.dumps(value, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")


def digest(path):
    with Path(path).open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest().upper()


def verify_sources(bindings):
    verified = {}
    for binding in bindings:
        for source in binding["inputs"]:
            receipt = read_json(source["captureManifest"])
            for key in ("sourceKey", "takeId", "path", "sha256"):
                if receipt[key] != source[key]:
                    raise ValueError(f"Capture receipt differs for {source['sourceKey']}: {key}")
            if receipt["status"] != "VERIFIED" or receipt["approval"]["status"] != "TECHNICALLY_ACCEPTED":
                raise ValueError(f"Capture lacks approval: {source['sourceKey']}")
            for file_key, hash_key in (("path", "sha256"), ("pcmPath", "audioSha256")):
                path = source[file_key]
                if not path:
                    continue
                if path not in verified:
                    verified[path] = digest(path)
                if verified[path] != source[hash_key]:
                    raise ValueError(f"Source hash differs: {path}")
    return verified


def packet_grid(binary, path):
    probe = subprocess.check_output([
        binary, "-v", "error", "-select_streams", "v:0", "-show_packets",
        "-show_entries", "packet=pts_time", "-of", "json", path,
    ])
    return sorted(round(float(packet["pts_time"]) * 1_000_000)
                  for packet in json.loads(probe)["packets"])


def trim_source(source, first, end, grid):
    if not 0 <= first < end < len(grid):
        raise ValueError(f"Cut lacks source handles: {source['sourceKey']} [{first},{end})")
    if source["eventPin"] or source["playbackSpeed"] != 1:
        raise ValueError(f"Retiming requires a separate event conform: {source['sourceKey']}")
    cadence = [b - a for a, b in zip(grid[first:end], grid[first+1:end+1])]
    if not all(0 < step < 66_700 for step in cadence):
        raise ValueError(f"Capture cadence exceeds 66.7 ms: {source['sourceKey']} [{first},{end})")
    for frame, key, pcm in (
        (first, "inPtsUs", "audioInSample"),
        (end, "outPtsUsExclusive", "audioOutSampleExclusive"),
    ):
        if source["pcmPath"]:
            source[pcm] += round((grid[frame] - source[key]) * 0.048)
        source[key] = grid[frame]
    source.update(sourceInFrame=first, sourceOutFrameExclusive=end,
                  decodedGridStartUs=grid[first], decodedGridEndUs=grid[end],
                  boundPtsUs=grid[first:end])


def conform(spec, baseline, accepted, ffprobe):
    cuts, shots, grids = [], [], {}
    original = {b["shotId"]: b for b in accepted}
    plan = {s["id"]: s for s in baseline["shots"]}
    cursor = 0
    for edit in spec["shots"]:
        source_id, shot_id = edit["source"], edit["id"]
        binding = copy.deepcopy(original[source_id])
        source, = binding["inputs"]
        length = binding["durationFrames"]
        if "in" in edit:
            path = source["path"]
            if path not in grids:
                grids[path] = packet_grid(ffprobe, path)
            trim_source(source, edit["in"], edit["out"], grids[path])
            length = edit["out"] - edit["in"]
        if not length or length % 3:
            raise ValueError(f"Cut must span complete MP4 millisecond intervals: {shot_id}")
        if source["pcmPath"] and not 0 <= source["audioInSample"] < source["audioOutSampleExclusive"] <= source["sourcePcmSamples"]:
            raise ValueError(f"PCM cut outside source: {shot_id}")
        if pin := source["eventPin"]:
            pin["masterFrame"] += cursor - binding["startFrame"]
        look = spec["looks"][edit["look"]] if "look" in edit else {"hud": "Cinematic"}
        if crop := look.get("crop"):
            width, height, x, y = crop
            if min(crop) < 0 or any(v % 2 for v in crop) or width * 9 != height * 16 or x + width > source["sourceWidth"] or y + height > source["sourceHeight"]:
                raise ValueError(f"Invalid crop: {shot_id}")
            source["cropPx"] = crop
            source["crop"] = str(crop)
        source["grade"] = {k: look[k] for k in ("contrast", "gamma", "saturation") if k in look}
        source.update(masterStart=cursor, masterEndExclusive=cursor+length)
        binding.update(shotId=shot_id, originalShot=source_id, startFrame=cursor,
                       endFrameExclusive=cursor+length, durationFrames=length, seconds=length/30,
                       eventTargetFrame=pin["masterFrame"] if pin else None,
                       hudPolicy=look["hud"], endCard=look.get("endCard", False),
                       silent=edit.get("silent", False), chapter=edit.get("chapter"),
                       transition={"kind": "hardCut", "durationFrames": 0, "overlapFrames": 0})
        cuts.append(binding)
        shots.append(dict(id=shot_id, audio=plan[source_id]["audio"]))
        cursor += length
    if not 2700 <= cursor <= 3600 or len({b["shotId"] for b in cuts}) != len(cuts):
        raise ValueError("R1 has an invalid range or duplicate shots")
    cut_map = {b["shotId"]: b for b in cuts}

    def at(anchor):
        shot_id, offset = anchor
        cut = cut_map[shot_id]
        if not 0 <= offset <= cut["durationFrames"]:
            raise ValueError(f"Anchor outside cut: {anchor}")
        return cut["startFrame"] + offset

    texts = []
    for cue in spec["text"]:
        start, end = at((cue["shot"], cue["in"])), at((cue["shot"], cue["out"]))
        texts.append(dict(id=cue["id"], text=cue["text"], centerPx=cue["center"],
                          fill=cue.get("fill"), fontSizePx=cue["size"], startFrame=start,
                          endFrameExclusive=end, fadeInFrames=min(10, (end-start)//3),
                          fadeOutFrames=0 if cue["shot"] == "SH41" else 9,
                          variant=cue.get("variant", "copy")))
    assets = {c["id"]: c["candidateAsset"] for c in baseline["audioCues"] if c.get("candidateAsset")}
    music = []
    for cue in spec["music"]:
        start, end = at(cue["from"]), at(cue["to"])
        music.append(dict(id=cue["id"], candidateAsset=assets[cue["id"]], startFrame=start,
                          endFrameExclusive=end, sourceIn=cue["sourceFrame"]/30,
                          sourceOut=(cue["sourceFrame"]+end-start)/30, gainDb=cue["gainDb"],
                          fadeInFrames=cue["fadeIn"], fadeOutFrames=cue["fadeOut"]))
    silence = list(map(at, spec["musicSilence"]))
    pickup = cut_map["SH22"]["eventTargetFrame"]
    if not silence[0] < pickup < silence[1] or any(
        cue["startFrame"] < silence[1] and cue["endFrameExclusive"] > silence[0] for cue in music
    ):
        raise ValueError("Music overlaps pickup silence")
    manifest = dict(manifestVersion=spec["manifestVersion"], baseline=spec["baseline"],
                    approval=spec["approval"], durationFrames=cursor, targetDurationSeconds=cursor/30,
                    textStyle=baseline["textStyle"], shots=shots, textCues=texts, audioCues=music,
                    musicSilenceFrames=silence, openingBlackFrames=0, pickupFrame=pickup)
    settings = dict(musicGainDb=-6, textPositions={},
                    musicDucks=[dict(start=at(d["from"]), end=at(d["to"]), db=d["db"])
                                for d in spec["ducks"]],
                    ambience=[dict(b, start=at(b["from"]), end=at(b["to"])) for b in spec["ambience"]])
    return cuts, manifest, settings


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--working", type=Path, default=Path("Marketing/Working/Trailer04R1"))
    parser.add_argument("--accepted", type=Path, default=Path("Marketing/Working/Trailer04/EditBindings.json"))
    parser.add_argument("--ffprobe", default="ffprobe")
    args = parser.parse_args()
    root = Path(__file__).parent
    spec = read_json(root / "TrailerManifest-R1.json")
    baseline = read_json(root / "TrailerManifest.json")
    accepted = read_json(args.accepted)
    sources = verify_sources(accepted)
    cuts, manifest, settings = conform(spec, baseline, accepted, args.ffprobe)
    args.working.mkdir(parents=True, exist_ok=True)
    for name, content in (
        ("EditBindings", cuts), ("RenderManifest", manifest), ("EditSettings", settings),
        ("SourceVerification", {"files": sources, "acceptedBindingSha256": digest(args.accepted),
                                "manifestSha256": digest(root / "TrailerManifest-R1.json")}),
    ):
        write_json(args.working / f"{name}.json", content)
    print(f"{len(cuts)} cuts, {manifest['durationFrames']} frames, first gem f{manifest['pickupFrame']}")


if __name__ == "__main__":
    main()
