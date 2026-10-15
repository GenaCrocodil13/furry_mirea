"""Render actual skinned meshes at four phases, also measuring deformation."""
import json
import sys
from pathlib import Path
import bpy
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "QA/Characters/Animation"
STEMS = ("lisa_ania2", "dog_nikita", "wolf_yla")
report = []
clips = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else ("Walk", "Run", "Gesture")
for clip in clips:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 16
    scene.render.resolution_x, scene.render.resolution_y = (1600, 550) if clip == "Dance" else (1600, 1600)
    scene.render.resolution_percentage = 100
    scene.world = bpy.data.worlds.new("Review world")
    scene.world.color = (.3, .3, .3)
    scene.view_settings.view_transform = "Standard"
    stems = ("dog_nikita",) if clip == "Dance" else STEMS
    for row, stem in enumerate(stems):
        path = ROOT / "ArtSource/Characters/Animated" / (stem + ".blend")
        action_name = clip if clip != "Gesture" else ("Listen", "Headphones", "Alert")[row]
        with bpy.data.libraries.load(str(path), link=False) as (source, target):
            target.objects = [n for n in source.objects if n == "CampusRig" or n == stem+"_Body"]
            target.actions = [action_name]
        rig = next(o for o in target.objects if o.type == "ARMATURE")
        body = next(o for o in target.objects if o.type == "MESH")
        for obj in target.objects: scene.collection.objects.link(obj)
        rig.animation_data.action = target.actions[0]
        action = target.actions[0]
        last_frame = action.frame_range[1]
        for column, phase in enumerate((0, .25, .5, .75)):
            scene.frame_set(round(1+phase*(last_frame-1)))
            graph = bpy.context.evaluated_depsgraph_get()
            evaluated = body.evaluated_get(graph)
            mesh = bpy.data.meshes.new_from_object(evaluated, depsgraph=graph)
            snap = bpy.data.objects.new(stem+action_name+str(column), mesh)
            scene.collection.objects.link(snap)
            snap.location = ((column-1.5)*1.18, 0, 0 if clip == "Dance" else (2-row)*2.04)
            points = [v.co for v in mesh.vertices]
            low, high = min(v.z for v in points), max(v.z for v in points)
            report.append({"stem": stem, "clip": action_name, "phase": phase,
                           "minimum_z": low, "height": high-low,
                           "width": max(v.x for v in points)-min(v.x for v in points)})
        bpy.data.objects.remove(body, do_unlink=True)
        bpy.data.objects.remove(rig, do_unlink=True)
    for position, power in (((-3,-5,8), 1600), ((4,-3,5), 1000), ((0,4,7), 1500)):
        data = bpy.data.lights.new("Review light", "AREA")
        data.energy, data.size = power, 5
        lamp = bpy.data.objects.new("Review light", data)
        scene.collection.objects.link(lamp)
        lamp.location = position
        lamp.rotation_euler = (Vector((0,0,3))-lamp.location).to_track_quat("-Z", "Y").to_euler()
    data = bpy.data.cameras.new("Review camera")
    camera = bpy.data.objects.new("Review camera", data)
    scene.collection.objects.link(camera)
    scene.camera = camera
    data.type, data.ortho_scale = "ORTHO", 5.7 if clip == "Dance" else 6.35
    center = Vector((0,0,.88 if clip == "Dance" else 3))
    camera.location = (0,-9,center.z)
    camera.rotation_euler = (center-camera.location).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(OUT / (clip.lower()+"-phases.png"))
    bpy.ops.render.render(write_still=True)
(OUT / ("dance-deformation-checks.json" if clips == ["Dance"] else "deformation-checks.json")).write_text(json.dumps(report, indent=2)+"\n")
print("ANIMATION_REVIEW_OK")
