"""Exercise MPFB and save a clay preview of the FaceBuilder photo fit."""
import bpy, json
from pathlib import Path
from keentools.addon_config import fb_settings
from bl_ext.user_default.mpfb.services.humanservice import HumanService

root = Path(__file__).resolve().parents[2]
scene = bpy.context.scene
body = bpy.data.objects.get('MPFB_Anatomical_WorkingBase')
if body is None:
    body = HumanService.create_human()
    body.name = 'MPFB_Anatomical_WorkingBase'
    collection = bpy.data.collections.new('MPFB Body - separate working base')
    scene.collection.children.link(collection)
    for old in list(body.users_collection):
        old.objects.unlink(body)
    collection.objects.link(body)
    for poly in body.data.polygons:
        poly.use_smooth = True
body.hide_render = True
body.hide_set(True)
settings = fb_settings()
head = settings.get_head(0)
obj = head.headobj
for poly in obj.data.polygons:
    poly.use_smooth = True
bpy.ops.object.select_all(action='DESELECT')
obj.select_set(True)
bpy.context.view_layer.objects.active = obj
scene.camera = head.get_camera(2).camobj
scene.render.engine = 'BLENDER_WORKBENCH'
scene.render.resolution_x = 861
scene.render.resolution_y = 750
scene.render.resolution_percentage = 100
scene.display.shading.light = 'STUDIO'
scene.display.shading.color_type = 'SINGLE'
scene.display.shading.single_color = (0.6, 0.55, 0.51)
scene.display.shading.background_type = 'WORLD'
scene.world.color = (0.035, 0.035, 0.04)
scene.display.shading.show_cavity = True
scene.render.image_settings.file_format = 'PNG'
scene.render.filepath = str(root / 'QA/Characters/facebuilder-fox-clay.png')
for area in bpy.context.screen.areas:
    if area.type == 'VIEW_3D':
        area.spaces.active.region_3d.view_perspective = 'CAMERA'
bpy.ops.wm.save_as_mainfile(filepath=str(root / 'ArtSource/Characters/FaceBuilder/fox_facebuilder_work.blend'))
bpy.ops.render.render(write_still=True)
print('WORKSHOP_VERIFIED', json.dumps({'mpfb_vertices': len(body.data.vertices),
    'head_vertices': len(obj.data.vertices),
    'pins_per_photo': [c.pins_count for c in head.cameras],
    'preview': scene.render.filepath}))
