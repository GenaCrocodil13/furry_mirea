"""Measure the supplied bodies in the same metre space used by the game."""
import json
from pathlib import Path
import bpy
import numpy as np
from mathutils import Vector, Matrix

ROOT = Path(__file__).resolve().parents[2]
report = {}
for stem in ("lisa_ania2", "dog_nikita", "wolf_yla"):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(ROOT / "3d" / (stem + ".glb")))
    obj = next(o for o in bpy.context.scene.objects if o.type == "MESH")
    vertices = np.array([obj.matrix_world @ v.co for v in obj.data.vertices])
    low, high = vertices.min(axis=0), vertices.max(axis=0)
    scale = 1.75 / (high[2] - low[2])
    vertices = vertices * scale - np.array([(low[0]+high[0])*scale/2, (low[1]+high[1])*scale/2, low[2]*scale])
    slices = {}
    for height in (.08, .45, .83, .98, 1.15, 1.34, 1.48, 1.62):
        points = vertices[abs(vertices[:, 2] - height) < .025]
        slices[str(height)] = {
            "bounds": [points.min(axis=0).round(3).tolist(), points.max(axis=0).round(3).tolist()],
            "centre": np.median(points, axis=0).round(3).tolist(),
            "side": np.median(points[points[:,0] > .2], axis=0).round(3).tolist() if any(points[:,0] > .2) else None,
        }
    report[stem] = slices
(ROOT / "QA/Characters/rig-measurements.json").write_text(json.dumps(report, indent=2))
print(json.dumps(report, indent=2))
