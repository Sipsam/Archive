"""The first traveller reaches a waiting partner on the actual terrace."""

from pathlib import Path
import math
import bpy
from mathutils import Vector, Quaternion

root = Path(__file__).resolve().parents[3]
scenes = root / "Marketing/Blender/Scenes"
assert Path(bpy.data.filepath) == scenes / "TwinEdge-Production-Travellers.blend"
s = bpy.context.scene
s.frame_set(0)
a = bpy.data.objects["A blocking"]
b = bpy.data.objects["B blocking"]
rig = bpy.data.objects["B CharacterArmature"]
forward = Vector((math.sin(a.rotation_euler.z), -math.cos(a.rotation_euler.z), 0))
right = forward.cross(Vector((0, 0, 1)))
terrain = next(
    o
    for o in s.objects
    if o.get("unity_path", "").endswith("Mountain_ConnectedGeology")
)
rig.animation_data_clear()
b.animation_data_clear()
b.location = right * (-0.48) + forward * (-0.45)
b.rotation_euler.z = a.rotation_euler.z + math.radians(143)
rig.animation_data_create()
idle = next(ac for ac in bpy.data.actions if ac.name.endswith("|Idle"))
rig.animation_data.action = idle
rig.animation_data.action_slot = idle.slots[0]
sampled = []
for f in range(0, 181, 3):
    phase = (f * 0.70 + 17) % 100 + 1
    s.frame_set(int(phase), subframe=phase % 1)
    sampled.append(
        (
            f,
            {
                p.name: (p.matrix_basis.copy(), p.matrix.to_quaternion().copy())
                for p in rig.pose.bones
            },
        )
    )
rig.animation_data.action = None


def ease(frame, first, end):
    v = min(1, max(0, (frame - first) / (end - first)))
    return v * v * (3 - 2 * v)


for f, pose in sampled:
    for name, (basis, axes) in pose.items():
        p = rig.pose.bones[name]
        pos, q, scale = basis.decompose()
        if name in ("Head", "Torso"):
            lag = 0 if name == "Head" else 10
            turn = ease(f, 35 + lag, 66 + lag) - 0.68 * ease(f, 112 + lag, 151 + lag)
            q = q @ Quaternion(
                axes.inverted() @ Vector((0, 0, 1)),
                math.radians(17 if name == "Head" else 8) * turn,
            )
        p.rotation_mode = "QUATERNION"
        p.location, p.rotation_quaternion, p.scale = pos, q, scale
        for field in ("rotation_quaternion", "location", "scale"):
            p.keyframe_insert(data_path=field, frame=f)
s.frame_set(18)
body = bpy.data.objects["B Body"].evaluated_get(bpy.context.evaluated_depsgraph_get())
hit, ground, *_ = terrain.ray_cast(
    b.location + Vector((0, 0, 12)), Vector((0, 0, -1)), distance=24
)
assert hit
b.location.z += ground.z - min((body.matrix_world @ v.co).z for v in body.data.vertices)
cam = s.camera
cam.animation_data_clear()
cam.name = "B waits at the lip"
cam.data.lens = 42
for f, lateral in [(19, 3.9), (76, 3.6), (147, 3.25)]:
    s.frame_set(f)
    aim = b.location.lerp(a.location, 0.27) + Vector((0, 0, 1.08))
    cam.location = aim + right * lateral - forward * 4.3 + Vector((0, 0, 1.8))
    cam.rotation_euler = (aim - cam.location).to_track_quat("-Z", "Y").to_euler()
    for field in ("rotation_euler", "location"):
        cam.keyframe_insert(data_path=field, frame=f)
s.frame_start, s.frame_end = 19, 147
s.frame_set(19)
bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(filepath=str(scenes / "TwinEdge-Production-Trust.blend"))
