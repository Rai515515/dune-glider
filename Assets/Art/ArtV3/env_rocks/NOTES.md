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
