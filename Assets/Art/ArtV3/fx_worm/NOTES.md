# fx_worm - 23 Dec 2026

## 3.7 SandBurst (prompt book)
- 9 separate objects in fbx/SandBurst.fbx, all with origin at the base centre (0,0,0), so code can scale/rotate each piece from the base:
  SandHair_SandSheet_A (11 m), SandHair_SandSheet_B (9 m), SandHair_SandSheet_C (7.4 m), SandHair_SandCrown (6 m wide, 1.5 m high), SandHair_SandClump_1..4 (0.6, 0.45, 0.32, 0.2 m).
- Names start with "SandHair_" so the material lookup gives every piece the cut-out, two-sided set SandHair (only "Hair" sets get cut-out). Find pieces by the name ending (SandSheet_A and so on).
- No LODs (book: not needed); qa_art only complains about the missing LOD names. 1,888 triangles total. Sand colour 214,170,118, lighter at the tips. Coder adds particles.
- The crown and sheet feet sink 0.25-0.3 m below Z = 0.
- DELETE OLD FILES: last night's set SandBurst (SandBurst_Albedo/Normal/MetallicSmoothness/Occlusion) and the old one-mesh SandBurst.fbx.

## 3.8 SandRidge (prompt book, Dec 23 night run)
- fbx/SandRidge.fbx: SandRidge_Rig (Root + Ridge_01 front .. Ridge_05 tail) + SandGround_SandRidge_LOD0/1/2 (2,064 / 1,031 / 453).
- 13.4 m long (front at -Y), 4.3 m wide at the front, 1.13 m high, edges and ends sink to Z = -0.3 so there is no border. Steep front cracked into tilted plates; long tail with slumped sides.
- Set SandGround (2048, 3 m repeat, wind ripples, dune colour 214,170,118). UV = world X/Y / 3 m, so it lines up with ground using the same set.
- Clip Ridge_Loop 2 s (30 fps, loops): a swell runs from front to tail, the front pushes a little. Move the whole object with the worm in code.
- The old SandRidge (creature_worm, pack 3) is retired.

## SandBurst _v2 (24 Dec polish)
- Sheets spread further apart (start radius 0.9 / 2.3 / 3.6 m, lean 10 / 26 / 40 deg), 4 torn vertical gaps per sheet up to 45-80% of its height, more holes: you see air and the sheet behind from every side. Now 20 x 19 m wide, 11 m tall.
- Clumps are clusters of 5 faceted chunks plus 5 loose crumbs each (flat shading), not round lumps.
- 2,368 tris. qa_art only flags the missing LODs (book: none needed).
Weak: the torn gaps are clean-edged, a bit like cut paper up close.
