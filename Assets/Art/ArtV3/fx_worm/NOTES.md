# fx_worm - 23 Dec 2026

## 3.7 SandBurst (prompt book)
- 9 separate objects in fbx/SandBurst.fbx, all with origin at the base centre (0,0,0), so code can scale/rotate each piece from the base:
  SandHair_SandSheet_A (11 m), SandHair_SandSheet_B (9 m), SandHair_SandSheet_C (7.4 m), SandHair_SandCrown (6 m wide, 1.5 m high), SandHair_SandClump_1..4 (0.6, 0.45, 0.32, 0.2 m).
- Names start with "SandHair_" so the material lookup gives every piece the cut-out, two-sided set SandHair (only "Hair" sets get cut-out). Find pieces by the name ending (SandSheet_A and so on).
- No LODs (book: not needed); qa_art only complains about the missing LOD names. 1,888 triangles total. Sand colour 214,170,118, lighter at the tips. Coder adds particles.
- The crown and sheet feet sink 0.25-0.3 m below Z = 0.
- DELETE OLD FILES: last night's set SandBurst (SandBurst_Albedo/Normal/MetallicSmoothness/Occlusion) and the old one-mesh SandBurst.fbx.
