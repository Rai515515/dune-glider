# creature_worm — 3.6 Sandworm (book v3, rebuilt Dec 23 night run)
- fbx/Sandworm.fbx: Sandworm_Rig + Sandworm_Body_LOD0/1/2 (14,955 / 7,172 / 2,987) + Sandworm_Head_LOD0/1/2 (9,566 / 4,586 / 1,910). Total LOD0 24,521.
- Sets: Sandworm_Body (2048, repeats every 6 m along the body, V = around, seam under the belly) and Sandworm_Head (2048, unique). Dry 0.15, wet mouth 0.7.
- 34 m long, 4.3 m tall at the shoulders, 5.8 m wide with spines. Nose tip at Y = -17, travel -Y.
- Bones (26): Root, Spine_01 (tail) .. Spine_14, Neck_01, Neck_02, Head, Jaw_L, Jaw_R, SideSpines_1-3 (left), SideSpines_4-6 (right).
- Clips 30 fps, Root fixed at Z = 0 at the strike point: Breach 2.4 s (surfaces at 0.1 s, head ~11 m at 0.6 s with jaws open, sags 0.6-0.95 s, curls over), Dive 1.8 s (continues from Breach's last frame, crashes toward -Y, small shake on impact), Lunge 1.2 s (5.6 m low burst, jaws snap at 0.5 s), Swim_Loop 3 s (side wave, back just above the sand, head under).
- Parts below Z = 0 are meant to be hidden by the sand. Coder adds the sand burst (fx_worm) at the strike point.
- Old pack-3 worm files (Sandworm_* single set, SandFall, old SandRidge) moved to art_full/retired/creature_worm.
