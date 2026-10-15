"""Read-only integration check run in a separate background Blender process."""
import bpy, json, sys
from pathlib import Path
from keentools.addon_config import fb_settings
from keentools.blender_independent_packages.pykeentools_loader import module

root = Path(sys.argv[sys.argv.index('--') + 1])
required = ['blender_mcp', 'keentools', 'bl_ext.user_default.mpfb']
assert all(name in bpy.context.preferences.addons for name in required)
assert module() is not None
settings = fb_settings()
assert len(settings.heads) == 1
head = settings.get_head(0)
assert len(head.cameras) == 4
assert all(c.cam_image.packed_file is not None for c in head.cameras)
settings.loader().load_model(0)
fb = settings.loader().get_builder()
pins = [fb.pins_count(c.get_keyframe()) for c in head.cameras]
assert all(count >= 3 for count in pins)
body = bpy.data.objects['MPFB_Anatomical_WorkingBase']
assert body.parent.type == 'ARMATURE'
assert any(m.type == 'ARMATURE' and m.object == body.parent for m in body.modifiers)
assert bpy.data.images[head.preview_texture_name()].packed_file is not None
report = {'passed': True, 'blender': bpy.app.version_string,
          'addons': required, 'packed_reference_photos': 4,
          'pins_after_reopen': pins, 'body_rig_bones': len(body.parent.data.bones),
          'face_vertices': len(head.headobj.data.vertices)}
(root / 'QA/Characters/workshop-reopen-check.json').write_text(json.dumps(report, indent=2), encoding='utf8')
print('WORKSHOP_REOPEN_CHECK', json.dumps(report), flush=True)
