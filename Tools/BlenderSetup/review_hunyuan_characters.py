"""Reimport the converted FBXs and render front/back contact sheets for review."""

import json
from math import pi
from pathlib import Path

import bpy
from mathutils import Vector


ROOT = Path(__file__).resolve().parents[2]
NAMES = ("wolf_yla", "dog_nikita", "lisa_ania2")
REPORT = ROOT / "QA/Characters/hunyuan-fbx-check.json"
OUT = ROOT / "QA/Characters"


def bounds(obj):
    points = [obj.matrix_world @ Vector(corner) for corner in obj.bound_box]
    return [[round(min(p[i] for p in points), 4) for i in range(3)],
            [round(max(p[i] for p in points), 4) for i in range(3)]]


bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.resolution_x = 2400
scene.render.resolution_y = 900
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "PNG"
scene.render.film_transparent = False
scene.world = bpy.data.worlds.new("Review world")
scene.world.color = (.12, .12, .12)
scene.view_settings.view_transform = "Standard"
scene.view_settings.look = "Medium High Contrast"

results = []
for index, name in enumerate(NAMES):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=str(ROOT / "Assets/Characters/Models" / (name + ".fbx")))
    imported = [obj for obj in bpy.data.objects if obj not in before and obj.type == "MESH"]
    if len(imported) != 1:
        raise RuntimeError(f"FBX {name} contains {len(imported)} meshes instead of one")
    obj = imported[0]
    measured = bounds(obj)
    height = measured[1][2] - measured[0][2]
    if abs(height - 1.75) > .03 or abs(measured[0][2]) > .03:
        raise RuntimeError(f"Wrong game height/ground in {name}: {measured}")
    results.append({"model": name, "bounds": measured, "height": round(height, 4),
                    "vertices": len(obj.data.vertices), "polygons": len(obj.data.polygons)})

    material = bpy.data.materials.new(name + "_review")
    material.use_nodes = True
    image = bpy.data.images.load(str(ROOT / "Assets/Characters/Textures/NewCharacters" / (name + "_albedo.png")))
    tex = material.node_tree.nodes.new("ShaderNodeTexImage")
    tex.image = image
    shader = material.node_tree.nodes.get("Principled BSDF")
    material.node_tree.links.new(tex.outputs["Color"], shader.inputs["Base Color"])
    shader.inputs["Roughness"].default_value = .65
    obj.data.materials.clear()
    obj.data.materials.append(material)
    world = obj.matrix_world.copy()
    world.translation.x += (index - 1) * 1.75
    obj.matrix_world = world

    text = bpy.data.curves.new(name + "_label", "FONT")
    text.body = name.replace("_", " ")
    text.align_x = "CENTER"
    text.size = .17
    label = bpy.data.objects.new(name + "_label", text)
    scene.collection.objects.link(label)
    label.location = ((index - 1) * 1.75, 0, 2.04)
    label.rotation_euler = (pi / 2, 0, 0)

floor_mat = bpy.data.materials.new("Review floor")
floor_mat.diffuse_color = (.2, .22, .24, 1)
bpy.ops.mesh.primitive_plane_add(size=200, location=(0, 0, -.01))
bpy.context.object.data.materials.append(floor_mat)

for name, location, power, size in (
    ("Key", (-3, -4, 5), 1100, 5),
    ("Fill", (3, -1, 4), 650, 4),
    ("Rim", (0, 4, 4), 950, 4),
):
    data = bpy.data.lights.new(name, "AREA")
    data.energy = power
    data.shape = "DISK"
    data.size = size
    lamp = bpy.data.objects.new(name, data)
    scene.collection.objects.link(lamp)
    lamp.location = location
    lamp.rotation_euler = (Vector((0, 0, 1)) - lamp.location).to_track_quat("-Z", "Y").to_euler()

camera_data = bpy.data.cameras.new("Review camera")
camera = bpy.data.objects.new("Review camera", camera_data)
scene.collection.objects.link(camera)
scene.camera = camera
camera_data.type = "ORTHO"
camera_data.ortho_scale = 6.8
for side, position in (("minus-y", (0, -8, 2.25)), ("plus-y", (0, 8, 2.25))):
    camera.location = position
    camera.rotation_euler = (Vector((0, 0, .9)) - camera.location).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(OUT / ("hunyuan-contact-" + side + ".png"))
    bpy.ops.render.render(write_still=True)

REPORT.write_text(json.dumps(results, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print("HUNYUAN_FBX_REIMPORT_OK", REPORT)
