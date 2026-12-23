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

## Phase 1 (23 Dec prompt book): PalmBark, PalmHair
- **PalmBark** (2048): cut leaf bases in a diamond pattern with fibre between; 8 diamonds across, 16 up; V = up the trunk; seamless both ways. Weak: diamonds too regular, tops a bit jagged; will be redone with the palms in 5C.
- **PalmHair** (2048, cut-out alpha, threshold 0.4, double-sided as "Hair"): x 0-1279 five frond strips 256 px wide, full height, base at the bottom: green A, green B, green C, half-dry, dead brown. x 1280-1535 reeds. x 1536-2047 top half grass tufts; bottom-left quarter of that dry shrub twigs; bottom-right small desert flowers. Background colour is the leaf average, so no dark halos.

## 5.10-5.12 Palms + OasisProps + PalmBark v2 (prompt book) - 23 Dec 2026
- New shared set OasisProps (2048, 3x3 cells from top-left: mud, stone, wood / rope, leather, dates / clay, dark shaft-water, weathered trunk wood).
- PalmBark redone (5C): irregular staggered cut leaf bases with fibre between, no regular diamond grid. Delivered as dune_p1_PalmBark_v2.zip.
- Each palm: meshes PalmBark_<Palm>, PalmHair_<Palm> (cut-out frond strips) and OasisProps_<Palm> (frond stems, date stalks, dates). LODs are rebuilt with fewer fronds and segments (not decimated) so the cut-out cards stay clean. Wind value in vertex colour (fronds 0.25 at the base to 1 at the tip, trunk up to 0.25 at the top).
- Every frond: one V-folded strip of 10 segments (LOD0) with PalmHair leaflets + a thin 3D stem; three ages (upright new, arching full, drooping half-dry) and a skirt of dead brown fronds.
- PalmTall: 9.07 m high, crown about 4.7 m, 34 fronds, 3 orange-brown date bunches on curved stalks, root flare into the sand, leaf-base bumps in the top 1.5 m. LOD 3,124 / 1,155 / 433 tris.
- PalmLeaning: 6.92 m high, leans toward +X, bends out low and curves up, exposed roots on the -X side, old scar halfway, 28 fronds, 2 date bunches. LOD 2,740 / 1,197 / 373.
- PalmYoung: 2.48 m high, crown about 3.9 m, fat short trunk covered in leaf bases, 16 fronds in a fountain, two small shoots. LOD 1,902 / 795 / 213.
- DELETE OLD FILES: sets PalmTall, PalmLeaning, PalmYoung (the one-set-per-model textures); moved to art_full/retired/env_oasis.

## 5.16 Well (v3 batch 4, Dec 23)
- Mesh OasisProps_Well_LOD0/1/2 on the shared OasisProps set (stone, trunk, wood, rope, leather, dark, mud). No textures of its own.
- About 2.36 x 1.96 m, 2.0 m high. Ground Z = 0; front = -Y. Stone ring 5 courses (bottom course sunk 0.2 m), 35 cm thick, rope grooves on the top rim.
- Dark shaft 3 m deep with a dark water disc at -2.6 m. Two forked trunks, crossbar thinner in the middle, wooden wheel; rope over the wheel to the bucket on the rim, slack end sags to a tie on the left post. Stone trough beside it, damp mud patch.
- LOD 3,724 / 1,862 / 737 tris.
- DELETE OLD FILES: Well_Albedo/Normal/MetallicSmoothness/Occlusion and fbx/Well.fbm (old per-model set); moved to art_full/retired/env_oasis.
