"""Build the matched still from Unity's stage receipt, or render a saved .blend."""
import argparse
import json
import math
import os
from pathlib import Path
import sys
import time

import bpy
from mathutils import Matrix, Vector

ROOT = Path(__file__).resolve().parents[3]
WORK = Path(os.environ.get("TWIN_EDGE_GEM_WORK", ROOT / "Marketing/Blender/Working"))
BLEND = Path(os.environ.get("TWIN_EDGE_GEM_BLEND", ROOT / "Marketing/Blender/Scenes/TwinEdge-Gem-Cinematic.blend"))
OUTPUT = Path(os.environ.get("TWIN_EDGE_GEM_OUTPUT", ROOT / "Marketing/Output/CinematicEngineComparison"))


def axis(point):
    x, y, z = point
    return Vector((x, z, y))


def material(spec, gem):
    mat = bpy.data.materials.new(spec["name"])
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    link = mat.node_tree.links.new
    bs = nodes.get("Principled BSDF")
    rgba = (*spec["tint"], 1)
    bs.inputs["Base Color"].default_value = rgba
    bs.inputs["Roughness"].default_value = 1 - spec["smoothness"]
    bs.inputs["Metallic"].default_value = spec["metallic"]
    bs.inputs["Emission Color"].default_value = (*spec["emission"], 1)
    bs.inputs["Emission Strength"].default_value = 1
    if gem:
        bs.inputs["Emission Color"].default_value = (.008, .16, .65, 1)
        bs.inputs["Emission Strength"].default_value = .6
        bs.inputs["Roughness"].default_value = .23
    def tex(prop, space):
        path = spec["maps"].get(prop)
        if not path or not (ROOT / path).is_file():
            return None
        img = bpy.data.images.load(str(ROOT / path), check_existing=True)
        img.colorspace_settings.name = space
        n = nodes.new("ShaderNodeTexImage")
        n.image = img
        return n.outputs["Color"]
    base = tex("_BaseMap", "sRGB")
    ao = tex("_OcclusionMap", "Non-Color")
    normal = tex("_BumpMap", "Non-Color")
    emission = tex("_EmissionMap", "sRGB")
    if emission is not None:
        tint = nodes.new("ShaderNodeMixRGB")
        tint.blend_type = "MULTIPLY"
        tint.inputs[0].default_value = 1
        tint.inputs[1].default_value = (*spec["emission"], 1)
        link(emission, tint.inputs[2])
        link(tint.outputs[0], bs.inputs["Emission Color"])
    col = None
    for src in (base, ao):
        if src is None:
            continue
        mix = nodes.new("ShaderNodeMixRGB")
        mix.blend_type = "MULTIPLY"
        mix.inputs[0].default_value = .65 if src == ao else 1
        mix.inputs[1].default_value = rgba
        if col is not None:
            link(col, mix.inputs[1])
        link(src, mix.inputs[2])
        col = mix.outputs[0]
    if col is not None:
        link(col, bs.inputs["Base Color"])
    if normal is not None:
        meta = Path(str(ROOT / spec["maps"]["_BumpMap"]) + ".meta")
        if "flipGreenChannel: 1" in meta.read_text():
            flip = nodes.new("ShaderNodeVectorMath")
            flip.operation = "MULTIPLY_ADD"
            link(normal, flip.inputs[0])
            flip.inputs[1].default_value = (1, -1, 1)
            flip.inputs[2].default_value = (0, 1, 0)
            normal = flip.outputs[0]
        n = nodes.new("ShaderNodeNormalMap")
        n.inputs["Strength"].default_value = spec["normalStrength"]
        link(normal, n.inputs["Color"])
        link(n.outputs[0], bs.inputs["Normal"])
    return mat


def geometry(stage):
    materials = {}
    for s in stage["surfaces"]:
        faces, slots = [], []
        for slot, indices in enumerate(s["indices"]):
            for i in range(0, len(indices), 3):
                tri = indices[i:i+3]
                faces.append(tri if s["mirrored"] else tri[::-1])
                slots.append(slot)
        mesh = bpy.data.meshes.new(s["mesh"])
        mesh.from_pydata([axis(p) for p in s["vertices"]], [], faces)
        mesh.update()
        obj = bpy.data.objects.new(s["path"].split("/")[-1], mesh)
        bpy.context.collection.objects.link(obj)
        obj["unity_path"] = s["path"]
        obj["actor_slot"] = s["actorSlot"]
        for spec in s["materials"]:
            gem = obj.name.startswith("UI_Gem_Blue")
            key = (json.dumps(spec, sort_keys=True), gem)
            if key not in materials:
                materials[key] = material(spec, gem)
            mesh.materials.append(materials[key])
        uvs = mesh.uv_layers.new()
        for poly, slot in zip(mesh.polygons, slots):
            if slot == len(s["indices"])-1:
                slot = len(s["materials"])-1
            poly.material_index = slot
            spec = s["materials"][slot]
            world = "World Surface" in spec["shader"]
            face = axis(poly.normal)
            across = Vector((0, 1, 0)).cross(face)
            if across.length_squared < .0001:
                across = Vector((1, 0, 0))
            across.normalize()
            along = face.cross(across)
            for loop in poly.loop_indices:
                idx = mesh.loops[loop].vertex_index
                if world:
                    p = Vector(s["vertices"][idx]) + Vector(stage["origin"])
                    u, v = p.dot(across), p.dot(along)
                else:
                    u, v = s["uv"][idx] if s["uv"] else (0, 0)
                uvs.data[loop].uv = (u*spec["tile"][0], v*spec["tile"][1])
            poly.use_smooth = bool(s["normals"])
        if len(s["normals"]) == len(mesh.vertices):
            mesh.normals_split_custom_set_from_vertices([axis(n) for n in s["normals"]])


def lamp(name, kind, pos, target, power, color, size):
    data = bpy.data.lights.new(name, kind)
    obj = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(obj)
    obj.location = axis(pos)
    obj.rotation_euler = (axis(target)-obj.location).to_track_quat("-Z", "Y").to_euler()
    data.energy, data.color = power, color
    if kind == "AREA":
        data.shape = "DISK"
        data.size = size
    elif kind == "POINT":
        data.shadow_soft_size = size
    return obj


def build(shot):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    stage = json.loads((WORK / "stage.json").read_text())
    geometry(stage)
    scene = bpy.context.scene
    scene["actor_b_pivot"] = list(axis(Vector(stage["feet"][1]["root"]) - Vector(stage["origin"])))
    spec = next(c for c in stage["cameras"] if c["id"] == shot)
    bpy.ops.object.camera_add(location=axis(spec["position"]))
    cam = scene.camera = bpy.context.object
    cam.rotation_euler = (axis(spec["target"])-cam.location).to_track_quat("-Z", "Y").to_euler()
    cam.data.sensor_fit = "VERTICAL"
    cam.data.lens = cam.data.sensor_height / (2*math.tan(math.radians(spec["fov"])/2))
    cam.data.clip_start, cam.data.clip_end = .05, 140
    cam.data.dof.focus_distance = (axis(stage["gem"])-cam.location).length
    key = lamp("Chamber key", "AREA", (-2.3,4,1), stage["gem"], 260, (.72,.82,1), 1.2)
    key.data.spread = math.radians(75)
    rim = lamp("Warm rim", "AREA", (3.3,3.4,2.4), (0,1,0), 520, (1,.54,.26), 1.25)
    rim.data.spread = math.radians(80)
    lamp("Lens fill", "AREA", (.6,3,-3), stage["gem"], 55, (.49,.68,1), 3)
    lamp("Vault grazing light", "AREA", (7,2,47), (24,13,70), 24000, (.38,.63,.89), 12)
    lamp("Rear gallery", "AREA", (28,7,42), (50,0,74), 18000, (.49,.59,.78), 18)
    x,y,z = stage["gem"]
    lamp("Blue spill", "POINT", (x,y+.08,z-.18), (0,0,0), 24, (.035,.36,1), .17)
    lamp("Vault", "SUN", (5,6,8), (0,0,0), .48, (.53,.64,.85), 0)
    world = scene.world = bpy.data.worlds.new("Chamber ambient")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (.14,.18,.24,1)
    world.node_tree.nodes["Background"].inputs[1].default_value = .065
    scene.render.resolution_x, scene.render.resolution_y = 1920, 1080
    scene.view_settings.view_transform = "AgX"
    scene.render.image_settings.color_mode = "RGB"
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 24
    scene.cycles.use_denoising = True
    scene.cycles.max_bounces = 5
    BLEND.parent.mkdir(parents=True, exist_ok=True)
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=str(BLEND), relative_remap=True)


def render(args):
    scene = bpy.context.scene
    scene.render.engine = "CYCLES" if args.engine == "Cycles" else "BLENDER_EEVEE_NEXT"
    scene.cycles.device = "CPU"
    scene.cycles.samples = 16 if args.preview else 24
    scene.eevee.taa_render_samples = 16 if args.preview else 32
    scene.render.resolution_percentage = 40 if args.preview else 100
    scene.view_settings.view_transform = args.view
    if args.beauty:
        cam = scene.camera
        cam.location = axis((-1.74, 1.84, -2.68))
        focus = axis((.09, 1.35, .06))
        cam.rotation_euler = (focus-cam.location).to_track_quat("-Z", "Y").to_euler()
        cam.data.dof.focus_distance = (focus-cam.location).length
        scene.camera.data.dof.use_dof = True
        scene.camera.data.dof.aperture_fstop = 1.6
        scene.camera.data.lens *= 1.07
        pivot = Vector(scene["actor_b_pivot"])
        turn = Matrix.Rotation(math.radians(-25), 4, "Z")
        stance = Matrix.Translation(pivot + axis((.12, 0, -.42))) @ turn @ Matrix.Translation(-pivot)
        for obj in scene.objects:
            if obj.get("actor_slot") == 1:
                obj.matrix_world = stance @ obj.matrix_world
            if obj.name.startswith("UI_Gem_Blue"):
                prism = obj.data.materials[0].node_tree.nodes["Principled BSDF"]
                prism.inputs["Emission Strength"].default_value = 1.5
        # The point proxy illuminates the travellers and pedestal. The crystal
        # already supplies its own emission and should retain its blue facets.
        receivers = bpy.data.collections.new("Gem spill receivers")
        for obj in scene.objects:
            if obj.type == "MESH" and not obj.name.startswith("UI_Gem_Blue"):
                receivers.objects.link(obj)
        lamp_obj = bpy.data.objects["Blue spill"]
        lamp_obj.light_linking.receiver_collection = receivers
        lamp_obj.location += axis((-.15, -.04, .03))
        bpy.data.lights["Lens fill"].energy *= .7
        bpy.data.lights["Chamber key"].energy *= .32
        bpy.data.lights["Warm rim"].energy *= .42
        lamp("Traveller edge", "AREA", (-2.3, 2.2, .2), (-1.2, 1, -.6),
             44, (1, .38, .18), .75).data.spread = math.radians(45)
        lamp("Gem return", "AREA", (.14, 1.76, -.10), (1.2, 1.48, .3),
             12, (.09, .47, 1), .32).data.spread = math.radians(48)
        scene.view_settings.exposure = -.5
    stem = "Gem-BeautyRender" if args.beauty else "Gem-Blender-" + args.engine
    path = WORK / (stem+"-"+args.view+"-preview.png") if args.preview else OUTPUT / (stem+".png")
    path.parent.mkdir(parents=True, exist_ok=True)
    scene.render.filepath = str(path)
    start = time.perf_counter()
    bpy.ops.render.render(write_still=True)
    (WORK / (path.stem+".json")).write_text(json.dumps(dict(engine=scene.render.engine,
        seconds=time.perf_counter()-start, samples=scene.cycles.samples if args.engine=="Cycles" else scene.eevee.taa_render_samples,
        view=args.view,device=scene.cycles.device if args.engine=="Cycles" else "OpenGL", source=bpy.data.filepath)))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--build", choices=["D01","D02","D03"])
    parser.add_argument("--engine", choices=["EEVEE","Cycles"])
    parser.add_argument("--view", default="AgX")
    parser.add_argument("--preview", action="store_true")
    parser.add_argument("--beauty", action="store_true")
    args = parser.parse_args(sys.argv[sys.argv.index("--")+1:])
    if args.build:
        build(args.build)
    if args.engine:
        render(args)
