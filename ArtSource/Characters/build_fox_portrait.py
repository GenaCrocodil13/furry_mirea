"""FaceBuilder-based fox portrait. Run in the installed Blender workshop.
Keeps the fitted source head and references; adds an editable portrait collection.
"""
import bpy, bmesh, math, random, json, bisect
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from keentools.addon_config import fb_settings
from keentools.utils.materials import bake_tex

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'ArtSource/Characters/FaceBuilder'
QA = ROOT / 'QA/Characters'
rng = random.Random(314159)
scene = bpy.context.scene
settings = fb_settings()
source = settings.get_head(0).headobj
collection = bpy.data.collections.get('Fox Portrait')
if collection:
    for o in list(collection.objects): bpy.data.objects.remove(o, do_unlink=True)
    bpy.data.collections.remove(collection)
collection = bpy.data.collections.new('Fox Portrait')
scene.collection.children.link(collection)

def link(obj):
    for c in list(obj.users_collection): c.objects.unlink(obj)
    collection.objects.link(obj)
    return obj

def smooth(a,b,x):
    t=max(0,min(1,(x-a)/(b-a)))
    return t*t*(3-2*t)

def mesh(name, verts, faces, material):
    data=bpy.data.meshes.new(name);data.from_pydata(verts,[],faces);data.update()
    obj=bpy.data.objects.new(name,data);collection.objects.link(obj)
    data.materials.append(material)
    for p in data.polygons:p.use_smooth=True
    return obj

def material(name,color,rough=.45):
    mat=bpy.data.materials.new(name);mat.use_nodes=True
    bs=next(n for n in mat.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
    bs.inputs['Base Color'].default_value=(*color,1)
    bs.inputs['Roughness'].default_value=rough
    return mat,bs

def hairmaterial(name,color):
    mat=bpy.data.materials.new(name);mat.use_nodes=True
    nodes=mat.node_tree.nodes;nodes.clear()
    bs=nodes.new('ShaderNodeBsdfHairPrincipled');bs.parametrization='COLOR'
    bs.inputs['Color'].default_value=(*color,1)
    bs.inputs['Roughness'].default_value=.36
    bs.inputs['Radial Roughness'].default_value=.48
    out=nodes.new('ShaderNodeOutputMaterial');mat.node_tree.links.new(bs.outputs[0],out.inputs['Surface'])
    return mat

def strands(name,paths,mat,width):
    data=bpy.data.hair_curves.new(name)
    data.add_curves([len(path) for path in paths])
    data.set_types(type='CATMULL_ROM')
    data.attributes['position'].data.foreach_set('vector',[v for path in paths for p in path for v in p])
    radius=data.attributes.new(name='radius',type='FLOAT',domain='POINT')
    radius.data.foreach_set('value',[width*max(.025,(1-i/(len(path)-1))**.65) for path in paths for i in range(len(path))])
    data.materials.append(mat)
    obj=bpy.data.objects.new(name,data);collection.objects.link(obj)
    return obj

# Fit geometry is preserved; two complementary source views cover otherwise occluded skin.
for i,c in enumerate(settings.get_head(0).cameras):c.use_in_tex_baking=(i in (1,2))
settings.tex_width=settings.tex_height=2048
texname='Fox_TwoView_Colour'
if texname not in bpy.data.images:
    status=bake_tex(0,texname)
    assert status.success,status.error_message
photo=bpy.data.images[texname];photo.pack()
head=source.copy();head.data=source.data.copy();head.name='Fox_Portrait_Head';collection.objects.link(head)
head.hide_render=False;head.hide_set(False)
source.hide_render=True;source.hide_set(True)
for o in scene.objects:
    if o.name.startswith('MPFB_'):o.hide_render=True;o.hide_set(True)
bvh=BVHTree.FromObject(head,bpy.context.evaluated_depsgraph_get())

skin,bs=material('Fox Skin - photo detail and subsurface',(.56,.31,.23),.48)
bs.inputs['Subsurface Weight'].default_value=.085
bs.inputs['Subsurface Radius'].default_value=(1,.42,.24)
bs.inputs['Subsurface Scale'].default_value=.022
bs.inputs['IOR'].default_value=1.43
nt=skin.node_tree
tex=nt.nodes.new('ShaderNodeTexImage');tex.image=photo
mask=nt.nodes.new('ShaderNodeAttribute');mask.attribute_name='PhotoCoverage'
base=nt.nodes.new('ShaderNodeAttribute');base.attribute_name='SkinToFur'
mix=nt.nodes.new('ShaderNodeMixRGB')
valid=nt.nodes.new('ShaderNodeMath');valid.operation='MULTIPLY'
nt.links.new(mask.outputs['Fac'],valid.inputs[0]);nt.links.new(tex.outputs['Alpha'],valid.inputs[1])
nt.links.new(valid.outputs[0],mix.inputs[0]);nt.links.new(base.outputs['Color'],mix.inputs[1]);nt.links.new(tex.outputs['Color'],mix.inputs[2]);nt.links.new(mix.outputs[0],bs.inputs['Base Color'])
noise=nt.nodes.new('ShaderNodeTexNoise');noise.inputs['Scale'].default_value=360;noise.inputs['Detail'].default_value=2
bump=nt.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.17;bump.inputs['Distance'].default_value=.0013
nt.links.new(noise.outputs['Fac'],bump.inputs['Height']);nt.links.new(bump.outputs['Normal'],bs.inputs['Normal'])

def furmask(p):
    cheek=smooth(.41,.68,abs(p.x))*(1-smooth(.43,.82,p.z))
    neck=1-smooth(-1.22,-.84,p.z)
    back=smooth(-.38,.05,p.y)
    return max(cheek,neck,back)

coverage=head.data.attributes.new('PhotoCoverage','FLOAT','POINT')
tint=head.data.color_attributes.new(name='SkinToFur',type='FLOAT_COLOR',domain='POINT')
for v in head.data.vertices:
    p=v.co;f=furmask(p)
    eye_distance=min(math.hypot((p.x-.298)/.16,(p.z-.358)/.088),math.hypot((p.x+.253)/.16,(p.z-.358)/.088))
    eye_clear=smooth(.80,1.45,eye_distance)
    coverage.data[v.index].value=(1-f)*(1-smooth(.76,1.02,p.z))*(1-smooth(-.62,-.38,p.y))*smooth(-.68,-.46,p.z)*eye_clear*.88
    coat=Vector((.36,.17,.075)) if p.z>-.5 else Vector((.63,.48,.32))
    color=Vector((.55,.325,.255)).lerp(coat,f)
    tint.data[v.index].color=(*color,1)
head.data.materials.clear();head.data.materials.append(skin)
for poly in head.data.polygons:poly.use_smooth=True
sub=head.modifiers.new('Portrait surface smoothing','SUBSURF');sub.levels=1;sub.render_levels=1

def front_y(x,z):
    hit=bvh.ray_cast(Vector((x,-3,z)),Vector((0,1,0)))
    return hit[0].y if hit[0] else -.85

# Open the fitted orbital surfaces so full eyeballs sit behind the existing eyelids.
bm=bmesh.new();bm.from_mesh(head.data)
remove=[]
for face in bm.faces:
    p=face.calc_center_median()
    if p.y<-.68 and any(((p.x-cx)/.121)**2+((p.z-.358)/.048)**2<1 for cx in [-.253,.298]):remove.append(face)
bmesh.ops.delete(bm,geom=remove,context='FACES')
bm.to_mesh(head.data);bm.free();head.data.update()

eyemat,eye_bs=material('Eyes - grey green iris and wet sclera',(.5,.5,.45),.20)
eye_bs.inputs['Coat Weight'].default_value=.65
eye_bs.inputs['Coat Roughness'].default_value=.07
attr=eyemat.node_tree.nodes.new('ShaderNodeAttribute');attr.attribute_name='EyeColour'
eyemat.node_tree.links.new(attr.outputs['Color'],eye_bs.inputs['Base Color'])
lashmat=hairmaterial('Eyelashes - brown',(.027,.013,.009))
for side in [-1,1]:
    cx=.298 if side==1 else -.253;cz=.358
    cy=front_y(cx,cz)+.125
    vs=[];fs=[];colors=[];upper=[];lower=[]
    for i in range(101):
        u=i/100; x=cx+(u-.5)*.235;arc=math.sin(math.pi*u)**.78
        tilt=side*(x-cx)*.06
        top=cz+.048*arc+tilt;bottom=cz-.039*arc+tilt
        upper.append(Vector((x,front_y(x,top)-.005,top)))
        lower.append(Vector((x,front_y(x,bottom)-.005,bottom)))
    for row in range(65):
        theta=math.pi*row/64
        for column in range(129):
            angle=math.tau*column/128
            r=.123*math.sin(theta);x=cx+r*math.cos(angle);z=cz+r*math.sin(angle)
            y=cy-.123*math.cos(theta)
            if theta<math.pi/2:y-=.006*(1-smooth(.035,.068,r))
            vs.append((x,y,z))
            if theta<math.pi/2 and r<.021:col=(.004,.005,.004)
            elif theta<math.pi/2 and r<.060:
                fibre=.65+.18*math.sin(angle*93+r*100)+.12*math.sin(angle*147-r*75)
                rim=1-smooth(.052,.060,r)
                col=tuple((.08,.115,.10)[k]*(.55+fibre)*rim+.012*(1-rim) for k in range(3))
            else:
                redness=smooth(.08,.123,r)*.08
                col=(.59,.565-redness,.515-redness)
            colors.append((*col,1))
            if row<64 and column<128:
                a=row*129+column;fs.append((a,a+129,a+130,a+1))
    eye=mesh('Fox Eye '+str(side),vs,fs,eyemat)
    ca=eye.data.color_attributes.new(name='EyeColour',type='FLOAT_COLOR',domain='POINT')
    for v,c in zip(ca.data,colors):v.color=c
    paths=[]
    for i in range(6,98,2):
        p=upper[i];length=rng.uniform(.026,.042)
        paths.append([p,p+Vector((side*.006,-length*.6,length*.5)),p+Vector((side*.016,-length,length*.65))])
    strands('Upper lashes '+str(side),paths,lashmat,.0011)
    browpaths=[]
    for k in range(165):
        u=rng.random();x=side*(.115+.35*u)
        z=.55+.042*math.sin(math.pi*u)-.046*u+rng.uniform(-.018,.018)*(1-u*.7)
        p=Vector((x,front_y(x,z)-.004,z))
        q=Vector((x+side*.032,front_y(x+side*.032,z+.008)-.006,z+.008))
        browpaths.append([p,p.lerp(q,.5)+Vector((0,-.003,.007)),q])
    strands('Eyebrow fibres '+str(side),browpaths,lashmat,.00085)

# Soft anatomically modelled fox pinnae with a recessed inner surface.
earmat,earbs=material('Fox ears - warm underfur',(.27,.092,.035),.66)
earbs.inputs['Subsurface Weight'].default_value=.04
innermat,innerbs=material('Fox ears - inner skin',(.38,.20,.16),.63)
ear_sources=[]
for side in [-1,1]:
    vs=[];fs=[]
    rows=25;cols=25
    for j in range(rows):
        t=j/(rows-1);width=.38*(1-t)**.75+.008
        center=side*(.53+.27*t)
        for i in range(cols):
            u=i/(cols-1)*2-1
            x=center+u*width;z=.91+.80*t-.075*u*u*(1-t)
            y=-.025+.12*t-.19*u*u*(1-t)+.12*(1-u*u)*math.sin(math.pi*t)
            vs.append((x,y,z))
            if j<rows-1 and i<cols-1:
                a=j*cols+i;fs.append((a,a+1,a+1+cols,a+cols))
    ear=mesh('Fox ear '+str(side),vs,fs,earmat)
    ear.data.materials.append(innermat)
    for p in ear.data.polygons:
        c=p.center
        if .12<(p.index//24)/24<.85 and 4<p.index%24<20:p.material_index=1
    sol=ear.modifiers.new('Ear thickness','SOLIDIFY');sol.thickness=.045
    su=ear.modifiers.new('Soft cartilage','SUBSURF');su.levels=2
    ear_sources.append(ear)

# Auburn hairstyle: continuous individual tapered fibres, with a centre part and loose waves.
hairmats=[hairmaterial('Auburn hair '+str(i),c) for i,c in enumerate([(.048,.009,.004),(.030,.005,.002),(.072,.016,.006)])]
capmat,capbs=material('Auburn hair roots',(.058,.014,.007),.57)
cap_vs=[];cap_fs=[];remap={}
for poly in head.data.polygons:
    points=[head.data.vertices[i].co for i in poly.vertices]
    if not all(p.z > .87-.22*smooth(-.5,.4,p.y) for p in points):continue
    face=[]
    for index in poly.vertices:
        if index not in remap:
            v=head.data.vertices[index];remap[index]=len(cap_vs);cap_vs.append(v.co+v.normal*.012)
        face.append(remap[index])
    cap_fs.append(face)
cap=mesh('Auburn scalp roots',cap_vs,cap_fs,capmat)
cap.hide_render=True;cap.hide_set(True)
cap_sub=cap.modifiers.new('Scalp smoothing','SUBSURF');cap_sub.levels=1
hairpaths=[[],[],[]]
center=Vector((0,0,.25))
for k in range(23000):
    phi=rng.uniform(-math.pi,math.pi)
    side=1 if phi>=0 else -1
    theta_max=.87+.88*smooth(.25,1.6,abs(phi))
    theta=rng.uniform(.035,theta_max)
    d=Vector((math.sin(theta)*math.sin(phi),-math.sin(theta)*math.cos(phi),math.cos(theta)))
    hit=bvh.ray_cast(center+d*3,-d)
    if not hit[0] or hit[0].z<.25:continue
    root=hit[0]+hit[1]*.014
    endz=rng.uniform(-2.3,-1.55)
    wave=math.sin(phi*9)*.7+rng.uniform(-.30,.30);length=rng.uniform(.90,1.07)
    flyaway=rng.random()<.045
    path=[]
    theta=min(theta,1.48)
    cap_length=(math.pi/2-theta)*1.08
    drop_length=.25-endz
    for j in range(32):
        t=j/31;distance=t*(cap_length+drop_length)
        a=min(math.pi/2,theta+distance/1.08)
        fall=max(0,(distance-cap_length)/drop_length)
        ph=phi+side*max(0,1.0-abs(phi))*smooth(theta,math.pi/2,a)
        x=.83*math.sin(a)*math.sin(ph)
        y=-.10-.98*math.sin(a)*math.cos(ph)
        z=.25+1.08*math.cos(a)-drop_length*fall
        x+=side*.095*math.sin(fall*7+wave)*smooth(0,.3,fall)
        y+=.08*math.sin(fall*7+wave)*smooth(0,.3,fall)
        if flyaway:
            x+=side*.065*math.sin(math.pi*t)
            y-=.035*math.sin(math.pi*t)
        point=root.lerp(Vector((x,y,z)),smooth(0,.13,t))
        if point.z>.52:
            radial=point-center;direction=radial.normalized()
            surface=bvh.ray_cast(center+direction*3,-direction)
            if surface[0] and radial.length<(surface[0]-center).length+.018:
                point=surface[0]+surface[1]*.018
        path.append(point)
    hairpaths[k%3].append(path)
for i,paths in enumerate(hairpaths):strands('Auburn groom '+str(i),paths,hairmats[i],.00125)

# Surface-sampled guard hairs and underfur. Density and length fade continuously into skin.
furmats=[hairmaterial('Fox fur copper',(.28,.10,.035)),hairmaterial('Fox fur cream',(.64,.46,.28)),hairmaterial('Fox fur dark tips',(.065,.025,.011))]
furpaths=[[],[],[]]
for obj in [head]+ear_sources:
    obj.data.calc_loop_triangles();tris=list(obj.data.loop_triangles)
    weights=[];total=0
    for tri in tris:total+=tri.area;weights.append(total)
    for k in range(39000 if obj==head else 11000):
        tri=tris[bisect.bisect_left(weights,rng.random()*total)]
        a,b,c=[obj.data.vertices[i] for i in tri.vertices]
        u=math.sqrt(rng.random());v=rng.random();p=a.co*(1-u)+b.co*(u*(1-v))+c.co*(u*v)
        n=(a.normal*(1-u)+b.normal*(u*(1-v))+c.normal*(u*v)).normalized()
        f=furmask(p) if obj==head else 1
        if rng.random()>f or (obj==head and p.z>.70):continue
        if obj!=head and n.y>0:n=-n
        length=rng.uniform(.023,.063)*(.25+.75*f)
        direction=(n*.58+Vector((math.copysign(.28,p.x),0,-.65))).normalized()
        if obj!=head:direction=(n*.45+Vector((math.copysign(.18,p.x),0,.8))).normalized();length*=1.2
        p+=n*.002
        path=[p,p+direction*length*.42+n*length*.18,p+direction*length+n*length*.1]
        cream=(obj==head and p.z<-.45) or (obj!=head and abs(p.x)<.84)
        index=1 if cream else (2 if rng.random()<.13 else 0)
        furpaths[index].append(path)
for i,paths in enumerate(furpaths):strands('Fox transition fur '+str(i),paths,furmats[i],.0007)

# A fitted dark collar and shoulder silhouette provide scale without a disconnected floating neck.
cloth,clothbs=material('Charcoal knit',(.014,.019,.024),.82)
nt=cloth.node_tree;n=nt.nodes.new('ShaderNodeTexNoise');n.inputs['Scale'].default_value=160
b=nt.nodes.new('ShaderNodeBump');b.inputs['Strength'].default_value=.22;b.inputs['Distance'].default_value=.003
nt.links.new(n.outputs['Fac'],b.inputs['Height']);nt.links.new(b.outputs['Normal'],clothbs.inputs['Normal'])
vs=[];fs=[]
rings=[(-1.30,.40,.35),(-1.45,.43,.38),(-1.67,.48,.42),(-1.85,.83,.48),(-2.04,1.30,.57),(-2.35,1.57,.65),(-2.70,1.58,.69)]
for j,(z,rx,ry) in enumerate(rings):
    for i in range(96):
        a=i/96*math.tau;vs.append((rx*math.cos(a),.08+ry*math.sin(a),z))
        if j:fs.append(((j-1)*96+i,(j-1)*96+(i+1)%96,j*96+(i+1)%96,j*96+i))
sweater=mesh('Fox charcoal sweater',vs,fs,cloth)
sub=sweater.modifiers.new('Soft knit silhouette','SUBSURF');sub.levels=2

def aim(obj,target):obj.rotation_euler=(Vector(target)-obj.location).to_track_quat('-Z','Y').to_euler()
for name,loc,power,size,color in [('Key softbox',(-3,-4,4),650,4,(1,.86,.73)),('Fill softbox',(3,-2,1),380,3,(.72,.84,1)),('Hair rim',(1,2,3),850,2,(1,.64,.40))]:
    data=bpy.data.lights.new(name,'AREA');data.energy=power;data.shape='DISK';data.size=size;data.color=color
    obj=bpy.data.objects.new(name,data);collection.objects.link(obj);obj.location=loc;aim(obj,(0,0,0))
camdata=bpy.data.cameras.new('Fox portrait camera');cam=bpy.data.objects.new('Fox portrait camera',camdata);collection.objects.link(cam)
cam.location=(2.5,-8,.65);camdata.lens=58;aim(cam,(0,-.1,-.30));scene.camera=cam
scene.world.use_nodes=True
background=next(n for n in scene.world.node_tree.nodes if n.type=='BACKGROUND');background.inputs['Color'].default_value=(.085,.10,.13,1);background.inputs['Strength'].default_value=.35
scene.render.engine='CYCLES';scene.cycles.samples=32;scene.cycles.use_denoising=True
prefs=bpy.context.preferences.addons['cycles'].preferences
try:
    prefs.compute_device_type='OPTIX';prefs.get_devices()
    for dev in prefs.devices:dev.use=dev.type=='OPTIX'
    scene.cycles.device='GPU'
except Exception:scene.cycles.device='CPU'
try:scene.view_settings.view_transform='AgX'
except TypeError:pass
scene.render.resolution_x=900;scene.render.resolution_y=1100;scene.render.resolution_percentage=70
scene.render.filepath=str(QA/'fox_portrait_v4_preview.png')
bpy.ops.object.select_all(action='DESELECT');head.hide_set(False);head.select_set(True);bpy.context.view_layer.objects.active=head
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':area.spaces.active.region_3d.view_perspective='CAMERA'
bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(OUT/'fox_portrait_v4.blend'))
print('FOX_PORTRAIT_BUILT',json.dumps({'objects':len(collection.objects),'hair_strands':sum(map(len,hairpaths)),'fur_strands':sum(map(len,furpaths))}),flush=True)
