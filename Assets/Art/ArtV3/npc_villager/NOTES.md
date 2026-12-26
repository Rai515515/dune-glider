# Outskirts Villager (NPC 6) — art_v3

City-outskirts client who hires Sora for small deliveries. Weathered woman around 50, greying hair under a fitted
striped headscarf tied at the nape (two tails on the back), patched ochre robe with a woven hem, brown sash,
striped shoulder shawl, two-strand clay bead necklace, copper bangles, sandals, woven basket of dates tied to the sash.

## Files
- fbx/Villager.fbx — rig (Unity Humanoid, 55 bones incl. Jaw + eyes, T-pose) + LOD0/1/2
- blend/Villager.blend · textures/ (URP Lit: Skin, Cloth, Gear 2K; lashes 1K; Eye 512)
- renders/ — hero, back, face close-up, turntable
- build script: ../scripts/npc_villager.py

## Triangles
- LOD0 / LOD1 / LOD2: (46872, 23435, 9773). Use LOD1 in normal play on Android.

## Weak spots (honest)
- The shawl's collar crumples into a jagged ring at the neck; only visible in close-ups.
- Headscarf stripes stretch at the back of the head, and the scarf bulges over the ears.
- The robe shows a small crease at the waist that reads like a navel.
- Basket, beads and bangles are rigid (no swing); robe/shawl need cloth or spring bones in Unity to move.
- Not tested in Unity yet; no animations (use Humanoid mocap).

## Phase 2.7 (prompt book) - 23 Dec 2026
- Rebuilt from the prompt book: woman, 52, 1.61 m, sturdy. Round weathered face: soft jowls, broad nose, eye bags (tired, kind eyes), corners of a thin mouth slightly down, deep forehead/eye/mouth lines and age spots painted in.
- Outfit: ochre robe to the ankles in one closed shell (no waist crease), long sleeves, woven hem, 4 sewn patches with dark seams and running stitches. Brown sash with side knot and two short ends. Brown-and-cream striped shawl over the shoulders: smooth drape, stripes run straight along the cloth, soft rolled edge at the neck, two front corners. Fitted striped headscarf: one smooth hood, soft over the ears, folds gathered to a knot at the nape, two tails. Two strands of clay beads lying on the shawl. 3 copper bangles per wrist, sandals, woven basket of dates hanging from the sash (left hip).
- Hair: grey strands escaping at the forehead and temples (cut-out cards). Old plastic hair shell removed; skull/ear skin under the closed scarf removed (never seen).
- Sets: Villager_Skin, _Eye, _Hair (cut-out), _Cloth, _Gear. LOD0 30,359 tris (Skin 20,024, Cloth 5,899, Gear 3,500, Hair 360, eyes 288 each).
- Bones 77: 55 Humanoid unchanged + Swing_Hem1-6_01/02, Swing_ShawlL/R_01/02, Swing_ScarfA/B_01/02, Swing_Beads_01, Swing_Basket_01.
- Face shapes: Blink_L/R, Smile, Frown, BrowsUp, Squint, MouthPress, MouthOpen (new).
- qa_art PASS (2 fix rounds: grey band painted on the forehead, hair strands too white and wide).
- Weak: escaping hair strands are small and read faintly; long robe hem tears into points in crouch and sit (no cloth sim); shawl sides meet the sleeves in T-pose.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
