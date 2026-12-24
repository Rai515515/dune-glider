# env_flora (7.6 desert plants, night run 23 Dec)
Sets: **FloraHair** (2048, cut-out alpha threshold 0.4, double-sided, like the other "Hair" sets) and **FloraBark** (2048; top half acacia bark, bottom half bleached deadwood; tiles left-right, V along the branch).
FloraHair layout: acacia leaf sprays (TL), grey-green sprigs (TR), dry twig tangles + thorn sprays (BL), 4 pink-gold flowers (BR top), 3 toothed aloe leaf strips + faded red cloth scrap (BR bottom).
Mesh names FloraBark_<Plant>_LODn and FloraHair_<Plant>_LODn. LODs rebuilt with fewer cards and branches (not decimated). Wind sway in vertex colour R (0 at the ground to 1 at the top). Pivot ground centre, Z up.
| Plant | Size | LOD0 / LOD1 / LOD2 tris |
|---|---|---|
| ShrubDry | 1.3 x 1.2 x 0.95 m | 352 / 160 / 80 |
| ShrubGreen | 1.25 x 1.1 x 0.8 m | 288 / 96 / 60 |
| ThornBush | 1.85 x 1.9 x 1.4 m, red cloth scrap caught on the +X side | 510 / 184 / 106 |
| Acacia | crown 9.8 x 7.2 m, 5.3 m high, twisted double trunk, flat crown | 2,444 / 456 / 384 |
| DeadTree | 3.1 m high, split trunk, bleached, leaning to +X (wind) | 852 / 240 / 240 |
| Aloe | 0.5 m rosette, flower stalk to 1.0 m | 208 / 80 / 64 |
| PetalFlowers | 0.6 m patch, 0.3 m high, pale pink and gold | 76 / 36 / 24 |
Weak: DeadTree has few branches (reads like a post with twigs); ShrubDry twigs very pale; acacia LOD1 drops a lot of crown.
