# env_guild (prompt book 3.2-3.5, Dec 23 night run)

## 3.2 GuildRoom (fbx/GuildRoom.fbx)
- Inside 30 x 30 m, 6 m high, floor top Z = 0, pivot floor centre, faces inward. Doorway (2.8 x 3.0 m, round arch, 0.8 m deep reveal) in the middle of the front wall (-Y).
- Meshes (one set each): GuildWall_GuildRoom, GuildFloor_GuildRoom, GuildFloorBorder_GuildRoom, GuildFloorTrack_GuildRoom, GuildCeiling_GuildRoom, GuildCeilingBorder_GuildRoom, GuildProps_GuildRoom, each _LOD0/1/2. LOD0 total 12,944 tris (LOD1 ~7,100, LOD2 ~3,200).
- Sets: GuildWall (8 m along x 6 m high strip), GuildFloor and GuildCeiling (4 m repeat), GuildFloorBorder / GuildCeilingBorder (1.5 m strips along walls and round pillars, 50% darker at the wall), GuildFloorTrack (paler walked track from the doorway to Y = -6), GuildProps (beams, plank patch, rugs, shelves, pots). All 2048 (border 2048x768, track 820x2048).
- Pillars at (+-6, -0.5) and (+-6, 9.5), joined along Y by low arches (springing 3.2 m, crown 4.5 m) with wall above to the ceiling. Seating ledge 0.3 m high, 0.8 m deep along the back wall.
- 6 niches (1.2 m wide, sill 1.0 m, 0.6 m deep, shelf + pots): left and right walls at Y = -5 and Y = 11, back wall at X = -5 and X = 11.
- Soot plumes in GuildWall sit every 8 m: 2, 10, 18 and 26 m along each wall from its left corner (seen from inside), so two per wall are above the niches. Good spots for WallLamps (about 2.4 m high).
- Kept clear: the 4 m path from the doorway to Y = -5, the 3 m circle round (0, -8), the prop areas near (+-9.5..12.5, -3..-9.5) and (+-7.5, 4.5). Rugs at (0, 3.2) and (-11, 9.5).
- Check render: P3_GuildRoom.jpg uses only the 4 warm point lights at (+-5, -8.5) and (+-6, 3), 4.8 m up, black sky.
