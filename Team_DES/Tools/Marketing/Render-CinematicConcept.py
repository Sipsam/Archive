"""Assemble the internally reviewed, frame-indexed concept takes and their PCM."""
import argparse
import hashlib
import json
import subprocess
import tempfile
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy.io import wavfile
from scipy.signal import resample

ROOT = Path(__file__).resolve().parents[2]
WORK = ROOT / "Marketing/Working/CinematicConcept"
FONT = ROOT / "Assets/Game/UI/Fonts/NotoSansKR-Regular.otf"
PNG_COLOR = ("format=gbrp,zscale=matrixin=gbr:primariesin=709:transferin=iec61966-2-1:"
             "rangein=full:matrix=709:transfer=709:primaries=709:range=limited:dither=ordered,format=yuv420p")
LIVE_COLOR = ("scale=1920:1080:flags=lanczos,zscale=transferin=iec61966-2-1:transfer=709:"
              "matrixin=709:matrix=709:primariesin=709:primaries=709:rangein=limited:range=limited")


def sha256(path):
    with Path(path).open("rb") as stream:
        return hashlib.file_digest(stream,"sha256").hexdigest()


def ff(args, log="error"):
    result = subprocess.run(["ffmpeg","-nostdin","-hide_banner","-v",log,"-y","-xerror",*map(str,args)],
                          capture_output=True)
    if result.returncode:
        raise RuntimeError(result.stderr.decode(errors="replace")[-3000:])
    return result


def load(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def title(plate, amount):
    img = Image.open(plate).convert("RGB")
    rgb = np.array(img,dtype=np.float32)/255
    # Keep the actual ridge legible behind the wordmark.
    rgb = rgb * np.array([.27,.29,.31]) + np.array([.035,.038,.042])
    img = Image.fromarray(np.uint8(np.clip(rgb,0,1)*255))
    layer = img.copy()
    draw = ImageDraw.Draw(layer)
    def lettering(content, size, y, tracking, fill):
        font = ImageFont.truetype(str(FONT),size)
        width = sum(font.getlength(c) for c in content) + tracking*(len(content)-1)
        x = (1920-width)/2
        for c in content:
            draw.text((x,y),c,font=font,fill=fill,anchor="ls")
            x += font.getlength(c)+tracking
    lettering("TWIN EDGE",136,538,14,(246,238,216))
    draw.rectangle((872,593,1048,595),fill=(192,154,89))
    lettering("\uc591\ub0a0\uc758\uac80",43,676,9,(235,224,201))
    return Image.blend(img,layer,amount)


def audio(path):
    raw = ff(["-i",path,"-ar",48000,"-ac",2,"-f","f32le","pipe:1"]).stdout
    return np.frombuffer(raw,dtype="<f4").reshape(-1,2)


def edges(x, first, last):
    x = x.copy()
    if first: x[:first] *= np.linspace(0,1,first)[:,None]
    if last: x[-last:] *= np.linspace(1,0,last)[:,None]
    return x


def clip(src, first, end, count):
    if not 0 <= first < end <= len(src):
        raise ValueError("PCM outside recorded interval")
    return resample(src[first:end],count,axis=0)


def render(decisions, output):
    plan = load(ROOT/"Tools/Marketing/CinematicConceptManifest.json")
    bound = {r["shot"]:r for r in load(WORK/"gameplay-bindings.json")}
    bound["P03"] = decisions["observation"]
    mix = np.zeros((plan["delivery"]["pcmSamplesPerChannel"],2),np.float32)
    tracks = ROOT/"Assets/Game/Audio/CourseClips"
    def layer(name, first, last, source_second, gain, attack, release):
        x = audio(tracks/name)
        begin = round(source_second*48000)
        n = (last-first)*1600
        mix[first*1600:last*1600] += edges(x[begin:begin+n],attack,release)*10**(gain/20)
    layer("MountainWind.ogg",0,153,1,-9,4800,7200)
    layer("SunsetWalk.ogg",81,300,3,-9,14400,60000)
    # Leave room for the pole contact, then carry that quieter motif into the altar.
    mix[199*1600:216*1600] *= np.linspace(1,.42,17*1600)[:,None]
    mix[216*1600:300*1600] *= .42
    layer("Cavern.ogg",240,312,1,-12,4800,1600)
    layer("DeterminedPursuit.ogg",390,540,6,-7,3200,32000)
    with tempfile.TemporaryDirectory(dir=WORK) as tmp:
        dest = Path(tmp)
        segments = []
        for shot in plan["shots"]:
            id = shot["id"]
            count = shot["durationFrames"]
            if id in bound:
                r = bound[id]
                if sha256(r["media"]) != r["sha256"].lower():
                    raise ValueError(id+" video hash changed")
                if sha256(r["pcm"]) != r["audioSha256"].lower():
                    raise ValueError(id+" PCM hash changed")
                a,b = r["frames"]
                if b-a != count: raise ValueError(id+" trim length changed")
                source = ["-i",r["media"]]
                crop = ("crop="+":".join(map(str,r["crop"]))+",") if r.get("crop") else ""
                video = f"trim=start_frame={a}:end_frame={b},setpts=N/(30*TB),"+crop+LIVE_COLOR
                x = audio(r["pcm"])
                start,end = r["pcmSamples"]
                if id == "P05":
                    n = (shot["event"]["masterFrame"]-shot["first"])*1600
                    split = r["sourceVisualSample"]
                    field = np.concatenate([clip(x,start,split,n),clip(x,split,end,count*1600-n)])
                else: field = clip(x,start,end,count*1600)
                mix[shot["first"]*1600:shot["last"]*1600] += edges(field,240,480)
                wavfile.write(WORK/(id+"-field.wav"),48000,field.astype(np.float32))
            else:
                folder = Path(decisions["frames"][id])
                if id == "P07":
                    for f in range(9):
                        title(folder/"0000.png",.22+.78*(1-(1-f/8)**2)).save(dest/f"title{f:04}.png")
                    source = ["-framerate","30","-i",dest/"title%04d.png"]
                    video = f"tpad=stop_mode=clone:stop={count-9},"+PNG_COLOR
                    title(folder/"0000.png",1).save(WORK/"title.png")
                else:
                    if len(list(folder.glob("*.png"))) != count: raise ValueError("Incomplete "+id)
                    source = ["-framerate","30","-i",folder/"%04d.png"]
                    video = PNG_COLOR
            segment = dest/(id+".mp4")
            ff([*source,"-vf",video,"-an","-frames:v",count,"-r",30,"-c:v","libx264","-preset","veryfast",
                "-crf",16,"-threads",3,"-filter_threads",2,"-colorspace","bt709","-color_trc","bt709",
                "-color_primaries","bt709","-color_range","tv",segment])
            segments.append(segment)
        wav = dest/"mix.wav"
        wavfile.write(wav,48000,mix)
        measure = ff(["-i",wav,"-af","ebur128=peak=true","-f","null","-"],"info").stderr.decode(errors="replace")
        import re
        summary = measure.rsplit("Summary:",1)[1]
        level = float(re.search(r"I:\s*([-\d.]+) LUFS",summary)[1])
        peak = float(re.search(r"Peak:\s*([-\d.]+) dBFS",summary)[1])
        gain = -16-level
        (dest/"list.txt").write_text("".join("file '"+s.name+"'\n" for s in segments))
        ff(["-f","concat","-safe",0,"-i",dest/"list.txt","-i",wav,"-map","0:v","-map","1:a","-c:v","copy",
            "-af",f"volume={gain}dB,alimiter=limit=0.85:level=false:latency=true",
            "-c:a","aac","-b:a","320k","-movflags","+faststart",output])
        (WORK/"mix-levels.json").write_text(json.dumps(dict(inputLufs=level,inputPeak=peak,gainDb=gain)))

if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--decisions",type=Path)
    parser.add_argument("--output",type=Path,default=ROOT/"Marketing/Output/TwinEdge-Cinematic-Concept-18s-1080p.mp4")
    args = parser.parse_args()
    if args.output.exists(): parser.error("Output already exists")
    if args.decisions:
        decisions = load(args.decisions)
    else:
        manifest = load(ROOT/"Tools/Marketing/CinematicConceptManifest.json")
        capture = manifest["offlineCapture"]
        decisions = dict(frames={job["id"]: str(ROOT/capture["directory"]/job["name"])
                                 for job in capture["jobs"]}, observation=manifest["observationBinding"])
    render(decisions,args.output)
