"""Assemble the supplied lisa.glb with the existing v3 body; never edit source files.

Run in the workshop after importing Lisa_User_Head_Source and appending fox_v3.
"""
import bpy
import bmesh
from mathutils import Matrix, Vector
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'ArtSource/Characters/UserFox'
OUT.mkdir(parents=True, exist_ok=True)
scene = bpy.context.scene
rig = bpy.data.objects['fox_v3']
source = bpy.data.objects['Lisa_User_Head_Source']
archive = bpy.data.collections.new('Source - original user head (hidden)')
scene.collection.children.link(archive)
for c in list(source.users_collection):
    c.objects.unlink(source)
archive.objects.link(source)
source.hide_render = True
source.hide_set(True)

assembly = bpy.data.collections.new('Lisa - user head and existing body')
scene.collection.children.link(assembly)
keep = ['fox_v3', 'fox_ContinuousBody', 'fox_Sweatshirt', 'fox_Shorts',
        'fox_SoftCollar', 'fox_TailV3', 'fox_PointedEar', 'fox_PointedEar.001',
        'fox_EarVelvet', 'fox_EarVelvet.001']
proxies = ['fox_BodyGroom', 'fox_CollarGroom', 'fox_TailGroom', 'fox_EarGroom']
for name in keep + proxies:
    obj = bpy.data.objects[name]
    for c in list(obj.users_collection):
        c.objects.unlink(obj)
    assembly.objects.link(obj)
    obj.hide_render = name in proxies
    obj.hide_set(name in proxies)

head = source.copy()
head.data = source.data.copy()
head.name = 'Lisa_Head'
assembly.objects.link(head)
head.data.transform(Matrix.Translation((0, -.042, 1.463)) @ Matrix.Scale(.32, 4) @ source.matrix_world)
head.matrix_world = Matrix.Identity(4)
head.hide_render = False
head.hide_set(False)

def cut_at_z(obj, z, remove_above):
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces),
        plane_co=(0, 0, z), plane_no=(0, 0, 1), dist=.000001,
        clear_outer=remove_above, clear_inner=not remove_above)
    bm.to_mesh(obj.data)
    bm.free()
    obj.data.update()

# Hidden boundaries sit inside the collar; original GLB and v3 blend stay intact.
cut_at_z(head, 1.487, False)
body = bpy.data.objects['fox_ContinuousBody']
cut_at_z(body, 1.48, True)
for modifier in list(body.modifiers):
    if modifier.type == 'PARTICLE_SYSTEM' and modifier.particle_system.vertex_group_density == 'FaceDownDensity':
        body.modifiers.remove(modifier)

head.parent = rig
for v in head.data.vertices:
    t = max(0., min(1., (1.52 - v.co.z) / .033))
    v.co.x *= 1 - .18*t
    v.co.y = -.02 + (v.co.y + .02)*(1 - .18*t)
for name in ['fox_PointedEar', 'fox_PointedEar.001', 'fox_EarVelvet', 'fox_EarVelvet.001', 'fox_EarGroom']:
    ear = bpy.data.objects[name]
    for v in ear.data.vertices:
        sign = 1 if v.co.x > 0 else -1
        pivot = Vector((sign*.083, 0, 1.72))
        v.co = pivot + (v.co-pivot)*.75 + Vector((-sign*.027, -.025, -.037))
    ear.data.update()
arm = head.modifiers.new('Body skeleton', 'ARMATURE')
arm.object = rig
groups = {name: head.vertex_groups.new(name=name) for name in ['neck01', 'head']}
for v in head.data.vertices:
    # Keep the entire jaw rigid with the head; blend only the low neck.
    t = max(0., min(1., (v.co.z - 1.487) / .014))
    weights = {'neck01': 1-t, 'head': t}
    for name, w in weights.items():
        if w > 0:
            groups[name].add([v.index], w, 'REPLACE')

# Remove only the obsolete appended head parts, not objects in either source file.
for obj in list(bpy.data.objects):
    if obj.name.startswith('fox') and obj.name not in keep + proxies:
        bpy.data.objects.remove(obj, do_unlink=True)

target = Vector((0, -.02, 1.48))
for name, pos, energy, size in [
    ('Assembly Key', (-1.5, -2, 3), 160, 2),
    ('Assembly Fill', (1.5, -1, 2), 90, 2),
    ('Assembly Rim', (0, 1, 2.5), 140, 1.5)]:
    light = bpy.data.objects[name]
    light.location = pos
    light.rotation_euler = (target-light.location).to_track_quat('-Z','Y').to_euler()
    light.data.energy = energy
    light.data.shape = 'DISK'
    light.data.size = size
camera = scene.camera
camera.location = (0, -3, 1.56)
camera.rotation_euler = (Vector((0,-.02,1.56))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.ortho_scale = .73
scene.render.resolution_x = 850
scene.render.resolution_y = 1000
scene.render.filepath = str(ROOT/'QA/Characters/lisa_assembly_front.png')
bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(OUT/'lisa_assembled.blend'))
bpy.ops.render.render(write_still=True)
print('ASSEMBLY_SAVED', len(head.data.vertices), 'head vertices')
