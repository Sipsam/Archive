"""Build the travelling two-shot on the camera-visible Peak_27 terrace."""

import json
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
from gem_study import axis, geometry  # noqa: E402 (Blender script directory)
from supported_walk import supported_walk  # noqa: E402 (Blender script directory)

root = Path(__file__).resolve().parents[3]
scene = bpy.context.scene
source = root / "Marketing/Blender/Scenes/TwinEdge-Gem-Motion.blend"
assert Path(bpy.data.filepath) == source
stage = json.loads(
    (root / "Marketing/Blender/Working/Production/ridge.json").read_text()
)
for marker in list(scene.timeline_markers):
    scene.timeline_markers.remove(marker)
for obj in list(scene.objects):
    if obj.type in ("LIGHT", "CAMERA") or (
        obj.type == "MESH" and not obj.find_armature() and obj.parent_type != "BONE"
    ):
        bpy.data.objects.remove(obj, do_unlink=True)
geometry(stage)
terrain = next(
    obj
    for obj in scene.objects
    if obj.get("unity_path", "").endswith("Mountain_ConnectedGeology")
)
forward = axis(stage["forward"]).normalized()
right = forward.cross(Vector((0, 0, 1)))
scene.frame_start, scene.frame_end = 0, 179

for slot, name in enumerate("AB"):
    base = right * (0.72 if slot == 0 else -0.72) - forward * (5 if slot == 0 else 5.7)
    supported_walk(scene, slot, name, base, forward, terrain, root)
scene.world.use_nodes = True
bg = scene.world.node_tree.nodes.get("Background")
bg.inputs[0].default_value = (0.37, 0.52, 0.69, 1)
bg.inputs[1].default_value = 0.65
bpy.ops.object.light_add(type="SUN")
sun = bpy.context.object
sun.rotation_euler = (
    (forward * 0.45 - right * 0.65 - Vector((0, 0, 1)))
    .to_track_quat("-Z", "Y")
    .to_euler()
)
sun.data.energy = 3.2
sun.data.color = (1, 0.87, 0.70)
sun.data.angle = math.radians(8)
bpy.ops.object.camera_add()
cam = scene.camera = bpy.context.object
cam.name = "Travel toward Peak_24"
cam.data.lens = 37
cam.data.clip_end = 240
for f, offset, aim_forward, height in [
    (0, 2.3, -3.9, 1.1),
    (75, 2.4, -3.35, 1.4),
    (179, 2.7, -2.55, 2.1),
]:
    scene.frame_set(f)
    a = bpy.data.objects["A blocking"].location.copy()
    b = bpy.data.objects["B blocking"].location.copy()
    mid = (a + b) * 0.5
    cam.location = (
        mid + right * offset - forward * (3.9 + f / 115) + Vector((0, 0, height))
    )
    target = mid + forward * (aim_forward + 3.9) + Vector((0, 0, 0.88))
    cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
    for channel in ("location", "rotation_euler"):
        cam.keyframe_insert(data_path=channel, frame=f)
scene.render.fps = 30
scene.frame_set(0)
scene.render.image_settings.file_format = "JPEG"
scene.render.use_persistent_data = True
bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(
    filepath=str(source.with_name("TwinEdge-Production-Travellers.blend"))
)
