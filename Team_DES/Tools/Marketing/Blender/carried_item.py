"""Reconstruct the two renderers under the actual moving ITEM_GEM_01 root."""

import json
import bpy
from mathutils import Matrix, Vector
from gem_study import geometry


def carried_item(root, crystal_material):
    transfer = json.loads((root / "Marketing/Blender/Working/stage.json").read_text())
    surfaces = [r for r in transfer["surfaces"] if "/ITEM_GEM_01 display/" in r["path"]]
    assert len(surfaces) == 2
    before = set(bpy.data.objects)
    geometry({"origin": transfer["origin"], "surfaces": surfaces})
    meshes = set(bpy.data.objects) - before
    bpy.ops.object.empty_add()
    mount = bpy.context.object
    mount.name = "ITEM_GEM_01 carried display"
    for obj in meshes:
        # R2 vertices were baked relative to seal origin. Runtime Display is +1.45 m above it.
        obj.data.transform(Matrix.Translation(Vector((0, 0, -1.45))))
        if obj.get("unity_path", "").endswith("UI_Gem_Blue"):
            obj.data.materials[0] = crystal_material
        obj.parent = mount
    return mount
