# Sora's dune home (env_home)

Built by `scripts/env_home.py` (build | bake | render). Original design.

| Piece | LOD0 tris | Notes |
|---|---|---|
| DuneHome | 12,000 | low mud-plaster dome half-sunk in a dune, arched entrance vault + wooden door, 2 round windows with wooden grilles, wind-catcher tower, roof beam ends, stone door step |
| SandDrift | 4,000 | sand piled by the wind against the back and sides (doorway kept clear) |
| HomeYard | 4,680 | shade cloth on 4 poles with guy ropes, big clay water cistern with lid, plank bench on stones, rack for the sand board, hanging lantern, pots, rug |

- Each FBX = LOD0/1/2. Textures 2K URP Lit in `textures/`.
- The board rack is sized for `board/SandBoard.fbx` (lean it at about 70 degrees).
- Inside the house is a dark hollow behind the door; no interior modelled yet.

## Weak spots (honest)
- The shade cloth's stripes look slightly purple in sunlight.
- The sand drift ends in a visible edge on flat ground; in Unity, sculpt the terrain up to meet it (or hide the edge with terrain paint).
- No interior yet (the doorway just goes dark).
