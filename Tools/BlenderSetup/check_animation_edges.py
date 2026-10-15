from pathlib import Path
import bpy
ROOT = Path(__file__).resolve().parents[2]
for stem, clip, frame in (("dog_nikita", "Headphones", 38), ("wolf_yla", "Alert", 23)):
    bpy.ops.wm.open_mainfile(filepath=str(ROOT / "ArtSource/Characters/Animated" / (stem+".blend")))
    rig = bpy.data.objects["CampusRig"]
    obj = bpy.data.objects[stem+"_Body"]
    rig.animation_data.action = bpy.data.actions[clip]
    bpy.context.scene.frame_set(frame)
    mesh = obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
    bad = []
    for edge in obj.data.edges:
        a,b = edge.vertices
        delta = (mesh.vertices[a].co-mesh.vertices[b].co).length
        original = (obj.data.vertices[a].co-obj.data.vertices[b].co).length
        if delta > .12 and delta > original*3: bad.append((delta, a,b, original))
    print("STRETCH", stem, len(bad))
    for delta, a,b,original in sorted(bad, reverse=True)[:8]:
        for i in (a,b):
            v = obj.data.vertices[i]
            print(i, list(v.co), [(obj.vertex_groups[g.group].name,round(g.weight,3)) for g in v.groups])
        print(delta, original)
