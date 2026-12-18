# Gear Seller (NPC 3) — art_v3

City market gear seller; explains camping gear to Sora. Woman in her 30s, dark hair pulled tight into a coiled
braid bun with a short nape braid, rust headband, brass ear studs. Dusty teal tunic, cuffed sand trousers, cloth shin
wraps over short dark boots, fingerless gloves, stiff leather bib apron (neck strap) with two pockets holding a
hammer, awl and cloth swatch, coiled rope on the left hip, leather pouch at the back, brass compass on a cord.

## Files
- fbx/GearSeller.fbx — rig (Unity Humanoid, 55 bones incl. Jaw + eyes, T-pose) + LOD0/1/2
- blend/GearSeller.blend · textures/ (URP Lit: Skin, Cloth, Gear 2K; lashes 1K; Eye 512)
- renders/ — hero, back, face close-up, turntable
- build script: ../scripts/npc_gear_seller.py

## Triangles
- LOD0 / LOD1 / LOD2: (38688, 19341, 7972). Use LOD1 in normal play on Android.

## Weak spots (honest)
- Hair is a thin solid shell: from the front it reads like a dark cap under the headband, not individual hair.
- The apron and bib are stiff flat leather; they will not bend when she walks.
- The shin wraps look torn and papery up close.
- The tunic creases oddly at the chest and has a slight shine.
- Rope, tools, compass and pouch are rigid (no swing).
- Not tested in Unity yet; no animations (use Humanoid mocap).
