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
