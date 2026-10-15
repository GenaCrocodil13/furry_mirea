"""Bridge the fitted eye openings to the separate eyeballs with fleshy lid margins."""
import bpy,bmesh,math
from mathutils import Vector
from mathutils.bvhtree import BVHTree

collection=bpy.data.collections['Fox Portrait']
head=bpy.data.objects['Fox_Portrait_Head']
bm=bmesh.new();bm.from_mesh(head.data)
mat=bpy.data.materials.new('Fox eyelids - skin margin');mat.use_nodes=True
bs=next(n for n in mat.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
bs.inputs['Base Color'].default_value=(.55,.325,.255,1)
bs.inputs['Roughness'].default_value=.41
bs.inputs['Subsurface Weight'].default_value=.085
bs.inputs['Subsurface Scale'].default_value=.022
for side,cx in [(-1,-.253),(1,.298)]:
    name='Fox eyelid margin '+str(side)
    if name in bpy.data.objects:bpy.data.objects.remove(bpy.data.objects[name],do_unlink=True)
    edges=[e for e in bm.edges if e.is_boundary and all(abs(v.co.x-cx)<.20 and abs(v.co.z-.358)<.14 and v.co.y<-.65 for v in e.verts)]
    boundary=sorted(set(v for e in edges for v in e.verts),key=lambda v:math.atan2((v.co.z-.358)/.05,(v.co.x-cx)/.12))
    eyebvh=BVHTree.FromObject(bpy.data.objects['Fox Eye '+str(side)],bpy.context.evaluated_depsgraph_get())
    vs=[];fs=[];n=len(boundary)
    for v in boundary:
        p=v.co.copy();angle=math.atan2((p.z-.358)/.05,(p.x-cx)/.12)
        x=cx+.108*math.cos(angle)
        z=.358+(.038 if math.sin(angle)>0 else .033)*math.sin(angle)
        hit=eyebvh.ray_cast(Vector((x,-2,z)),Vector((0,1,0)))
        assert hit[0] is not None
        inner=Vector((x,hit[0].y-.004,z))
        outer=Vector((cx+(p.x-cx)*1.10,p.y-.002,.358+(p.z-.358)*1.14))
        for t in [0,.28,.65,1]:
            q=outer.lerp(inner,t);q.y-=.006*math.sin(math.pi*t)
            vs.append(q)
    for i in range(n):
        for j in range(3):fs.append((i*4+j,((i+1)%n)*4+j,((i+1)%n)*4+j+1,i*4+j+1))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(vs,[],fs);mesh.update();mesh.materials.append(mat)
    obj=bpy.data.objects.new(name,mesh);collection.objects.link(obj)
    for poly in mesh.polygons:poly.use_smooth=True
    sub=obj.modifiers.new('Soft lid margin','SUBSURF');sub.levels=1
bm.free()
bpy.ops.wm.save_as_mainfile(filepath=bpy.data.filepath)
print('EYELID_MARGINS_SAVED')
