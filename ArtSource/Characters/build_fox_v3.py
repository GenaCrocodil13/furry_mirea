"""Fox likeness revision using the user's four explicitly assigned references.
Reuses v2 mesh/rig helpers; saves separate v3 files, leaving v2 unchanged.
blender -b --python build_fox_v3.py -- PROJECT_ROOT
"""
from pathlib import Path
import sys

root=Path(sys.argv[sys.argv.index('--')+1])
# Load the existing generator's definitions without its three-character run.
source=(root/'ArtSource/Characters/build_characters_v2.py').read_text(encoding='utf8')
definitions=source.split('characters=[]; report=[]',1)[0]
exec(compile(definitions.replace('_v2','_v3').replace('V2','V3'),str(root/'ArtSource/Characters/build_characters_v2.py'),'exec'),globals())

CONFIG['fox'].update(head=1.0,hair=(.072,.023,.010),iris=(.12,.16,.14),skin=(.53,.31,.23))
base_morph=morph
base_subset=subset_from_obj
base_strands=emit_strands

def smoothstep(a,b,x):
    t=max(0,min(1,(x-a)/(b-a))); return t*t*(3-2*t)

def bell(x,center,width): return math.exp(-((x-center)/width)**2)

def morph(p,c):
    q=base_morph(p,c)/c['scale']
    if q.z>1.49:
        front=1-smoothstep(-.11,-.055,p.y)
        # Cheek volume, narrower lower jaw and a less square chin.
        q.x*=1+front*(.045*bell(p.z,1.591,.030)-.07*bell(p.z,1.526,.021))
        q.y-=front*.003*bell(abs(p.x),.046,.022)*bell(p.z,1.59,.032)
        # Longer projecting nasal bridge/tip visible in reference 3.
        nose=front*bell(p.x,0,.013)
        q.y-=nose*(.006*bell(p.z,1.586,.014)+.003*bell(p.z,1.610,.018))
        q.z-=nose*.002*bell(p.z,1.586,.016)
        # Slightly narrower lips; soften the square jaw silhouette.
        q.x*=1-.10*front*bell(p.z,1.552,.010)*bell(p.x,0,.03)
        q.y+=.002*front*bell(p.z,1.513,.014)
        eye=bell(abs(p.x),.0323,.015)*bell(p.z,1.6224,.012)*front
        q.z+=(p.z-1.6224)*.20*eye
    return q*c['scale']

def subset_from_obj(name,group,mat,c,predicate=lambda p:True):
    if name.endswith('_HairScalp'):
        # Skull centre is behind the face at y=-.08, not at the world origin.
        def predicate(p):
            front=1-smoothstep(-.125,-.045,p.y)
            hairline=1.565+front*.133-.010*bell(abs(p.x),.066,.02)
            return p.z>hairline and abs(p.x)<.092
    return base_subset(name,group,mat,c,predicate)

def fur_amount(p):
    # Human central face, soft cheek/temple boundary, fur beneath the jaw.
    side=smoothstep(.047,.083,abs(p.x))
    back=smoothstep(-.111,-.056,p.y)
    neck=1-smoothstep(1.482,1.522,p.z)
    return max(side,back,neck)*(1-smoothstep(1.69,1.73,p.z))

def bake_body(body,kind,c):
    nt=body.data.materials[0].node_tree; bs=nt.nodes.get('Principled BSDF')
    bs.inputs['Subsurface Weight'].default_value=.045
    bs.inputs['Roughness'].default_value=.62
    tex=nt.nodes.new('ShaderNodeTexImage'); tex.image=bpy.data.images.load(str(TEX/'fox_face_v3.png')); tex.image.pack(); tex.extension='EXTEND'
    proj=body.data.uv_layers.new(name='PortraitProjection')
    # Manually measured feature anchors on the generated frontal reference.
    anchors=[(1.49,.065),(1.508,.110),(1.553,.255),(1.583,.367),(1.6224,.537),(1.653,.630),(1.698,.805),(1.75,.96)]
    def vertical(z):
        for (za,va),(zb,vb) in zip(anchors,anchors[1:]):
            if z<=zb: return va+(vb-va)*(z-za)/(zb-za)
        return .96
    outline=[(.06,.065),(.11,.12),(.20,.175),(.30,.215),(.40,.245),(.54,.265),(.65,.25),(.80,.225),(.96,.10)]
    def halfwidth(v):
        for (a,wa),(b,wb) in zip(outline,outline[1:]):
            if v<=b: return wa+(wb-wa)*(v-a)/(b-a)
        return .10
    mask=body.data.color_attributes.new(name='PortraitMaskV3',type='FLOAT_COLOR',domain='CORNER')
    tint=body.data.color_attributes.new(name='SkinFurV3',type='FLOAT_COLOR',domain='CORNER')
    for loop in body.data.loops:
        vertex=body.data.vertices[loop.vertex_index]; p=vertex.co/c['scale']
        u=.498+p.x*(3.72-.55*bell(p.z,1.545,.03)); v=vertical(p.z)
        proj.data[loop.index].uv=(u,v)
        front=1-smoothstep(-.105,-.060,p.y)
        face=(1-smoothstep(.052,.081,abs(p.x)))*smoothstep(1.492,1.518,p.z)*(1-smoothstep(1.688,1.725,p.z))*front
        # Fade before the photo silhouette so gray background never reaches the jaw.
        boundary=halfwidth(v); face*=1-smoothstep(boundary-.035,boundary,abs(u-.498))
        mask.data[loop.index].color=(face,face,face,1)
        head=smoothstep(1.46,1.51,p.z)
        f=fur_amount(p)
        skin=Vector(c['skin']); coat=Vector(c['fur'])
        # Cream peach root colour avoids the old abrupt saturated orange edge.
        softcoat=Vector((.42,.23,.125)).lerp(coat,.35)
        col=coat.lerp(skin.lerp(softcoat,f*.78),head)
        tint.data[loop.index].color=(*col,1)
    uv=nt.nodes.new('ShaderNodeUVMap'); uv.uv_map=proj.name; nt.links.new(uv.outputs['UV'],tex.inputs['Vector'])
    attr=nt.nodes.new('ShaderNodeVertexColor'); attr.layer_name=mask.name
    base=nt.nodes.new('ShaderNodeVertexColor'); base.layer_name=tint.name
    mix=nt.nodes.new('ShaderNodeMixRGB'); nt.links.new(attr.outputs['Color'],mix.inputs[0]); nt.links.new(base.outputs['Color'],mix.inputs[1]); nt.links.new(tex.outputs['Color'],mix.inputs[2]); nt.links.new(mix.outputs[0],bs.inputs['Base Color'])
    body.data.uv_layers.active_index=0; body.data.uv_layers[0].active_render=True
    atlas=bpy.data.images.new('fox_body_albedo_v3',2048,2048,alpha=False)
    target=nt.nodes.new('ShaderNodeTexImage'); target.image=atlas; nt.nodes.active=target
    active(body); bpy.context.scene.render.engine='CYCLES'; bpy.context.scene.cycles.samples=1; bpy.context.scene.render.bake.margin=12
    bpy.ops.object.bake(type='DIFFUSE',pass_filter={'COLOR'})
    atlas.filepath_raw=str(TEX/'fox_body_albedo_v3.png'); atlas.file_format='PNG'; atlas.save(); atlas.pack()
    nt.links.new(target.outputs['Color'],bs.inputs['Base Color']); body.data.uv_layers.remove(proj)

def emit_strands(name,sources,count,mat,length,width,rig,bone=None,body=None,hair_kind=None,c=None):
    if hair_kind!='fox': return base_strands(name,sources,count,mat,length,width,rig,bone,body,hair_kind,c)
    # Individual continuous curves distributed around the actual skull, with a part.
    verts=[]; faces=[]; colors=[]; scale=c['scale']; count=18000
    scalp=sources[0][0]; scalp.data.calc_loop_triangles()
    triangles=[]; areas=[]; area=0
    for tri in scalp.data.loop_triangles:
        points=[scalp.data.vertices[i].co.copy()/scale for i in tri.vertices]
        area+=(points[1]-points[0]).cross(points[2]-points[0]).length*.5
        triangles.append((points,tri.normal.copy())); areas.append(area)
    for k in range(count):
        tri,normal=triangles[bisect.bisect_left(areas,random.random()*area)]
        a=math.sqrt(random.random()); b=random.random()
        p=tri[0]*(1-a)+tri[1]*a*(1-b)+tri[2]*a*b+normal*.001
        side=1 if p.x>.002 else -1
        front=1-smoothstep(-.12,-.06,p.y)
        x=side*(.090+random.uniform(-.004,.015))
        # One side is gently tucked back, making the skin/fur edge inspectable.
        y=p.y*.80+.006+(front*.038 if side>0 else 0)
        end=1.25+random.uniform(-.08,.09)
        wave=random.uniform(.002,.009); phase=random.uniform(-math.pi,math.pi)
        top=p+normal*.003+Vector((side*.012,.002,.003))
        shoulder=min(1.678,p.z-.020)
        pts=curve_points([p,top,Vector((x,y,shoulder)),
             Vector((x*1.06,y-.004,min(1.51,shoulder-.06))),
             Vector((x*1.22,y+.006,end+.085)),Vector((x*1.16,y+.018,end))],3)
        start=len(verts); strandshade=random.uniform(.72,1.35)
        for j,q in enumerate(pts):
            t=j/(len(pts)-1); q=q*scale
            q.x+=wave*math.sin(t*7+phase)*t; q.y+=wave*.4*math.sin(t*10+phase)*t
            direction=(pts[min(j+1,len(pts)-1)]-pts[max(0,j-1)]).normalized()
            axis=direction.cross(Vector((0,1,0)))
            if axis.length<.01: axis=Vector((1,0,0))
            axis.normalize(); other=direction.cross(axis).normalized()
            radius=.00014*scale*(1-.94*t)*random.uniform(.9,1.1)
            for a in range(3): verts.append(tuple(q+radius*(math.cos(a*2*math.pi/3)*axis+math.sin(a*2*math.pi/3)*other)))
        for j in range(len(pts)-1):
            for a in range(3):
                i=start+j*3+a; n=start+j*3+(a+1)%3; faces.append((i,n,n+3,i+3)); colors.append(strandshade)
    obj=object_mesh(name,verts,faces,mat); bind(obj,rig,'head')
    shade=obj.data.color_attributes.new(name='StrandTint',type='FLOAT_COLOR',domain='CORNER')
    for poly,value in zip(obj.data.polygons,colors):
        for idx in poly.loop_indices: shade.data[idx].color=(*(v*value for v in c['hair']),1)
    nt=mat.node_tree; attr=nt.nodes.new('ShaderNodeVertexColor'); attr.layer_name=shade.name
    nt.links.new(attr.outputs['Color'],nt.nodes.get('Principled BSDF').inputs['Base Color'])
    # Scalp shares this material; absent colour attributes would make it black.
    scalp=sources[0][0]; layer=scalp.data.color_attributes.new(name='StrandTint',type='FLOAT_COLOR',domain='CORNER')
    for item in layer.data: item.color=(*c['hair'],1)
    return obj

rig,parts,stats=create_character('fox',1)
body=bpy.data.objects['fox_ContinuousBody']; scale=CONFIG['fox']['scale']
# Fine facial down has graded density and length, unlike an orange painted mask.
down=material('fox_FaceDownV3',(.46,.28,.15),.87)
soft_fur(body,down,11000,.004)
ps=body.particle_systems[-1]; settings=ps.settings
settings.roughness_1=.0003; settings.roughness_2=.0002; settings.roughness_endpoint=.0003
settings.radius_scale=.00007; settings.rendered_child_count=12
density=body.vertex_groups.new(name='FaceDownDensity'); lengthgroup=body.vertex_groups.new(name='FaceDownLength')
for vertex in body.data.vertices:
    p=vertex.co/scale
    if 1.475<p.z<1.70:
        amount=fur_amount(p); density.add([vertex.index],amount*.8,'REPLACE'); lengthgroup.add([vertex.index],.12+.88*amount,'REPLACE')
ps.vertex_group_density=density.name; ps.vertex_group_length=lengthgroup.name
face_proxy=base_strands('fox_FaceDownProxyV3',[(body,lambda p:1.48<p.z/scale<1.69 and fur_amount(p/scale)>.20)],7500,down,.0028,.00006,rig,body=body)
face_proxy.hide_render=True; face_proxy['render_proxy']=True; parts.append(face_proxy)
# Muted gray-green iris and a limbal ring; keep the gaze aligned with the eyelids.
for name in ['fox_Iris.L','fox_Iris.R']:
    obj=bpy.data.objects[name]; center=sum((v.co for v in obj.data.vertices),Vector())/len(obj.data.vertices)
    for vertex in obj.data.vertices:
        delta=vertex.co-center; vertex.co=center+Vector((delta.x*1.02,delta.y,delta.z*1.02))

active(rig)
for obj in parts: obj.select_set(True)
bpy.ops.export_scene.fbx(filepath=str(OUT/'fox_v3.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='COPY',embed_textures=True)
scene=bpy.context.scene; scene.render.engine='CYCLES'; scene.cycles.samples=48; scene.cycles.use_denoising=True
try:
    prefs=bpy.context.preferences.addons['cycles'].preferences; prefs.compute_device_type='CUDA'; prefs.get_devices()
    for device in prefs.devices: device.use=device.type=='CUDA'
    if any(d.use for d in prefs.devices): scene.cycles.device='GPU'
except Exception as exc: print('CPU fallback',exc)
scene.render.image_settings.file_format='PNG'; scene.render.resolution_x=1100; scene.render.resolution_y=1200; scene.render.resolution_percentage=100
scene.world.use_nodes=True; bg=scene.world.node_tree.nodes['Background']; bg.inputs[0].default_value=(.05,.07,.085,1); bg.inputs[1].default_value=.4
scene.view_settings.view_transform='AgX'
for name,pos,power,size,color in [('Key',(-2,-3,3),180,3,(1,.93,.88)),('Fill',(2,-2,2.4),130,3,(.84,.92,1)),('Rim',(0,1,2.5),200,2,(1,.83,.65))]:
    data=bpy.data.lights.new(name,'AREA'); data.energy=power; data.shape='DISK'; data.size=size; data.color=color
    obj=bpy.data.objects.new(name,data); scene.collection.objects.link(obj); obj.location=pos; obj.rotation_euler=(Vector((0,-.06,1.62))-obj.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(); cam=bpy.context.object; scene.camera=cam; cam.data.type='ORTHO'; cam.data.ortho_scale=.53
def shot(name,position):
    cam.location=position; cam.rotation_euler=(Vector((0,-.08,1.64))-cam.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=str(QA/name); bpy.ops.render.render(write_still=True)
cam.location=(0,-3,1.66); cam.rotation_euler=(Vector((0,-.08,1.64))-cam.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.wm.save_as_mainfile(filepath=str(ART/'fox_v3.blend'))
shot('fox_portrait_v3.png',(0,-3,1.66)); shot('fox_threequarter_v3.png',(1.65,-3,1.68)); shot('fox_profile_v3.png',(3,-.08,1.65))
stats.update(vertices=sum(len(o.data.vertices) for o in parts),triangles=sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in parts),face_down=True,version='v3')
(QA/'fox_mesh_report_v3.json').write_text(json.dumps(stats,indent=2),encoding='utf8')
cam.location=(0,-3,1.66); cam.rotation_euler=(Vector((0,-.08,1.64))-cam.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.wm.save_as_mainfile(filepath=str(ART/'fox_v3.blend')); print('FOX_V3_OK',json.dumps(stats),flush=True)
