"""Block a production Walk on measured support, with a delayed partner and Idle settle."""

import math

import bpy
from mathutils import Vector


def supported_walk(scene, slot, name, base, forward, terrain, root, action_name="Walk"):
    rig = bpy.data.objects[name + " CharacterArmature"]
    mark = bpy.data.objects[name + " blocking"]
    body = bpy.data.objects[name + " Body"]
    rig.animation_data_clear()
    mark.animation_data_clear()
    for bone in rig.pose.bones:
        for constraint in list(bone.constraints):
            bone.constraints.remove(constraint)
    action = next(
        (a for a in bpy.data.actions if a.name.endswith("|" + action_name)), None
    )
    if not action:
        # Only used Actions survive R3 save. Import the production Action once.
        before = set(bpy.data.objects)
        bpy.ops.import_scene.fbx(
            filepath=str(next(root.glob("Assets/**/CHAR_PLAYER_BASE_01.fbx")))
        )
        action = next(a for a in bpy.data.actions if a.name.endswith("|" + action_name))
        for obj in set(bpy.data.objects) - before:
            bpy.data.objects.remove(obj, do_unlink=True)
    rig.animation_data_create()
    track = rig.animation_data.nla_tracks.new()
    strip = track.strips.new("Measured stride", 0, action)
    strip.use_animated_time = True
    lo, hi = action.frame_range
    strip.frame_end = 180
    idle = next((a for a in bpy.data.actions if a.name.endswith("|Idle")), None)
    if idle is None:
        before = set(bpy.data.objects)
        bpy.ops.import_scene.fbx(
            filepath=str(next(root.glob("Assets/**/CHAR_PLAYER_BASE_01.fbx")))
        )
        idle = next(a for a in bpy.data.actions if a.name.endswith("|Idle"))
        for obj in set(bpy.data.objects) - before:
            bpy.data.objects.remove(obj, do_unlink=True)
    rest = rig.animation_data.nla_tracks.new().strips.new("Wait, walk, settle", 0, idle)
    rest.repeat = 3
    rest.use_animated_influence = True
    start, stop = (4, 135) if slot == 0 else (24, 165)
    for f, w in [
        (0, 1),
        (start, 1),
        (start + 10, 0),
        (stop - 12, 0),
        (stop, 1),
        (179, 1),
    ]:
        rest.influence = w
        rest.keyframe_insert(data_path="influence", frame=f)
    yaw = math.atan2(forward.x, -forward.y)
    mark.rotation_euler.z = yaw
    last_feet = {}
    travel = 0
    for f in range(180):
        # B waits for A before following. Both decelerate on the terrace.
        start = 4 if slot == 0 else 24
        stop = 135 if slot == 0 else 165
        t = max(0, min(stop - start, f - start))

        def eased_time(t):
            return t * t / 16 if t < 8 else t - 4

        elapsed = eased_time(t) - eased_time(max(0, t - (stop - start - 8)))
        phase = (elapsed * 0.8 + slot * 8) % (hi - lo)
        strip.strip_time = lo + phase
        strip.keyframe_insert(data_path="strip_time", frame=f)
        scene.frame_set(f)
        # Pin the stance foot along the travel axis across consecutive poses.
        mark.location = base
        bpy.context.view_layer.update()
        feet = {
            k: rig.matrix_world @ rig.pose.bones["Foot." + k].tail for k in ("L", "R")
        }
        stance = min(feet, key=lambda k: feet[k].z)
        if last_feet and f > start and f <= stop:
            travel += (last_feet[stance] - feet[stance]).dot(forward)
        last_feet = feet
        mark.location = base + forward * travel
        hit, point, normal, _ = terrain.ray_cast(
            mark.location + Vector((0, 0, 12)), Vector((0, 0, -1)), distance=24
        )
        if not hit or normal.z < 0.85:
            raise RuntimeError(f"Terrace support failed {name} {f} {mark.location}")
        bpy.context.view_layer.update()
        mesh = body.evaluated_get(bpy.context.evaluated_depsgraph_get())
        mark.location.z += point.z - min(
            (mesh.matrix_world @ v.co).z for v in mesh.data.vertices
        )
        mark.keyframe_insert(data_path="location", frame=f)
    print("MEASURED_TRAVEL", name, travel, flush=True)
    assert travel > 0.25, "Production Walk did not advance the stance foot"
    return travel
