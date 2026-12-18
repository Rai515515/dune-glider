# Sora (hero) — art_v3, Dec 17 2026

Files: `fbx/Sora.fbx` (rig + 3 LODs), `blend/Sora.blend`, `textures/` (5 URP Lit sets), `renders/`.
Built by code in Blender 5.3 from CC0 MakeHuman base data (body, face shapes, rig weights). Scripts: `../scripts/sora_s1_body.py` → `s2_cloth` → `s3_gear` → `s4_bake` → `s5_export` → `s6_render`.

## Counts
| LOD | Triangles |
|---|---|
| LOD0 | 45,937 |
| LOD1 | 22,966 |
| LOD2 | 9,567 |

Meshes per LOD: Sora_Skin (face/hands/body that shows), Sora_Cloth, Sora_Gear, Sora_Hair (solid hair locks + alpha lashes), Sora_Eye_L/R.

## Materials (Unity URP Lit, 2048 px, hair 1024, eye 512)
| Material | Maps | Notes |
|---|---|---|
| M_Sora_Skin | Albedo, Normal, MetallicSmoothness, Occlusion | face has a bigger share of the atlas |
| M_Sora_Cloth | same | Render Face = Both |
| M_Sora_Gear | same | leather, brass, bone, glass |
| M_Sora_Hair | Albedo (alpha), Normal, MetallicSmoothness | Alpha Clipping 0.4, Render Face = Both |
| M_Sora_Eye | Albedo, Normal, MetallicSmoothness | |
MetallicSmoothness: R = metallic, A = smoothness (Unity "Metallic Alpha").

## Rig
- 55 bones, Unity Humanoid names (Hips…Head, Jaw, LeftEye, RightEye, full fingers, Toes). Rest pose = T-pose. Rig → Humanoid, Create From This Model.
- Blendshapes on Sora_Skin_LOD0: Blink_L, Blink_R, Smile, Frown, BrowsUp, Squint, MouthPress.
- Rigid parts skinned 100%: satchel/vials/knife/pouch/buckle → Hips; goggles, hair locks, head wrap → Head.
- No animations included on purpose (last pack's code-keyframed clips were stiff). Use Humanoid mocap clips retargeted.

## Outfit (original design)
Sun-bleached linen tunic (belted, side slits), rust capelet with woven indigo/ochre border and a slumped cowl, striped scarf tails, indigo sash with knot and tails, olive trousers bunched over linen shin wraps, dark leather boots with thick soles, fingerless gloves, leather belt with brass buckle, bone-handled knife in a back sheath, front pouch, tooled-leather cargo satchel with a brass petal seal and 3 vials of Powder of Petals, head wrap with 3 wound bands, brass goggles pushed up, longer dark hair: fringe locks swept to his left, side locks to the cheekbone, nape hair to the collar.

## Honest weak spots
- Clothes are cloth-simulated in a standing pose, then skinned to the body: they will stretch at extreme poses (deep crouch, arms overhead). No cloth physics in Unity yet.
- Head-wrap bands and shin wraps are code-built ribbons: up close they look layered/flat, not truly wound.
- Hair (Dec 17 update, longer per Rahul) is solid sculpted locks, not strands: clean, but reads a little cut-out up close. Skin tone lightened (sora_specs.py SKIN tone 0.53,0.38,0.28).
- Skin is procedural (no photo scan): reads well at game distance, smooth/clean in extreme close-up.
- Capelet edges and hems are slightly ragged (cut from the body mesh).
- Not opened in Unity yet (no Unity here); the import script `../unity/ArtV3Import.cs` is untested.
