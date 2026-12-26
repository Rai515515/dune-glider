# TownB, scholar (prompt 6.7)

- fbx/TownB.fbx: man, 66, small and thin (1.59 m: the TribalElder body scaled to 0.93). Script art_full/scripts/npc_tb.py.
- Triangles: LOD0 17,842 / LOD1 8,901 / LOD2 3,341 (budget 20,000 / 9,000 / 3,500). 78 bones, same humanoid rig.
- Texture sets 2048: TownB_Cloth, _Gear, _Skin, _Hair, _Eye. No _Occlusion.
- Look: long blue-grey robe with a plain woven hem and patches, slate mantle, slate cap tied at the nape with two tails, full white
  beard, thin face with deep lines, dark wood counting beads, leather scroll case with brass caps on the left hip, sandals.
- Swing chains: robe (from the people rig), cap tails, beads, scroll case (Swing_Scroll_01).
- "Walking bent" is for the walk clip: the rest pose stays the standard T-pose so the shared animations fit.
- qa_art PASS (1 fix round: LOD1 trimmed under 9,000).
- Weak: built on the same garments as the OasisElder, so the outline is close to his from far away (colours differ);
  the white beard reads as a solid block at close range.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
