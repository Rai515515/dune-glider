# OasisElder (prompt 8.3)

- Files: fbx/OasisElder.fbx (man, 74, 1.68 m) and fbx/OasisElderStaff.fbx (separate carved palm-wood staff).
- Built with the Phase 2 people method on the v3 TribalElder body (script art_full/scripts/npc_oe_p2.py; staff oe_staff.py).
- LOD0 31,707 / LOD1 ~15,850 / LOD2 ~6,800 triangles, 76 bones, same humanoid rig as the other people. Eyes 288 each.
- Texture sets (2048 unless noted): OasisElder_Cloth, _Gear, _Skin, _Hair, _Eye (1024x512). No _Occlusion (soft shadow baked into Albedo).
- Look: indigo robe with worn pale folds and patches, darker indigo mantle, wide white head wrap with two tails down the back,
  short salt-and-pepper beard, deep wrinkles, two strings of cream and blue clay beads, copper bangles, bare feet.
- Cloudy left eye: one eye map, right half = milky film over the iris (left eye), left half = clear brown iris (right eye).
- Swing bones: robe hem, wrap tails, bead strings (Swing_* chains, same as the other people).
- Face shapes: Blink_L/R, Smile, Frown, BrowsUp, Squint, MouthPress, MouthOpen.
- Staff: 1.59 m, carved rings at the grip and top, bulb knob with six leaf ridges, rope grip wrap, two bead cords.
  Pivot = centre of the grip (parent it to the right hand), Z along the staff, front -Y. 1,873 LOD0 triangles.
  Uses the SHARED City sets: meshes CityWood_OasisElderStaff_LOD0/1/2 and CityProps_OasisElderStaff_LOD0/1/2 -> materials CityWood and
  CityProps from env_city/textures (already in the game). No new textures for the staff.
- qa_art: OasisElder PASS (2 fix rounds: shawl stripes removed, beard and hairline toned down). Staff WEAK only by the AO check of the
  shared CityProps map (AO maps are not delivered).
- Weak: the head wrap reads as a close cap more than a wide wrap; the beard sides sit a little proud of the cheek in side view;
  the cloudy eye only reads up close (by design, a milky film, not a white ball).


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
