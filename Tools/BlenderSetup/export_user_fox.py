"""Export the current user fox assembly without modifying the source blend."""
import bpy
from pathlib import Path

root = Path(__file__).resolve().parents[2]
textures = root / 'Assets/Characters/Textures/UserFox'
textures.mkdir(parents=True, exist_ok=True)
names = {
    'texture_pbr_20250901': 'lisa_albedo.png',
    'texture_pbr_20250901_normal': 'lisa_normal.png',
    'texture_pbr_20250901_metallic-texture_pbr_20250901_roughness': 'lisa_metal_rough.png',
}
for name, filename in names.items():
    image = bpy.data.images[name]
    assert image.packed_file, name
    (textures / filename).write_bytes(image.packed_file.data)

objects = list(bpy.data.collections['Lisa - user head and existing body'].objects)
state = [(o, o.hide_get(), o.select_get()) for o in bpy.context.scene.objects]
bpy.ops.object.select_all(action='DESELECT')
try:
    for o in objects:
        o.hide_set(False)
        o.select_set(True)
    bpy.context.view_layer.objects.active = bpy.data.objects['fox_v3']
    bpy.ops.export_scene.fbx(
        filepath=str(root/'Assets/Characters/Models/lisa_user.fbx'),
        use_selection=True, object_types={'ARMATURE','MESH'}, add_leaf_bones=False,
        bake_anim=False, axis_forward='-Z', axis_up='Y', use_mesh_modifiers=False,
        path_mode='STRIP', embed_textures=False)
finally:
    for o, hidden, selected in state:
        o.hide_set(hidden)
        o.select_set(selected)
print('LISA_FBX_EXPORTED', [(o.name, len(o.data.vertices)) for o in objects if o.type == 'MESH'])
print('ARM_BONES', [b.name for b in bpy.data.objects['fox_v3'].data.bones if 'arm' in b.name])
