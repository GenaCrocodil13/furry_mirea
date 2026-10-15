"""Initial FaceBuilder fit from the four user-labelled fox references."""
import bpy, json, traceback
from pathlib import Path
from keentools.addon_config import fb_settings, get_operator
from keentools.facebuilder_config import FBConfig
from keentools.facebuilder.pick_operator import _init_fb_detected_faces
from keentools.utils.detect_faces import get_detected_faces
from keentools.utils.focal_length import configure_focal_mode_and_fixes
from keentools.utils.coords import update_head_mesh_non_neutral

root = Path(__file__).resolve().parents[2]
output = root / 'ArtSource/Characters/FaceBuilder'
output.mkdir(parents=True, exist_ok=True)
settings = fb_settings()
loader = settings.loader()
head = settings.get_head(0)
head.headobj.name = 'Fox_FaceBuilder_PhotoFit'
if not head.cameras:
    get_operator(FBConfig.fb_multiple_filebrowser_idname)(
        'EXEC_DEFAULT', headnum=0,
        directory=str(root / 'ArtSource/Characters/References/fox_v3'),
        files=[{'name': f'{i}.png'} for i in range(1, 5)])
loader.load_model(0)
fb = loader.get_builder()
results = []
try:
    # Begin with the largest, clearest source; retain all originals in the file.
    for index in [2, 1, 3, 0]:
        camera = head.get_camera(index)
        record = {'photo': index + 1, 'keyframe': camera.get_keyframe()}
        results.append(record)
        _init_fb_detected_faces(fb, 0, index)
        faces = get_detected_faces()
        record['detected_faces'] = len(faces)
        if not faces:
            record['status'] = 'No face detected; manual pins needed'
            continue
        face = max(faces, key=lambda f: abs((f.xy_max[0]-f.xy_min[0])*(f.xy_max[1]-f.xy_min[1])))
        configure_focal_mode_and_fixes(fb, head)
        kid = camera.get_keyframe()
        record['pose_detected'] = bool(fb.detect_face_pose(kid, face))
        if record['pose_detected']:
            fb.remove_pins(kid)
            fb.add_preset_pins_and_solve(kid)
            update_head_mesh_non_neutral(fb, head)
            loader.update_camera_pins_count(0, index)
            record['status'] = 'Initial automatic fit; visual review required'
        loader.update_all_camera_positions(0)
        loader.update_all_camera_focals(0)
        loader.save_fb_serial_and_image_pathes(0)
except Exception as error:
    results.append({'error_type': type(error).__name__, 'error': str(error)})
    traceback.print_exc()
finally:
    loader.save_fb_serial_and_image_pathes(0)
    bpy.ops.file.pack_all()
    bpy.ops.wm.save_as_mainfile(filepath=str(output / 'fox_facebuilder_work.blend'))
    report = {'photos': len(head.cameras), 'results': results,
              'vertices': len(head.headobj.data.vertices),
              'blend': str(output / 'fox_facebuilder_work.blend')}
    (root / 'QA/Characters/facebuilder-fit.json').write_text(json.dumps(report, indent=2), encoding='utf8')
    print('FACEBUILDER_FIT_REPORT', json.dumps(report))
