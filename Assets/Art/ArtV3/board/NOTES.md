# Sand board — art_v3, Dec 17 2026
Files: `fbx/SandBoard.fbx`, `blend/SandBoard.blend`, `textures/` (one 2048 URP Lit set), `renders/`.
- 1.42 m laminated wood deck, nose rocker + tail kick, painted petal-sun motif and triangle bands, brass runner rails under the base, leather stance pads + foot straps with brass buckles, curled horn on the nose with brass cap, cloth tassels.
- 12,452 triangles (one mesh, one material). Origin = board centre on the base, +Z forward in Unity (nose).
- Sockets: Socket_FrontFoot, Socket_BackFoot (empties) for foot IK targets.
- Weak spots: tassels are flat ribbons; straps are rigid (no bones); triangle count is higher than it needs to be (bevels) — a 6k LOD can be made later.

## 2.8 Sand Board rebuild (prompt book) - 23 Dec 2026
- Length 1.45 m, width 0.29 m (deck; tassels hang 1 cm outside), pivot = centre of the base, nose toward -Y. Brass rails stand 4 mm below the base.
- Empties Socket_FrontFoot (0, -0.25, 0.032) and Socket_BackFoot (0, +0.25, 0.032), 50 cm apart, on the pad tops.
- Two meshes and sets: SandBoard_Wood (deck, rails, pads, straps, buckles, horn, cap) and SandBoard_HairTassel. LOD0 4,396 / LOD1 2,228 / LOD2 1,112 tris.
- DELETE in Unity: the old set named just `SandBoard` (SandBoard_Albedo/Normal/MetallicSmoothness/Occlusion). Old files moved to art_full/retired/board.
- Laminated deck (8 layers visible on the edge), nose rises 13 cm, tail 5 cm; base polished pale with long scratches; brass runner rails rubbed bright on the edges; painted sun-petal motif and triangle bands, paint chipped at the edges and worn under the feet; stitched 4 cm leather straps with brass buckles; rough leather pads; small curled horn with brass cap; two tassels of 7 cut thread strips (wind value in vertex colour).
- Scripts: art_full/scripts/sand_board.py (mesh) and tex_board.py (textures).

## BoardEngine (night run, Dec 23)
- fbx/BoardEngine.fbx, set EngineMetal (1024: brass, heat-stained brass, ribbed copper, iron, soot, leather, rope, fan steel, dark interior).
- Size 0.30 wide x 0.20 high x 0.38 long. Pivot = centre of the bottom clamp plate (base at Z = 0). Front (intakes) -Y, exhausts +Y.
- Place it on the SandBoard tail behind the back foot: about (0, +0.53, deck top) in the board's space; check it clears the back foot.
- Meshes: EngineMetal_BoardEngine_LOD0/1/2 = 2,956 / 1,477 / 649 tris. Fan_L and Fan_R = 120 tris each, 6 blades, pivot at the fan centre, spin around Y. Fans use the same EngineMetal material.
- Empties Exhaust_L / Exhaust_R at the exhaust openings (arrow along +Y) for the coder's glow and sand jets.
- Two hammered brass barrels with riveted bands, dark heat-stained exhaust rings, ribbed copper tank with brass filler cap and iron straps, leather-wrapped feed pipes with brass ferrules, 2 iron clamps on a bolted plate, rope repair on the right barrel. No glow (coder adds it).
- Script: art_full/scripts/board_engine.py, textures tex_engine.py.
