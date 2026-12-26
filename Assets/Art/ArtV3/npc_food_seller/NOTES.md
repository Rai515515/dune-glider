# Food & Water Seller (NPC 4) — art_v3

City stall-keeper who sells water, dates and dried food. Lean, cheerful man around 40 with a thick moustache under a
wide woven straw sun hat. Long off-white shirt with an indigo woven hem, short open indigo vest, rust striped sash,
brown trousers, sandals, big leather water skin on his back on a cross strap, brass dipper and a cloth date bundle at the belt.

## Files
- fbx/FoodSeller.fbx — rig (Unity Humanoid, 55 bones incl. Jaw + eyes, T-pose) + LOD0/1/2
- blend/ · textures/ (URP Lit: Skin, Cloth, Gear 2K; lashes 1K; Eye 512)
- renders/ — hero, back, face close-up, turntable
- build script: ../scripts/npc_food_seller.py

## Triangles
- LOD0 / LOD1 / LOD2: (43696, 21846, 9076). Use LOD1 in normal play on Android.

## Weak spots (honest)
- The chest strap reads thick and round, more like a tube than a flat leather strap.
- Moustache is dark and glossy; looks a little stuck-on in close-ups.
- Vest top edge and sash edges are ragged (frayed cloth look) — fine at game distance, rough up close.
- Water skin, dipper and bundle are rigid (no swing); shirt/vest need cloth or spring bones in Unity to move.
- Not tested in Unity yet; no animations (use Humanoid mocap).

## Phase 2.5 (prompt book) - 23 Dec 2026
- Rebuilt from the prompt book: man, 42, thin. Narrow face, long nose, sunken cheeks, big ears, smile lines and crinkled eyes, sun-dark skin.
- Moustache: thick, brown-black with grey: a shell on the upper lip + ~90 cards growing out to both sides (old "glued comb" removed). Short dark hair painted under the hat.
- Outfit: long off-white shirt with a straight indigo woven hem and cuffs, short open indigo vest with clean bound edges, rust striped sash with two hanging ends, brown trousers, sandals (sole, two toe straps, toe post, ankle and heel straps). Wide straw hat with a spiral-braid texture, 1 cm rim, bent down on one side, chin cord. Big wrinkled leather water skin on the back, dark and damp at the spout, carried on a flat leather strap across the chest. Brass dipper (right hip), cloth date bundle (left hip).
- Sets: FoodSeller_Skin, _Eye, _Hair (cut-out), _Cloth, _Gear. LOD0 30,526 tris (Skin 20,258 incl. bare feet, Cloth 5,800, Gear 2,824, Hair 1,068, eyes 288 each).
- Bones 71: 55 Humanoid unchanged + Swing_Hem1-4_01/02, Swing_Sash_01/02, Swing_SashB_01/02, Swing_Skin_01/02, Swing_Dipper_01, Swing_Bundle_01.
- Face shapes: Blink_L/R, Smile, Frown, BrowsUp, Squint, MouthPress, MouthOpen (new).
- qa_art PASS (1 fix round: hat crown too tall, chin cord through the face; shirt-hem weights). Pose test fine for walk/run/arms/head; sitting stretches the shirt front (no cloth sim).
- Weak: shirt hem stretches when sitting; sandal soles a bit wide; hat brim plain at the edge.

## _v2 fixes
- v2 (Dec 23): back-hem streak fixed. Cuff bands on the shins had been tied to the skirt swing bones, so they stayed behind and stretched to the foot when a leg lifted; they now follow the leg.
- v2 (Dec 23): collar gaps fixed. A thin seal ring of cloth now closes the gap between the neck and the collar, wrongly wound faces were flipped, and the collar band is two-sided. These were black gaps with one-sided (culled) faces, as in Unity. Cloth normals are now computed by the importer (custom normals cleared).

## FoodSeller _v3 (24 Dec polish: shoulder slits + collar slivers)
- Cloth and gear faces round the shoulders, collar and chest that were wound the wrong way (they vanish with backface culling and show the empty inside) are turned the right way, in all 3 LODs.
- The two face rings along open garment edges round the shoulders, armholes and collar get a lining from behind (reversed copy 0.8 mm under), LOD0 only.
- LOD0 31980 tris (max 32,000); gear trimmed a little where needed to stay under. LOD1/LOD2 unchanged in size.
Weak: some small slits remain under the arms and at the shoulder seam when seen close with backface culling. Setting the cloth materials to render both sides in Unity (Render Face: Both) hides all of them at no triangle cost.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
