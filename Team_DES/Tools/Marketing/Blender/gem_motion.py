"""Create the internal staged pickup from the saved D02 set; render from its own file."""

import math
import sys
from pathlib import Path

import bpy
from mathutils import Matrix, Quaternion, Vector

ROOT = Path(__file__).resolve().parents[3]
SCENES = ROOT / "Marketing/Blender/Scenes"
WORK = ROOT / "Marketing/Blender/Working/Motion"
WORK.mkdir(exist_ok=True)
SOURCE = SCENES / "TwinEdge-Gem-Cinematic.blend"
DEST = SCENES / "TwinEdge-Gem-Motion.blend"
FBX = next(ROOT.glob("Assets/**/CHAR_PLAYER_BASE_01.fbx"))
s = bpy.context.scene
V = Vector
rad = math.radians
GEM = V((0, 0, 1.715625 - 0.54))
CONTACT = 191
PICKS = [24, 73, 126, 161, 189, 228]
# Master time is zero based. Camera positions and aim points are in metres.
SHOTS = [
    (0, (-0.26, -1.35, 1.69), (0.023, 0, 1.16), 66),
    (45, (-1.14, -2.23, 1.73), (0.04, 0.10, 1.22), 42),
    (90, (-0.42, -2.05, 1.35), (-0.30, -0.07, 1.07), 52),
    (135, (-0.60, -1.65, 1.49), (0.78, 0.42, 1.39), 69),
    (180, (0.16, -1.42, 1.42), (-0.10, -0.05, 1.10), 62),
    (210, (-0.12, -2.88, 1.84), (0.10, 0.13, 1.17), 43),
]


def ramp(f, a, b):
    t = min(1, max(0, (f - a) / (b - a)))
    return t * t * (3 - 2 * t)


def key(obj, field, f):
    obj.keyframe_insert(data_path=field, frame=f)


def angles(f, actor):
    if actor == "A":
        look = ramp(f, 48, 76)
        reach = ramp(f, 78, 146)
        turn = ramp(f, 193, 227)
        return (
            4 + 5 * look - 12 * turn,
            8 * reach + 9 * turn,
            6 * look - 9 * turn,
            5 * reach + 23 * turn,
        )
    notice = ramp(f, 137, 152)
    settle = ramp(f, 150, 176)
    hold = ramp(f, 187, 211)
    return (
        3 - 7 * notice,
        -3 * settle - 4 * hold,
        5 - 13 * notice,
        -22 * notice + 5 * settle,
    )


def perform(rig, idle, actor):
    # Sample the original action at its import rate, then layer rotations in
    # character space. Parent rotations propagate through the production hierarchy.
    rig.animation_data.action = idle
    rig.animation_data.action_slot = idle.slots[0]
    start, end = idle.frame_range
    sampled = []
    for f in range(0, 241, 3):
        phase = (
            f * 24 / 30 * (0.72 if actor == "A" else 0.89) + (0 if actor == "A" else 17)
        ) % (end - start)
        at = start + phase
        s.frame_set(int(at), subframe=at - int(at))
        sampled.append(
            (
                f,
                {
                    b.name: (b.matrix_basis.copy(), b.matrix.to_quaternion())
                    for b in rig.pose.bones
                },
            )
        )
    rig.animation_data.action = None
    previous = {}
    for f, pose in sampled:
        lean, twist, nod, gaze = angles(f, actor)
        for b in rig.pose.bones:
            basis, axes = pose[b.name]
            loc, rot, scale = basis.decompose()
            pitch, yaw = {
                "Abdomen": (lean * 0.55, twist * 0.4),
                "Torso": (lean * 0.45, twist * 0.6),
                "Head": (nod, gaze),
            }.get(b.name, (0, 0))
            # Rotate in the performer's local axes before applying the stage mark.
            forward_pitch = Quaternion(axes.inverted() @ V((1, 0, 0)), rad(pitch))
            head_turn = Quaternion(axes.inverted() @ V((0, 0, 1)), rad(yaw))
            rot = rot @ head_turn @ forward_pitch
            if b.name in previous:
                rot.make_compatible(previous[b.name])
            previous[b.name] = rot.copy()
            b.rotation_mode = "QUATERNION"
            b.location, b.rotation_quaternion, b.scale = loc, rot, scale
            for field in ("location", "rotation_quaternion", "scale"):
                key(b, field, f)
    rig.animation_data.action.name = actor + " - staged performance from Idle"


def actor(slot, static, idle_geometry):
    name = "AB"[slot]
    previous = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=str(FBX), anim_offset=1)
    imported = set(bpy.data.objects) - previous
    rig = next(o for o in imported if o.type == "ARMATURE")
    body = next(o for o in imported if o.type == "MESH")
    assert len(rig.pose.bones) == 32 and body.find_armature() == rig
    weights = [sum(g.weight for g in v.groups) for v in body.data.vertices]
    print(
        "Skin coverage",
        len(weights),
        min(weights),
        max(weights),
        sum(w == 0 for w in weights),
    )
    assert min(weights) > 0
    rig.name, body.name = name + " CharacterArmature", name + " Body"
    materials = {m.name.split("_")[-1]: m for m in static[0].data.materials}
    for i, m in enumerate(body.data.materials):
        body.data.materials[i] = materials[m.name.split(".")[0]]
    idle = next(a for a in bpy.data.actions if a.name.endswith("|Idle"))
    # Reproduce B's Unity sampled accessory alignment before moving the actor.
    root = V((1.16, 0.72, 0.01065))
    original_yaw = math.atan2(-1.16, 0.72)
    yaw = rad(101 if slot == 0 else -65)
    bpy.ops.object.empty_add()
    mark = bpy.context.object
    mark.name = name + " blocking"
    mark.scale = (0.539634,) * 3
    mark.location = root
    mark.rotation_euler.z = original_yaw
    rig.parent = mark
    perform(rig, idle, name)
    s.frame_set(0)
    for item, source, bone in zip(static[1:3], idle_geometry, ("Torso", "Hips")):
        item.data = source.copy()
        item.data.materials[0] = static[3 if bone == "Torso" else 4]
        item.parent, item.parent_type, item.parent_bone = rig, "BONE", bone
        bpy.context.view_layer.update()
        item.matrix_world = Matrix.Identity(4)
    bpy.data.objects.remove(static[0], do_unlink=True)
    mark.location = (-0.56, -0.245, 0) if slot == 0 else (0.87, 0.48, 0)
    mark.rotation_euler.z = yaw
    bpy.context.view_layer.update()
    evaluated = body.evaluated_get(bpy.context.evaluated_depsgraph_get())
    bottom = min((evaluated.matrix_world @ v.co).z for v in evaluated.data.vertices)
    mark.location.z -= bottom
    bpy.context.view_layer.update()
    return rig


def reach(rig):
    bpy.ops.object.empty_add()
    target = bpy.context.object
    target.name = "A wrist blocking"
    b = rig.pose.bones["LowerArm.R"]
    ik = b.constraints.new("IK")
    ik.target, ik.chain_count, ik.use_stretch = target, 2, False
    fist = rig.pose.bones["Fist.R"]
    bpy.ops.object.empty_add(location=GEM)
    aim = bpy.context.object
    aim.name = "Crystal contact"
    track = fist.constraints.new("DAMPED_TRACK")
    track.target, track.track_axis = aim, "TRACK_Y"
    for f, pt, w in [
        (0, (-0.44, -0.50, 0.55), 0),
        (86, (-0.44, -0.50, 0.55), 0),
        (113, (-0.285, -0.45, 0.88), 0.72),
        (136, (-0.212, -0.222, 1.034), 1),
        (166, (-0.201, -0.215, 1.050), 1),
        (182, (-0.186, -0.20, 1.064), 1),
        (190, (-0.157, -0.177, 1.083), 1),
        (196, (-0.16, -0.18, 1.083), 1),
        (218, (-0.31, -0.20, 1.06), 1),
        (239, (-0.38, -0.21, 1.02), 0.93),
    ]:
        target.location = pt
        key(target, "location", f)
        for c in (ik, track):
            c.influence = w
            key(c, "influence", f)


def build():
    assert Path(bpy.data.filepath) == SOURCE
    s.render.fps = 24  # FBX importer converts source key times to scene fps.
    actors = []
    for slot in (0, 1):
        objects = sorted(
            (o for o in s.objects if o.get("actor_slot") == slot), key=lambda o: o.name
        )
        actors.append(
            objects + [objects[1].data.materials[0], objects[2].data.materials[0]]
        )
    accessories = [o.data.copy() for o in actors[1][1:3]]
    a = actor(0, actors[0], accessories)
    actor(1, actors[1], accessories)
    reach(a)
    crystal = next(o for o in s.objects if o.name.startswith("UI_Gem_Blue"))
    for o in s.objects:
        if "FIX_GEM_ALTAR_01" in o.get("unity_path", ""):
            o.location.z -= 0.54
            for mat in o.data.materials:
                bs = mat.node_tree.nodes["Principled BSDF"].inputs
                bs["Base Color"].default_value = (0.092, 0.068, 0.039, 1)
                bs["Roughness"].default_value = 0.53
                bs["Metallic"].default_value = 0.32
                bs["Emission Strength"].default_value = 0
    # Rotate about crystal centre. Baked Unity mesh vertices are stage-relative.
    center = V((0, 0, 1.715625))
    crystal.data.transform(Matrix.Translation(-center))
    crystal.location = GEM
    mat = crystal.data.materials[0]
    bs = mat.node_tree.nodes["Principled BSDF"]
    facets = mat.node_tree.nodes.new("ShaderNodeLayerWeight")
    tones = mat.node_tree.nodes.new("ShaderNodeValToRGB")
    tones.color_ramp.elements[0].color = (0.006, 0.076, 0.26, 1)
    tones.color_ramp.elements[1].color = (0.024, 0.42, 0.67, 1)
    mat.node_tree.links.new(facets.outputs["Facing"], tones.inputs[0])
    mat.node_tree.links.new(tones.outputs[0], bs.inputs["Base Color"])
    bs.inputs["Metallic"].default_value = 0.35
    bs.inputs["Coat Weight"].default_value = 0.36
    bs.inputs["Emission Strength"].default_value = 0.26
    for f, deg in ((0, -18), (190, 53)):
        crystal.rotation_euler.z = rad(deg)
        key(crystal, "rotation_euler", f)
    for f, hidden in ((0, False), (CONTACT, True)):
        crystal.hide_render = hidden
        key(crystal, "hide_render", f)
        crystal.hide_viewport = hidden
        key(crystal, "hide_viewport", f)
    spill = bpy.data.objects["Blue spill"]
    spill.location = GEM + V((-0.10, -0.20, 0.05))
    receivers = bpy.data.collections.new("Chamber spill receivers")
    for obj in s.objects:
        if obj.type == "MESH" and obj != crystal:
            receivers.objects.link(obj)
    spill.light_linking.receiver_collection = receivers
    for name, position, aim, color, power, size in [
        (
            "Amber edge",
            (-1.6, 0.64, 2.20),
            (-0.48, -0.18, 1.25),
            (1, 0.49, 0.24),
            92,
            0.85,
        ),
        (
            "Soft face return",
            (0.22, -2.31, 2.26),
            (0.68, 0.16, 1.26),
            (0.77, 0.86, 1),
            75,
            1.18,
        ),
    ]:
        bpy.ops.object.light_add(type="AREA", location=position)
        light = bpy.context.object
        light.name = name
        light.rotation_euler = (
            (V(aim) - light.location).to_track_quat("-Z", "Y").to_euler()
        )
        light.data.color, light.data.energy, light.data.size = color, power, size
    for f, power in ((0, 8), (188, 8), (191, 12), (198, 1), (212, 0.4)):
        spill.data.energy = power
        key(spill.data, "energy", f)
    for light, factor in (
        ("Chamber key", 0.55),
        ("Warm rim", 0.7),
        ("Rear gallery", 1.5),
        ("Vault grazing light", 1.4),
    ):
        bpy.data.lights[light].energy *= factor
    s.world.node_tree.nodes["Background"].inputs[1].default_value = 0.18
    for i, (f, pos, aim, lens) in enumerate(SHOTS, 1):
        bpy.ops.object.camera_add(location=pos)
        cam = bpy.context.object
        cam.name = f"G{i:02d}"
        cam.data.lens = lens
        cam.data.clip_end = 200
        cam.rotation_euler = (V(aim) - cam.location).to_track_quat("-Z", "Y").to_euler()
        cam.data.dof.focus_distance = (V(aim) - cam.location).length
        cam.data.dof.use_dof = i == 1
        cam.data.dof.aperture_fstop = 5.6
        if i == 1:
            key(cam, "location", 0)
            cam.location += (V(aim) - cam.location).normalized() * 0.065
            key(cam, "location", 44)
            s.camera = cam
        if i == 2:
            # Clear the near helmet as A begins to lean into the two-shot.
            for field in ("location", "rotation_euler"):
                key(cam, field, f)
            cam.location.x = -0.73
            cam.rotation_euler = (
                (V(aim) - cam.location).to_track_quat("-Z", "Y").to_euler()
            )
            for field in ("location", "rotation_euler"):
                key(cam, field, 83)
        s.timeline_markers.new(cam.name, frame=f).camera = cam
    s.frame_start, s.frame_end, s.render.fps = 0, 239, 30
    s.render.engine = "BLENDER_EEVEE_NEXT"
    s.eevee.taa_render_samples = 12
    s.render.use_persistent_data = True
    s.frame_set(0)
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=str(DEST))


def render(mode, shot=None):
    assert Path(bpy.data.filepath) == DEST
    folder = WORK / mode
    folder.mkdir(exist_ok=True)
    s.render.image_settings.file_format = "JPEG"
    s.render.image_settings.quality = 96
    s.render.filepath = str(folder / "f")
    if mode == "animatic":
        s.render.resolution_percentage = 50
        s.eevee.taa_render_samples = 3
        s.frame_step = 2
    elif mode in ("cycles", "sample720", "plates"):
        s.render.resolution_x, s.render.resolution_y = 1280, 720
        if mode == "cycles":
            s.render.engine = "CYCLES"
            s.cycles.samples = 12
            s.cycles.use_denoising = True
        for f in PICKS if mode != "sample720" else [122, 123, 124]:
            s.frame_set(f)
            s.render.filepath = str(folder / f"f{f:04}.jpg")
            bpy.ops.render.render(write_still=True)
        return
    elif mode != "review":
        raise ValueError(mode)
    if shot:
        starts = {f"G{i:02d}": cut[0] for i, cut in enumerate(SHOTS, 1)}
        start = starts[shot]
        s.frame_end = next((f - 1 for f in starts.values() if f > start), 239)
        s.frame_start = start + (-start % s.frame_step)
    bpy.ops.render.render(animation=True)


arguments = sys.argv[sys.argv.index("--") + 1 :]
if arguments == ["build"]:
    build()
else:
    render(*arguments)
