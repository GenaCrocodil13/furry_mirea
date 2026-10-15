"""Blender 5.2: create editable character drafts, skinned FBX assets and review renders.
Run with blender --background --python this_file.py -- <project-root>.
Image files are used as UV textures; this script does not edit source photographs.
"""
import bpy, math, random, json, sys
from pathlib import Path
from mathutils import Vector

ROOT = Path(sys.argv[sys.argv.index('--') + 1])
OUT = ROOT / 'Assets/Characters/Models'
TEX = ROOT / 'Assets/Characters/Textures'
ART = ROOT / 'ArtSource/Characters'
QA = ROOT / 'QA/Characters'
for p in (OUT, TEX, ART, QA): p.mkdir(parents=True, exist_ok=True)
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
random.seed(52)
PARTS = []
RIG = None

def material(name, color, rough=.7, fur=False):
    m = bpy.data.materials.new(name); m.diffuse_color = (*color, 1); m.use_nodes = True
    bsdf = m.node_tree.nodes.get('Principled BSDF')
    bsdf.inputs['Base Color'].default_value = (*color, 1)
    bsdf.inputs['Roughness'].default_value = rough
    if fur:
        n = m.node_tree.nodes.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value = 140
        bump = m.node_tree.nodes.new('ShaderNodeBump'); bump.inputs['Strength'].default_value = .22; bump.inputs['Distance'].default_value = .012
        m.node_tree.links.new(n.outputs['Fac'], bump.inputs['Height']); m.node_tree.links.new(bump.outputs['Normal'], bsdf.inputs['Normal'])
    return m

def bind(obj, bone):
    obj.parent = RIG
    vg = obj.vertex_groups.new(name=bone); vg.add(list(range(len(obj.data.vertices))), 1, 'REPLACE')
    mod = obj.modifiers.new('Skin', 'ARMATURE'); mod.object = RIG
    PARTS.append(obj)
    return obj

def mesh(name, verts, faces, mat, bone=None, uv=None):
    data = bpy.data.meshes.new(name); data.from_pydata(verts, [], faces); data.update()
    obj = bpy.data.objects.new(name, data); bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    for p in data.polygons: p.use_smooth = True
    if uv:
        layer = data.uv_layers.new(name='UVMap')
        for poly in data.polygons:
            for loop in poly.loop_indices: layer.data[loop].uv = uv[data.loops[loop].vertex_index]
    if bone: bind(obj, bone)
    return obj

def ellipsoid(name, loc, scale, mat, bone, direction=None, seg=20, rings=12):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg, ring_count=rings, location=loc)
    obj=bpy.context.object; obj.name=name; obj.scale=scale
    if direction: obj.rotation_mode='QUATERNION'; obj.rotation_quaternion=Vector(direction).to_track_quat('Z','Y')
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    for p in obj.data.polygons: p.use_smooth=True
    return bind(obj,bone)

def tube(name, points, radii, mat, bone, sides=12, ellipse=1):
    if len(points)>=3:
        smooth_points=[]; smooth_radii=[]
        for k in range(len(points)-1):
            p0,p1,p2,p3=[Vector(points[max(0,min(len(points)-1,q))]) for q in [k-1,k,k+1,k+2]]
            for sample in range(4):
                t=sample/4
                smooth_points.append(tuple(.5*((2*p1)+(-p0+p2)*t+(2*p0-5*p1+4*p2-p3)*t*t+(-p0+3*p1-3*p2+p3)*t*t*t)))
                smooth_radii.append(radii[k]*(1-t)+radii[k+1]*t)
        points=smooth_points+[points[-1]]; radii=smooth_radii+[radii[-1]]
    verts=[]; uv=[]; faces=[]
    for i,p in enumerate(points):
        p=Vector(p)
        tangent=Vector(points[min(i+1,len(points)-1)])-Vector(points[max(i-1,0)])
        tangent.normalize(); axis=tangent.cross(Vector((0,1,0)))
        if axis.length<.01: axis=tangent.cross(Vector((1,0,0)))
        axis.normalize(); other=tangent.cross(axis).normalized()
        for j in range(sides):
            a=2*math.pi*j/sides
            verts.append(tuple(p+radii[i]*(math.cos(a)*axis+math.sin(a)*other*ellipse)))
            uv.append((j/sides,i/(len(points)-1)))
    for i in range(len(points)-1):
        for j in range(sides):
            a=i*sides+j; b=i*sides+(j+1)%sides; faces.append((a,b,b+sides,a+sides))
    faces.extend([tuple(range(sides-1,-1,-1)),tuple((len(points)-1)*sides+j for j in range(sides))])
    return mesh(name,verts,faces,mat,bone,uv)

def interpolate(profile,t):
    for i in range(len(profile)-1):
        a,b=profile[i:i+2]
        if a[0]<=t<=b[0]: return a[1]+(b[1]-a[1])*(t-a[0])/(b[0]-a[0])
    return profile[-1][1]

def face(kind,skin,width,height,zbase):
    image=bpy.data.images.load(str(TEX/(kind+'_face.png')),check_existing=True)
    image.pack()
    m=material(kind+'_HumanFace',skin,.78)
    nt=m.node_tree; bsdf=nt.nodes.get('Principled BSDF')
    tex=nt.nodes.new('ShaderNodeTexImage'); tex.image=image; tex.label='Identity reference, frontal UV projection'
    attr=nt.nodes.new('ShaderNodeVertexColor'); attr.layer_name='FaceBlend'
    mix=nt.nodes.new('ShaderNodeMixRGB'); mix.blend_type='MIX'; mix.inputs[1].default_value=(*skin,1)
    nt.links.new(attr.outputs['Color'],mix.inputs[0]); nt.links.new(tex.outputs['Color'],mix.inputs[2]); nt.links.new(mix.outputs[0],bsdf.inputs['Base Color'])
    # Nose, cheeks, chin and eye sockets are real volume, not a flat portrait plane.
    verts=[]; faces=[]; uvs=[]; blends=[]; ns=80; nr=48
    profile=[(0,.20),(.045,.5),(.12,.74),(.25,.90),(.45,1),(.65,.97),(.8,.9),(.92,.67),(1,.015)]
    for i in range(nr+1):
        t=i/nr; w=width*interpolate(profile,t)
        depth=.081*max(.10,math.sin(math.pi*t)**.40)
        for j in range(ns+1):
            a=-math.pi+2*math.pi*j/ns; x=math.sin(a)*w; c=math.cos(a)
            y=-c*depth
            if c>0:
                nose=.034*math.exp(-(x/.017)**2-((t-.355)/.085)**2)
                bridge=.012*math.exp(-(x/.012)**2-((t-.465)/.13)**2)
                lips=.009*math.exp(-(x/.039)**4-((t-.235)/.035)**2)
                cheeks=.007*(math.exp(-((x-.048)/.025)**2)+math.exp(-((x+.048)/.025)**2))*math.exp(-((t-.38)/.095)**2)
                sockets=.006*(math.exp(-((x-.038)/.022)**2)+math.exp(-((x+.038)/.022)**2))*math.exp(-((t-.51)/.04)**2)
                y-=(nose+bridge+lips+cheeks-sockets)*c**3
            verts.append((x,y,zbase+t*height))
            u_scale={'dog':.275,'wolf':.278,'fox':.225}[kind]
            v0,vscale={'dog':(.042,.93),'wolf':(.018,.95),'fox':(.085,.89)}[kind]
            uvs.append((.5+x/width*u_scale,v0+t*vscale))
            blends.append(max(0,min(1,(c-.12)/.52)))
    for i in range(nr):
        for j in range(ns):
            a=i*(ns+1)+j; faces.append((a,a+1,a+ns+2,a+ns+1))
    obj=mesh(kind+'_SculptedHumanHead',verts,faces,m,'Head',uvs)
    colors=obj.data.color_attributes.new(name='FaceBlend',type='FLOAT_COLOR',domain='CORNER')
    for loop in obj.data.loops:
        v=blends[loop.vertex_index]; colors.data[loop.index].color=(v,v,v,1)
    # Bake the projected reference and the side/back skin into a normal game UV atlas.
    # This avoids a Blender-only shader graph or mirrored faces on the back of the FBX head.
    obj.data.uv_layers[0].name='FaceProjection'
    source_uv=nt.nodes.new('ShaderNodeUVMap'); source_uv.uv_map='FaceProjection'; nt.links.new(source_uv.outputs['UV'],tex.inputs['Vector'])
    game_uv=obj.data.uv_layers.new(name='UVMap')
    for loop in obj.data.loops:
        row,col=divmod(loop.vertex_index,ns+1); game_uv.data[loop.index].uv=(col/ns,row/nr)
    obj.data.uv_layers.active_index=1
    game_uv.active_render=True
    baked=bpy.data.images.new(kind+'_head_albedo',width=1024,height=1024,alpha=False)
    target=nt.nodes.new('ShaderNodeTexImage'); target.image=baked; nt.nodes.active=target
    bpy.ops.object.select_all(action='DESELECT'); obj.select_set(True); bpy.context.view_layer.objects.active=obj
    bpy.context.scene.render.engine='CYCLES'; bpy.context.scene.cycles.samples=1
    bpy.context.scene.render.bake.margin=8
    bpy.ops.object.bake(type='DIFFUSE',pass_filter={'COLOR'})
    baked.filepath_raw=str(TEX/(kind+'_head_albedo.png')); baked.file_format='PNG'; baked.save(); baked.pack()
    nt.links.new(target.outputs['Color'],bsdf.inputs['Base Color'])
    # The export uses only the ordinary UVMap layer and a direct albedo texture.
    obj.data.uv_layers.remove(obj.data.uv_layers['FaceProjection'])
    return obj

def hair_cap(kind,mat,w,h,z):
    verts=[]; faces=[]; ns=48; rows=12
    for i in range(rows+1):
        for j in range(ns+1):
            a=-math.pi+2*math.pi*j/ns
            low=.40
            if math.cos(a)>.12:
                low=.79-.13*abs(math.sin(a))+.012*math.sin(a*19)
                if kind=='wolf': low=.75-.12*abs(math.sin(a))+.022*math.sin(a*15)
                if kind=='fox': low=.84-.23*abs(math.sin(a))**.7
            t=low+(1-low)*i/rows
            width=w*interpolate([(0,.2),(.4,1),(.7,.98),(.85,.9),(.95,.55),(1,.015)],t)
            depth=.088*max(.08,math.sin(math.pi*t)**.4)
            verts.append((math.sin(a)*width,-math.cos(a)*depth,z+t*h+.006))
    for i in range(rows):
        for j in range(ns):
            n=i*(ns+1)+j; faces.append((n,n+1,n+ns+2,n+ns+1))
    mesh(kind+'_HairCap',verts,faces,mat,'Head')

def ear(kind,side,fur,inner,z):
    x=side*.092
    if kind=='dog':
        points=[(x,.01,z+.22),(side*.153,.012,z+.27),(side*.177,-.005,z+.20),(side*.16,-.025,z+.11)]
        tube('Floppy ear',points,[.028,.04,.035,.008],fur,'Head',16,.48)
        tube('Ear lining',[(p[0],p[1]-.013,p[2]) for p in points[1:]], [.022,.022,.003],inner,'Head',12,.23)
    else:
        top=z+(.43 if kind=='fox' else .41)
        v=[(x-side*.036,.009,z+.25),(x+side*.067,.014,z+.25),(x+side*.027,.013,top),
           (x,.059,z+.25),(x+side*.032,.04,top-.008)]
        mesh('Pointed ear',v,[(0,2,1),(0,3,4,2),(1,2,4,3),(0,1,3)],fur,'Head')
        mesh('Ear velvet',[(x-side*.017,.006,z+.266),(x+side*.045,.008,z+.266),(x+side*.027,.009,top-.034)],[(0,2,1)],inner,'Head')

def make_rig(kind):
    global RIG
    data=bpy.data.armatures.new(kind+'_Skeleton'); RIG=bpy.data.objects.new(kind+'_Rig',data); bpy.context.collection.objects.link(RIG)
    bpy.context.view_layer.objects.active=RIG; RIG.select_set(True); bpy.ops.object.mode_set(mode='EDIT')
    def bone(n,a,b,parent=None):
        eb=data.edit_bones.new(n); eb.head=a; eb.tail=b
        if parent: eb.parent=data.edit_bones[parent]
    bone('Hips',(0,0,.89),(0,0,1.04))
    bone('Spine',(0,0,1.04),(0,0,1.23),'Hips'); bone('Chest',(0,0,1.23),(0,0,1.43),'Spine')
    bone('Neck',(0,0,1.43),(0,0,1.57),'Chest'); bone('Head',(0,0,1.57),(0,0,1.84),'Neck')
    for s,label in [(-1,'Right'),(1,'Left')]:
        shoulder=(s*.205,0,1.42); elbow=(s*.36,-.015,1.19); wrist=(s*.46,-.045,.99); tip=(s*.50,-.055,.895)
        bone(label+'Shoulder',(0,0,1.4),shoulder,'Chest')
        bone(label+'UpperArm',shoulder,elbow,label+'Shoulder'); bone(label+'LowerArm',elbow,wrist,label+'UpperArm'); bone(label+'Hand',wrist,tip,label+'LowerArm')
        for f,offset,length in [('Index',-.026,.085),('Middle',-.007,.092),('Ring',.013,.084),('Little',.032,.066)]:
            start=Vector(tip)+Vector((s*offset,0,0)); delta=Vector((s*.02,0,-length))
            for j in range(3): bone(label+f+str(j+1),start+delta*j/3,start+delta*(j+1)/3,label+'Hand' if j==0 else label+f+str(j))
        start=Vector(wrist)+Vector((-s*.026,-.005,-.04)); delta=Vector((-s*.045,-.016,-.063))
        for j in range(3): bone(label+'Thumb'+str(j+1),start+delta*j/3,start+delta*(j+1)/3,label+'Hand' if j==0 else label+'Thumb'+str(j))
        bone(label+'UpperLeg',(s*.105,0,.94),(s*.12,-.018,.52),'Hips')
        bone(label+'LowerLeg',(s*.12,-.018,.52),(s*.14,.045,.15),label+'UpperLeg')
        bone(label+'Foot',(s*.14,.045,.15),(s*.14,-.14,.065),label+'LowerLeg')
        bone(label+'Toes',(s*.14,-.14,.065),(s*.14,-.21,.055),label+'Foot')
    bone('Tail1',(0,.07,.93),(0,.24,.77),'Hips'); bone('Tail2',(0,.24,.77),(0,.42,.71),'Tail1'); bone('Tail3',(0,.42,.71),(0,.59,.89),'Tail2')
    bpy.ops.object.mode_set(mode='OBJECT'); RIG.show_in_front=True; RIG.select_set(False)

def hand(side,label,fur,pad,claw):
    a=Vector(RIG.data.bones[label+'Hand'].head_local); b=Vector(RIG.data.bones[label+'Hand'].tail_local)
    ellipsoid(label+' palm',(a+b)/2,(.047,.028,(b-a).length*.58),fur,label+'Hand',b-a)
    ellipsoid(label+' palm pad',(a+b)/2+Vector((0,-.024,0)),(.025,.008,.032),pad,label+'Hand',b-a)
    for finger in ['Index','Middle','Ring','Little','Thumb']:
        for j in range(1,4):
            n=label+finger+str(j); eb=RIG.data.bones[n]; p=eb.head_local; q=eb.tail_local
            r=.0105 if finger!='Little' else .0085
            ellipsoid(n+' fur',(p+q)/2,(r,r*.85,(q-p).length*.7),fur,n,q-p,12,8)
            if j==3:
                direction=(q-p).normalized()
                tube(n+' nail',[q-direction*.007,q+direction*.011],[r*.62,.001],claw,n,8,.65)

def join_by_material(objects,prefix):
    grouped={}
    for obj in objects: grouped.setdefault(obj.data.materials[0].name,[]).append(obj)
    result=[]
    for mat,group in grouped.items():
        bpy.ops.object.select_all(action='DESELECT')
        for obj in group: obj.select_set(True)
        bpy.context.view_layer.objects.active=group[0]
        if len(group)>1: bpy.ops.object.join()
        obj=bpy.context.object; obj.name=prefix+'_'+mat; result.append(obj)
    return result

def character(kind,index):
    global PARTS
    PARTS=[]; make_rig(kind)
    cfg={
      'dog':dict(fur=(.43,.27,.12),light=(.75,.61,.40),hair=(.16,.077,.027),skin=(.58,.34,.23),cloth=(.66,.65,.55),width=.108,height=.315),
      'wolf':dict(fur=(.17,.21,.23),light=(.47,.51,.51),hair=(.021,.018,.016),skin=(.51,.32,.20),cloth=(.035,.09,.095),width=.098,height=.325),
      'fox':dict(fur=(.54,.16,.047),light=(.82,.66,.43),hair=(.20,.039,.012),skin=(.66,.44,.35),cloth=(.024,.029,.035),width=.088,height=.315)
    }[kind]
    fur=material(kind+'_Fur',cfg['fur'],fur=True); light=material(kind+'_CreamFur',cfg['light'],fur=True)
    hair=material(kind+'_Hair',cfg['hair'],.83,fur=True); cloth=material(kind+'_Clothing',cfg['cloth'],.92)
    inner=material(kind+'_EarInner',tuple(c*.50 for c in cfg['light']))
    dark=material(kind+'_Dark',(.026,.03,.036),.67); pad=material(kind+'_PawPads',(.13,.077,.069),.75)
    steel=material(kind+'_Silver',(.31,.33,.35),.3)
    # A continuous lofted torso has weights transitioning between pelvis, spine and chest.
    pts=[(0,0,.88),(0,0,.99),(0,0,1.12),(0,0,1.28),(0,0,1.42),(0,0,1.46)]
    body=tube(kind+'_Torso',pts,[.15,.18,.16,.20,.22,.15],cloth,'Spine',32,.60)
    body.vertex_groups.clear()
    groups={n:body.vertex_groups.new(name=n) for n in ['Hips','Spine','Chest']}
    for v in body.data.vertices:
        z=v.co.z
        if z<1.1: factor=max(0,min(1,(z-.95)/.15)); names=('Hips','Spine')
        else: factor=max(0,min(1,(z-1.1)/.20)); names=('Spine','Chest')
        groups[names[0]].add([v.index],1-factor,'REPLACE'); groups[names[1]].add([v.index],factor,'REPLACE')
    ellipsoid('Neck ruff',(0,0,1.5),(.070,.059,.073),light,'Neck')
    for i in range(13):
        a=i/12*math.pi; end=1.448+random.random()*.028
        tube('Ruff tuft',[(math.cos(a)*.057,-.012-math.sin(a)*.044,1.515),
                         (math.cos(a)*.068,-.018-math.sin(a)*.05,1.48),
                         (math.cos(a)*.079,-.024-math.sin(a)*.044,end)], [.014,.017,.001],light,'Neck',10)
    # Hoodie collar, seam and pocket reinforce the clothing references without hiding the paws.
    ellipsoid('Hood',(0,.045,1.43),(.165,.093,.095),cloth,'Chest')
    tube('Zip seam',[(0,-.128,1.09),(0,-.129,1.30),(0,-.083,1.43)],[.006,.006,.006],dark,'Chest',6)
    for s in [-1,1]:
        tube('Pocket edge',[(s*.035,-.116,1.095),(s*.13,-.096,1.13)],[.005,.005],dark,'Spine',6)
        tube('Hood cord',[(s*.038,-.09,1.43),(s*.042,-.139,1.30)],[.004,.003],light,'Chest',6)
    for s,label in [(-1,'Right'),(1,'Left')]:
        for bone,radius,mat in [(label+'UpperArm',.067,cloth),(label+'LowerArm',.048,fur),(label+'UpperLeg',.083,fur),(label+'LowerLeg',.059,fur)]:
            eb=RIG.data.bones[bone]; a=eb.head_local; b=eb.tail_local
            tube(bone+' surface',[a,a.lerp(b,.3),a.lerp(b,.8),b],[radius*.83,radius,radius*.77,radius*.69],mat,bone,20)
            ellipsoid(bone+' joint',a,(radius*.83,)*3,mat,bone,seg=16,rings=10)
        eb=RIG.data.bones[label+'UpperLeg']; a=eb.head_local; b=eb.tail_local
        tube('Shorts',[a,a.lerp(b,.45),a.lerp(b,.58)],[.092,.095,.087],dark,label+'UpperLeg',20)
        for k in range(3):
            tube('Forearm fur tuft',[(s*(.405+k*.019),.004,1.14-k*.037),(s*(.46+k*.013),.012,1.08-k*.037)],[.018,.001],fur,label+'LowerArm',8)
        hand(s,label,fur,pad,dark)
        ellipsoid(label+' paw',(s*.14,-.045,.086),(.078,.127,.077),fur,label+'Foot')
        for i in range(3):
            x=s*.14+(i-1)*.047
            ellipsoid('Toe',(x,-.146,.057),(.03,.06,.043),light,label+'Toes',seg=16,rings=10)
            tube('Toe claw',[(x,-.188,.06),(x,-.216,.041)],[.012,.001],dark,label+'Toes',8)
    # Tail follows three deform bones, with a species-specific silhouette and tip.
    tp=[(0,.075,.95),(0,.22,.80),(0,.41,.72),(0,.57,.80),(0,.64,1.02)]
    radii=[.049,.076,.087,.062,.004] if kind=='fox' else [.035,.054,.054,.04,.004]
    tail=tube(kind+'_Tail',tp,radii,fur,'Tail1',20)
    tail.vertex_groups.clear()
    for n in ['Tail1','Tail2','Tail3']: tail.vertex_groups.new(name=n)
    for v in tail.data.vertices:
        n='Tail1' if v.co.y<.26 else 'Tail2' if v.co.y<.45 else 'Tail3'
        tail.vertex_groups[n].add([v.index],1,'REPLACE')
    tube('Tail tip',tp[-2:], [radii[-2]*1.015,.001],light if kind!='wolf' else dark,'Tail3',20)
    z=1.54; face(kind,cfg['skin'],cfg['width'],cfg['height'],z)
    hair_cap(kind,hair,cfg['width']*1.05,cfg['height'],z)
    for s in [-1,1]: ear(kind,s,fur,inner,z)
    if kind in ['dog','wolf']:
        for i in range(32):
            x=random.uniform(-.073,.073); y=random.uniform(-.06,.055)
            top=z+cfg['height']*(.92-.10*abs(x)/.073)
            if kind=='dog': points=[(x,y,top-.012),(x-.008,y-.004,top+.024),(x+.018,y+.013,top+.042),(x+.044,y+.037,top+.016)]
            else: points=[(x,y,top-.012),(x+.009,y-.011,top+.019),(x+.018,y-.04,top+.012),(x+.016,y-.063,top-.025)]
            tube('Hair lock',points,[.013,.018,.015,.0015],hair,'Head',10,.8)
        if kind=='dog':
            # Recognizable headphones sit around the neck, leaving the ears and hair visible.
            for s in [-1,1]: ellipsoid('Headphone cup',(s*.133,-.063,1.46),(.034,.03,.055),steel,'Chest')
            tube('Headphone band',[(-.13,-.02,1.46),(-.08,.068,1.39),(0,.09,1.37),(.08,.068,1.39),(.13,-.02,1.46)],[.013]*5,dark,'Chest',10)
    else:
        for s in [-1,1]:
            for i in range(13):
                x=s*(.057+i*.0045); y=-.057+i*.012
                points=[(s*.010,y*.45,z+.308),(x,-.035+i*.012,z+.24),(s*(.081+i*.006),-.025+i*.012,z+.12),(s*(.12+i*.004),-.045+i*.016,1.42),(s*(.13+i*.004),-.016+i*.017,1.27+random.random()*.08)]
                tube('Long auburn lock',points,[.008,.018,.020,.020,.001],hair,'Head',12,.52)
    # Consolidate pieces per material to keep the in-game renderer count reasonable.
    arm_bones={b.name for b in RIG.data.bones if any(s in b.name for s in ['Arm','Hand','Index','Middle','Ring','Little','Thumb'])}
    arm_copies=[]
    for obj in PARTS:
        if any(g.name in arm_bones for g in obj.vertex_groups):
            duplicate=obj.copy(); duplicate.data=obj.data.copy(); bpy.context.collection.objects.link(duplicate); arm_copies.append(duplicate)
    arms=join_by_material(arm_copies,kind+'_ViewArms')
    for obj in arms: obj.hide_render=True
    PARTS=join_by_material(PARTS,kind+'_Body')
    # Verify that rotating a finger bone actually deforms weighted vertices.
    test_mesh=next(o for o in PARTS if o.vertex_groups.get('LeftIndex1') is not None)
    group_index=test_mesh.vertex_groups['LeftIndex1'].index
    vertex_index=next(v.index for v in test_mesh.data.vertices if any(g.group==group_index and g.weight>.5 for g in v.groups))
    bpy.context.view_layer.update()
    deps=bpy.context.evaluated_depsgraph_get()
    before=test_mesh.evaluated_get(deps).data.vertices[vertex_index].co.copy()
    finger=RIG.pose.bones['LeftIndex1']; finger.rotation_mode='XYZ'; finger.rotation_euler.x=.7
    bpy.context.view_layer.update()
    after=test_mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()).data.vertices[vertex_index].co.copy()
    assert (before-after).length>.0001, 'Finger skin did not deform'
    finger.rotation_euler.x=0; bpy.context.view_layer.update()
    # Keep the source editable, export skinned parts with a single armature.
    stats={'kind':kind,'vertices':sum(len(o.data.vertices) for o in PARTS),'triangles':sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in PARTS),'bones':len(RIG.data.bones),'meshes':len(PARTS)}
    assert all(len(o.vertex_groups)>0 for o in PARTS)
    assert all(all(math.isfinite(c) for c in v.co) for o in PARTS for v in o.data.vertices)
    bpy.ops.object.select_all(action='DESELECT'); RIG.select_set(True)
    for o in PARTS: o.select_set(True)
    bpy.context.view_layer.objects.active=RIG
    bpy.ops.export_scene.fbx(filepath=str(OUT/(kind+'_v1.fbx')),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='COPY',embed_textures=True)
    # Separate arms reuse the skeleton so later viewmodel animation can use identical bone names.
    bpy.ops.object.select_all(action='DESELECT'); RIG.select_set(True)
    for o in arms: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(OUT/(kind+'_viewarms_v1.fbx')),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='COPY',embed_textures=True)
    stats['view_arm_meshes']=len(arms)
    stats['finger_deformation_checked']=True
    for obj in arms: obj.hide_set(True)
    RIG.location.x=(index-1)*1.25
    return RIG,list(PARTS),stats

characters=[]; stats=[]
for index,kind in enumerate(['dog','wolf','fox']):
    rig,parts,info=character(kind,index); characters.append((rig,parts)); stats.append(info)

# Render an actual Blender review scene, not a generated concept image.
scene=bpy.context.scene; scene.render.engine='BLENDER_EEVEE'
scene.render.resolution_x=1800; scene.render.resolution_y=1100; scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG'; scene.render.film_transparent=False
scene.world.color=(.09,.09,.09)
scene.world.use_nodes=True; scene.world.node_tree.nodes['Background'].inputs[0].default_value=(.065,.08,.095,1)
scene.world.node_tree.nodes['Background'].inputs[1].default_value=.45
scene.view_settings.view_transform='AgX'
stage=material('Studio floor',(.045,.058,.07),.8)
bpy.ops.mesh.primitive_plane_add(size=200); bpy.context.object.name='Studio floor'; bpy.context.object.data.materials.append(stage)
def area(name,pos,power,size,color):
    data=bpy.data.lights.new(name,'AREA'); data.energy=power; data.shape='DISK'; data.size=size; data.color=color
    obj=bpy.data.objects.new(name,data); scene.collection.objects.link(obj); obj.location=pos; obj.rotation_euler=(Vector((0,0,1))-obj.location).to_track_quat('-Z','Y').to_euler()
area('Large warm key',(-3,-4,5),550,5,(1,.88,.75))
area('Cool fill',(3,-2,3),400,4,(.72,.84,1))
area('Rim',(0,3,4),650,3,(.77,.91,1))
bpy.ops.object.camera_add(location=(.1,-7,2.6)); camera=bpy.context.object; camera.name='Review camera'; scene.camera=camera
camera.data.type='ORTHO'; camera.data.ortho_scale=4.1
def aim(point): camera.rotation_euler=(Vector(point)-camera.location).to_track_quat('-Z','Y').to_euler()
aim((0,0,1.02))
for index,label in enumerate(['01 / DOG','02 / WOLF','03 / FOX']):
    bpy.ops.object.text_add(location=((index-1)*1.25,-.40,.005))
    text=bpy.context.object; text.name=label; text.data.body=label; text.data.align_x='CENTER'; text.data.size=.075; text.data.extrude=0
    text.data.materials.append(material(label,(.6,.71,.72)))
bpy.ops.wm.save_as_mainfile(filepath=str(ART/'characters_v1.blend'))
scene.render.filepath=str(QA/'lineup_v1.png'); bpy.ops.render.render(write_still=True)
for index,(rig,parts) in enumerate(characters):
    kind=['dog','wolf','fox'][index]
    for other,otherparts in characters:
        for obj in otherparts: obj.hide_render=other!=rig
    scene.render.resolution_x=1000; scene.render.resolution_y=1100
    camera.location=(rig.location.x+.12,-3,1.83); camera.data.ortho_scale=.64; aim((rig.location.x,0,1.73))
    scene.render.filepath=str(QA/(kind+'_portrait_v1.png')); bpy.ops.render.render(write_still=True)
    camera.location=(rig.location.x+2.2,-3,1.85); camera.data.ortho_scale=.72; aim((rig.location.x,0,1.71))
    scene.render.filepath=str(QA/(kind+'_threequarter_v1.png')); bpy.ops.render.render(write_still=True)
    if kind=='dog':
        camera.location=(rig.location.x+.70,-2,1.05); camera.data.ortho_scale=.39; aim((rig.location.x+.47,-.03,.96))
        scene.render.filepath=str(QA/'dog_hand_v1.png'); bpy.ops.render.render(write_still=True)
for rig,parts in characters:
    for obj in parts: obj.hide_render=False
camera.location=(.1,-7,2.6); camera.data.ortho_scale=4.1; aim((0,0,1.02))
scene.render.resolution_x=1800; scene.render.resolution_y=1100
bpy.ops.wm.save_as_mainfile(filepath=str(ART/'characters_v1.blend'))
(QA/'mesh_report.json').write_text(json.dumps(stats,indent=2),encoding='utf8')
print('CHARACTERS_BUILD_OK',json.dumps(stats))
