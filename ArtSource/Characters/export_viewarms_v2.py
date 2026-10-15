"""Re-export view arms with mesh fur from an already generated v2 blend."""
import bpy, bmesh, sys
from pathlib import Path

root=Path(sys.argv[sys.argv.index('--')+1])
for kind,scale in [('dog',1.035),('wolf',1.06),('fox',.995)]:
    rig=bpy.data.objects[kind+'_v2']
    arms=bpy.data.objects[kind+'_ViewArmsV2']
    name=kind+'_ViewArmsFurV2'
    fur=bpy.data.objects.get(name)
    if fur is None:
        source=bpy.data.objects[kind+'_BodyGroom']
        fur=source.copy(); fur.data=source.data.copy(); fur.name=name
        bpy.context.collection.objects.link(fur)
        bm=bmesh.new(); bm.from_mesh(fur.data)
        bmesh.ops.delete(bm,geom=[v for v in bm.verts if abs(v.co.x/scale)<.27 or v.co.z/scale<.98 or v.co.z/scale>1.35],context='VERTS')
        bm.to_mesh(fur.data); bm.free()
    assert len(fur.data.vertices)>1000
    location=rig.location.copy(); rig.location=(0,0,0)
    bpy.ops.object.select_all(action='DESELECT')
    for obj in (rig,arms,fur): obj.hide_set(False); obj.select_set(True)
    bpy.context.view_layer.objects.active=rig
    bpy.ops.export_scene.fbx(filepath=str(root/'Assets/Characters/Models'/(kind+'_viewarms_v2.fbx')),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='COPY',embed_textures=True)
    rig.location=location
    arms.hide_set(True); fur.hide_set(True); fur.hide_render=True
    print('VIEWARMS_FUR_OK',kind,len(fur.data.vertices))
bpy.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Characters/characters_v2.blend'))
