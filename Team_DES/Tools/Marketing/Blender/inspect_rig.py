"""Run with Blender --background --factory-startup --python-exit-code 1 --python."""
import bpy
import json
import os
from pathlib import Path

root = Path(__file__).resolve().parents[3]
work = Path(os.environ.get("TWIN_EDGE_GEM_WORK", root / "Marketing/Blender/Working"))
work.mkdir(parents=True, exist_ok=True)
prefs = bpy.context.preferences.addons["cycles"].preferences
devices = {}
for backend in ("HIP", "CUDA", "OPTIX", "ONEAPI"):
    try:
        prefs.compute_device_type = backend
        prefs.refresh_devices()
        devices[backend] = [(d.name, d.type) for d in prefs.devices]
    except TypeError:
        devices[backend] = []
bpy.ops.wm.read_factory_settings(use_empty=True)
fbx = next(root.glob("Assets/**/CHAR_PLAYER_BASE_01.fbx"))
bpy.ops.import_scene.fbx(filepath=str(fbx))
rigs = {o.name: [b.name for b in o.data.bones] for o in bpy.context.scene.objects if o.type == "ARMATURE"}
actions = [a.name for a in bpy.data.actions]
arm = next(o for o in bpy.context.scene.objects if o.type == "ARMATURE")
samples = {}
for name in ("Idle", "PickUp"):
    action = next(a for a in bpy.data.actions if a.name.endswith("|" + name))
    arm.animation_data.action = action
    arm.animation_data.action_slot = action.slots[0]
    first, last = action.frame_range
    poses = []
    for phase in (0, .22, .5):
        bpy.context.scene.frame_set(round(first + (last-first)*phase))
        evaluated = arm.evaluated_get(bpy.context.evaluated_depsgraph_get())
        poses.append({bone: list(evaluated.matrix_world @ evaluated.pose.bones[bone].head)
                      for bone in ("Head", "Fist.L", "Foot.L", "Foot.R")})
    samples[name] = poses
    print(name, list(action.frame_range), arm.animation_data.action_slot.identifier, poses[1])
gem = next(root.glob("Assets/**/ITEM_GEM_01.glb"))
bpy.ops.import_scene.gltf(filepath=str(gem))
bpy.ops.export_scene.gltf(filepath=str(work / "io-probe.glb"), use_selection=True)
report = dict(version=bpy.app.version_string, cycles=devices,
              armatures=rigs, actions=actions, sampled_bones=samples, fbx=str(fbx), glb=str(gem))
(work / "environment.json").write_text(json.dumps(report, indent=2))
print(report)
