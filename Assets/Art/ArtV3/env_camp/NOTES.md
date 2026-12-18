# Tents: checkpoint + rebel camp (env_camp)

Built by `scripts/env_camp.py` (build | bake | render). All original designs.

| Piece | LOD0 tris | Notes |
|---|---|---|
| CheckpointTent | 7,732 | low ridge tent, tall marker pole with long orange pennant (visible from the dunes = respawn point), lantern, bedroll, jar |
| RebelTent | 12,000 | big woven tent peaked at 6 poles, side walls, open front, rug, cushions, chest |
| Campfire | 2,336 | stone ring, charred logs, ash, tripod + pot, seat logs |
| SupplyPile | 6,000 | crates, sacks, barrel with hoops, rolled rug, rope |
| Banner | 2,900 | rebels' own banner: rust cloth with sand-coloured rising chevrons, tattered hem |
| WindScreen | 2,360 | low cloth fence on stakes |

- Each FBX = LOD0/1/2. Textures 2K URP Lit in `textures/`.
- Unity tip: give the lantern glass an emissive material at night; pennant and banner can use a simple vertex-wave shader to flap.

## Weak spots (honest)
- Cloth is sculpted, not simulated: it doesn't move unless you add a wind shader.
- Sacks are smooth blobs up close.
- Tent pole tops poke through the cloth a little (looks like real pole caps, but it's a shortcut).
