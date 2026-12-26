# env_saferock - 23 Dec 2026

## 3.1 SafeRockShelf (prompt book)
- fbx/SafeRockShelf.fbx: RockTop_SafeRockShelf_LOD0/1/2 (new set RockTop, 2048, 4 m repeat: pale wind-polished stone, pebbles, sand film, fine sand-filled cracks) and RockStrata_SafeRockShelf_LOD0/1/2 (shared set RockStrata from env_rocks). LOD0 9,288 / LOD1 4,642 / LOD2 1,856 tris.
- Size 55.5 x 55.3 m, irregular rounded outline. 92 big pavement plates (2.6-6 m) with 5-20 cm sand joints; plate tops 0.34-0.78 m above Z = 0, steps under 0.1 m, tilt under 2 degrees. Joint floor 0.15-0.6 m.
- Broken stepped rim; skirt goes to 3.2 m below ground. Three open gaps (about 22, 148 and 262 degrees, at least 10 m wide) where the rim becomes an 8-degree ramp into the sand.
- 12 joined boulders (2.5-5.6 m) and 2 tilted fins in 3 uneven groups on the outer ring; centre 35 m clear.
- fbx/SafeRockShelf_Collider.fbx: mesh SafeRockShelf_Collider, 584 tris, smooth top, sloped rim, simple blocks around the boulder groups. No material.
- textures/RockStrata_* here is only a local copy for checks; the game uses the shared one in env_rocks (not in the zip).
- DELETE OLD FILES: last night's set SafeRockShelf_Edge (and any other SafeRockShelf_* sets) with the old SafeRockShelf.fbx.

## SafeRockShelf _v2 (24 Dec polish)
- Plates are uneven: heights vary by up to 20 cm, tilts up to 4.5 deg, tops slightly warped, 3 in 10 have one edge heaved up, chamfers vary. Walkable top stays 0.31-0.84 m.
- RockTop texture less clean: dark desert-varnish stains, dark speckle, darker crack lips, rusty blotches.
- Boulders are broken blocks (cut by 16 random flat faces, flat shaded) instead of rounded loaves; 3 broken rubble chunks at the foot of each.
- 10,008 / 5,002 / 1,984 tris (max 14,000). Collider rebuilt, 584 tris.
Weak: pavement still reads pale in noon light; fins unchanged.
