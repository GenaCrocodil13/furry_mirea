"""Build editable, skinned rigs and authored in-place clips from the user's GLBs.

No source GLB is changed. Run with Blender --factory-startup -b --python this_file.
Feet follow an analytic two-bone IK cycle; extra appendages have separate weights.
"""
import json
import math
from pathlib import Path
import bpy
import bmesh
import numpy as np
from mathutils import Matrix, Quaternion, Vector

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Assets/Characters/Animated"
SOURCE = ROOT / "ArtSource/Characters/Animated"
QA = ROOT / "QA/Characters/Animation"
FPS = 30
CLIPS = {"Idle": 120, "Walk": 24, "Run": 20, "Listen": 75,
         "Greet": 60, "Headphones": 75, "Alert": 45}


def load(stem):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(ROOT / "3d" / (stem + ".glb")))
    obj = next(o for o in bpy.context.scene.objects if o.type == "MESH")
    points = np.array([obj.matrix_world @ v.co for v in obj.data.vertices])
    lo, hi = points.min(axis=0), points.max(axis=0)
    scale = 1.75 / (hi[2] - lo[2])
    points *= scale
    points[:, 2] -= lo[2] * scale
    feet = points[(points[:, 2] > .04) & (points[:, 2] < .12)]
    cx = (feet[:, 0].min() + feet[:, 0].max()) / 2
    body = points[(points[:, 2] > 1.0) & (points[:, 2] < 1.2) & (abs(points[:, 0]-cx) < .1)]
    cy = sum(np.quantile(body[:, 1], [.1, .9])) / 2
    points[:, 0] -= cx
    points[:, 1] -= cy
    obj.parent = None
    obj.matrix_world = Matrix.Identity(4)
    obj.data.vertices.foreach_set("co", points.astype(np.float32).ravel())
    obj.data.update()
    # glTF UV seams split identical spatial vertices. Welding the geometry
    # preserves UVs on face loops and prevents cracks under skin deformation.
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.remove_doubles(bm, verts=list(bm.verts), dist=.00002)
    bmesh.ops.dissolve_degenerate(bm, edges=list(bm.edges), dist=.000001)
    bm.to_mesh(obj.data)
    bm.free()
    obj.data.update()
    points = np.array([v.co for v in obj.data.vertices])
    obj.name = stem + "_Body"
    return obj, points


def median_slice(points, z, side, threshold):
    near = points[(abs(points[:, 2]-z) < .028) & (points[:, 0]*side > threshold) & (points[:, 1] < .15)]
    return Vector(np.median(near, axis=0)) if len(near) else Vector((side*threshold, 0, z))


def skeleton(obj, points):
    data = bpy.data.armatures.new("CampusSkeleton")
    rig = bpy.data.objects.new("CampusRig", data)
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    rig.select_set(True)
    bpy.ops.object.mode_set(mode="EDIT")
    joints = {}

    def bone(name, head, tail, parent=None, deform=True):
        b = data.edit_bones.new(name)
        b.head, b.tail = head, tail
        b.use_deform = deform
        if parent: b.parent = data.edit_bones[parent]
        joints[name] = (Vector(head), Vector(tail), parent)

    bone("Root", (0, 0, 0), (0, 0, .12), deform=False)
    bone("Hips", (0, 0, .88), (0, 0, 1.01), "Root")
    bone("Spine", (0, 0, 1.01), (0, 0, 1.17), "Hips")
    bone("Chest", (0, 0, 1.17), (0, 0, 1.35), "Spine")
    bone("Neck", (0, 0, 1.35), (0, 0, 1.46), "Chest")
    bone("Head", (0, 0, 1.46), (0, 0, 1.68), "Neck")
    for side, suffix in ((1, "L"), (-1, "R")):
        shoulder = median_slice(points, 1.31, side, .17)
        shoulder.z = 1.31
        elbow = median_slice(points, 1.065, side, .205)
        elbow.z = 1.065
        wrist = median_slice(points, .845, side, .25)
        wrist.z = .845
        hand = median_slice(points, .765, side, .26)
        hand.z = .755
        hip = Vector((side*.105, 0, .875))
        knee = median_slice(points, .46, side, .065)
        knee.z = .46
        ankle = median_slice(points, .14, side, .07)
        ankle.z = .115
        toe = ankle + Vector((side*.01, -.125, -.065))
        bone("Shoulder."+suffix, (0, 0, 1.32), shoulder, "Chest")
        bone("UpperArm."+suffix, shoulder, elbow, "Shoulder."+suffix)
        bone("Forearm."+suffix, elbow, wrist, "UpperArm."+suffix)
        bone("Hand."+suffix, wrist, hand, "Forearm."+suffix)
        bone("Thigh."+suffix, hip, knee, "Hips")
        bone("Shin."+suffix, knee, ankle, "Thigh."+suffix)
        bone("Foot."+suffix, ankle, toe, "Shin."+suffix)
        bone("Ear."+suffix, (side*.085, -.015, 1.63), (side*.12, -.015, 1.745), "Head", False)
    tail = points[(points[:, 1] > .18) & (points[:, 2] < .9)]
    end = Vector(np.mean(tail[tail[:, 2] < np.quantile(tail[:, 2], .28)], axis=0))
    start = Vector((0, .12, .85))
    middle = start.lerp(end, .5) + Vector((0, .07, .025))
    bone("Tail.01", start, middle, "Hips", False)
    bone("Tail.02", middle, end, "Tail.01", False)
    bone("Tail.03", end, end + (end-middle).normalized()*.1, "Tail.02", False)
    bpy.ops.object.mode_set(mode="OBJECT")
    return rig, joints


def skin(obj, rig, points, stem):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    rig.select_set(True)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.object.parent_set(type="ARMATURE_AUTO")
    # Heat weights handle the human body; appendages are assigned explicitly.
    for b in rig.data.bones: b.use_deform = b.name != "Root"
    for b in rig.data.bones:
        if b.use_deform and obj.vertex_groups.get(b.name) is None: obj.vertex_groups.new(name=b.name)
    groups = {g.name: g for g in obj.vertex_groups}
    unweighted = 0
    for v in obj.data.vertices:
        x, y, z = v.co
        forced = None
        if y > .17 and z < .94:
            start = rig.data.bones["Tail.01"].head_local
            end = rig.data.bones["Tail.02"].tail_local
            along = max(0, min(1, (v.co-start).dot(end-start)/(end-start).length_squared))
            forced = {"Tail.01": max(0, 1-along*1.5), "Tail.02": min(1, along*1.5)}
        elif z > 1.46:
            forced = {"Head": 1}
            # Headphones stay rigid with the head; only pointed ears have their own weights.
            if stem != "dog_nikita" and z > 1.665 and abs(x) > .065:
                factor = min(1, (z-1.665)/.055)
                forced = {"Head": 1-factor, "Ear."+("L" if x > 0 else "R"): factor}
        if forced is not None:
            for g in list(v.groups): obj.vertex_groups[g.group].remove([v.index])
            for name, weight in forced.items():
                if weight > .001: groups[name].add([v.index], weight, "REPLACE")
        elif not v.groups:
            unweighted += 1
            # Scanned clothes often defeat heat weights. Restrict each anatomical
            # region before blending, so adjacent legs/arms do not pull each other.
            suffix = "L" if x > 0 else "R"
            arm_joints = [rig.data.bones[name+suffix].head_local for name in ("UpperArm.", "Forearm.", "Hand.")]
            arm_joints += [rig.data.bones["Hand."+suffix].tail_local]
            arm_x = float(np.interp(z, [p.z for p in reversed(arm_joints)],
                                    [abs(p.x) for p in reversed(arm_joints)]))
            arm_boundary = arm_x - (.078 if stem == "dog_nikita" else .075)
            if abs(x) > arm_boundary and .65 < z < 1.34:
                candidates = ["Shoulder."+suffix, "UpperArm."+suffix, "Forearm."+suffix, "Hand."+suffix]
                if z > 1.17: candidates += ["Chest"]
            elif z < .79:
                candidates = ["Thigh."+suffix, "Shin."+suffix, "Foot."+suffix]
            elif z < .97:
                candidates = ["Hips", "Spine", "Thigh."+suffix]
            else:
                candidates = ["Hips", "Spine", "Chest", "Neck", "Head"]
            scores = []
            for name in candidates:
                b = rig.data.bones[name]
                segment = b.tail_local-b.head_local
                alpha = max(0, min(1, (v.co-b.head_local).dot(segment)/segment.length_squared))
                distance = (v.co-b.head_local-alpha*segment).length
                scores.append((name, math.exp(-distance*distance/(2*.075**2))))
            scores.sort(key=lambda item: -item[1])
            scores = scores[:3]
            total = sum(value for _, value in scores)
            for name, value in scores:
                if value/total > .015: groups[name].add([v.index], value/total, "REPLACE")
    # Smooth along the surface, including vertices split only by a UV seam.
    # This prevents hard anatomical classification boundaries from stretching
    # a handful of triangles across a moving joint.
    weights = np.zeros((len(points), len(obj.vertex_groups)), dtype=np.float32)
    for v in obj.data.vertices:
        for g in v.groups: weights[v.index, g.group] = g.weight
    edges = np.array([e.vertices[:] for e in obj.data.edges], dtype=np.int32)
    seam_pairs = []
    coincident = {}
    for i, point in enumerate(points):
        key = tuple(np.round(point/1e-5).astype(int))
        if key in coincident: seam_pairs.append((i, coincident[key]))
        else: coincident[key] = i
    if seam_pairs: edges = np.concatenate((edges, np.array(seam_pairs, dtype=np.int32)))
    a, b = edges[:, 0], edges[:, 1]
    degree = np.bincount(np.concatenate((a,b)), minlength=len(points)).clip(1)
    pinned = (points[:,2] > 1.46) | ((points[:,1] > .17) & (points[:,2] < .94))
    for _ in range(18):
        sums = np.zeros_like(weights)
        np.add.at(sums, a, weights[b])
        np.add.at(sums, b, weights[a])
        smoothed = weights*.6 + sums/degree[:,None]*.4
        weights[~pinned] = smoothed[~pinned]
    for v in obj.data.vertices:
        for g in list(v.groups): obj.vertex_groups[g.group].remove([v.index])
        indices = np.argsort(weights[v.index])[-4:]
        values = weights[v.index, indices]
        total = values.sum()
        for index, value in zip(indices, values):
            if value/total > .005: obj.vertex_groups[int(index)].add([v.index], float(value/total), "REPLACE")
    # Clamp to four influences so skinning cost and Unity import stay predictable.
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.vertex_group_limit_total(limit=4)
    bpy.ops.object.vertex_group_normalize_all(lock_active=False)
    return unweighted


def ik_joint(start, end, a, b, pole):
    delta = end-start
    distance = max(.0001, min(delta.length, a+b-.0001))
    axis = delta.normalized()
    along = (a*a-b*b+distance*distance)/(2*distance)
    height = math.sqrt(max(0, a*a-along*along))
    normal = pole-axis*pole.dot(axis)
    normal.normalize()
    return start + axis*along + normal*height


def animate(rig, joints, name, frames):
    action = bpy.data.actions.new(name)
    rig.animation_data_create()
    rig.animation_data.action = action
    scene = bpy.context.scene
    scene.render.fps = FPS
    scene.frame_start, scene.frame_end = 1, frames+1
    rest = {b.name: b.matrix_local.copy() for b in rig.data.bones}
    locomotion = name in ("Walk", "Run")
    running = name == "Run"
    for frame in range(frames+1):
        scene.frame_set(frame+1)
        phase = frame/frames
        t = phase*math.tau
        sway = math.sin(t)
        dancing = name == "Dance"
        bob = (.022 if running else .009)*math.cos(2*t) if locomotion else .003*math.sin(t)
        hip_offset = Vector((.035*sway if dancing else .009*sway if locomotion else .003*sway, 0,
                             -.045+.025*math.sin(2*t) if dancing else
                             bob-(.105 if running else .065) if locomotion else bob))
        body_rotation = Quaternion((1, 0, 0), math.radians(8 if running else 1.5))
        body_rotation @= Quaternion((0, 0, 1), math.radians((3 if running else 2)*sway if locomotion else .6*sway))
        matrices = {}

        def place(bone, head, tail, twist=0):
            rh, rt, parent = joints[bone]
            rotation = (rt-rh).normalized().rotation_difference((tail-head).normalized())
            rotation @= Quaternion((rt-rh).normalized(), twist)
            matrices[bone] = Matrix.Translation(head) @ rotation.to_matrix().to_4x4() @ rest[bone].to_3x3().to_4x4()

        def attached(bone, rotation=None):
            rh, rt, parent = joints[bone]
            matrix = matrices[parent] @ rest[parent].inverted() @ rest[bone] if parent else rest[bone].copy()
            if rotation: matrix = matrix @ rotation.to_matrix().to_4x4()
            matrices[bone] = matrix

        matrices["Root"] = rest["Root"].copy()
        rh, rt, _ = joints["Hips"]
        place("Hips", rh+hip_offset, rh+hip_offset+body_rotation@(rt-rh))
        for bone in ("Spine", "Chest", "Neck", "Head"):
            attached(bone)
        if name == "Listen":
            # Turn toward the noise, pause, then glance to the opposite side.
            glance = math.sin(t)*.38
            attached("Head", Quaternion((0, 1, 0), glance) @ Quaternion((0, 0, 1), .07*math.sin(t/2)**2))
        elif name == "Headphones":
            attached("Head", Quaternion((1, 0, 0), .10*math.sin(math.pi*phase)**2))
        elif dancing:
            attached("Head", Quaternion((1, 0, 0), .09*math.sin(2*t)))

        for side, suffix in ((1, "L"), (-1, "R")):
            p = (phase+(0 if side == 1 else .5)) % 1
            hip = (matrices["Hips"] @ rest["Hips"].inverted()) @ joints["Thigh."+suffix][0]
            ankle_rest = joints["Shin."+suffix][1]
            ankle = ankle_rest.copy()
            toe_rotation = 0
            if locomotion:
                stance = .32 if running else .55
                speed = 3.25 if running else 1.4
                stride = speed*(frames/FPS)*stance
                if p < stance:
                    ankle.y += -stride/2 + stride*p/stance
                else:
                    swing = (p-stance)/(1-stance)
                    ankle.y += stride/2 - stride*swing
                    ankle.z += (.17 if running else .095)*math.sin(math.pi*swing)
                    toe_rotation = -.22*math.sin(math.pi*swing)
            elif dancing:
                ankle.x += side*.06*abs(math.sin(t))
                ankle.z += .05*max(0, math.sin(t+(0 if side == 1 else math.pi)))
            thigh_length = (joints["Thigh."+suffix][1]-joints["Thigh."+suffix][0]).length
            shin_length = (joints["Shin."+suffix][1]-joints["Shin."+suffix][0]).length
            # Keep reach legal instead of stretching the trousers at long strides.
            reach = (ankle-hip).length
            if reach > thigh_length+shin_length-.002:
                ankle = hip+(ankle-hip).normalized()*(thigh_length+shin_length-.002)
            knee = ik_joint(hip, ankle, thigh_length, shin_length, Vector((0, -1, 0)))
            place("Thigh."+suffix, hip, knee)
            place("Shin."+suffix, knee, ankle)
            foot_delta = joints["Foot."+suffix][1]-joints["Foot."+suffix][0]
            place("Foot."+suffix, ankle, ankle+Quaternion((1, 0, 0), toe_rotation)@foot_delta)

            attached("Shoulder."+suffix)
            shoulder = matrices["Shoulder."+suffix] @ rest["Shoulder."+suffix].inverted() @ joints["UpperArm."+suffix][0]
            elbow_rest = joints["UpperArm."+suffix][1]
            wrist_rest = joints["Forearm."+suffix][1]
            upper_length = (elbow_rest-joints["UpperArm."+suffix][0]).length
            lower_length = (wrist_rest-elbow_rest).length
            swing_angle = math.radians((29 if running else 16)*side*sway) if locomotion else .015*side*math.sin(t)
            arm_direction = Quaternion((1, 0, 0), swing_angle)@(elbow_rest-joints["UpperArm."+suffix][0])
            elbow = shoulder+arm_direction
            forearm_direction = Quaternion((1, 0, 0), swing_angle-math.radians(50 if running else 8))@(wrist_rest-elbow_rest)
            wrist = elbow+forearm_direction
            gesture = math.sin(math.pi*phase)**2
            if name == "Greet" and suffix == "R":
                target = Vector((-.31, -.20, 1.51))
                wrist = wrist.lerp(target, gesture)
                wrist.x += .04*math.sin(t*3)*gesture
                elbow = ik_joint(shoulder, wrist, upper_length, lower_length, Vector((-1, -.3, -.1)))
            if name == "Headphones" and suffix == "R":
                wrist = wrist.lerp(Vector((-.12, -.03, 1.60)), gesture)
                elbow = ik_joint(shoulder, wrist, upper_length, lower_length, Vector((-1, 0, -.2)))
            if name == "Alert" and suffix == "R":
                wrist = wrist.lerp(Vector((-.17, -.49, 1.33)), gesture)
                elbow = ik_joint(shoulder, wrist, upper_length, lower_length, Vector((-1, -.3, 0)))
            if dancing:
                target = Vector((side*.36, -.23-.07*math.sin(2*t+side), 1.33+.06*math.sin(2*t+side)))
                wrist = wrist.lerp(target, gesture)
                elbow = ik_joint(shoulder, wrist, upper_length, lower_length, Vector((side, -.3, -.1)))
            if (wrist-shoulder).length > upper_length+lower_length-.002:
                wrist = shoulder+(wrist-shoulder).normalized()*(upper_length+lower_length-.002)
                elbow = ik_joint(shoulder, wrist, upper_length, lower_length, Vector((side, -.3, -.1)))
            place("UpperArm."+suffix, shoulder, elbow)
            place("Forearm."+suffix, elbow, wrist)
            hand_delta = joints["Hand."+suffix][1]-joints["Hand."+suffix][0]
            if name in ("Greet", "Headphones") and suffix == "R":
                hand_delta = Quaternion((1, 0, 0), math.pi*gesture)@hand_delta
            place("Hand."+suffix, wrist, wrist+hand_delta)
            attached("Ear."+suffix, Quaternion((0, 0, 1), .07*side*math.sin(t+(0 if name == "Listen" else 1))))
        for i in range(1, 4):
            attached("Tail.%02d" % i, Quaternion((1, 0, 0), (.12 if dancing else .075 if locomotion else .035)*math.sin(t-i*.6)))
        for bone in rig.data.bones:
            parent = bone.parent
            basis = bone.convert_local_to_pose(matrices[bone.name], rest[bone.name],
                parent_matrix=matrices[parent.name] if parent else Matrix.Identity(4),
                parent_matrix_local=rest[parent.name] if parent else Matrix.Identity(4), invert=True)
            pb = rig.pose.bones[bone.name]
            pb.matrix_basis = basis
            pb.keyframe_insert("location", frame=frame+1, group=bone.name)
            pb.keyframe_insert("rotation_quaternion", frame=frame+1, group=bone.name)
        bpy.context.view_layer.update()
    action.use_fake_user = True
    return action


def export(stem):
    obj, points = load(stem)
    rig, joints = skeleton(obj, points)
    unweighted = skin(obj, rig, points, stem)
    clips = dict(CLIPS)
    if stem == "dog_nikita": clips["Dance"] = 60
    actions = {name: animate(rig, joints, name, frames) for name, frames in clips.items()}
    rig.animation_data.action = actions["Idle"]
    bpy.context.scene.frame_set(1)
    SOURCE.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE / (stem + ".blend")))
    # Export each take independently, avoiding exporter action-slot ambiguity.
    OUT.mkdir(parents=True, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    rig.select_set(True)
    for name, action in actions.items():
        rig.animation_data.action = action
        bpy.context.scene.frame_start, bpy.context.scene.frame_end = 1, clips[name]+1
        bpy.context.scene.frame_set(1)
        bpy.ops.export_scene.fbx(filepath=str(OUT / (stem + "_" + name + ".fbx")),
            use_selection=True, object_types={"ARMATURE", "MESH"},
            add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=False,
            bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0,
            apply_scale_options="FBX_SCALE_ALL",
            axis_forward="-Z", axis_up="Y", path_mode="STRIP", embed_textures=False)
    qa = {"stem": stem, "vertices": len(points), "bones": len(rig.data.bones),
          "unweighted_before_repair": unweighted, "clips": clips,
          "max_influences": max(len(v.groups) for v in obj.data.vertices),
          "weight_error": max(abs(sum(g.weight for g in v.groups)-1) for v in obj.data.vertices),
          "joints": {name: [list(h), list(t), p] for name, (h, t, p) in joints.items()}}
    print("CHARACTER_ANIMATION_EXPORTED", stem, flush=True)
    return qa


QA.mkdir(parents=True, exist_ok=True)
reports = [export(stem) for stem in ("lisa_ania2", "dog_nikita", "wolf_yla")]
(QA / "rig-checks.json").write_text(json.dumps(reports, indent=2)+"\n", encoding="utf-8")
print("CAMPUS_ANIMATION_EXPORT_OK", flush=True)
