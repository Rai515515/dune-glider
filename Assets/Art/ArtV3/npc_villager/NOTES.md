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
