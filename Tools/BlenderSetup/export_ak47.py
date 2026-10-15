"""Export supplied AK-47 and pose copies of the existing furry arms for first person."""
import bpy, math, bmesh, sys
import numpy as np
from pathlib import Path
from mathutils import Vector, Matrix, Quaternion

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(Path(__file__).parent))
from fps_sleeves import create_sleeve
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(ROOT/'3d/ak-47.glb'))
OUT = ROOT/'Assets/Weapons'; OUT.mkdir(exist_ok=True)
TEX = OUT/'Textures'; TEX.mkdir(exist_ok=True)
scene = bpy.context.scene
gun = next(o for o in scene.objects if o.type == 'MESH' and o.name.startswith('AK-47'))
gun.data = gun.data.copy()
world = gun.matrix_world.copy()
# Canonical Blender -Y forward, Z up; origin at pistol grip.
rotation = Matrix.Rotation(math.pi/2, 4, 'Z')
gun.data.transform(rotation @ Matrix.Translation((0, -.01, -.045)) @ world)
gun.parent = None; gun.matrix_world = Matrix.Identity(4); gun.name = 'AK47'
for name, filename in [('Image_0','ak_albedo.png'),('Image_1','ak_normal.png'),('Image_2','ak_metal_rough.png')]:
    image=bpy.data.images[name]
    values=np.empty(len(image.pixels),dtype=np.float32)
    image.pixels.foreach_get(values)
    converted=bpy.data.images.new(name+' PNG',width=image.size[0],height=image.size[1],alpha=True)
    if name!='Image_0': converted.colorspace_settings.name='Non-Color'
    converted.pixels.foreach_set(values)
    converted.filepath_raw=str(TEX/filename)
    converted.file_format='PNG'
    converted.save()
    bpy.data.images.remove(converted)
source=bpy.data.images['Image_2']
pixels=np.empty(len(source.pixels),dtype=np.float32);source.pixels.foreach_get(pixels)
channels=pixels.reshape(-1,4)
packed=np.zeros_like(channels);packed[:,0]=channels[:,2];packed[:,3]=1-channels[:,1]
metal=bpy.data.images.new('AK metallic and smoothness',width=source.size[0],height=source.size[1],alpha=True,float_buffer=False)
metal.pixels.foreach_set(packed.ravel());metal.filepath_raw=str(TEX/'ak_metal_smooth.png')
metal.file_format='PNG';metal.save()
bpy.ops.object.select_all(action='DESELECT'); gun.select_set(True); bpy.context.view_layer.objects.active=gun
bpy.ops.export_scene.fbx(filepath=str(OUT/'ak47.fbx'), use_selection=True, object_types={'MESH'},
    bake_anim=False, axis_forward='-Z', axis_up='Y', path_mode='STRIP')

with bpy.data.libraries.load(str(ROOT/'ArtSource/Characters/fox_v3.blend'), link=False) as (src, dst):
    dst.objects=['fox_ViewArmsV3','fox_ViewArmsFurV3']
arms = list(dst.objects)
rig = arms[0].parent
scene.collection.objects.link(rig)
rig.hide_set(False)
for o in arms:
    scene.collection.objects.link(o); o.hide_set(False); o.hide_render=False
    for mod in list(o.modifiers):
        if mod.type != 'ARMATURE': o.modifiers.remove(mod)
bpy.context.view_layer.update()

def v(unity):
    return Vector((-unity[0], -unity[2], unity[1]))

def basis(y, x):
    y=y.normalized(); x=(x-y*x.dot(y)).normalized()
    return Matrix((x,y,x.cross(y))).transposed()

for side, shoulder, elbow, wrist, palm, across in [
    ('R', (.32,-.59,.12), (.20,-.37,.27), (.06,-.22,.48), (0,.98,.2), (0,-.2,.98)),
    ('L', (-.16,-.56,.10), (-.04,-.37,.40), (.10,-.17,.68), (.1,.15,1), (-1,0,.1))]:
    db=rig.data.bones; pb=rig.pose.bones
    name='wrist.'+side
    origin=db[name].head_local
    source_basis=basis(db['finger3-1.'+side].head_local-origin,
                       db['finger2-1.'+side].head_local-db['finger5-1.'+side].head_local)
    target_basis=basis(v(palm),v(across))
    hand_rotation=target_basis@source_basis.transposed()
    upper_rotation=(db['lowerarm01.'+side].head_local-db['upperarm01.'+side].head_local).rotation_difference(v(elbow)-v(shoulder))
    for bone_name, position in [('upperarm01.'+side,v(shoulder)),('upperarm02.'+side,(v(shoulder)+v(elbow))*.5)]:
        matrix=upper_rotation.to_matrix().to_4x4()@db[bone_name].matrix_local
        matrix.translation=position; pb[bone_name].matrix=matrix
        bpy.context.view_layer.update()
    forearm_rotation=(db[name].head_local-db['lowerarm01.'+side].head_local).rotation_difference(v(wrist)-v(elbow))
    for bone_name, position in [('lowerarm01.'+side,v(elbow)),('lowerarm02.'+side,(v(elbow)+v(wrist))*.5)]:
        matrix=forearm_rotation.to_matrix().to_4x4()@db[bone_name].matrix_local
        matrix.translation=position; pb[bone_name].matrix=matrix
        bpy.context.view_layer.update()
    matrix=hand_rotation.to_4x4()@db[name].matrix_local
    matrix.translation=v(wrist); pb[name].matrix=matrix
    bpy.context.view_layer.update()
    for digit in range(1,6):
        for joint, angle in ([(1,45),(2,60),(3,40)] if digit==1 else [(1,50),(2,70),(3,45)]):
            bone=pb[f'finger{digit}-{joint}.{side}']
            direction=bone.vector.normalized()
            normal=target_basis.col[2]
            axis=direction.cross(normal).normalized()
            local_axis=bone.matrix.to_3x3().inverted()@axis
            bone.rotation_mode='QUATERNION'
            bone.rotation_quaternion=Quaternion(local_axis,math.radians(angle))
            bpy.context.view_layer.update()

# Bake the posed mesh into separate arms for simple reload motion; keep source rig untouched.
exported=[]
dg=bpy.context.evaluated_depsgraph_get()
for source in arms:
    mesh=bpy.data.meshes.new_from_object(source.evaluated_get(dg),depsgraph=dg)
    for side, label in [('R','Right'),('L','Left')]:
        obj=bpy.data.objects.new(label+('Fur' if 'Fur' in source.name else 'Arm'),mesh.copy())
        scene.collection.objects.link(obj)
        # Group membership is unavailable on baked copies; retain original vertex mapping.
        bm=bmesh.new(); bm.from_mesh(obj.data); bm.verts.ensure_lookup_table()
        remove=[bv for bv in bm.verts if
                (source.data.vertices[bv.index].co.x>0) != (side=='L') or
                abs(source.data.vertices[bv.index].co.x)<.43]
        bmesh.ops.delete(bm,geom=remove,context='VERTS')
        bm.to_mesh(obj.data); bm.free()
        exported.append(obj)
    source.hide_render=True; source.hide_set(True)
rig.hide_set(True)
sleeve_material=bpy.data.materials.new('Dark hoodie')
sleeve_material.diffuse_color=(.035,.04,.04,1)
sleeve_material.use_nodes=True
sleeve_material.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=(.035,.04,.04,1)
sleeve_material.node_tree.nodes.get('Principled BSDF').inputs['Roughness'].default_value=.82
for sleeve in [
    create_sleeve('LeftSleeve',[(.10,-.23,.62),(-.20,-.38,.40)],[.052,.058]),
    create_sleeve('RightSleeve',[(.06,-.23,.46),(.32,-.38,.27)],[.052,.058])
]:
    sleeve.data.materials.append(sleeve_material)
    exported.append(sleeve)
bpy.ops.object.select_all(action='DESELECT')
for obj in exported:obj.select_set(True)
bpy.context.view_layer.objects.active=exported[0]
bpy.ops.export_scene.fbx(filepath=str(OUT/'fox_ak_arms.fbx'),use_selection=True,object_types={'MESH'},
    bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='STRIP')
# Place gun for a first-person preview; exported gun itself stays at grip origin.
gun.location=v((.10,-.15,.48))
for obj in [gun]+exported:
    obj.location=v((.02,-.03,.05))+obj.location*.72
    obj.scale=Vector((.72,.72,.72))
bpy.ops.object.camera_add()
scene.camera=bpy.context.object
scene.camera.location=(0,0,0); scene.camera.rotation_euler=(math.pi/2,0,math.pi)
scene.camera.data.type='PERSP'; scene.camera.data.lens=14
scene.camera.data.clip_start=.015
scene.render.resolution_x=1280;scene.render.resolution_y=720
scene.render.resolution_percentage=100; scene.render.engine='BLENDER_EEVEE'
scene.world=bpy.data.worlds.new('Weapon Studio');scene.world.use_nodes=True
next(n for n in scene.world.node_tree.nodes if n.type=='BACKGROUND').inputs['Color'].default_value=(.15,.15,.15,1)
bpy.ops.object.light_add(type='AREA',location=(0,-.4,1));bpy.context.object.data.energy=80;bpy.context.object.data.size=2
scene.render.filepath=str(ROOT/'QA/ak-arms-preview.png')
bpy.ops.render.render(write_still=True)
print('WEAPON_AND_ARMS_EXPORTED')
