"""Measure the reopened motion stage and write local per-frame rig evidence."""

import json
from pathlib import Path

import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

ROOT = Path(__file__).resolve().parents[3]
WORK = ROOT / "Marketing/Blender/Working/Motion"
s = bpy.context.scene
assert Path(bpy.data.filepath).name == "TwinEdge-Gem-Motion.blend"
crystal = next(o for o in s.objects if o.name.startswith("UI_Gem_Blue"))
actors = []
for actor in "AB":
    rig = bpy.data.objects[actor + " CharacterArmature"]
    body = bpy.data.objects[actor + " Body"]

    def group(prefix):
        return [
            v.index
            for v in body.data.vertices
            if any(
                body.vertex_groups[g.group].name == prefix and g.weight > 0.75
                for g in v.groups
            )
        ]

    attachments = {
        o.parent_bone: o
        for o in s.objects
        if o.parent == rig and o.parent_type == "BONE"
    }
    assert (
        set(attachments) == {"Torso", "Hips"}
        and len(rig.pose.bones) == 32
        and body.find_armature() == rig
    )
    # Exclude the shoulder seam. Test triangles whose three vertices all
    # belong predominantly to the torso or to the same distal arm.
    strongest = [
        body.vertex_groups[max(v.groups, key=lambda g: g.weight).group].name
        for v in body.data.vertices
    ]
    regions = [
        {"Hips", "Torso", "Abdomen", "Body"},
        {"Fist.R", "LowerArm.R"},
        {"Fist.L", "LowerArm.L"},
    ]
    triangles = [
        [
            p.vertices[:]
            for p in body.data.polygons
            if all(strongest[i] in names for i in p.vertices)
        ]
        for names in regions
    ]
    actors.append(
        (
            actor,
            rig,
            body,
            [group("Foot.L"), group("Foot.R")],
            group("Fist.R"),
            attachments,
            triangles,
        )
    )
floor_obj = next(o for o in s.objects if o.name.startswith("JointSealLanding"))
rows = []
for f in range(240):
    s.frame_set(f)
    row = {"frame": f, "camera": s.camera.name, "visible": not crystal.hide_render}
    dg = bpy.context.evaluated_depsgraph_get()
    vertices = [crystal.matrix_world @ v.co for v in crystal.data.vertices]
    tree = BVHTree.FromPolygons(
        vertices, [p.vertices[:] for p in crystal.data.polygons]
    )
    for actor, rig, body, boots, hand, attachments, triangles in actors:
        obj = body.evaluated_get(dg)
        points = [obj.matrix_world @ v.co for v in obj.data.vertices]
        torso, right, left = [
            BVHTree.FromPolygons(points, faces) for faces in triangles
        ]
        assert not torso.overlap(right) and not torso.overlap(left), (
            actor,
            f,
            "forearm/torso",
        )
        feet = [min((points[i] for i in boot), key=lambda p: p.z) for boot in boots]
        # Test the actual landing surface below the boot, excluding the performer.
        floor = []
        for point in feet:
            inv = floor_obj.matrix_world.inverted()
            hit, loc, _, _ = floor_obj.ray_cast(
                inv @ (point + Vector((0, 0, 0.5))), Vector((0, 0, -1))
            )
            assert hit
            floor.append(point.z - (floor_obj.matrix_world @ loc).z)
        row[actor] = {
            "armatureWorld": [list(r) for r in rig.matrix_world],
            "soleClearance": floor,
            "feet": [
                list(rig.matrix_world @ rig.pose.bones["Foot." + side].head)
                for side in "LR"
            ],
            "height": max(p.z for p in points) - min(p.z for p in points),
            "handSurfaceGap": min(tree.find_nearest(points[i])[3] for i in hand),
            "accessoryToBone": [
                list(
                    (rig.matrix_world @ rig.pose.bones[b].matrix).inverted()
                    @ o.matrix_world.translation
                )
                for b, o in sorted(attachments.items())
            ],
            "boneMatrices": {
                b.name: [list(r) for r in b.matrix] for b in rig.pose.bones
            },
        }
        assert max(abs(x) for x in floor) < 0.001
    assert row["visible"] == (f < 191)
    rows.append(row)
for actor in "AB":
    for i in (0, 1):
        for field in ("accessoryToBone", "feet"):
            first = Vector(rows[0][actor][field][i])
            drift = max((Vector(row[actor][field][i]) - first).length for row in rows)
            print(actor, field, i, drift)
            assert drift < 0.001
assert rows[190]["A"]["handSurfaceGap"] < 0.015
assert rows[180]["A"]["handSurfaceGap"] > 0.03
print("contact", rows[190]["A"]["handSurfaceGap"])
(WORK / "rig-frames.json").write_text(json.dumps(rows, separators=(",", ":")))

scene_record = {
    "source": "Marketing/Blender/Scenes/TwinEdge-Gem-Cinematic.blend",
    "stage": "Marketing/Blender/Scenes/TwinEdge-Gem-Motion.blend",
    "type": "offline_staged",
    "fps": s.render.fps,
    "frames": [s.frame_start, s.frame_end],
    "renderEngine": s.render.engine,
    "samples": s.eevee.taa_render_samples,
    "view": s.view_settings.view_transform,
    "cuts": [],
    "actors": {},
    "lights": {},
}
for marker in sorted(s.timeline_markers, key=lambda marker: marker.frame):
    s.frame_set(marker.frame)
    cam = marker.camera
    scene_record["cuts"].append(
        {
            "frame": marker.frame,
            "camera": cam.name,
            "lensMm": cam.data.lens,
            "world": [list(r) for r in cam.matrix_world],
            "focusDistance": cam.data.dof.focus_distance,
            "dof": cam.data.dof.use_dof,
        }
    )
s.frame_set(0)
for actor, rig, body, boots, hand, attachments, triangles in actors:
    scene_record["actors"][actor] = {
        "rig": rig.name,
        "performance": rig.animation_data.action.name,
        "sourceAction": "CharacterArmature|CharacterArmature|Idle",
        "boneParents": {
            b.name: b.parent.name if b.parent else None for b in rig.data.bones
        },
        "mesh": body.name,
        "local": [list(r) for r in body.matrix_local],
        "materials": [m.name for m in body.data.materials],
        "attachments": {
            o.name: {
                "bone": b,
                "local": [list(r) for r in o.matrix_local],
                "material": o.data.materials[0].name,
            }
            for b, o in attachments.items()
        },
    }
for light in (o for o in s.objects if o.type == "LIGHT"):
    scene_record["lights"][light.name] = {
        "type": light.data.type,
        "initialEnergy": light.data.energy,
        "color": list(light.data.color),
        "world": [list(r) for r in light.matrix_world],
    }
(WORK / "stage-manifest.json").write_text(json.dumps(scene_record, indent=2))
