# Remaining wall artifacts — 2026-10-04

Status: the large diagonal black wedges in the two user screenshots have **not** been reproduced or fixed. No production lighting or geometry was changed in this investigation.

`CampusShadowCheck` is opt-in (`-campusQA -campusQAShadows -campusQAShadowScan -campusQANoScreen`). It compares identical cameras with and without shadows using explicit camera rendering, which works with a hidden game window. `-campusQAShadowLamps` selects ceiling lamps instead of the torch. It disables flicker and the fox/wolf models, so this is isolation evidence rather than full gameplay coverage.

The torch scan checked 77 door frames, six poses each (462 poses). It completed without logged runtime errors. The largest measured differences included ordinary door occlusion; grazing poses exposed small jagged shadows beside jambs. They do not demonstrate the large wedge reported by the user. Ceiling-light comparisons were too dark in many poses to establish the reported cause.

Results: `QA/Shadows/scan.txt`, `scan-*-original.png`, `scan-*-control.png`. The scan overwrites these files. The separate six-room mode also compares depth bias, shadow near plane and transparent shadow casting.

Two builds exist. `Builds/Windows/Furr_Data/level0` is from September 27; `Builds/Windows-Optimized/Furr_Data/level0` contains the October 4 overlap repair. Build.ps1 and the README use Windows-Optimized. The executable timestamp alone is not a reliable build date: Unity can reuse its launcher.

Needed to reproduce the exact case: the floor / nearby room, whether the torch was enabled, and which build the user launched. Keep the existing darkness, collision layout and texture filtering while identifying the cause.
