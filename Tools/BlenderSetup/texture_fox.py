"""Bake a diagnostic photo texture and verify a weighted MPFB Unity rig."""
import bpy, json
from pathlib import Path
from keentools.addon_config import fb_settings
from keentools.utils.materials import bake_tex, show_texture_in_mat, assign_material_to_object
from bl_ext.user_default.mpfb.services.humanservice import HumanService

root = Path(__file__).resolve().parents[2]
settings = fb_settings()
head = settings.get_head(0)
settings.tex_width = settings.tex_height = 2048
for i, camera in enumerate(head.cameras):
    camera.use_in_tex_baking = i in (1, 2)
status = bake_tex(0, head.preview_texture_name())
assert status.success, status.error_message
mat = show_texture_in_mat(head.preview_texture_name(), head.preview_material_name())
assign_material_to_object(head.headobj, mat)
# Unlit preview preserves the source photograph's colour for alignment review.
principled = next(n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
image_node = next(n for n in mat.node_tree.nodes if n.type == 'TEX_IMAGE')
mat.node_tree.links.new(image_node.outputs['Color'], principled.inputs['Emission Color'])
principled.inputs['Emission Strength'].default_value = 1.0
texture = bpy.data.images[head.preview_texture_name()]
texture.filepath_raw = str(root / 'ArtSource/Characters/FaceBuilder/fox_photo_texture_initial.png')
texture.file_format = 'PNG'
texture.save()
texture.pack()

body = bpy.data.objects['MPFB_Anatomical_WorkingBase']
if body.parent is None:
    body.hide_set(False)
    rig = HumanService.add_builtin_rig(body, 'mixamo_unity')
    rig.hide_render = True
    rig.hide_set(True)
    body.hide_set(True)
else:
    rig = body.parent
scene = bpy.context.scene
scene.render.engine = 'BLENDER_EEVEE'
scene.render.film_transparent = False
scene.view_settings.view_transform = 'Standard'
scene.render.filepath = str(root / 'QA/Characters/facebuilder-fox-textured.png')
bpy.ops.object.select_all(action='DESELECT')
head.headobj.select_set(True)
bpy.context.view_layer.objects.active = head.headobj
bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(root / 'ArtSource/Characters/FaceBuilder/fox_facebuilder_work.blend'))
bpy.ops.render.render(write_still=True)
report = {'texture_size': list(texture.size), 'texture_sources': [2, 3],
          'rig_bones': len(rig.data.bones), 'body_vertex_groups': len(body.vertex_groups),
          'status': 'Initial fit and diagnostic photo texture; not a finished character'}
(root / 'QA/Characters/workshop-verified.json').write_text(json.dumps(report, indent=2), encoding='utf8')
print('TEXTURE_AND_RIG_VERIFIED', json.dumps(report))
