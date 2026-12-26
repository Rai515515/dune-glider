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

## 4.2 HouseTall (prompt book, Rahul 23 Dec: max 6,000 tris) - 23 Dec 2026
- Rebuilt with the shared City sets (CityPlasterA, CityWood, CityCloth, CityProps). Old HouseTall_* textures and HouseTall.fbm retired (moved to art_full/retired/env_city); delete them from the Unity project.
- Footprint X -2.22..+4.54 (incl. outside stair), Y -2.45..+2.30, main roof 6.70 m, shade cloth top 8.24 m. Ground Z = 0; walls and stair go 0.3-0.5 m below ground.
- LOD0 5,728 tris (PlasterA 2,396, Wood 2,124, Cloth 428, Props 816); LOD1 ~2,880; LOD2 766.
- Two storeys, upper one set back and leaning slightly; 16 real worn steps with a low side wall up to the lower roof terrace (gap in the parapet); wooden balcony box with a petal lattice (real holes) and dark inside; faded blue shutters; two irregular rows of beam ends; roof terrace with sagging ochre shade cloth on 4 crooked poles (wind in vertex colour), clothes line with 3 cloths, 3 stacked jars, zigzag brick band, clay spout with a water stain below. Deep openings with dark interior planes.
- CityProps_Normal.png: the dark interior strip now has a faint bump (it was perfectly flat, which failed qa_art on houses with many openings). Shipped as dune_p1_CityProps_v3.zip.

## 4.2 HouseTall _v2 - 23 Dec 2026
- Same model; wall UVs fixed: above 4 m the plaster's dark ground band repeated as a brown stripe across the walls. Now the map mirrors above 4 m, so the dark band is only at the foot.

## 4.5 WallSegment, WallSegmentB, WallSegmentC (prompt book) - 23 Dec 2026
- Shared City sets (CityPlasterA/B, CityWood, CityProps). Old WallSegment_* textures + WallSegment.fbm retired (art_full/retired/env_city).
- Width exactly 8.02 m (X +-4.01). OUTSIDE = -Y, inside walkway = +Y. Both end cross-sections are identical in all three versions (checked vertex by vertex), and the plaster U runs exactly 0..2 across the segment, so copies join without a seam.
- Base 2.1 m thick (Y +-1.05) tapering to 1.2 m; merlon tops 6.70 m max. Ground Z = 0, foot 0.5 m below. The sand pile outside reaches Y -1.98 (-2.07 for the B props): it sits outside the 2.1 m base on purpose, against the outer foot.
- A 2,616 tris: soft wavy faces, 2 shallow buttresses, 6 uneven worn merlons (2 with real arrow slits), walkway ledge at 5.3 m inside, 5 beam ends, 3 rain channels with stains, sand 0.5 m against the outside.
- B 3,324 tris: + raised lime plaster repair patch, 3 timber shores on a sole plank with iron lashings.
- C 3,026 tris: one battlement collapsed (parapet broken down), exposed brick courses, fallen bricks on the walkway and in the sand, bird droppings under merlons.

## 4.4 GateTower (prompt book) - 23 Dec 2026
- Shared City sets (CityPlasterA/B, CityWood, CityCloth, CityProps). Old GateTower_* textures + GateTower.fbm retired (art_full/retired/env_city).
- Total width exactly 13.42 m (X -6.71..+6.71, checked), Y -2.88..+2.30, top 10.46 m. Front (outside) = -Y. Ground Z = 0, foot 0.5 m below. LOD0 10,032 tris.
- Two different tapering towers with rounded corners, the left (-X) 0.6 m taller; buttress ribs, 3 arrow slits each (real depth, dark backs), rows of beam ends, three bands of raised brick triangles, uneven stepped battlements. Pointed arch 4.4 m wide, 5.6 m high, clear through, with a rolled plaster moulding.
- Double gates (12 cm planks, iron straps, studs) folded back against the passage walls; one stone paving surface in the passage (2 cm proud, no overlaps), wheel-worn threshold, scraped arcs where the gates swing.
- Banner 1.6 x 2.6 m plum with gold petal crest and gold edge, soft folds, hung by 6 loops from a pole on two brackets. Two iron fire bowls on brackets (fire = game effect).
- CityCloth: the right half of the hessian band now holds two banner cloths (plum/gold for the gate, wine/cream for the guild hall). Shipped as dune_p1_CityCloth_v2.zip.

## 4.3 DomeHall / Guild Hall (prompt book + Rahul 23 Dec) - 23 Dec 2026
- Shared City sets. Old DomeHall_* textures + DomeHall.fbm retired (art_full/retired/env_city).
- NO stairs going down (Rahul). Inside the open door: a dark room (3.8 x 3.0 x 3.9 m, dark interior surface) with a flat stone floor at exactly Z = 0; worn stone threshold. The way down is a separate street hatch (not in this model).
- Footprint X -3.97..+3.95, Y -5.55..+3.96, dome top + finial 8.20 m. Front = -Y. Ground Z = 0. LOD0 6,934 tris.
- Uneven dome with crack rings and a flared lower edge, small clay finial; square drum with 8 small arched openings (dark backs); front portal with three stepped pointed arches and a carved band of petals and triangles; thick double doors with iron studs, the right leaf open inward; banner 1.0 x 1.6 m wine red with the cream petal emblem on a pole with loops (CityCloth_v2 needed); stone benches both sides, two brass wall lamps; one worn paving surface in front (2 cm proud).

## 4.6 MarketStall (prompt book) - 23 Dec 2026
- Shared City sets (CityWood, CityCloth, CityProps, CityPlasterA for the sand). Old MarketStall_* textures + MarketStall.fbm retired (art_full/retired/env_city). No black cubes left.
- Bounds X -2.05..+2.18, Y -1.23..+1.58, top 2.47 m (poles sink 0.15 m, jars sink 0.24 m). Ground Z = 0. LOD0 6,934 tris.
- Counter at the front (-Y). Floor behind it (Y -0.55..+0.55, X -1.2..+1.2) left free for the seller; the space in front of the counter is outside the model.
- Knotted crooked poles, rope ties at every joint; rust/cream striped canopy sagging between poles, scalloped front valance, back-right corner tied lower to a stake, two cloth patches; wind value in vertex colour on canopy and counter cloth.
- Counter: mismatched planks on two trestles, rug cloth hanging over the front. Goods: two woven trays of dates, spice cones in bowls (ochre, red, brown), stacked bowls, a tipped bowl, brass scales; gourds and three strings of dried peppers on the front beam. Behind: three open sacks with rolled rims, a basket, two jars half buried in a sand mound.

## 6.6 street props, part (v3 batch 4, Dec 23) - all on the shared City sets, no new textures
- HandCart: CityWood_ + CityProps_HandCart_LOD0-2. 2,642 / 1,321 / 511 tris. Rests on its wheels and handle grips (bed tilted). Left wheel mended (one new warm spoke, rope lashing, iron splint). Load: 4 jars (two lying), a sack, a rope.
- JarGroup: CityProps_JarGroup. 1,258 / 629 / 251. Five jars of four shapes (storage, amphora-bottle, pot, small bottle) + one broken storage jar and six shards.
- ClothLine: CityWood_ + CityCloth_ + CityProps_ClothLine. 726 / 361 / 163. Two knotted poles 5 m apart, rope sags 34 cm, three tunics, one cloth and a rug. Vertex colour R = wind sway (0 at rope/poles, up to 1 at hems; rope 0.2 in the middle).
- Bench: CityPlasterA_ + CityProps_ + CityCloth_Bench. 596 / 297 / 116. 1.7 m mud bench, reed mat draped over the front, striped cushion, two loose bricks.
- CrateStack: CityWood_ + CityProps_CrateStack, plus CityProps_CrateStackCat (sleeping grey cat, 358 tris, curled on a folded sack). 1,262 / 630 / 191 total. Four broken crates (one tipped on its side), two loose slats. Cat vertex colour R = breathing weight (back rises).
- Ground Z = 0, front = -Y, pivot at the ground centre.

## 6.1 HouseSmallB (fbx/HouseSmallB.fbx)
- Fits the HouseSmall footprint. Meshes CityPlasterB/CityWood/CityCloth/CityProps_HouseSmallB_LOD0/1/2: 4,438 / 2,216 / 536 tris (LOD2 under 800). Uses the shared City sets already delivered.
- Domed roof inside the parapet, round-topped faded blue door (ajar 12 deg), lattice window, outside beehive bread oven with dark mouth and soot, firewood, low stick fence with a gap at the path, drying peppers on a string (sway in vertex colour), jar, stone seat. Front = -Y, ground Z = 0, walls 0.5 m below ground.
- Weak (honest): limewash pattern reads blotchy in strong sun, soot patch is a hard-edged dark shape, fence rails are thin.

## 6.2 HouseSmallC (fbx/HouseSmallC.fbx)
- Fits the HouseSmall footprint. Meshes CityPlasterC/CityWood/CityCloth/CityProps_HouseSmallC_LOD0/1/2: 5,728 / 2,862 / 556 tris (LOD2 under 800).
- Workshop: 2.5 m wide open front, 1.55 m deep dark room, folding shutters opened back (blue left, grey right), workbench with vise, shelf and planks, tool pegs with saw, mallet, adze and rope coil, four clay pots hanging on ropes, striped indigo cloth half pulled across the left (sways), sawhorse with a log, leaning planks, wood chips, stool, stone sill. Roof cap added over the flat roof.
- Weak (honest): the second shutter leaves fold flat behind the first, so the zig-zag barely shows; tools are simple shapes; curtain stripes are very bright.

## 6.3 HouseTallB (fbx/HouseTallB.fbx)
- Inside the HouseTall footprint (X -1.9..2.1, Y -2.65..2.0 with the balcony and awning), 9.5 m to the wind-tower cap. Meshes CityPlasterB/CityWood/CityCloth/CityProps_HouseTallB_LOD0/1/2: 5,226 / 2,612 / 658 tris (kept to the 6,000 / 800 tall-house limits from 23 Dec).
- Three narrow storeys, each set back and smaller, roof caps on all three flat roofs, long lattice balcony on four brackets along the second storey with three carpets draped over the rail (sway), wind tower with slots and a stone cap, small shop niche at street level with counter, jars and an ochre awning on poles, grey plank door, blue shutters, beams poking out under the parapets.
- Weak (honest): storeys read similar in size from the back, lattice crossing slats are very thin, the striped rug reads high-contrast.

## 6.4 HouseTallC (fbx/HouseTallC.fbx)
- Inside the HouseTall footprint (X -2.35..4.56 incl. props and ladder, Y -2.57..2.07), 5.9 m parapet, ladder top 6.25 m. Meshes CityPlasterC/CityWood/CityCloth/CityProps_HouseTallC_LOD0/1/2: 5,739 / 2,868 / 686 tris.
- Two storeys joined over a 1.2 m wide covered passage with a low arched top (dark sides and ceiling, worn floor slabs), floor-line beams, pigeon holes with perches high on the +X wall and front, two heavy props braced against the +X wall with stone wedges, ladder up the +X side to the parapet, half-collapsed front-left corner with a scaffold (4 poles, two board platforms, lashings, hessian dust screen, basket on a rope), rubble pile and a stack of fresh mud bricks, blue door ajar, grey shutters. Roof cap clipped to the broken corner.
- Weak (honest): rubble bricks are plain boxes, the collapse reads as a clean V notch from some angles, passage floor slabs sit slightly proud.

## 6.5 Stalls (fbx/StallCloth.fbx, StallWater.fbx, StallGear.fbx)
- Same frame, footprint (X -2.05..2.18, Y -1.25..1.58, 2.47 m) and counter as MarketStall; seller zone (X -1.2..1.2, Y -0.55..0.55, below 2 m) left empty in all three. LOD0 / LOD2: StallCloth 6,016 / 1,266, StallWater 5,864 / 1,147, StallGear 5,846 / 1,335.
- StallCloth: indigo striped canopy, five stacks of folded cloth bolts on the counter, four rugs on a rod at the back, seven scarves on the front beam (full sway), two rolled carpets.
- StallWater: ochre canopy, four tall jars in three-legged wooden stands, dark wet sand under them, five leather water skins on ropes, six clay cups on strings along the counter, bowls and a pitcher.
- StallGear: rust striped canopy, three rope coils, three goggles (brass rims, dark lenses, strap), four small brass and iron lanterns on ropes, a tied bundle of tent pegs and loose pegs, two sand boards standing upright with straps, crates and a rolled tent.
- All three are marked WEAK only because qa flags the shared rope/plaster occlusion cells as blotchy; occlusion maps are not delivered, so this does not show in the game.
- Weak (honest): ochre canopy is plain, crates read like stone blocks, sand boards are simple shapes.

## 6.6 Street props, rest (fbx/BasketGroup, StreetAwning, StreetLantern, Firewood, Trough, ArchPassage, RubbleCorner)
- LOD0 tris: BasketGroup 1,348, StreetAwning 1,340, StreetLantern 730, Firewood 772, Trough 560, ArchPassage 1,466 (limit 3,500), RubbleCorner 1,084. All on the shared City sets, pivot at ground centre.
- BasketGroup: round basket with an indigo napkin, tall lidded basket, flat tray with four loaves, one upside down.
- StreetAwning: 5 x 3 m hessian sail at 3 m, 40 cm sag, two patches, gathered corners with knots, ropes and iron rings (put the rings on wall hooks), loose rope ends; sway in vertex colour. Marked WEAK only because qa flags the rope occlusion cell; occlusion maps are not delivered.
- StreetLantern: 2.6 m pole leaning back about 6 deg, arm with brace, brass lantern on a chain with dark glass, moth specks, stone wedges; lantern parts sway lightly.
- Firewood: one lying and one standing tied bundle, six loose branches (some forked), chips.
- Trough: stone trough with hollow, rim lips, dark water at 34 cm, wet line, floating and scattered straw, a hay clump.
- ArchPassage: 4 m wide, 4.5 m high, 0.7 m deep mud arch, 2.7 m opening, exposed brick ring and patch, beams through the top, lamp hook, stone footings. Ends are flat to butt against two houses.
- RubbleCorner: L-shaped broken wall stub with jagged tops, fallen bricks, stones, a fallen beam, sand drifted into the corner.
- Weak (honest): trough stone texture reads like crazy paving, arch bricks sit loosely, standing firewood bundle reads like one post from afar.

## 6.6 props _v2 (24 Dec polish)
- JarGroup: the broken jar is now an outer wall only, broken jaggedly and given a real 14 mm wall, so the break shows its thickness; shards are smaller-radius curved pieces, 17 mm thick, with ragged outlines. 1,344 / 672 / 267.
- ClothLine: garments have 8 x 10 rows (was 5 x 7) with vertical pleats from the rope, a wavy hem and sleeves that blend into the body (no hard steps). 1,176 / 586 / 252. qa only flags the rope cell shadow map (not delivered).
- Bench: three patches where the plaster fell off show rows of bricks standing proud; cushion is rounder with a tie dent and pinched corners. 860 / 430 / 171.
- CrateStack: the sleeping cat uses the sandy sack cell instead of the dark iron cell (it read as a dark ring from far). 1,262 / 630 / 191.
Weak: clothes still fairly flat seen from the side; the cat is a pale smooth ring up close.
