"""Anatomical character revision. Blender 5.2, no addon installation required.
The MakeHuman mesh and rig data are CC0; see ThirdParty/MakeHuman.
Run: blender -b --python build_characters_v2.py -- PROJECT_ROOT [dog|wolf|fox]
"""
import bpy, math, random, json, sys, bisect, bmesh
from pathlib import Path
from mathutils import Vector
from mathutils.kdtree import KDTree

ROOT=Path(sys.argv[sys.argv.index('--')+1]); ONLY=sys.argv[sys.argv.index('--')+2:]
ART=ROOT/'ArtSource/Characters'; DATA=ART/'ThirdParty/MakeHuman'
OUT=ROOT/'Assets/Characters/Models'; TEX=ROOT/'Assets/Characters/Textures'; QA=ROOT/'QA/Characters'
for p in (ART,OUT,TEX,QA): p.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
RAW=[]; UV=[]; GROUPS={}; group='body'
for line in (DATA/'base.obj').read_text().splitlines():
    row=line.split()
    if not row: continue
    if row[0]=='v': RAW.append(Vector(tuple(map(float,row[1:4]))))
    elif row[0]=='vt': UV.append(tuple(map(float,row[1:3])))
    elif row[0]=='g': group=row[1]
    elif row[0]=='f': GROUPS.setdefault(group,[]).append([(int(v.split('/')[0])-1,int(v.split('/')[1])-1) for v in row[1:]])
SKEL=json.loads((DATA/'default.mhskel').read_text())
WEIGHTS=json.loads((DATA/'default_weights.mhw').read_text())['weights']
SOURCE_WEIGHTS={}
for name,items in WEIGHTS.items():
    for idx,w in items: SOURCE_WEIGHTS.setdefault(idx,[]).append((name,w))

CONFIG={
 'dog':dict(fur=(.20,.105,.035),cream=(.55,.40,.23),hair=(.070,.033,.009),cloth=(.41,.43,.37),skin=(.50,.28,.17),iris=(.10,.13,.14),scale=1.035,head=1.08),
 'wolf':dict(fur=(.075,.105,.13),cream=(.34,.39,.40),hair=(.012,.009,.007),cloth=(.024,.060,.060),skin=(.40,.23,.13),iris=(.12,.055,.019),scale=1.06,head=1.01),
 'fox':dict(fur=(.38,.085,.018),cream=(.62,.48,.31),hair=(.10,.019,.004),cloth=(.018,.024,.032),skin=(.59,.37,.29),iris=(.08,.20,.24),scale=.995,head=.98)
}
def original(v): return Vector((v.x*.105,-v.z*.105,(v.y+8.1676)*.105))
def morph(p,c):
    q=p.copy()
    if q.z>1.49: q.x*=c['head']
    if 1.575<q.z<1.68 and abs(q.x)>.078:
        q.x=math.copysign(.078+(abs(q.x)-.078)*.25,q.x)
    if q.z<.105:
        center=math.copysign(.23,q.x); q.x=center+(q.x-center)*1.13; q.y*=1.08
    q*=c['scale']; return q
def material(name,col,rough=.7,noise=0):
    m=bpy.data.materials.new(name); m.diffuse_color=(*col,1); m.use_nodes=True
    bs=m.node_tree.nodes.get('Principled BSDF'); bs.inputs['Base Color'].default_value=(*col,1); bs.inputs['Roughness'].default_value=rough
    if noise:
        n=m.node_tree.nodes.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=420
        bump=m.node_tree.nodes.new('ShaderNodeBump'); bump.inputs['Strength'].default_value=.16; bump.inputs['Distance'].default_value=noise
        m.node_tree.links.new(n.outputs['Fac'],bump.inputs['Height']); m.node_tree.links.new(bump.outputs['Normal'],bs.inputs['Normal'])
    return m
def object_mesh(name,verts,faces,mat):
    data=bpy.data.meshes.new(name); data.from_pydata(verts,[],faces); data.update()
    obj=bpy.data.objects.new(name,data); bpy.context.collection.objects.link(obj)
    if mat: data.materials.append(mat)
    for f in data.polygons: f.use_smooth=True
    return obj
def active(obj):
    bpy.ops.object.select_all(action='DESELECT'); obj.select_set(True); bpy.context.view_layer.objects.active=obj
def smooth(obj,levels=1):
    active(obj); mod=obj.modifiers.new('Subdivision surface','SUBSURF'); mod.levels=levels; bpy.ops.object.modifier_apply(modifier=mod.name)
def bind(obj,rig,bone=None):
    obj.parent=rig
    if bone:
        g=obj.vertex_groups.new(name=bone); g.add(list(range(len(obj.data.vertices))),1,'REPLACE')
    mod=obj.modifiers.new('Skeleton','ARMATURE'); mod.object=rig
def curve_points(points,steps=4):
    result=[]; pts=list(map(Vector,points))
    for i in range(len(pts)-1):
        p0,p1,p2,p3=[pts[max(0,min(len(pts)-1,j))] for j in [i-1,i,i+1,i+2]]
        for k in range(steps):
            t=k/steps; result.append(.5*((2*p1)+(-p0+p2)*t+(2*p0-5*p1+4*p2-p3)*t*t+(-p0+3*p1-3*p2+p3)*t*t*t))
    return result+[pts[-1]]
def tube(name,points,radii,mat,sides=12):
    pts=curve_points(points); verts=[]; faces=[]
    for i,p in enumerate(pts):
        t=i/(len(pts)-1)*(len(radii)-1); k=min(int(t),len(radii)-2); f=t-k; radius=radii[k]*(1-f)+radii[k+1]*f
        direction=(pts[min(i+1,len(pts)-1)]-pts[max(0,i-1)]).normalized()
        axis=direction.cross(Vector((0,1,0)))
        if axis.length<.01: axis=direction.cross(Vector((1,0,0)))
        axis.normalize(); other=direction.cross(axis).normalized()
        for j in range(sides):
            a=j*2*math.pi/sides; verts.append(tuple(p+radius*(math.cos(a)*axis+math.sin(a)*other)))
    for i in range(len(pts)-1):
        for j in range(sides):
            a=i*sides+j; b=i*sides+(j+1)%sides; faces.append((a,b,b+sides,a+sides))
    faces.extend([tuple(range(sides-1,-1,-1)),tuple((len(pts)-1)*sides+j for j in range(sides))])
    return object_mesh(name,verts,faces,mat)
def ellipsoid(name,loc,radii,mat):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=20,location=loc)
    obj=bpy.context.object; obj.name=name; obj.scale=radii; bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    obj.data.materials.append(mat)
    for f in obj.data.polygons: f.use_smooth=True
    return obj
def skeleton(kind,c):
    data=bpy.data.armatures.new(kind+'_AnatomicalSkeleton'); rig=bpy.data.objects.new(kind+'_v2',data); bpy.context.collection.objects.link(rig); active(rig)
    bpy.ops.object.mode_set(mode='EDIT')
    def joint(name):
        ids=SKEL['joints'][name]; return morph(original(sum((RAW[i] for i in ids),Vector())/len(ids)),c)
    for name,spec in SKEL['bones'].items():
        bone=data.edit_bones.new(name); bone.head=joint(spec['head']); bone.tail=joint(spec['tail'])
        if (bone.tail-bone.head).length<.0001: bone.tail.z+=.001
    for name,spec in SKEL['bones'].items():
        if spec['parent']: data.edit_bones[name].parent=data.edit_bones[spec['parent']]
    parent='pelvis'
    if parent not in data.edit_bones: parent='root'
    for i,(a,b) in enumerate([((0,.06,.96),(0,.23,.80)),((0,.23,.80),(0,.38,.61)),((0,.38,.61),(0,.56,.70))]):
        bone=data.edit_bones.new('Tail'+str(i)); bone.head=morph(Vector(a),c); bone.tail=morph(Vector(b),c); bone.parent=data.edit_bones[parent if i==0 else 'Tail'+str(i-1)]
    bpy.ops.object.mode_set(mode='OBJECT'); rig.show_in_front=True
    return rig
def subset_from_obj(name,group,mat,c,predicate=lambda p:True):
    polys=[f for f in GROUPS[group] if predicate(sum((original(RAW[i]) for i,t in f),Vector())/len(f))]
    indices=sorted({i for f in polys for i,t in f}); mapping={idx:i for i,idx in enumerate(indices)}
    obj=object_mesh(name,[morph(original(RAW[i]),c) for i in indices],[[mapping[i] for i,t in f] for f in polys],mat)
    uv=obj.data.uv_layers.new(name='UVMap')
    for poly,src in zip(obj.data.polygons,polys):
        for loop,(idx,t) in zip(poly.loop_indices,src): uv.data[loop].uv=UV[t]
    return obj,indices
def source_skin_weights(obj,indices,rig):
    groups={n:obj.vertex_groups.new(name=n) for n in SKEL['bones']}
    for local,idx in enumerate(indices):
        weights=SOURCE_WEIGHTS.get(idx,[]); total=sum(w for n,w in weights)
        if not total: groups['root'].add([local],1,'REPLACE'); continue
        for name,w in weights: groups[name].add([local],w/total,'REPLACE')
    bind(obj,rig)
def nearest_weights(obj,body,rig):
    kd=KDTree(len(body.data.vertices))
    for v in body.data.vertices: kd.insert(v.co,v.index)
    kd.balance(); names={g.index:g.name for g in body.vertex_groups}; groups={n:obj.vertex_groups.new(name=n) for n in names.values()}
    for v in obj.data.vertices:
        _,idx,_=kd.find(v.co); values=body.data.vertices[idx].groups
        for g in values:
            if g.weight>.00001: groups[names[g.group]].add([v.index],g.weight,'REPLACE')
    bind(obj,rig)
def apply_rest_modifiers(obj):
    active(obj)
    for mod in list(obj.modifiers):
        if mod.type!='ARMATURE': bpy.ops.object.modifier_apply(modifier=mod.name)
def bake_body(body,kind,c):
    m=body.data.materials[0]; nt=m.node_tree; bs=nt.nodes.get('Principled BSDF')
    bs.inputs['Subsurface Weight'].default_value=.035
    tex=nt.nodes.new('ShaderNodeTexImage'); tex.image=bpy.data.images.load(str(TEX/(kind+'_face.png')),check_existing=True); tex.image.pack(); tex.extension='EXTEND'
    proj=body.data.uv_layers.new(name='PortraitProjection')
    for loop in body.data.loops:
        p=body.data.vertices[loop.vertex_index].co/c['scale']; p.x/=c['head'] if p.z>1.49 else 1
        u={'dog':.515+p.x*3.35,'wolf':.515+p.x*3.58,'fox':.50+p.x*3.65}[kind]
        v0,slope={'dog':(.04,3.78),'wolf':(.022,3.85),'fox':(.075,3.72)}[kind]
        lip_adjust={'dog':.043,'wolf':.055,'fox':-.012}[kind]*math.exp(-((p.z-1.548)/.023)**2)
        proj.data[loop.index].uv=(u,v0+(p.z-1.50)*slope+lip_adjust)
    uvnode=nt.nodes.new('ShaderNodeUVMap'); uvnode.uv_map='PortraitProjection'; nt.links.new(uvnode.outputs['UV'],tex.inputs['Vector'])
    colors=body.data.color_attributes.new(name='FaceMask',type='FLOAT_COLOR',domain='CORNER')
    for loop in body.data.loops:
        vert=body.data.vertices[loop.vertex_index]; p=vert.co/c['scale']
        front=max(0,min(1,(-vert.normal.y-.0)/.50)); height=max(0,min(1,(p.z-1.49)/.035)); side=max(0,min(1,(.09-abs(p.x))/.024))
        value=front*height*side; colors.data[loop.index].color=(value,value,value,1)
    attr=nt.nodes.new('ShaderNodeVertexColor'); attr.layer_name='FaceMask'
    mix=nt.nodes.new('ShaderNodeMixRGB'); mix.inputs[1].default_value=(*c['fur'],1)
    nt.links.new(attr.outputs['Color'],mix.inputs[0]); nt.links.new(tex.outputs['Color'],mix.inputs[2]); nt.links.new(mix.outputs[0],bs.inputs['Base Color'])
    body.data.uv_layers.active_index=0; body.data.uv_layers[0].active_render=True
    image=bpy.data.images.new(kind+'_body_albedo_v2',2048,2048,alpha=False); target=nt.nodes.new('ShaderNodeTexImage'); target.image=image; nt.nodes.active=target
    active(body); bpy.context.scene.render.engine='CYCLES'; bpy.context.scene.cycles.samples=1; bpy.context.scene.render.bake.margin=12
    bpy.ops.object.bake(type='DIFFUSE',pass_filter={'COLOR'})
    image.filepath_raw=str(TEX/(kind+'_body_albedo_v2.png')); image.file_format='PNG'; image.save(); image.pack()
    nt.links.new(target.outputs['Color'],bs.inputs['Base Color']); body.data.uv_layers.remove(proj)

def emit_strands(name,sources,count,mat,length,width,rig,bone=None,body=None,hair_kind=None,c=None):
    # Tapered mesh fibers keep the groom visible after FBX import, without particle addons.
    tris=[]; cumulative=[]; total=0
    for source,predicate in sources:
        source.data.calc_loop_triangles()
        for tri in source.data.loop_triangles:
            v=[source.data.vertices[i].co.copy() for i in tri.vertices]; center=sum(v,Vector())/3
            if not predicate(center): continue
            area=(v[1]-v[0]).cross(v[2]-v[0]).length*.5
            if area<1e-10: continue
            total+=area; cumulative.append(total); tris.append((v,tri.normal.copy()))
    if not tris: raise RuntimeError('No groom surface: '+name)
    verts=[]; faces=[]
    for k in range(count):
        tri,n=tris[bisect.bisect_left(cumulative,random.random()*total)]
        a=math.sqrt(random.random()); b=random.random(); p=tri[0]*(1-a)+tri[1]*(a*(1-b))+tri[2]*(a*b)
        jitter=Vector((random.uniform(-1,1),random.uniform(-1,1),random.uniform(-.3,.3)))
        strand_length=length*random.uniform(.65,1.25)
        if hair_kind=='fox':
            s=1 if p.x>0 else -1; scale=c['scale']
            angle=math.atan2(p.y/scale-.004,abs(p.x/scale)+.002)
            angle=max(-.75,min(1.46,angle+random.uniform(-.12,.12)))
            spread=random.uniform(.092,.119)
            x=s*spread*math.cos(angle); y=.016+spread*math.sin(angle)
            points=[p,p+Vector((s*.014,.001,.016))*scale,
                    Vector((x,y,1.65))*scale,
                    Vector((x*1.18,y+.003,1.49))*scale,
                    Vector((x*1.32,y+.014,1.30+random.uniform(-.055,.055)))*scale]
        elif hair_kind:
            direction=Vector((.45,.75,0)) if hair_kind=='dog' else Vector((random.uniform(-.65,.65),-.5,0))
            if p.z/c['scale']<1.67: strand_length*=.3; direction=Vector((0,.20,-.75))
            points=[p,p+n*strand_length*.50+direction*strand_length*.12,p+n*strand_length*.66+direction*strand_length*.45,p+n*strand_length*.22+direction*strand_length*.86]
        else:
            flow=Vector((0,.08,-.6))+jitter*.13
            points=[p,p+n*strand_length*.55+flow*strand_length*.15,p+n*strand_length*.8+flow*strand_length*.6]
        if hair_kind: points=curve_points(points,2 if hair_kind=='fox' else 3)
        start=len(verts)
        for j,q in enumerate(points):
            direction=(points[min(j+1,len(points)-1)]-points[max(0,j-1)]).normalized()
            axis=direction.cross(Vector((0,1,0)))
            if axis.length<.01: axis=direction.cross(Vector((1,0,0)))
            axis.normalize(); other=direction.cross(axis).normalized()
            radius=width*(1-j/(len(points)-1)*.94)*random.uniform(.85,1.1)
            for t in range(3): verts.append(tuple(q+radius*(math.cos(t*2*math.pi/3)*axis+math.sin(t*2*math.pi/3)*other)))
        for j in range(len(points)-1):
            for t in range(3):
                v=start+j*3+t; w=start+j*3+(t+1)%3; faces.append((v,w,w+3,v+3))
    obj=object_mesh(name,verts,faces,mat)
    if bone: bind(obj,rig,bone)
    else: nearest_weights(obj,body,rig)
    return obj

def soft_fur(obj,mat,count,length,predicate=None):
    # Dense native Blender hair is retained in the source file. Mesh fibers remain in FBX.
    active(obj); bpy.ops.object.particle_system_add()
    ps=obj.particle_systems[-1]; settings=ps.settings; settings.type='HAIR'
    settings.count=count; settings.hair_length=length; settings.hair_step=3
    settings.child_type='INTERPOLATED'; settings.child_percent=4; settings.rendered_child_count=18
    settings.root_radius=.7; settings.tip_radius=.07; settings.radius_scale=.00016
    settings.roughness_1=.003; settings.roughness_2=.002; settings.roughness_endpoint=.002
    settings.clump_factor=.1
    obj.data.materials.append(mat); settings.material=len(obj.data.materials)
    if predicate:
        group=obj.vertex_groups.new(name='FurDensity')
        for v in obj.data.vertices:
            if predicate(v.co): group.add([v.index],1,'REPLACE')
        ps.vertex_group_density=group.name

def ears(kind,c,rig,fur,inner):
    parts=[]; scale=c['scale']
    for s in [-1,1]:
        if kind=='dog':
            points=[(s*.08,.002,1.718),(s*.115,.015,1.745),(s*.14,-.007,1.69),(s*.13,-.025,1.62)]
            ear=tube(kind+'_FloppyEar',[[v*scale for v in p] for p in points],[r*scale for r in [.022,.033,.032,.003]],fur,20)
            # Flatten the ear thickness while preserving a curved, closed volume.
            for v in ear.data.vertices: v.co.y*=.55
            smooth(ear,1)
        else:
            points=[(s*.079,.005,1.72),(s*.105,.015,1.79),(s*.12,.02,1.86)]
            ear=tube(kind+'_PointedEar',[[v*scale for v in p] for p in points],[r*scale for r in [.037,.025,.001]],fur,24)
            for v in ear.data.vertices: v.co.y*=.47
            smooth(ear,1)
            inset=tube(kind+'_EarVelvet',[[v*scale for v in p] for p in [(s*.08,-.012,1.736),(s*.103,-.009,1.79),(s*.117,.001,1.842)]],[.018*scale,.012*scale,.0005],inner,16)
            for v in inset.data.vertices: v.co.y=-.010*scale+(v.co.y+.01*scale)*.35
            bind(inset,rig,'head'); parts.append(inset)
        bind(ear,rig,'head'); parts.append(ear)
    return parts

def create_character(kind,index):
    random.seed(733+index); c=CONFIG[kind]; scale=c['scale']; rig=skeleton(kind,c); parts=[]
    fur=material(kind+'_FurV2',c['fur'],.82,.0005); cream=material(kind+'_CreamV2',c['cream'],.84,.0005)
    cloth=material(kind+'_ClothV2',c['cloth'],.92,.00025); dark=material(kind+'_DarkV2',(.018,.023,.032),.9,.0002)
    hair=material(kind+'_HairV2',c['hair'],.76); hair.node_tree.nodes.get('Principled BSDF').inputs['Specular IOR Level'].default_value=.18
    inner=material(kind+'_EarInnerV2',tuple(v*.68 for v in c['cream']),.82)
    skin=material(kind+'_BodyV2',c['fur'],.70,.00012)
    body,ids=subset_from_obj(kind+'_ContinuousBody','body',skin,c); source_skin_weights(body,ids,rig); bake_body(body,kind,c)
    # Original anatomical topology is retained through subdivision; fingers remain continuous.
    smooth(body,1); parts.append(body)
    def top(p): return 1.00<p.z<1.505 and (abs(p.x)<.218 or p.z>1.285)
    def shorts(p): return .685<p.z<1.035 and abs(p.x)<.30
    for label,predicate,mat,offset in [('Sweatshirt',top,cloth,.014),('Shorts',shorts,dark,.012)]:
        garment,_=subset_from_obj(kind+'_'+label,'helper-tights',mat,c,predicate)
        bm=bmesh.new(); bm.from_mesh(garment.data)
        for v in bm.verts:
            if any(e.is_boundary for e in v.link_edges):
                if label=='Sweatshirt' and v.co.z/scale<1.04: v.co.z=1.00*scale
                if label=='Shorts' and v.co.z/scale<.75: v.co.z=.685*scale
        bm.to_mesh(garment.data); bm.free(); garment.data.update()
        # Keep the garment loose, with soft hem and compression folds.
        for v in garment.data.vertices:
            p=v.co/scale; edge=math.exp(-((p.z-(1.02 if label=='Sweatshirt' else .72))/.045)**2)
            fold=.0015*math.sin(p.z*115+p.x*40)+edge*.004*math.sin(p.x*105+p.z*30)
            v.co+=v.normal*(offset+fold)*scale
        smooth(garment,2)
        sol=garment.modifiers.new('Fabric thickness','SOLIDIFY'); sol.thickness=.003*scale
        apply_rest_modifiers(garment); nearest_weights(garment,body,rig); parts.append(garment)
    # Fur-bearing collar joins the head and garment instead of a row of separate tufts.
    collar=ellipsoid(kind+'_SoftCollar',morph(Vector((0,-.009,1.473)),c),(.061*scale,.059*scale,.040*scale),cream)
    bind(collar,rig,'neck01' if 'neck01' in rig.data.bones else 'head'); parts.append(collar)
    collar_fur=emit_strands(kind+'_CollarGroom',[(collar,lambda p:True)],2000,cream,.010*scale,.00028*scale,rig,bone='head'); parts.append(collar_fur)
    collar_fur.hide_render=True; collar_fur['render_proxy']=True; soft_fur(collar,cream,1400,.009*scale)
    ear_parts=ears(kind,c,rig,fur,inner); parts.extend(ear_parts)
    outer=[e for e in ear_parts if 'Velvet' not in e.name]
    ear_proxy=emit_strands(kind+'_EarGroom',[(e,lambda p:True) for e in outer],1700,fur,.009*scale,.00020*scale,rig,bone='head'); ear_proxy.hide_render=True; ear_proxy['render_proxy']=True; parts.append(ear_proxy)
    for e in outer: soft_fur(e,fur,1100,.009*scale)
    tail=tube(kind+'_TailV2',[morph(Vector(p),c) for p in [(0,.045,.94),(0,.20,.83),(0,.37,.61),(0,.53,.60),(0,.61,.72)]],[(.06 if kind=='fox' else .034)*scale,r:=.065*scale,(.07 if kind=='fox' else .047)*scale,.045*scale,.001],fur,24)
    smooth(tail,1); bind(tail,rig,'Tail0'); parts.append(tail)
    tail_proxy=emit_strands(kind+'_TailGroom',[(tail,lambda p:True)],3500,fur,.026*scale,.00025*scale,rig,bone='Tail0'); tail_proxy.hide_render=True; tail_proxy['render_proxy']=True; parts.append(tail_proxy)
    soft_fur(tail,fur,2400,.026*scale)
    # Hair cap follows the anatomical skull. Groom fibers replace the old molded strips.
    cap,capids=subset_from_obj(kind+'_HairScalp','body',hair,c,lambda p:p.z>(1.685 if p.y<.01 else 1.60) and abs(p.x)<.10)
    for v in cap.data.vertices: v.co+=v.normal*.003*scale
    smooth(cap,1); bind(cap,rig,'head'); parts.append(cap)
    parts.append(emit_strands(kind+'_HairStrands',[(cap,lambda p:True)],10000 if kind=='fox' else 8000,hair,.036*scale if kind=='dog' else .027*scale,.00017*scale,rig,bone='head',hair_kind=kind,c=c))
    def exposed(p):
        p=p/scale
        return p.z<.674 or (abs(p.x)>.288 and 1.00<p.z<1.30)
    body_proxy=emit_strands(kind+'_BodyGroom',[(body,exposed)],11000,fur,.009*scale,.00018*scale,rig,body=body); body_proxy.hide_render=True; body_proxy['render_proxy']=True; parts.append(body_proxy)
    soft_fur(body,fur,16000,.012*scale,exposed)
    # Separate eyeballs sit behind the anatomical eyelids, with actual iris/pupil geometry.
    white=material(kind+'_Sclera',(.40,.42,.40),.30); iris=material(kind+'_Iris',c['iris'],.40); pupil=material(kind+'_Pupil',(.002,.003,.004),.21)
    for side in ['L','R']:
        center=rig.data.bones['eye.'+side].head_local.copy(); radius=.0119*scale
        eye=ellipsoid(kind+'_Eye.'+side,center,(radius,radius,radius),white); bind(eye,rig,'eye.'+side); parts.append(eye)
        ir=ellipsoid(kind+'_Iris.'+side,center+Vector((0,-radius*.94,0)),(.0062*scale,.0016*scale,.0062*scale),iris); bind(ir,rig,'eye.'+side); parts.append(ir)
        pu=ellipsoid(kind+'_Pupil.'+side,center+Vector((0,-radius*1.07,0)),(.0023*scale,.00055*scale,.0023*scale),pupil); bind(pu,rig,'eye.'+side); parts.append(pu)
    # Familiar accessory from reference one; padded earcups rather than metal blobs.
    if kind=='dog':
        metal=material('Dog_Headphones',(.25,.27,.30),.32)
        for s in [-1,1]:
            e=ellipsoid('Headphone cup',morph(Vector((s*.076,-.045,1.46)),c),(.025*scale,.018*scale,.037*scale),metal); bind(e,rig,'spine01'); parts.append(e)
    # Check all meshes and a genuine finger deformation before export.
    finger=rig.pose.bones['finger2-1.L']; finger.rotation_mode='XYZ'
    candidate=body.vertex_groups['finger2-2.L'].index
    vertex=next(v.index for v in body.data.vertices if any(g.group==candidate and g.weight>.5 for g in v.groups))
    bpy.context.view_layer.update(); before=body.evaluated_get(bpy.context.evaluated_depsgraph_get()).data.vertices[vertex].co.copy()
    finger.rotation_euler.x=.6; bpy.context.view_layer.update(); after=body.evaluated_get(bpy.context.evaluated_depsgraph_get()).data.vertices[vertex].co.copy()
    assert (before-after).length>.0001, 'Finger deformation failed'
    finger.rotation_euler.x=0; bpy.context.view_layer.update()
    stats=dict(kind=kind,vertices=sum(len(o.data.vertices) for o in parts),triangles=sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in parts),bones=len(rig.data.bones),finger_deformation=True)
    for obj in parts:
        assert len(obj.vertex_groups)>0
        assert all(math.isfinite(v) for vertex in obj.data.vertices for v in vertex.co)
    active(rig)
    for obj in parts: obj.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(OUT/(kind+'_v2.fbx')),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='COPY',embed_textures=True)
    # A genuine connected hand and forearm mesh for the future first-person viewmodel.
    arms=body.copy(); arms.data=body.data.copy(); bpy.context.collection.objects.link(arms); arms.name=kind+'_ViewArmsV2'
    bm=bmesh.new(); bm.from_mesh(arms.data)
    remove=[v for v in bm.verts if abs(v.co.x/scale)<.275 or v.co.z/scale<.99 or v.co.z/scale>1.34]
    bmesh.ops.delete(bm,geom=remove,context='VERTS'); bm.to_mesh(arms.data); bm.free()
    arms_fur=body_proxy.copy(); arms_fur.data=body_proxy.data.copy(); bpy.context.collection.objects.link(arms_fur); arms_fur.name=kind+'_ViewArmsFurV2'
    bm=bmesh.new(); bm.from_mesh(arms_fur.data)
    bmesh.ops.delete(bm,geom=[v for v in bm.verts if abs(v.co.x/scale)<.27 or v.co.z/scale<.98 or v.co.z/scale>1.35],context='VERTS')
    bm.to_mesh(arms_fur.data); bm.free()
    active(rig); arms.select_set(True); arms_fur.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(OUT/(kind+'_viewarms_v2.fbx')),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='COPY',embed_textures=True)
    arms.hide_render=True; arms.hide_set(True); arms_fur.hide_render=True; arms_fur.hide_set(True)
    rig.location.x=(index-1)*1.15
    return rig,parts,stats

characters=[]; report=[]
for idx,kind in enumerate(['dog','wolf','fox']):
    if ONLY and kind not in ONLY: continue
    rig,parts,stats=create_character(kind,idx); characters.append((kind,rig,parts)); report.append(stats)
scene=bpy.context.scene; scene.render.engine='CYCLES'; scene.cycles.samples=32; scene.cycles.use_denoising=True; scene.cycles.max_bounces=5
try:
    prefs=bpy.context.preferences.addons['cycles'].preferences; prefs.compute_device_type='CUDA'; prefs.get_devices()
    for d in prefs.devices: d.use=d.type=='CUDA'
    if any(d.use for d in prefs.devices): scene.cycles.device='GPU'
except Exception as exc: print('GPU unavailable, using CPU:',exc)
scene.render.image_settings.file_format='PNG'; scene.render.resolution_x=1800; scene.render.resolution_y=1200; scene.render.resolution_percentage=100
scene.world.use_nodes=True; bg=scene.world.node_tree.nodes['Background']; bg.inputs[0].default_value=(.08,.09,.11,1); bg.inputs[1].default_value=.38
scene.view_settings.view_transform='AgX'
floor=material('Studio V2',(.032,.041,.055),.9)
bpy.ops.mesh.primitive_plane_add(size=200); bpy.context.object.data.materials.append(floor)
def area(name,pos,power,size,color):
    data=bpy.data.lights.new(name,'AREA'); data.energy=power; data.shape='DISK'; data.size=size; data.color=color
    obj=bpy.data.objects.new(name,data); scene.collection.objects.link(obj); obj.location=pos; obj.rotation_euler=(Vector((0,0,1.1))-obj.location).to_track_quat('-Z','Y').to_euler()
area('Softbox key',(-3,-4,4),450,4,(1,.88,.77)); area('Fill',(3,-1,3),260,3,(.75,.85,1)); area('Rim',(1,2,3.2),500,3,(.79,.88,1))
bpy.ops.object.camera_add(location=(.2,-6,2.45)); cam=bpy.context.object; scene.camera=cam; cam.data.type='ORTHO'; cam.data.ortho_scale=3.75
def aim(point): cam.rotation_euler=(Vector(point)-cam.location).to_track_quat('-Z','Y').to_euler()
aim((0,0,1.0))
bpy.ops.wm.save_as_mainfile(filepath=str(ART/('characters_v2.blend' if not ONLY else ONLY[0]+'_preview_v2.blend')))
scene.render.filepath=str(QA/'lineup_v2.png'); bpy.ops.render.render(write_still=True)
for kind,rig,parts in characters:
    for other,other_rig,other_parts in characters:
        for o in other_parts: o.hide_render=other!=kind or bool(o.get('render_proxy',False))
    s=CONFIG[kind]['scale']; scene.render.resolution_x=1100; scene.render.resolution_y=1200
    cam.data.ortho_scale=.56*s; cam.location=(rig.location.x+.065,-3,1.73*s); aim((rig.location.x,0,1.66*s))
    scene.render.filepath=str(QA/(kind+'_portrait_v2.png')); bpy.ops.render.render(write_still=True)
    cam.location=(rig.location.x+1.8,-3,1.78*s); aim((rig.location.x,0,1.65*s)); scene.render.filepath=str(QA/(kind+'_threequarter_v2.png')); bpy.ops.render.render(write_still=True)
    if kind=='dog':
        p=rig.data.bones['finger3-1.L'].head_local+rig.location; cam.location=p+Vector((.18,-1.3,.22)); cam.data.ortho_scale=.22; aim(p)
        scene.render.filepath=str(QA/'dog_hand_v2.png'); bpy.ops.render.render(write_still=True)
for kind,rig,parts in characters:
    for o in parts: o.hide_render=bool(o.get('render_proxy',False))
cam.data.ortho_scale=3.75; cam.location=(.2,-6,2.45); aim((0,0,1.0)); scene.render.resolution_x=1800; scene.render.resolution_y=1200
bpy.ops.wm.save_as_mainfile(filepath=str(ART/('characters_v2.blend' if not ONLY else ONLY[0]+'_preview_v2.blend')))
(QA/'mesh_report_v2.json').write_text(json.dumps(report,indent=2),encoding='utf8'); print('CHARACTERS_V2_OK',json.dumps(report))
