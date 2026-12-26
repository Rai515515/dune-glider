# City Guard (NPC 5) — art_v3

Royal city guard at the gates and on patrol. Man around 30 with cropped hair under a rounded steel helmet with a
brass rim, nose bar and mail neck guard. Scale-armour vest over a plum padded tunic, plum front panel with a gold
border, brass petal crest (the crown's mark), leather shoulder plates, bracers and shin guards, boots, short sword
at the belt, round shield on his back.

## Files
- fbx/CityGuard.fbx — rig (Unity Humanoid, 55 bones incl. Jaw + eyes, T-pose) + LOD0/1/2
- blend/ · textures/ (URP Lit: Skin, Cloth, Gear 2K; lashes 1K; Eye 512)
- renders/ — hero, back, face close-up, turntable
- build script: ../scripts/npc_city_guard.py

## Triangles
- LOD0 / LOD1 / LOD2: (48308, 24151, 10089). Use LOD1 in normal play on Android.

## Weak spots (honest)
- Shoulder guard edges are a little ragged (cloth-sim leather).
- The front panel hangs flat and stiff, like a board; it needs cloth or spring bones to swing.
- Helmet, armour and sword are rigid on the rig; fine for walking, may clip in big arm poses.
- Not tested in Unity yet; no animations (use Humanoid mocap).

## Phase 2.6 (prompt book) - 23 Dec 2026
- Rebuilt from the prompt book: man, 30, tall and broad. Square face, thick neck, broken nose bent to his left, narrow watchful eyes, short dark beard (painted on the skin + short cards), pale strip on the forehead under the helmet rim, small nose-bridge scar.
- Outfit: rounded steel helmet with dents and scratches, brass rim, nose bar, brass petal crest; mail curtain to the shoulders (mail in the texture on one wavy sheet). Plum padded tunic with quilting, skirt to mid-thigh. Scale vest: scales painted into colour/normal, one row of real scales on the lower edge. Plum front panel with gold border and soft folds, leather belt with brass buckle. Smooth leather shoulder plates in 3 overlapping layers with rolled edges, stitching and brass rivets. Bracers, front shin guards, boots, dark trousers. Short sword in a leather scabbard (left hip). Round wooden shield with plum leather face, iron rim and boss on the back, flat strap across the chest.
- Old 22,800-triangle scale armour removed.
- Sets: CityGuard_Skin, _Eye, _Hair (cut-out), _Cloth, _Gear. LOD0 29,632 tris (Skin 16,240, Cloth 5,600, Gear 6,400, Hair 816, eyes 288 each).
- Bones 73: 55 Humanoid unchanged + Swing_Skirt1-4_01/02, Swing_PanelL/R_01..03, Swing_MailL/B/R_01, Swing_Scabbard_01.
- Face shapes: Blink_L/R, Smile, Frown, BrowsUp, Squint, MouthPress, MouthOpen (new).
- qa_art PASS (2 fix rounds: shin guards on the wrong side, rivets off the plates, beard read as a black mask, scales too faint, flat hair map).
- Weak: beard is mostly paint (reads short and dark, flat up close); mail curtain is one smooth sheet; scabbard hangs straight when he sits.

## _v2 fixes
- v2 (Dec 23): back-hem streak fixed. Cuff bands on the shins had been tied to the skirt swing bones, so they stayed behind and stretched to the foot when a leg lifted; they now follow the leg.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
