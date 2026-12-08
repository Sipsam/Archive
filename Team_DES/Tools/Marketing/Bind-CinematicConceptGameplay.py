"""Conform the two approved gameplay inserts to the 18-second concept clock."""
import json
import runpy
import subprocess
from pathlib import Path

tools = Path(__file__).resolve().parent
r1 = runpy.run_path(str(tools / "Build-TrailerR1Bindings.py"))
read = r1["read_json"]
work = Path("Marketing/Working/CinematicConcept")
work.mkdir(exist_ok=True, parents=True)
plan = read(tools / "CinematicConceptManifest.json")
sources = {s["sourceKey"]: s for shot in read("Marketing/Working/Trailer04/EditBindings.json")
           for s in shot["inputs"]}
receipts = []
for shot in plan["shots"]:
    if shot["type"] != "existing_gameplay":
        continue
    binding = shot["binding"]
    source = sources[binding["sourceKey"]]
    r1["verify_sources"]([{"inputs": [source]}])
    receipt = read(source["captureManifest"])
    if (receipt["audioSha256"] != source["audioSha256"] or source["takeId"] != binding["takeId"]
            or (source["path"], source["pcmPath"]) != (binding["media"], binding["pcm"])):
        raise ValueError("Binding changed for " + shot["id"])
    a, b = binding["candidateSourceFrames"]
    grid = r1["packet_grid"]("ffprobe", source["path"])
    if not source["sourceInFrame"] <= a < b <= source["sourceOutFrameExclusive"]:
        raise ValueError("Trim exceeds accepted interval")
    if grid[a:b] != source["boundPtsUs"][a-source["sourceInFrame"]:b-source["sourceInFrame"]]:
        raise ValueError("Decoded packet timeline differs from approved grid")
    event = shot["event"]["sourceFrame"]
    master = shot["first"] + event-a
    cue, = [c for c in receipt["localEventFrames"] if c["frame"] == event]
    if master != shot["event"]["masterFrame"]:
        raise ValueError("Event outside planned master frame")
    start = source["audioInSample"] + round(.048*(grid[a]-source["inPtsUs"]))
    end = source["audioOutSampleExclusive"] + round(.048*(grid[b]-source["outPtsUsExclusive"]))
    result = dict(shot=shot["id"], take=source["takeId"], media=source["path"], pcm=source["pcmPath"],
                  sha256=source["sha256"], audioSha256=source["audioSha256"], frames=[a,b],
                  ptsUs=grid[a:b+1], pcmSamples=[start,end], event=cue, masterEvent=master)
    if shot["id"] == "P05":
        residual = round(cue["shiftedResidualMs"]*48)
        split = cue["audioSample"] - residual
        result["sourceVisualSample"] = split
        result["masterAudioSample"] = master*1600 + round(residual*(b-event)*1600/(end-split))
    receipts.append(result)
    frames = [event-5,event-1,event,event+5,event+15,event+25]
    select = "+".join(f"eq(n\\,{n})" for n in frames)
    subprocess.run(["ffmpeg","-hide_banner","-loglevel","error","-y","-i",source["path"],
                    "-vf",f"select={select},scale=640:360,tile=3x2","-frames:v","1",
                    str(work/(shot["id"]+"-event.jpg"))],check=True)
r1["write_json"](work/"gameplay-bindings.json",receipts)
