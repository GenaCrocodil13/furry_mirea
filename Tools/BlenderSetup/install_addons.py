"""Install the user-requested official add-ons without changing project scenes."""
import bpy, addon_utils, sys, json, shutil
from pathlib import Path

root=Path(sys.argv[sys.argv.index('--')+1]); downloads=root/'Tools/BlenderSetup/Downloads'
prefs=Path(bpy.utils.user_resource('CONFIG'))/'userpref.blend'
if prefs.exists():
    backup=prefs.with_name('userpref.before-furr-tools.blend')
    if not backup.exists(): shutil.copy2(prefs,backup)

print('INSTALL_MCP',flush=True)
addon_utils.enable('blender_mcp',default_set=True,persistent=True)
bpy.context.preferences.addons['blender_mcp'].preferences.telemetry_consent=False

print('INSTALL_MPFB',flush=True)
repo=next(r for r in bpy.context.preferences.extensions.repos if r.module=='user_default')
if (Path(repo.directory)/'mpfb/blender_manifest.toml').exists():
    addon_utils.enable('bl_ext.user_default.mpfb',default_set=True,persistent=True)
    result='already installed, enabled'
else:
    result=bpy.ops.extensions.package_install_files(filepath=str(downloads/'mpfb-2.0.17.zip'),repo='user_default',enable_on_install=True)
print('MPFB_RESULT',result,flush=True)

print('INSTALL_KEENTOOLS',flush=True)
if not (Path(bpy.utils.user_resource('SCRIPTS'))/'addons/keentools/__init__.py').exists():
    bpy.ops.preferences.addon_install(filepath=str(downloads/'keentools-2026.3.1.zip'))
addon_utils.enable('keentools',default_set=True,persistent=True)
from keentools.addon_config import Config
core=downloads/'keentools-core-2026.3.1-windows.zip'
if not core.exists(): shutil.copy2(downloads/'keentools-core-2026.3.1.zip',core)
namespace,operator=Config.kt_install_pkt_from_file_idname.split('.')
print('INSTALL_CORE',getattr(getattr(bpy.ops,namespace),operator)(filepath=str(core),license_accepted=True),flush=True)
bpy.ops.wm.save_userpref()
report={'blender':bpy.app.version_string,'addons':list(bpy.context.preferences.addons.keys())}
(root/'QA/Characters/tool-install.json').write_text(json.dumps(report,indent=2),encoding='utf8')
print('ADDONS_INSTALLED',json.dumps(report),flush=True)
