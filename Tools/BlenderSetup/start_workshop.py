import bpy, addon_utils, os, sys
from pathlib import Path
os.environ['DISABLE_TELEMETRY']='true'
root=Path(sys.argv[sys.argv.index('--')+1])
for name in ['blender_mcp','bl_ext.user_default.mpfb','keentools']:
    if name not in bpy.context.preferences.addons:
        addon_utils.enable(name,default_set=True,persistent=True)
bpy.context.preferences.addons['blender_mcp'].preferences.telemetry_consent=False
bpy.context.scene.blendermcp_use_hyper3d=False
bpy.context.scene.blendermcp_use_hunyuan3d=False
bpy.context.scene.blendermcp_use_sketchfab=False
bpy.context.scene.blendermcp_use_polypizza=False
bpy.context.scene.blendermcp_port=9876
if not getattr(bpy.types,'blendermcp_server',None):
    bpy.ops.blendermcp.start_server()
bpy.context.scene.name='Furr Character Workshop'
print('FURR_WORKSHOP_READY',flush=True)
