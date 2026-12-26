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

## Phase 2.4 (prompt book) - 23 Dec 2026
- Rebuilt from the prompt book: woman, 33, wiry. Heart-shaped face (narrow jaw, pointed chin, wide high cheekbones, short upturned nose, large dark eyes), light crow's feet, faint burn mark on the chin.
- Hair: black, a fitted strand shell combed back from the hairline + short hairline strand cards, coiled braid bun at the back of the crown, nape braid with a tie, loose wisps at temples and nape, rust headband pressing into the hair. Old rubber cap removed.
- Outfit: dusty teal linen tunic to the upper thigh with a woven neck trim and 3/4 sleeves, sand trousers with cuffs, neat ridged cloth shin wraps, short dark boots, fingerless gloves (old glove shape kept: the skin has no palm under it). Thick leather bib apron that curves round the body and stiffens below the hip, scratches and oil stains, one flat 3 cm neck strap lying on the shoulders, two waist ties knotted at the back with tails. Pockets with hammer, awl and blue cloth swatch. Rope coil on the left hip, pouch at the back, brass compass on a cord.
- Sets: GearSeller_Skin, _Eye, _Hair (cut-out), _Cloth, _Gear. LOD0 29,306 tris (Skin 14,342, Cloth 7,600, Gear 4,184, Hair 2,604, eyes 288 each).
- Bones 65: 55 Humanoid unchanged + Swing_Apron1-3_01/02, Swing_Rope_01, Swing_Compass_01, Swing_Braid_01/02.
- Face shapes: Blink_L/R, Smile, Frown, BrowsUp, Squint, MouthPress, MouthOpen (new).
- qa_art PASS (2 fix rounds: palms missing under the gloves; flat hair colour). Pose test clean except sitting (apron through the thighs: no cloth sim).
- Weak: hair still reads a little like a smooth cap from the side (strands are in the texture, not the shape); apron is a stiff shell.

## _v2 fixes
- v2 (Dec 23): collar gaps fixed. A thin seal ring of cloth now closes the gap between the neck and the collar, wrongly wound faces were flipped, and the collar band is two-sided. These were black gaps with one-sided (culled) faces, as in Unity. Cloth normals are now computed by the importer (custom normals cleared).

## GearSeller _v3 (24 Dec polish: shoulder slits + collar slivers)
- Cloth and gear faces round the shoulders, collar and chest that were wound the wrong way (they vanish with backface culling and show the empty inside) are turned the right way, in all 3 LODs.
- The two face rings along open garment edges round the shoulders, armholes and collar get a lining from behind (reversed copy 0.8 mm under), LOD0 only.
- LOD0 31154 tris (max 32,000); gear trimmed a little where needed to stay under. LOD1/LOD2 unchanged in size.
Weak: some small slits remain under the arms and at the shoulder seam when seen close with backface culling. Setting the cloth materials to render both sides in Unity (Render Face: Both) hides all of them at no triangle cost.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
