# Guild Master (NPC 2) — art_v3

Boss of the underground smugglers' guild; hands out missions. Heavy man, late 50s, salt-and-pepper stubble beard with
one braided chin braid ending in a brass ring. Deep wine robe with a woven gold hem, sleeveless open olive kaftan with
a shawl collar, wide ochre striped sash, belt, felt pillbox cap with a woven band and five brass petal studs,
soft wine leather slippers, heavy iron/brass key ring (right hip), leather ledger on a chain (left hip), three finger rings.

## Files
- fbx/GuildMaster.fbx — rig (Unity Humanoid, 55 bones incl. Jaw + eyes, T-pose) + LOD0/1/2
- blend/GuildMaster.blend · textures/ (URP Lit: Skin, Cloth, Gear 2K; Hair/lashes 1K; Eye 512)
- renders/ — hero, back, face close-up, turntable
- build script: ../scripts/npc_guild_master.py

## Triangles
- LOD0 / LOD1 / LOD2: (46996, 23497, 9799). Use LOD1 in normal play on Android.

## Weak spots (honest)
- The shawl collar crumples and looks blotchy up close.
- Beard is mostly painted stubble; only the chin braid is real geometry.
- Keys, ledger, chain and braid are rigid (no swing); robe/kaftan need cloth or spring bones in Unity to move.
- Not tested in Unity yet; no animations (use Humanoid mocap).
