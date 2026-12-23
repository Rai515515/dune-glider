# City kit (env_city)

Sun-baked mud-plaster town pieces for the walled city. Built by `scripts/env_city.py` (build | bake | render).

| Piece | LOD0 tris | Notes |
|---|---|---|
| HouseSmall | 6,000 | one room, door, shutters, awning, poles, jars |
| HouseTall | 9,000 | two storeys, outer stair, roof terrace with shade cloth |
| DomeHall | 8,995 | guild front: dome, arched wood door frame, stair down to the underground guild, banner |
| MarketStall | 6,000 | counter, striped awning, clay pots |
| WallSegment | 6,000 | city wall with crenellations and beam ends |
| GateTower | 8,992 | arched gate, two towers, open gate leaves, banner |

- Each FBX = LOD0 + LOD1 (~50%) + LOD2 (~20%). Textures 2K URP Lit (Albedo, Normal, MetallicSmoothness, Occlusion) in `textures/`.
- Unity: LOD Group per piece; mix pieces, rotate and repeat to build streets. Metres, Y-up on import.

## Weak spots (honest)
- Windows have no interior: you see plaster behind the shutters, not darkness. Put a dark quad behind them in Unity, or I can add one.
- Plaster colour is one warm tone on every building; a second, paler wash would add variety.
- Awning stripes read slightly purple in some light.
- Doorways into the guild hall are open but have nothing behind them (interior not modelled yet).

## Pack 1 texture fix (Dec 22 2026)
- Occlusion maps re-baked: clean soft greyscale on a white background (old ones were blotchy on a blue fill).
- Albedo now ALREADY CONTAINS 30 % of that soft shadow. The game currently ignores _Occlusion; if the coder turns
  Occlusion on later, set Occlusion Strength to about 0.5 so the shadow is not applied twice.
- Normals and Albedo re-baked with new plaster / wood / woven cloth materials. Mesh, UVs and FBX are unchanged.

## Phase 1 (23 Dec prompt book): shared City sets + HouseSmall
AO already in Albedo: 30% (cavity shading from each set's own surface pattern). Shared sets can't hold one model's contact shadows; use Unity SSAO or lighting for those. _Occlusion files are not delivered.
Mesh names start with the set name; the game picks the longest matching set.
- **CityPlasterA / B / C** (2048, wall strip 4 m wide x 4 m high, repeats sideways only): map every wall with V = height above ground / 4 and U = distance along the wall / 4 (512 px per metre). Bottom 0.6 m darker, splashed, chipped, straw; top 0.5 m rain streaks and sun-bleach. A = sand-ochre, B = lime wash flaking to show A, C = rosy earth. Walls above 4 m: reuse V 0.25-0.75.
- **CityWood** (2048): rows of 256 px from the top: 0 grey-brown plank, 1 warm brown plank, 2 dark plank, 3 faded blue paint plank, 4-5 round log side grain (512 px), 6-7 end-grain discs (6 discs, 341 px each). Grain runs along U and tiles left-right.
- **CityCloth** (2048, double-sided as "Cloth"): 5 bands of 409 px from the top: rust/cream stripes, indigo/cream stripes, plain ochre, patterned rug, hessian. Stripes run along V; each band tiles left-right.
- **CityProps** (2048): 3 x 3 cells: clay1, clay2, clay3 / rope, basket, iron / brass, stone, sacks. Bottom-right strip (x 1366-2048, bottom 128 px) is the flat dark interior colour RGB 25,20,16 for window and door backs. Iron and brass areas are metal (255); rusty or tarnished spots are 0.
- **HouseSmall** (fbx/HouseSmall.fbx, rebuilt): meshes CityPlasterA_HouseSmall, CityPlasterB_HouseSmall (newer plaster patch), CityWood_HouseSmall, CityCloth_HouseSmall, CityProps_HouseSmall, each with _LOD0/1/2. Tris 5,568 / 2,782 / 1,108. Size 4.04 x 5.33 m (inside X +-2.1, Y -3.1..+2.3), top 3.52 m, walls go 0.5 m below ground. Door ajar with dark interior, 2 shutters (one crooked), 5 beam ends, awning sagging on bent poles with rope ties, 2 jars (one chipped), basket, folded rug, worn step, broken corner with bricks, back vent, crack and 2 leaning poles. Awning has wind sway in vertex colour red (0 at the wall, 1 at the front edge). qa_art: PASS.
- Weak spots: silhouette still fairly boxy from 10 m; the lime patch edge is straight-ish; door boards read flat; roof texture density 448 px/m (under the 500 target, roof is rarely seen); bricks at the broken corner are small.
- DELETE OLD FILES: env_city/textures/HouseSmall_Albedo.png, HouseSmall_Normal.png, HouseSmall_MetallicSmoothness.png, HouseSmall_Occlusion.png (a set named exactly like the FBX would cover the whole model).
