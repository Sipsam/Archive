"""Stage the return pursuit on the exported ridge, keeping A's production carrier point."""

from pathlib import Path
import sys
import math
import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[3]
sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
from supported_walk import supported_walk  # noqa: E402 (Blender script directory)
from carried_item import carried_item  # noqa: E402 (Blender script directory)

scenes = root / "Marketing/Blender/Scenes"
assert Path(bpy.data.filepath) == scenes / "TwinEdge-Production-Travellers.blend"
s = bpy.context.scene
s.frame_set(0)
yaw = bpy.data.objects["A blocking"].rotation_euler.z
forward = Vector((math.sin(yaw), -math.cos(yaw), 0))
right = forward.cross(Vector((0, 0, 1)))
terrain = next(
    o
    for o in s.objects
    if o.get("unity_path", "").endswith("Mountain_ConnectedGeology")
)
for slot, name in enumerate("AB"):
    base = right * (0.65 if slot == 0 else -0.65) - forward * (
        9.4 if slot == 0 else 11.6
    )
    supported_walk(s, slot, name, base, forward, terrain, root, "Run")
with bpy.data.libraries.load(str(scenes / "TwinEdge-Gem-Motion.blend"), link=False) as (
    available,
    request,
):
    request.objects = ["UI_Gem_Blue"]
template = request.objects[0]
gem = carried_item(root, template.data.materials[0])
bpy.data.objects.remove(template, do_unlink=True)
cam = s.camera
cam.animation_data_clear()
cam.name = "B follows the carrier"
cam.data.lens = 43
for f in range(180):
    s.frame_set(f)
    a = bpy.data.objects["A blocking"].location.copy()
    b = bpy.data.objects["B blocking"].location.copy()
    a.z = 0
    # Unity carrier right is forward cross Unity down after axis conversion.
    gem.location = a + right * 0.46 - forward * 0.24 + Vector((0, 0, 1.32))
    gem.rotation_euler.z = math.radians(-f * 38 / 30)
    for channel in ("location", "rotation_euler"):
        gem.keyframe_insert(data_path=channel, frame=f)
    weight = min(1, max(0, (f - 12) / 90))
    mid = a.lerp(b, 0.08 + 0.32 * weight)
    cam.location = (
        mid
        + right * (2.8 + 0.6 * weight)
        - forward * (5.7 + 0.8 * weight)
        + Vector((0, 0, 2.3 + weight * 0.35))
    )
    cam.rotation_euler = (
        (mid + Vector((0, 0, 1.01)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    )
    for channel in ("location", "rotation_euler"):
        cam.keyframe_insert(data_path=channel, frame=f)
s.frame_start, s.frame_end = 9, 158
s.frame_set(9)
bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(filepath=str(scenes / "TwinEdge-Production-Pursuit.blend"))
