"""Approach the altar from both sides with the supported production Walk."""

import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
from supported_walk import supported_walk  # noqa: E402 (Blender script directory)

root = Path(__file__).resolve().parents[3]
scene = bpy.context.scene
source = root / "Marketing/Blender/Scenes/TwinEdge-Gem-Motion.blend"
assert Path(bpy.data.filepath) == source
scene.frame_set(0)
# The real return opening looks into an unlit gallery behind the exported set.
# Keep the chamber bounce, and show darkness on camera rays through that opening.
world = scene.world.node_tree
ambient = world.nodes.get("Background")
dark = world.nodes.new("ShaderNodeBackground")
dark.inputs["Color"].default_value = (0.009, 0.014, 0.022, 1)
mix = world.nodes.new("ShaderNodeMixShader")
world.links.new(
    world.nodes.new("ShaderNodeLightPath").outputs["Is Camera Ray"], mix.inputs[0]
)
world.links.new(ambient.outputs[0], mix.inputs[1])
world.links.new(dark.outputs[0], mix.inputs[2])
world.links.new(mix.outputs[0], world.nodes.get("World Output").inputs["Surface"])
for marker in list(scene.timeline_markers):
    scene.timeline_markers.remove(marker)
floor = next(
    o for o in scene.objects if o.get("unity_path", "").endswith("JointSealLanding")
)
for slot, name in enumerate("AB"):
    mark = bpy.data.objects[name + " blocking"]
    yaw = mark.rotation_euler.z
    forward = Vector((math.sin(yaw), -math.cos(yaw), 0))
    destination = mark.location.copy()
    destination.z = 0
    # End before the pedestal; the close shot handles the final reach.
    base = destination - forward * (3.95 if slot == 0 else 4.10)
    supported_walk(scene, slot, name, base, forward, floor, root)
bpy.ops.object.camera_add()
cam = scene.camera = bpy.context.object
cam.name = "Converging on the altar"
cam.data.lens = 35
for f, pos, aim in [
    (41, (0.3, -8.1, 2.20), (0, 0, 0.98)),
    (100, (-0.35, -6.6, 1.90), (0, 0, 1.05)),
    (163, (-0.65, -4.80, 1.55), (0.02, 0, 1.1)),
]:
    cam.location = pos
    cam.rotation_euler = (
        (Vector(aim) - cam.location).to_track_quat("-Z", "Y").to_euler()
    )
    for channel in ("location", "rotation_euler"):
        cam.keyframe_insert(data_path=channel, frame=f)
scene.frame_start, scene.frame_end = 41, 163
scene.frame_set(41)
bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(
    filepath=str(source.with_name("TwinEdge-Production-Approach.blend"))
)
