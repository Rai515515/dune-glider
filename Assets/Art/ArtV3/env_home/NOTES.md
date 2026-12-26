# env_home (5.7-5.9 Sora's home, night run 23 Dec)
New sets (2048, no alpha, AO kept in Albedo):
- HomePlaster: wall strip, V = height, 4 m per repeat (row 2047 = ground). Hand-smoothed mud with straw, finger sweeps, hairline cracks, pale old-sand dust line at 0.75-0.95 m.
- HomeCloth: 4 bands of 512 px from the top: shade stripes (cream / faded blue, 30 cm, patched) | rug | indigo | hessian rag. Bands tile left-right. Use double-sided.
- HomeProps: 3 x 3 cells: wood, rope, clay / iron, brass, stone / pressed tile (indigo + cream), plant (aloe top half, dry shrub bottom half), dark (flat interior black for openings).
- SandDrift uses SandGround (shipped with fx_worm; local copy here only for checks).
Front -Y, ground Z = 0, pivot ground centre.
| Model | Size | LOD0 / LOD1 / LOD2 tris |
|---|---|---|
| DuneHome | X -2.6..2.6, Y -4.75..2.6, top of wind tower 3.7 m | 5,814 / 2,906 / 1,268 |
| SandDrift | +-8.15 m, crest 2.1 m at the back, doorway side clear, outer edge 0.4 m under ground | 1,680 / 840 / 368 |
| HomeYard | X -4.4..2.75, Y -7.4..-2.3, shade top 2.4 m | 4,202 / 2,100 / 909 |
- DuneHome: lopsided dome 34 cm thick, entrance vault with thick rounded lip and pressed tile band (some tiles missing), plank door ajar 32 deg with patched board and rope handle, dark interior behind; two round windows with wooden petal lattice, 34 cm deep; wind tower with four dark openings and 4 brass chimes (front side, for a wind sound); worn stone step; potted aloe; wall niche with plank shelf and clay oil lamp.
- HomeYard: shade cloth on 4 crooked poles (sag, wind in vertex colour 0.25) with 4 guy ropes; water jar 1.1 m (28 sides) with lid and dipper; plank bench on stones with indigo cushion; board rack (rope-wrapped rests) with the 1.45 m board leaning at 70 deg and a broken old board; work mat with wax pot, brush and rag; brass lantern hanging from the back-right pole; 3 pots, one with a dry shrub; rug.
- SandDrift: terrain must stay flat under the doorway side; the drift hides the dome base at the back.
Weak: dome surface still a bit even; wind tower is a plain box; drift crest broad rather than knife-sharp.

## 8.6 HomeInterior (night run 24 Dec)
Sets HomePlaster, HomeProps, HomeCloth (this folder) + ItemsB (shipped in dune_p8_ItemsB.zip: map, bread, petal drawing). Floor top Z = 0, pivot floor centre, front -Y.
| Model | Size | LOD0 / LOD1 / LOD2 tris |
|---|---|---|
| HomeInterior | X/Y 5.7 m (wall outer), clear inside 5.2 m, dome 3.0 m inside | 7,305 / 3,647 / 1,581 |
- Faces point inward; wall 25 cm thick so the door and the two round windows have deep reveals. Windows sit at the same angles as DuneHome (about 190 and 350 deg, 1.55 m up), with a wooden cross in each: point a spot or the sun through them for the light shafts.
- Door opening on -Y (0.92 m wide, 1.78 m high): place DuneHome's door outside it.
- Inside: raised mud-brick bed (right) with 3-patch blanket, side hangings and dented pillow; 3 arched wall niches 17 cm deep (books, 5 vials with brass caps, carved toy board with pieces); low table with half-eaten bread, bowl, cup and the route map with 4 pins; 2 floor cushions on a kilim rug; clay stove with arched dark mouth, chimney going up through the dome, brass kettle, 3 firewood sticks; board wax tin, scraper, file and rag by the door; peg rail with 3 scarves; small framed petal drawing on the back wall.
- Dark border: the bottom 0.6 m of the floor and wall uses the darker bottom of the HomePlaster strip.
Weak: scarves are flat sheets; the table wood reads pale; floor is one plain plaster colour away from the walls.
