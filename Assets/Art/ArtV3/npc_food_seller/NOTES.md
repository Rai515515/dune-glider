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
