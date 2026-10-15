"""Convert the three supplied static GLBs into game-sized FBXs and textures.

Run with Blender: blender -b --python Tools/BlenderSetup/import_hunyuan_characters.py
The GLBs in 3d/ remain untouched. These meshes have no armatures or animations.
"""

import json
import struct
from pathlib import Path

import bpy
import numpy as np
from mathutils import Matrix, Vector


ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "3d"
MODELS = ROOT / "Assets/Characters/Models"
TEXTURES = ROOT / "Assets/Characters/Textures/NewCharacters"
REPORT = ROOT / "QA/Characters/hunyuan-import.json"
CHARACTERS = ("wolf_yla", "dog_nikita", "lisa_ania2")
TARGET_HEIGHT = 1.75
TEXTURE_SIZE = 2048


def bounds(meshes):
    points = [obj.matrix_world @ Vector(corner) for obj in meshes for corner in obj.bound_box]
    minimum = Vector(tuple(min(point[i] for point in points) for i in range(3)))
    maximum = Vector(tuple(max(point[i] for point in points) for i in range(3)))
    return minimum, maximum


def glb_features(path):
    with path.open("rb") as stream:
        magic, _, _ = struct.unpack("<4sII", stream.read(12))
        chunk_size, chunk_type = struct.unpack("<II", stream.read(8))
        if magic != b"glTF" or chunk_type != 0x4E4F534A:
            raise RuntimeError("Invalid GLB: " + path.name)
        document = json.loads(stream.read(chunk_size))
    return {
        "skin_count": len(document.get("skins", [])),
        "animation_count": len(document.get("animations", [])),
        "morph_target_count": sum(len(p.get("targets", [])) for mesh in document.get("meshes", [])
                                  for p in mesh.get("primitives", [])),
    }


def save_texture(image, path):
    if image is None:
        raise RuntimeError("Missing embedded texture: " + path.name)
    image.scale(TEXTURE_SIZE, TEXTURE_SIZE)
    image.file_format = "PNG"
    image.filepath_raw = str(path)
    image.save()
    return path.stat().st_size


def save_unity_metallic(image, path):
    if image is None:
        raise RuntimeError("Missing embedded metallic/roughness texture: " + path.name)
    image.scale(TEXTURE_SIZE, TEXTURE_SIZE)
    source = np.empty(TEXTURE_SIZE * TEXTURE_SIZE * 4, dtype=np.float32)
    image.pixels.foreach_get(source)
    output = np.zeros_like(source)
    # glTF: roughness=G, metallic=B. Unity Standard: metallic=R, smoothness=A.
    output[0::4] = source[2::4]
    output[3::4] = 1.0 - source[1::4]
    packed = bpy.data.images.new(path.stem, TEXTURE_SIZE, TEXTURE_SIZE, alpha=True)
    packed.colorspace_settings.name = "Non-Color"
    packed.pixels.foreach_set(output)
    packed.file_format = "PNG"
    packed.filepath_raw = str(path)
    packed.save()
    return path.stat().st_size


def convert(name):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    source = SOURCE / (name + ".glb")
    features = glb_features(source)
    bpy.ops.import_scene.gltf(filepath=str(source))
    meshes = [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
    if len(meshes) != 1:
        raise RuntimeError(f"Expected one mesh in {source.name}, got {len(meshes)}")
    obj = meshes[0]
    original_mesh = obj.data
    original_min, original_max = bounds(meshes)
    height = original_max.z - original_min.z
    if height <= 0:
        raise RuntimeError("Invalid model height: " + source.name)
    scale = TARGET_HEIGHT / height

    # Keep the model upright, centre its footprint, and place its feet at z=0.
    world = obj.matrix_world.copy()
    obj.parent = None
    shift = Vector((-(original_min.x + original_max.x) * scale / 2,
                    -(original_min.y + original_max.y) * scale / 2,
                    -original_min.z * scale))
    obj.matrix_world = Matrix.Translation(shift) @ Matrix.Scale(scale, 4) @ world
    bpy.context.view_layer.update()
    final_min, final_max = bounds(meshes)

    albedo = bpy.data.images.get("texture_pbr_20250901")
    normal = bpy.data.images.get("texture_pbr_20250901_normal")
    metal_rough = bpy.data.images.get("texture_pbr_20250901_metallic-texture_pbr_20250901_roughness")
    texture_paths = {
        "albedo": TEXTURES / (name + "_albedo.png"),
        "normal": TEXTURES / (name + "_normal.png"),
        "metal_smooth": TEXTURES / (name + "_metal_smooth.png"),
    }
    texture_bytes = {
        "albedo": save_texture(albedo, texture_paths["albedo"]),
        "normal": save_texture(normal, texture_paths["normal"]),
        "metal_smooth": save_unity_metallic(metal_rough, texture_paths["metal_smooth"]),
    }

    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    output = MODELS / (name + ".fbx")
    bpy.ops.export_scene.fbx(
        filepath=str(output), use_selection=True, object_types={"MESH"},
        bake_anim=False, axis_forward="-Z", axis_up="Y",
        path_mode="STRIP", embed_textures=False,
    )
    return {
        "source": source.name,
        "source_bytes": source.stat().st_size,
        "mesh_vertices": len(original_mesh.vertices),
        "mesh_polygons": len(original_mesh.polygons),
        "material_count": len(original_mesh.materials),
        **features,
        "source_blender_height": round(height, 4),
        "scale": round(scale, 4),
        "fbx_bounds_min": [round(x, 4) for x in final_min],
        "fbx_bounds_max": [round(x, 4) for x in final_max],
        "fbx": str(output.relative_to(ROOT)),
        "fbx_bytes": output.stat().st_size,
        "texture_resolution": TEXTURE_SIZE,
        "textures": {key: str(path.relative_to(ROOT)) for key, path in texture_paths.items()},
        "texture_bytes": texture_bytes,
    }


MODELS.mkdir(parents=True, exist_ok=True)
TEXTURES.mkdir(parents=True, exist_ok=True)
REPORT.parent.mkdir(parents=True, exist_ok=True)
results = [convert(name) for name in CHARACTERS]
REPORT.write_text(json.dumps(results, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print("HUNYUAN_CHARACTER_EXPORT_OK", REPORT)
