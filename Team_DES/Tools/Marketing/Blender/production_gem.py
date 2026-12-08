"""Shoot the carried-gem reverse and the unlettered title plate on the R3 set.

Blender background invocation: open TwinEdge-Gem-Motion.blend and run this
script with -- owner|title block|animatic|final. Frame numbers are local.
"""

import math
import sys
import time
from pathlib import Path

import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[3]
shot, pass_name = sys.argv[sys.argv.index("--") + 1 :]
if shot not in ("owner", "title") or pass_name not in ("block", "animatic", "final"):
    raise ValueError((shot, pass_name))
sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
from carried_item import carried_item  # noqa: E402 (Blender script directory)

scene = bpy.context.scene
source = root / "Marketing/Blender/Scenes/TwinEdge-Gem-Motion.blend"
assert Path(bpy.data.filepath) == source
output = (
    root
    / "Marketing/Blender/Working/Production"
    / ("owner03" if shot == "owner" else "title")
    / pass_name
)
output.mkdir(parents=True, exist_ok=True)
for marker in list(scene.timeline_markers):
    scene.timeline_markers.remove(marker)

crystal = bpy.data.objects["UI_Gem_Blue"]
crystal.animation_data_clear()
crystal.hide_render = crystal.hide_viewport = False
# R3 baked actors use the FBX's -Y forward. Resolve player right from
# the rest shoulders, independently of the posing of the arms.
rig = bpy.data.objects["A CharacterArmature"]
bones = rig.data.bones
side = rig.matrix_world.to_3x3() @ (
    bones["Fist.R"].head_local - bones["Fist.L"].head_local
)
side.z = 0
side.normalize()
forward = Vector((0, 0, 1)).cross(side)
feet = bpy.data.objects["A blocking"].location.copy()
feet.z = 0
carrier = feet + side * 0.46 - forward * 0.24 + Vector((0, 0, 1.32))
center = Vector((0, 0, 1.175625))
first, end = (191, 239) if shot == "owner" else (0, 161)
scene.frame_set(first)
if shot == "owner":
    for obj in list(scene.objects):
        if "/ITEM_GEM_01 display/" in obj.get("unity_path", ""):
            obj.hide_render = True
    crystal = carried_item(root, crystal.data.materials[0])
    crystal.location = carrier
    # Render the unlit return opening dark while preserving chamber ambient bounce.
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
else:
    crystal.location = center
bpy.ops.object.camera_add()
cam = bpy.context.object
cam.name = "Carrier reverse" if shot == "owner" else "Title negative space"
scene.camera = cam
if shot == "title":
    for obj in scene.objects:
        if obj.type == "MESH" and (obj.find_armature() or obj.parent_type == "BONE"):
            obj.hide_render = True
cam.data.lens = 39 if shot == "owner" else 58
for frame, t in [(first, 0), (end, 1)]:
    if shot == "owner":
        cam.location = (
            carrier + 2.9 * side - 0.55 * forward + Vector((0, 0, 0.65 - 0.12 * t))
        )
        target = carrier.lerp(Vector((0.87, 0.48, 1.32)), 0.47 + 0.04 * t)
    else:
        cam.location = center + Vector((-0.25 + 0.11 * t, -1.08, 0.08))
        target = center + Vector((-0.22, 0, 0))
    cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
    for channel in ("location", "rotation_euler"):
        cam.keyframe_insert(data_path=channel, frame=frame)
    crystal.rotation_euler.z = math.radians(
        53 + (-38 if shot == "owner" else 38) * (frame - first) / 30
    )
    crystal.keyframe_insert(data_path="rotation_euler", frame=frame)
scene.frame_start, scene.frame_end = first, end
scene.frame_set(first)
scene.render.resolution_x, scene.render.resolution_y = 1920, 1080
scene.render.resolution_percentage = 100 if pass_name == "final" else 50
scene.eevee.taa_render_samples = 12 if pass_name == "final" else 3
scene.render.image_settings.file_format = "PNG" if pass_name == "final" else "JPEG"
scene.render.use_persistent_data = True
if pass_name == "final":
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(
        filepath=str(
            source.with_name(
                "TwinEdge-Production-"
                + ("owner03" if shot == "owner" else shot)
                + ".blend"
            )
        )
    )
frames = (
    [first, (first + end) // 2, end]
    if pass_name == "block"
    else range(first, end + 1, 2 if pass_name == "animatic" else 1)
)
for f in frames:
    ext = ".png" if pass_name == "final" else ".jpg"
    path = output / f"f{f:04}{ext}"
    if path.exists():
        continue
    scene.frame_set(f)
    scene.render.filepath = str(path.with_stem(path.stem + "-partial"))
    start = time.perf_counter()
    bpy.ops.render.render(write_still=True)
    Path(scene.render.filepath).replace(path)
    print("FRAME_SECONDS", shot, pass_name, f, time.perf_counter() - start, flush=True)
