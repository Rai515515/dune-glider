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

## Pack 1 texture fix (Dec 22 2026)
- Occlusion maps re-baked: clean soft greyscale on a white background (old ones were blotchy on a blue fill).
- Albedo now ALREADY CONTAINS 30 % of that soft shadow. The game currently ignores _Occlusion; if the coder turns
  Occlusion on later, set Occlusion Strength to about 0.5 so the shadow is not applied twice.
- Normals and Albedo re-baked with new plaster / wood / woven cloth materials. Mesh, UVs and FBX are unchanged.

## Phase 1.2 test (23 Dec prompt book): head and upper body rebuilt
Changed: face shape (oval, nose bump, left brow 2 mm higher, half-smile, slight asymmetry); skin maps rebuilt (pores, freckles on nose, faint stubble, darker lids, redder nose/ears/fingertips, scar through the left brow end); new eyes (288 tris each, 11.5 mm iris); hair as 71 cut-out cards in 3 layers + brow and lash cards; new head cloth (crown + 4 overlapping wound bands with rolled hems, knot, 2 tails); brass goggles with dark glass on a leather strap; new capelet with straight hems and a 4 cm indigo-zigzag-on-cream woven border; loose cowl; 2 scarf tails.
AO already in Albedo: 30% (baked from LOD0 onto itself, 15 cm rays). _Occlusion not delivered.
- New/changed sets: Sora_Skin, Sora_Eye, Sora_Hair (cut-out), Sora_ClothTop (head cloth, capelet, cowl, scarf; double-sided), Sora_GearTop (goggles). Meshes: Sora_ClothTop_LOD0/1/2, Sora_GearTop_LOD0/1/2, Sora_Hair_LOD0/1/2, Sora_Eye_L/R_LOD0/1.
- Sora_Hair_LOD0 carries the same 8 blendshapes as Sora_Skin_LOD0 (brows and lashes follow blinks and brow raises): drive both with the same weights.
- Bones: 86 = 55 body bones unchanged + 31 Swing_. New: Swing_HeadCloth_01/02 (head-cloth tails), Swing_ScarfB_01-03 (second scarf tail). Moved to the new shapes: Swing_Capelet{Front,Back,Left,Right}_01/02, Swing_Scarf_01-03, Swing_HairBack_01/02, Swing_HairFringe_01.
- Tris: LOD0 49,705 / LOD1 24,850 / LOD2 10,802. Over the 32,000 limit because the old lower-body cloth and gear (Sora_Cloth 8.3k, Sora_Gear 9.1k) are still in; they get rebuilt in Phase 2 (prompt 2.1), and Sora_ClothTop (16k) will be cut to about 9k then.
- qa_art: new sets pass (Skin normal detail 97% -> 3% flat). FAIL only on the old Sora_Cloth and Sora_Gear sets (broken normal patches, flat gear colour) which Phase 2 replaces.
- Weak spots: one scarf tail shows as a flat blue patch on the chest; capelet folds are simple; cowl reads like a stand-up collar; hair cards are sparse (most hair is under the cloth); old sleeve top edges show a jagged line near the shoulders; clothes were not cloth-simulated in an A-pose.
- DELETE OLD FILES: none (Sora_Eye and Sora_Hair keep their names; old Sora_Cloth/Sora_Gear stay until Phase 2).

## Phase 2.1 (23 Dec): full body rebuilt, Rahul's Phase 1 notes fixed
- New sets Sora_Cloth (tunic, skirt panels, trousers, shin wraps, sash, gloves) and Sora_Gear (boots, soles, satchel, strap, petal seal, vials, knife) replace the old ones (same names, new UVs). Sora_ClothTop now = head cloth, capelet, cowl. AO already in Albedo: 30%. No _Occlusion delivered.
- Fixed: no holes where capelet meets sleeves/chest (tunic is one whole garment under it); blue chest patch removed; soft loose cowl instead of the stand-up collar; head cloth lower and shorter at the back; stronger stubble, freckles and brow scar; loose hair over the forehead (never the eyes); goggles plain worn brass.
- Tris LOD0 31,872 / LOD1 15,934 / LOD2 6,881. Eyes 288 each. 90 bones (55 body unchanged + 35 Swing_). New/moved swing: Swing_Sash_01-03 + Swing_SashB_01-03 (sash tails), Swing_Satchel_01 (satchel), Swing_Skirt{Front,Back,Left,Right}_01/02 (tunic panels). Swing_Scarf_* and Swing_Pouch_01 are now unused (no weights).
- Sora_Hair_LOD0 carries the 8 face blendshapes too (brows/lashes follow): drive with the same weights as Sora_Skin_LOD0.
- qa_art: PASS. Pose test (walk, sprint, board crouch, arms up, sit, head turn): no tears; capelet stays closed with arms down.
- Weak: clothes shaped by projection, not cloth-simulated; sleeve tops bulge a little at the shoulder; shin wraps read thick from close up; small orange spot at the brow scar; hand-made pose test, not real animation clips.

## 2.9 Board riding clips (fbx/Sora_BoardClips.fbx)
- Sora_Rig (same bones, names, parents as Sora.fbx) + Sora_ClipProxy (low mesh, 6.9k tris, only so Unity imports it as Humanoid). Use the clips on Sora.fbx via the Humanoid avatar.
- 30 fps takes: Board_Ride_Loop 3 s, Board_CarveLeft_Loop 2 s, Board_CarveRight_Loop 2 s, Board_Tuck_Loop 2 s, Board_Air_Loop 1 s, Board_Land 0.6 s (not a loop).
- Stance: left foot forward. Ankles sit on the SandBoard sockets (0, -0.25) and (0, +0.25), deck top 0.032 above the board pivot. Parent Sora to the board with Sora's root at the board pivot.
- CarveLeft leans toward +X (heel side), CarveRight toward -X (toe side). Swap them in code if the board turns the other way.
- Feet drift max 0.1 mm. Loops: last frame = first frame (0 mm gap). Unity: Loop Time on for the 5 loops, off for Land. Swing_ bones are not keyed (cloth/hair sway stays free).
- Knee bend: Ride 42-51 deg, Carve 45-61, Tuck 88-92, Air 95-99, Land peaks 94 at 0.15 s.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
