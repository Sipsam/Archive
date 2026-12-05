"""Verify a decoded concept master and write internal frame review sheets."""
import argparse
import hashlib
import json
import re
import subprocess
from fractions import Fraction
from pathlib import Path

from PIL import Image, ImageDraw


def probe(args, src):
    return json.loads(subprocess.check_output(["ffprobe","-v","error",*args,"-of","json",str(src)]))


def sheet(src, rows, dst, columns=3):
    frames = [i for i,_ in rows]
    sel = "+".join(f"eq(n\\,{i})" for i in frames)
    raw = subprocess.check_output(["ffmpeg","-v","error","-threads","2","-i",str(src),"-vf",
         f"select={sel},scale=512:288","-fps_mode","passthrough","-an","-pix_fmt","rgb24","-threads","1","-f","rawvideo","-"])
    stride = 512*288*3
    assert len(raw) == len(rows)*stride
    img = Image.new("RGB",(512*columns,314*((len(rows)+columns-1)//columns)),(25,28,32))
    draw = ImageDraw.Draw(img)
    for index,(frame,label) in enumerate(rows):
        x,y=index%columns*512,index//columns*314
        img.paste(Image.frombytes("RGB",(512,288),raw[index*stride:(index+1)*stride]),(x,y))
        draw.text((x+9,y+293),f"{label}   f{frame}",fill=(243,235,212))
    img.save(dst,quality=94)


def validate(src, work):
    streams = probe(["-show_streams"],src)["streams"]
    video,audio = streams
    assert (video["width"],video["height"],video["codec_name"],video["pix_fmt"],video["color_space"],
            video["color_transfer"],video["color_primaries"],video["color_range"]) == (1920,1080,"h264","yuv420p","bt709","bt709","bt709","tv")
    frames = probe(["-select_streams","v","-show_frames","-show_entries","frame=best_effort_timestamp"],src)["frames"]
    assert len(frames)==540 and all(int(f["best_effort_timestamp"])*Fraction(video["time_base"])==Fraction(i,30) for i,f in enumerate(frames))
    assert float(video["duration"])==18 and (audio["codec_name"],audio["channels"],audio["sample_rate"],audio["duration_ts"])==("aac",2,"48000",864000)
    samples = sum(row["nb_samples"] for row in probe(["-select_streams","a","-show_frames","-show_entries","frame=nb_samples"],src)["frames"])
    assert samples == 864000, samples
    p = subprocess.run(["ffmpeg","-nostdin","-hide_banner","-xerror","-i",str(src),"-vf","blackframe=amount=98:threshold=20",
           "-af","ebur128=peak=true","-f","null","-"],capture_output=True,check=True)
    log = p.stderr.decode(errors="replace")
    assert "pblack:" not in log
    summary = log.rsplit("Summary:",1)[1]
    loudness = float(re.search(r"I:\s*([-\d.]+) LUFS",summary)[1])
    peak = float(re.search(r"Peak:\s*([-\d.]+) dBFS",summary)[1])
    assert -17 <= loudness <= -15 and peak <= -1, (loudness,peak)
    with src.open("rb") as f: digest = hashlib.file_digest(f,"sha256").hexdigest()
    result = dict(file=str(src),sha256=digest,frames=len(frames),samples=samples,
                  seconds=18, grid="all PTS = frame / 30",lufsI=loudness,decodedPeakDbtp=peak,blackFrames=0)
    (work/"master-validation.json").write_text(json.dumps(result,indent=2))
    sheet(src,list(zip([50,118,203,276,338,422,500],["P01  Reveal","P02  Travelers","P03  Pole","P04  Altar",
             "P05  First pickup","P06  Rivals","P07  Title"])),work/"seven-shots.jpg")
    sheet(src,[(316,"Before"),(318,"First ownership"),(329,"Return")],work/"pickup.jpg")
    print(json.dumps(result))

if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("master",type=Path)
    parser.add_argument("review",type=Path)
    args = parser.parse_args()
    validate(args.master,args.review)
