# Healer (prompt 8.1), Phase 2 rebuild

- fbx/Healer.fbx: woman, 60, 1.61 m. Phase 2 people method on the GearSeller body, scaled to 0.965 (script art_full/scripts/npc_he.py).
  Replaces the old v3 Healer in this folder (the old one is still in Drive with the earlier art).
- Triangles: LOD0 29,754 / LOD1 14,875 / LOD2 6,402 (people budget 32,000 / ~15,000 / ~6,000). 69 bones, same humanoid rig.
- Texture sets 2048: Healer_Cloth, _Gear, _Skin, _Hair, _Eye. No _Occlusion.
- Look: layered sage-green robe to the ankles with patches and long bell sleeves, cream shawl open at the front and longer at the back,
  silver hair pulled back into a loose coiled bun, calm pale-brown eyes, age lines, herb-stained yellow finger ends, leather belt with
  five small stoppered clay jars and three dried-herb bundles, cloth medicine bag on the right hip with a strap across the body.
- Swing chains: robe (4 chains), shawl (2), herb bundles (1), bag (1), bun braid (2).
- qa_art PASS (2 fix rounds: shawl rebuilt, it read as a square bib in front).
- Weak: the hair reads more as a tight cap with a bun than loose hair; the hand wraps are the old fingerless glove shape
  (this body has no palm skin under them); the robe is one layer with a trim, not separate layered robes.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
