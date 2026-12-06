"""Render the saved mountain and chamber shots in one process per pass."""

import bpy
import sys
import time
from pathlib import Path

root = Path(__file__).resolve().parents[3]
s = bpy.context.scene
scenes = {
    "TwinEdge-Production-Travellers.blend": "travellers",
    "TwinEdge-Production-Approach.blend": "approach",
    "TwinEdge-Production-Pursuit.blend": "pursuit",
    "TwinEdge-Production-Trust.blend": "trust",
    "TwinEdge-Production-Decision.blend": "decision",
}
source = Path(bpy.data.filepath)
assert source.parent == root / "Marketing/Blender/Scenes"
shot = {filename.casefold(): name for filename, name in scenes.items()}[
    source.name.casefold()
]
first, end = s.frame_start, s.frame_end
mode = sys.argv[-1]
frames = {
    "block": [first, (first + end) // 2, end],
    "animatic": range(first, end + 1, 2),
    "final": range(first, end + 1),
}[mode]
work = root / "Marketing/Blender/Working/Production" / shot / mode
work.mkdir(parents=True, exist_ok=True)
s.render.resolution_x, s.render.resolution_y = 1920, 1080
s.render.resolution_percentage = 100 if mode == "final" else 50
s.eevee.taa_render_samples = 8 if mode == "final" else 3
s.render.image_settings.file_format = "PNG" if mode == "final" else "JPEG"
for frame in frames:
    path = work / (f"f{frame:04}" + (".png" if mode == "final" else ".jpg"))
    if path.exists():
        continue
    s.frame_set(frame)
    s.render.filepath = str(path.with_stem(path.stem + "-partial"))
    start = time.perf_counter()
    bpy.ops.render.render(write_still=True)
    Path(s.render.filepath).replace(path)
    print("FRAME_SECONDS", mode, frame, time.perf_counter() - start, flush=True)
