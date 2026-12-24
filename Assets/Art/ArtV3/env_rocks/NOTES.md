# Sandstone rocks (env_rocks) — v2

Six layered sandstone pieces, original shapes. Built by `scripts/env_rocks.py` (build | bake | render).

| Piece | LOD0 tris | LOD1 | LOD2 |
|---|---|---|---|
| Rock_BoulderA | 2,500 | ~50% | ~20% |
| Rock_BoulderB | 2,499 | ~50% | ~20% |
| Rock_Slab | 1,998 | ~50% | ~20% |
| Rock_Pillar (hoodoo) | 4,000 | ~50% | ~20% |
| Rock_Arch | 5,999 | ~50% | ~20% |
| Rock_CliffChunk | 5,999 | ~50% | ~20% |

- Each FBX holds LOD0/1/2 meshes. Textures in `textures/`: Albedo, Normal, MetallicSmoothness, Occlusion (2K, URP Lit).
- Unity: import FBX, add LOD Group (0.6 / 0.25 / 0.08 screen size), material = URP Lit with the four maps.
- Scale is metres; rotate and scale (0.5x to 3x) freely to make many variants from six.

## Weak spots (honest)
- Cliff chunk still reads a bit boxy up close.
- Colour is one warm peach family; a second cooler/greyer variant would help variety.
- Boulders' strata look like stacked rings from some angles.

## Phase 1 (23 Dec prompt book): RockStrata
- **RockStrata** (2048): layered sandstone, beds 5-40 cm, desert varnish streaks, weathering pockets, joints. V = height, 4 m per repeat, seamless both ways (512 px per metre). AO already in Albedo: 30%.
- Weak: small dark dashes in some beds read a little like wood grain up close. Will be revisited with the rocks in Phase 5.

## 5.17-5.22 remade (night run, 23 Dec)
All rocks now use the shared sets only: RockStrata (env_rocks, shipped in dune_p1_RockStrata_v2.zip) and, for flat tops, RockTop (env_saferock, shipped with SafeRockShelf). The old per-rock textures are gone; textures/RockTop_* here is only a local copy for checks.
Mesh names RockStrata_<Model>_LOD0/1/2 (+ RockTop_<Model>_LOD0/1/2 where named). Pivot ground centre, ground Z = 0, bottom 0.5 m under ground. UVs: V = height, 4 m per repeat.
| Model | Size above ground | LOD0 / LOD1 / LOD2 tris | Notes |
|---|---|---|---|
| Rock_BoulderA | 2.6 x 1.95 x 1.35 | 1,746 / 872 / 384 | tilted 15 deg, flat split face -Y, rounded +X end |
| Rock_BoulderB | 2.0 x 1.9 x 2.0 | 1,746 / 872 / 384 | two blocks, dark gap, top overhangs, pits on +Y |
| Rock_Slab | 5.3 x 3.9 x 0.75 | 1,746 / 872 / 384 | 3 pieces, walkable top = RockTop_Rock_Slab (bumps < 6 cm) |
| Rock_Pillar | 2.7 x 2.8 x 6.2 | 3,394 / 1,696 / 746 | undercut -X side, leaning hard cap, rubble foot |
| Rock_Arch | 12.4 x 3.2 x 6.0 | 4,850 / 2,424 / 1,066 | opening about 6.5 x 4.1 m, layers straight through, fallen blocks |
| Rock_CliffChunk | 10.5 x 6.0 x 7.5 | 5,820 / 2,910 / 1,280 | ledges = RockTop, 3 cracks, detached tower +X, cave, rubble slope; ends lean back to overlap copies |
| Rock_CliffChunkB | 13.0 x 6.0 x 4.5 | 5,820 / 2,908 / 1,278 | lower, longer version |
Wind-worn smoother side is +X on all of them. Weak: BoulderA still a bit loaf-shaped; cliff silhouettes still fairly rectangular from far; pillar cap reads like a table top.
