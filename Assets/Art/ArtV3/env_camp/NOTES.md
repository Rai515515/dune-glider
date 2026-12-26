# Tents: checkpoint + rebel camp (env_camp)

Built by `scripts/env_camp.py` (build | bake | render). All original designs.

| Piece | LOD0 tris | Notes |
|---|---|---|
| CheckpointTent | 7,732 | low ridge tent, tall marker pole with long orange pennant (visible from the dunes = respawn point), lantern, bedroll, jar |
| RebelTent | 12,000 | big woven tent peaked at 6 poles, side walls, open front, rug, cushions, chest |
| Campfire | 2,336 | stone ring, charred logs, ash, tripod + pot, seat logs |
| SupplyPile | 6,000 | crates, sacks, barrel with hoops, rolled rug, rope |
| Banner | 2,900 | rebels' own banner: rust cloth with sand-coloured rising chevrons, tattered hem |
| WindScreen | 2,360 | low cloth fence on stakes |

- Each FBX = LOD0/1/2. Textures 2K URP Lit in `textures/`.
- Unity tip: give the lantern glass an emissive material at night; pennant and banner can use a simple vertex-wave shader to flap.

## Weak spots (honest)
- Cloth is sculpted, not simulated: it doesn't move unless you add a wind shader.
- Sacks are smooth blobs up close.
- Tent pole tops poke through the cloth a little (looks like real pole caps, but it's a shortcut).

## Pack 1 texture fix (Dec 22 2026)
- Occlusion maps re-baked: clean soft greyscale on a white background (old ones were blotchy on a blue fill).
- Albedo now ALREADY CONTAINS 30 % of that soft shadow. The game currently ignores _Occlusion; if the coder turns
  Occlusion on later, set Occlusion Strength to about 0.5 so the shadow is not applied twice.
- Normals and Albedo re-baked with new plaster / wood / woven cloth materials. Mesh, UVs and FBX are unchanged.

## Phase 1 (23 Dec prompt book): shared Camp sets
AO already in Albedo: 30%. No _Occlusion delivered.
- **CampCloth** (2048, double-sided as "Cloth"): 6 bands of 341 px from the top: goat-hair black-brown weave, undyed canvas, orange flag cloth, rust banner cloth (with ochre trim bars), rug, felt. Each band tiles left-right.
- **CampProps** (2048): 3 x 3 cells: wood, rope, clay / iron, brass, charred log / ash, sacks, leather. Iron and brass are metal (255) except rust/tarnish spots.
- Used from Phase 5 on (mesh names CampCloth_<Model>_LOD0 etc).

## 5.1 CheckpointTent (prompt book) - 23 Dec 2026
- Shared sets only: CampCloth_CheckpointTent_LOD0/1/2 and CampProps_CheckpointTent_LOD0/1/2. LOD0 4,812 tris.
- Bounds X -1.22..3.36, Y -2.85..2.18, marker pole top 4.0 m, poles sunk 0.2-0.3 m. Ground Z = 0. Front = -Y.
- Low ridge tent (ridge 1.36 m, slightly bent ridge pole), panels sag between supports and are pulled out at the 4 side guy points, seam ridges every 70 cm, hem on the sand. Front flap tied open (left half rolled and tied, right half folded back); closed back wall.
- Inside: rug mat, tied bedroll, folded blanket, water jar. 6 guy ropes with wooden pegs and stones. Brass lantern on an iron hook at the front pole. Outside: ring of 9 stones with ash and charred sticks, sitting cushion.
- Marker pole 4.0 m with an orange pennant 1.6 m long (flag band of CampCloth): swallow-tail split end, S-wave, wind value in vertex colour (0 at the pole, 1 at the tips).
- Uses the CampCloth felt band for the tent cloth (the canvas band reads as stained marble up close).
- DELETE OLD FILES: set CheckpointTent (CheckpointTent_Albedo/Normal/MetallicSmoothness/Occlusion). Moved to art_full/retired/env_camp.

## 5.2-5.6 remade (night run, 23 Dec)
Shared sets only (CampCloth, CampProps); WindScreen's sand bank uses SandGround (shipped with fx_worm; local copy in textures/ only for checks). Old per-model textures removed.
| Model | Size | LOD0 / LOD1 / LOD2 tris |
|---|---|---|
| RebelTent | body X +-4.3, Y -3.0..3.3, peaks 2.9 m (ropes/pegs reach X +-5.3, Y -4.3) | 8,544 / 4,272 / 1,867 |
| Campfire | 3.4 x 3.1 x 1.35 m (tripod top) | 2,596 / 1,298 / 559 |
| SupplyPile | 3.3 x 1.6 x 1.0 m | 5,578 / 2,769 / 1,194 |
| Banner | pole 5.2 m, cloth 1.05 x 2.1 m, ropes to 2.4 m | 2,402 / 1,201 / 598 |
| WindScreen | 5.1 m panels (6 m with sand), 1.1 m high | 2,072 / 1,035 / 496 |
- RebelTent: black goat-hair roof on two rows of 4 poles (soft peaks), open front with 4 edge poles, back and rear side walls pinned with 12 pins, rugs, 6 cushions, low table with map and brass teapot, iron-banded chest, hanging lamp, woven curtain at X 1.9. Wind in vertex colour (roof 0-0.15, curtain up to 0.2).
- Campfire: 11 soot stones, ash bed with coals, 5 logs (char + pale ends), tripod lashed with rope, dented iron pot on a chain, 2 split-log seats, saddle rug on a flat stone, wood pile, clay cup. Centre open for flames (radius 0.25 m above the ash).
- SupplyPile: 3 crates (one open with straw and jars, lid leaning), 4 slumped sacks with tied necks + grain spill, 14-stave barrel with 4 hoops tilted into the sand, rolled rug with spiral end, rope coil, saddle bag, felt cover over the crates.
- Banner: rust cloth, cream chevrons as painted strips 4 mm off the cloth (uneven edges), tattered bottom, 6 loops, rope grip, 3 guy ropes with pegs, base stones. Wind 0 at the bar to 1 at the bottom. WEAK only by the AO-map check (CampProps rope cell); AO maps are not delivered.
- WindScreen: 6 crooked stakes of different heights, 5 woven mats bulging to +Y (wind from -Y), middle mat torn and mended with a leather patch and stitches, laced to the stakes, sand bank 27 cm high on the -Y side sinking below ground at its edges.
Weak: tent peaks a little regular; seats on the campfire read grey; mats look like plain cloth from close.

## CheckpointTent _v2 (24 Dec polish)
- Seams: deeper sewn grooves (14 mm) plus a dark 5 cm stitched strip over each of the 8 seams, standing 6 mm off the cloth: visible from 10 m.
- 5 sewn-on patches (3 dark goat-hair, 2 faded red) on both roof panels, 20-50 cm, slightly skewed. The old light patch that read as a highlight is gone.
- 5,382 / 2,690 / 1,052 tris (max 8,000), same Camp sets.
Weak: stone ring and pennant unchanged.
