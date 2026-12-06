"""Sample the source FBX at 24 fps, the import rate used by the R3 stage."""

from pathlib import Path
import json

import bpy

root = Path(__file__).resolve().parents[3]
work = root / "Marketing/Blender/Working/Motion"
work.mkdir(parents=True, exist_ok=True)
fbx = next(root.glob("Assets/**/CHAR_PLAYER_BASE_01.fbx"))
bpy.ops.wm.read_factory_settings(use_empty=True)
s = bpy.context.scene
s.render.fps = 24
bpy.ops.import_scene.fbx(filepath=str(fbx))
rig = next(o for o in s.objects if o.type == "ARMATURE")
report = {}
for action in bpy.data.actions:
    rig.animation_data.action = action
    rig.animation_data.action_slot = action.slots[0]
    lo, hi = action.frame_range
    initial = {}
    moving = set()
    path = []
    for frame in range(round(lo), round(hi) + 1):
        s.frame_set(frame)
        for bone in rig.pose.bones:
            matrix = rig.matrix_world @ bone.matrix
            if bone.name not in initial:
                initial[bone.name] = matrix.copy()
            base = initial[bone.name]
            if (
                base.translation - matrix.translation
            ).length > 0.001 or base.to_quaternion().rotation_difference(
                matrix.to_quaternion()
            ).angle > 0.002:
                moving.add(bone.name)
        path.append(
            {
                b: list(rig.matrix_world @ rig.pose.bones[b].head)
                for b in ("Bone", "Body", "Fist.R", "Fist.L", "Head")
            }
        )
    report[action.name.split("|")[-1]] = {
        "frames": [lo, hi],
        "seconds": (hi - lo) / 24,
        "movingWorldBones": sorted(moving),
        "sourceTrajectory": path,
    }
(work / "source-actions.json").write_text(json.dumps(report))
for name in ("Idle", "PickUp", "Walk", "Run"):
    print(
        name,
        report[name]["frames"],
        report[name]["seconds"],
        len(report[name]["movingWorldBones"]),
    )
