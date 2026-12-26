# Hand items (prompt 8.4)

- Folder items/: one FBX per item in fbx/, two shared 2048 texture sets in textures/ (no _Occlusion):
  - ItemsA (tools, containers): PetalParcel, PowderVial, PocketKnife, WaterSkin, WaterFlask, HandLantern, RopeCoil, Compass, CoinPouch, Coin, Goggles.
  - ItemsB (food, paper): FlatBread, DateBunch, DriedMeat, Orange, MapRoll, MapOpen, Bandage, SpiceBox, Letter.
- Mesh names <Set>_<Item>_LOD0/1/2, material = the set name. Every item is under 1,500 LOD0 triangles (largest: RopeCoil 1,352, DateBunch 1,308).
- Real sizes (m): PetalParcel 0.235 x 0.155 x 0.087 (22 cm parcel, waxed cloth, cord, red wax petal seal); PowderVial 0.09 tall, brass cap,
  pink-gold powder; PocketKnife 0.18 open, bone handle, brass bolster and rivets; WaterSkin 0.37 tall; WaterFlask 0.20; HandLantern 0.23;
  RopeCoil 0.27; Compass 7 cm; CoinPouch 13 cm; Coin 2.6 cm with a petal stamp on both faces; Goggles 0.18 wide; FlatBread 22 cm;
  DateBunch 23 cm; DriedMeat 17 cm; Orange 7.5 cm; MapRoll 30 cm; MapOpen 40 x 30 cm (curled edges); Bandage 7 cm roll with a loose tail;
  SpiceBox 10 x 7.6 x 6 cm; Letter 16 x 10 cm with a red seal.
- Pivot = the grip (where a hand holds it): neck of the skin, flask and pouch, handle ring of the lantern, top of the rope coil,
  handle of the knife, centre of flat things. Z up, front -Y.
- Small rigs: PocketKnife has bones Root and Blade (blade turns round the brass pin, local X); Compass has Root and Needle (spins round Z).
- qa_art: all PASS except RopeCoil WEAK (shadow map check only; occlusion maps are not delivered). 2 fix rounds: rope texture now runs
  along the coil, flat straps instead of rods, bigger knife blade; paper, map, glass and dial got surface detail.
- Weak: DriedMeat reads as one bent strip from some angles; Bandage roll is plain at close range; the knife is thin from above.
