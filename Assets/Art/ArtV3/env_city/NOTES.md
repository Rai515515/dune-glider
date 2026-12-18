# City kit (env_city)

Sun-baked mud-plaster town pieces for the walled city. Built by `scripts/env_city.py` (build | bake | render).

| Piece | LOD0 tris | Notes |
|---|---|---|
| HouseSmall | 6,000 | one room, door, shutters, awning, poles, jars |
| HouseTall | 9,000 | two storeys, outer stair, roof terrace with shade cloth |
| DomeHall | 8,995 | guild front: dome, arched wood door frame, stair down to the underground guild, banner |
| MarketStall | 6,000 | counter, striped awning, clay pots |
| WallSegment | 6,000 | city wall with crenellations and beam ends |
| GateTower | 8,992 | arched gate, two towers, open gate leaves, banner |

- Each FBX = LOD0 + LOD1 (~50%) + LOD2 (~20%). Textures 2K URP Lit (Albedo, Normal, MetallicSmoothness, Occlusion) in `textures/`.
- Unity: LOD Group per piece; mix pieces, rotate and repeat to build streets. Metres, Y-up on import.

## Weak spots (honest)
- Windows have no interior: you see plaster behind the shutters, not darkness. Put a dark quad behind them in Unity, or I can add one.
- Plaster colour is one warm tone on every building; a second, paler wash would add variety.
- Awning stripes read slightly purple in some light.
- Doorways into the guild hall are open but have nothing behind them (interior not modelled yet).
