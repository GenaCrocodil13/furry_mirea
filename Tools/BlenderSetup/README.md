# Character workshop — 23 September 2026

## Installed and exercised

| Component | Version | Purpose |
| --- | --- | --- |
| Blender | 5.2.0 LTS | Modelling and rendering |
| MCP for Blender | 2.0.3 | Codex → local Blender control |
| KeenTools / FaceBuilder + native Core | 2026.3.1 | Head geometry fitted to original photographs |
| MPFB | 2.0.17 | Editable anatomical body and weighted skeleton |
| uv | 0.12.17 | Isolated Python environment for the MCP server |

MCP for Blender and the former Blender MCP are the same project; one server was installed.
MPFB supplies anatomy and rigs; it does not independently reconstruct a person's likeness.
FaceBuilder was chosen for the multi-view photo fitting. Its documented trial is 15 days;
continued use afterwards requires an appropriate licence. No subscription was purchased.

## Open the saved workshop

Run `Tools/BlenderSetup/Open-Workshop.ps1` from PowerShell. It opens
`ArtSource/Characters/FaceBuilder/fox_portrait_v4.blend` when present, otherwise
`fox_facebuilder_work.blend`, and starts the local
Blender socket on `127.0.0.1:9876`. If the port already has a listener, it leaves
the existing Blender instance alone. There is no auto-start at Windows login.

The Codex MCP entry is named `blender`, uses stdio, and launches
`C:\Users\aleks\.local\bin\mcp-for-blender.exe`. It was added using `codex mcp add`.
The pre-install Codex configuration backup is
`C:\Users\aleks\.codex\config.before-blender-mcp.20260923.toml`.
`DISABLE_TELEMETRY=true` is set for the server and Blender addon consent is false.
Optional external generation services are disabled in this scene.

The current conversation operated the actual server through `mcp_client.py`, using
the installed Python MCP SDK's stdio transport. This works even before the new
server's tools appear in the conversation's tool catalogue. The script is a client,
not a replacement MCP implementation. Example:

```powershell
& "$env:APPDATA\uv\tools\mcp-for-blender\Scripts\python.exe" `
  'Tools\BlenderSetup\mcp_client.py' 'Tools\BlenderSetup\request-verify.json'
```

That example renders the clay preview; it changes the workshop render setup.
Use a `get_scene_info` request for a read-only connection check.

## Saved work and its limits

- The fox head was fitted to user-labelled photographs 1–4; 26, 12, 21 and 14 pins
  were created respectively. All four originals are packed into the blend file.
- A 2048×2048 diagnostic texture was baked from photos 2 and 3. Green-lit photo 1
  and the very small photo 4 were excluded from colour baking.
- `MPFB_Anatomical_WorkingBase` is a separate hidden anatomical mesh with a
  weighted 64-bone `mixamo_unity` rig. The FaceBuilder head is not joined to it yet.
- The photo texture is for inspecting alignment: hair and lighting remain in the
  source photos, and blending leaves visible artifacts around the eyes. It is not
  production skin. The preview material uses emission to inspect source colour.
- Automatic fitting is an initial estimate. Eye/lip contours and chin require
  manual review against the photos. No finished furry likeness is claimed.
- Fur transition, animal ears, hair geometry, final eyes, facial animation and
  Unity import remain separate character-art work. The existing Unity assets
  were not replaced by this diagnostic head.

The install was checked through real MCP calls, photo fitting, texture baking,
MPFB mesh/rig creation and rendered previews. `verify_saved.py` additionally checks
the saved file in a separate Blender process. Reports are in `QA/Characters`:
`tool-install.json`, `facebuilder-fit.json`, `workshop-verified.json`, and
`workshop-reopen-check.json`. Preview PNGs: `facebuilder-fox-clay.png` and
`facebuilder-fox-textured.png`.

## Official sources

- [MCP for Blender](https://github.com/ahujasid/mcp-for-blender)
- [FaceBuilder download](https://keentools.io/download/facebuilder-for-blender)
- [FaceBuilder features and licensing](https://keentools.io/products/facebuilder-for-blender)
- [MPFB Blender extension](https://extensions.blender.org/add-ons/mpfb/)
- [MPFB installation documentation](https://static.makehumancommunity.org/mpfb/faq/how_do_i_install.html)
- [Codex MCP documentation](https://developers.openai.com/codex/mcp)
- [uv installation](https://docs.astral.sh/uv/getting-started/installation/)
