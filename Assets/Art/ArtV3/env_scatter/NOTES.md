# env_scatter (7.7 ground detail)
Set DesertScatter (2048, 2x2 cells: bleached bone | cracked mud | varnished stone | faded ribbon + dune sand). No glow, no alpha.
All pivots at the ground centre, Z up, ground Z = 0, front -Y. Mesh names DesertScatter_<Model>_LOD0/1/2.
| Model | Size | LOD0 / LOD1 / LOD2 tris |
|---|---|---|
| PebblePatch | 1.4 x 1.3 m, 20 pebbles | 400 / 200 / 82 |
| StonePatch | 2.1 x 2.3 m, 8 stones + chips | 760 / 380 / 166 |
| CrackedMud | 4.6 m plate field, real gaps, curled edges | 544 / 271 / 119 |
| RibBones | 3.1 x 7.8 x 2.1 m: spine, 14 ribs (2 missing, some broken), skull + tusks, sand drifted inside | 1,706 / 853 / 375 |
| Cairn | 1.3 m, 7 stacked stones, stick + faded red ribbon | 585 / 291 / 127 |
Scatter tips: rotate PebblePatch/StonePatch randomly on Z and scale 0.8-1.3. RibBones is a landmark: place alone, visible from far.
Weak: pebbles look faceted up close (budget 20 tris each); skull is a smooth wedge; rib tips taper evenly.
