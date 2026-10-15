# Materials for the entrance upgrade

Downloaded 2026-10-01 as original 2K PNG PBR maps.

- Marble Mosaic Tiles by Amal Kumar: https://polyhaven.com/a/marble_mosaic_tiles — physical repeat 2 × 2 m. Used for the corridor, borders and pale stair treads. Original names/maps are retained in `ArtSource/Environment/Downloads/MarbleMosaic`; project copies use the `MarbleMosaic_2K-PNG_*` convention. All four downloaded files were checked against provider MD5 hashes.
- Tiles111: https://ambientcg.com/a/Tiles111 — tiled floor. Used for the dark vestibule floor; repeat 2.4 × 2.4 m is an artistic choice, not a measured provider dimension.
- Plaster001: https://ambientcg.com/a/Plaster001 — plaster. Used for light walls and as a subtle finish on painted surfaces.

All source assets use Creative Commons CC0 1.0 Universal: https://docs.ambientcg.com/license/ and https://polyhaven.com/license . Original downloads are retained in `ArtSource/Environment/Downloads`.

Tiles131 (https://ambientcg.com/a/Tiles131) was also downloaded for evaluation but is not used in the final entrance materials.

Only color, OpenGL normal, roughness and (where provided) ambient occlusion maps are used. Unity's editor utility packs roughness into the alpha channel of a non-metallic Standard-shader mask as `1 - roughness`. This conversion is material data preparation, not a new painted texture. Original provider maps remain intact.
