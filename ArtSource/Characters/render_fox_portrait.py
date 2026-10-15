"""Render reproducible inspection views of the saved fox portrait."""
import bpy, json, math
from pathlib import Path
from mathutils import Vector

root=Path(__file__).resolve().parents[2]
scene=bpy.context.scene
prefs=bpy.context.preferences.addons['cycles'].preferences
try:
    prefs.compute_device_type='CUDA'
    prefs.get_devices()
    for device in prefs.devices:device.use=device.type=='CUDA'
    scene.cycles.device='GPU'
except TypeError:
    scene.cycles.device='CPU'
print('RENDER_DEVICES',[(d.name,d.type,d.use) for d in prefs.devices],flush=True)
cam=scene.camera
original_location=cam.location.copy();original_rotation=cam.rotation_euler.copy()
scene.cycles.samples=72
scene.render.resolution_percentage=100
scene.render.resolution_x=900;scene.render.resolution_y=1100
views=[('threequarter',(2.5,-8,.65)),('front',(0,-8.3,.55)),('side',(6.8,-4.8,.60))]
for name,location in views:
    cam.location=location
    cam.rotation_euler=(Vector((0,-.1,-.30))-cam.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=str(root/f'QA/Characters/fox_v4_{name}.png')
    bpy.ops.render.render(write_still=True)
    print('RENDERED',name,flush=True)
cam.location=original_location;cam.rotation_euler=original_rotation
objects=list(bpy.data.collections['Fox Portrait'].objects)
head=bpy.data.objects['Fox_Portrait_Head']
report={'source':'FaceBuilder fit from user-labelled fox photographs 1-4',
        'head_vertices':len(head.data.vertices),
        'portrait_objects':len(objects),
        'hair_curve_count':sum(len(o.data.curves) for o in objects if o.type=='CURVES'),
        'views':[v[0] for v in views],
        'native_hair_curves':True,
        'status':'Editable portrait study; not rigged or optimized for Unity'}
(root/'QA/Characters/fox-v4-report.json').write_text(json.dumps(report,indent=2),encoding='utf8')
print('FOX_QA',json.dumps(report),flush=True)
