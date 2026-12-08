"""Shoot B's decision after the first pickup from the carried-item reverse."""

from pathlib import Path
import math

import bpy
from mathutils import Quaternion, Vector

scenes = Path(__file__).resolve().parents[3] / "Marketing/Blender/Scenes"
assert Path(bpy.data.filepath) == scenes / "TwinEdge-Production-owner03.blend"
s = bpy.context.scene
s.frame_set(235)
rig = bpy.data.objects["B CharacterArmature"]
cam = s.camera
origin = cam.location.copy()
eye = rig.matrix_world @ rig.pose.bones["Head"].head
eye.z += 0.10
rig.animation_data_clear()
idle = next(a for a in bpy.data.actions if a.name.endswith("|Idle"))
rig.animation_data_create()
rig.animation_data.action = idle
rig.animation_data.action_slot = idle.slots[0]
poses = []
for frame in range(240, 380, 2):
    phase = 1 + ((frame - 240) * 0.77 + 33) % 99
    s.frame_set(int(phase), subframe=phase % 1)
    poses.append(
        (
            frame,
            {
                p.name: (p.matrix_basis.copy(), p.matrix.to_quaternion())
                for p in rig.pose.bones
            },
        )
    )
rig.animation_data.action = None


def ease(frame, start, end):
    t = max(0, min(1, (frame - start) / (end - start)))
    return t * t * (3 - 2 * t)


previous = {}
for f, pose in poses:
    for name, (basis, axes) in pose.items():
        bone = rig.pose.bones[name]
        loc, rot, scale = basis.decompose()
        if name in ("Head", "Torso"):
            head = name == "Head"
            delay = 0 if head else 11
            lift = ease(f, 262 + delay, 293 + delay)
            turn = ease(f, 284 + delay, 316 + delay) - 0.2 * ease(
                f, 330 + delay, 351 + delay
            )
            pitch = (12 - 20 * lift) if head else (4 - 8 * lift)
            yaw = (19 if head else 10) * turn
            rot = rot @ Quaternion(
                axes.inverted() @ Vector((0, 0, 1)), math.radians(yaw)
            )
            rot = rot @ Quaternion(
                axes.inverted() @ Vector((1, 0, 0)), math.radians(pitch)
            )
        if name in previous:
            rot.make_compatible(previous[name])
        previous[name] = rot.copy()
        bone.rotation_mode = "QUATERNION"
        bone.location, bone.rotation_quaternion, bone.scale = loc, rot, scale
        for channel in ("location", "rotation_quaternion", "scale"):
            bone.keyframe_insert(data_path=channel, frame=f)
cam.animation_data_clear()
cam.name = "B looks from the prize to A"
cam.data.lens = 49
for f, fraction in [(240, 0.27), (294, 0.32), (379, 0.40)]:
    cam.location = origin.lerp(eye, fraction) + Vector((0, 0, 0.08))
    aim = eye + Vector((0, 0, -0.01))
    cam.rotation_euler = (aim - cam.location).to_track_quat("-Z", "Y").to_euler()
    for channel in ("location", "rotation_euler"):
        cam.keyframe_insert(data_path=channel, frame=f)
s.frame_start, s.frame_end = 240, 379
s.frame_set(240)
bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(filepath=str(scenes / "TwinEdge-Production-Decision.blend"))
