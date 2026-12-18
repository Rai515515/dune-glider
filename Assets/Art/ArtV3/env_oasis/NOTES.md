# Oasis kit (env_oasis) — tribal home

Built by `scripts/env_oasis.py` (build | bake | render). Fronds and reeds are solid geometry (no see-through cards).

| Piece | LOD0 tris | Notes |
|---|---|---|
| PalmTall | 16,000 | 7.5 m date palm, bark ridges, 18 fronds, dry hanging fronds, date bunches |
| PalmLeaning | 14,000 | 6 m palm leaning out over water |
| PalmYoung | 7,942 | short young palm |
| ReedClump | 5,953 | reeds with seed heads and flat blades |
| GrassTuft | 480 | dry grass clump (scatter many) |
| PoolBank | 8,000 | muddy wet bank ring + pool floor + wet stones |
| PoolWater | 64 | flat water surface — use a URP water/transparent shader in Unity |
| Well | 3,258 | dry-stone ring, wooden frame + crank, rope, leather bucket |

- Each FBX = LOD0/1/2 (PoolWater: one mesh). Textures 2K URP Lit in `textures/`.
- Unity: cut a hole in the terrain (or lower it) where PoolBank sits; palms need a wind shader to sway.

## Weak spots (honest)
- Palms are heavy for phones (14-16k at full detail); use LOD1 (~8k) beyond a few metres.
- Fronds are double geometry, not a real leaf texture, so they look slightly plastic up close.
- The bank shows a raised rim where it meets flat ground; blend with terrain paint.
