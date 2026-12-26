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

## 5.13-5.15 remade (night run, 23 Dec)
- **PalmHair v3** (delivered as dune_p1_PalmHair_v3.zip): only the reed area changed (x 1280-1535): green blade, dry straw blade, pale gold feathery plume on a thin stem. Frond strips, grass, twigs and flowers unchanged, so the palms need nothing new.
- **OasisBank** (new, 2048): strip set for the pool shore. U runs along the shore (4 m repeat), V = distance from the water: floor (darker toward the middle) 0-0.25 | algae line at 0.25 | wet mud with footprints 0.25-0.45 | cracked drying plates 0.45-0.7 | pale salt line 0.7-0.78 | dry sand with ripples 0.78-1.
| Model | Size | LOD0 / LOD1 / LOD2 tris |
|---|---|---|
| ReedClump | 1.7 x 1.7 x 1.9 m | 928 / 432 / 208 (LODs rebuilt with fewer blades) |
| GrassTuft | about 0.9 m wide, 0.5 m high | 96 / 60 / 24 |
| GrassTuftB | about 1.0 m wide, 0.35 m high, drier | 96 / 60 / 24 |
| PoolBank | X -7.0..7.6, Y +-5.05, floor 0.9 m under the water | 2,140 / 1,070 / 531 (OasisBank shore + 14 OasisProps stones) |
| PoolWater | outline 10 cm beyond the water edge, Z -0.12 | 160, one mesh |
- ReedClump: 64 cut-out blades (a third dry, some snapped over, short dark ones at the base) + 12 real stems with crossed plume cards. Mesh PalmHair_ReedClump (cut-out, double-sided). Wind in vertex colour (0 at the ground to 1 at the top).
- PoolBank: outer edge slopes to 0.4 m BELOW ground all round. **Terrain must be lowered 1 m under the pool.**
- PoolWater: UVs 1 per 2 m, vertex colour green = depth (0 at the shore, 1 deep). Material name PoolWater for the coder's water shader.
Weak: pool outline close to an oval (the kidney notch is small); GrassTuftB reads thin from close.

## Palms _v2 (24 Dec polish)
- All three: fronds keep their arch and then fall softly at the tip; leaflets lift near the stem and hang down toward the tip (no more bottle-brush). Wider fronds.
- PalmTall: 44 fronds (was 34), crown 4.9 x 5.1 m, 9.2 m tall above ground; 3,876 / 1,743 / 517 tris.
- PalmLeaning: 36 fronds (was 28); exposed roots start inside the trunk flare, spread unevenly, differ in length and thickness and dive into the sand; 3,336 / 1,429 / 421.
- PalmYoung: leaf bases are curved boots wrapped round the trunk (were flat planks); fronds a bit lower, 2.6 m; 2,056 / 751 / 213.
- Same sets (PalmBark_v2, PalmHair, OasisProps), no texture change.
Weak: date bunches still read like cones; young palm bare stems show between fronds.

## Well _v2 (24 Dec polish)
- Bucket: soft leather look: 16 sides, sagging creases, one side caved in, a sewn seam ridge, rope sewn round the rolled rim.
- Trough water: separate mesh PoolWater_Well_LOD0/1/2 (48 tris) with material PoolWater, so your pool water shader works on it; 7.5 cm under the rim, tiny ripple, vertex colour green = depth like PoolWater. The trough floor under it is dark mud. qa_art flags this mesh because PoolWater has no texture set (same as PoolWater.fbx).
- Fixed: one trough wall had UVs running into the dark cell (it showed blue-black).
- OasisProps_Well 4,024 / 2,012 / 803 tris.
Weak: well stones still one pale tone.
