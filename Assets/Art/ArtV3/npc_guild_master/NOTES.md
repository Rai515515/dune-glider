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

## Phase 2.3 (prompt book) - 23 Dec 2026
- Rebuilt from the prompt book: man, 58, heavy. Face made broad and fleshy (double chin, thick neck, wide soft nose, heavy lids with bags, deep smile lines, left brow raised). Fuller hands.
- Beard: full, short, salt-and-pepper: a solid strand shell over the jaw (Hair set, opaque strands) + ~300 short cards for a soft outline + one 12 cm chin braid with a brass ring. Short cropped grey hair painted on the scalp under the cap.
- Outfit: deep wine robe (closed, full length, round belly, woven gold hem and cuffs), open sleeveless olive kaftan with a thick rounded shawl collar, wide ochre striped sash with a hanging end, leather belt with brass buckle, crushed felt pillbox cap with woven band and five brass petal studs, wine leather slippers, iron/brass key ring (right hip), leather ledger on a chain (left hip), three rings.
- Sets: GuildMaster_Skin, _Eye, _Hair (cut-out), _Cloth, _Gear. LOD0 31,948 tris (Skin 16,340, Cloth 8,000, Gear 3,200, Hair 3,832, eyes 288 each).
- Bones 85: 55 Humanoid unchanged + Swing_Robe1-6_01..03, Swing_KaftanL/R_01..03, Swing_Keys_01, Swing_Ledger_01, Swing_Beard_01/02, Swing_Sash_01/02.
- Face shapes: Blink_L/R, Smile, Frown, BrowsUp, Squint, MouthPress, MouthOpen (new). Beard follows the face shapes.
- qa_art PASS; pose test clean except sitting (legs push through the robe front: no cloth sim).
- Weak: robe + kaftan read as a straight barrel; beard shell edge visible at the sideburns up close; shoulders boxy.

## _v2 fixes
- v2 (Dec 23): collar gaps fixed. A thin seal ring of cloth now closes the gap between the neck and the collar, wrongly wound faces were flipped, and the collar band is two-sided. These were black gaps with one-sided (culled) faces, as in Unity. Cloth normals are now computed by the importer (custom normals cleared).
- v2: Gear LOD0 decimated by 600 triangles to make room (LOD0 31,886).

## GuildMaster _v3 (24 Dec polish: shoulder slits + collar slivers)
- Cloth and gear faces round the shoulders, collar and chest that were wound the wrong way (they vanish with backface culling and show the empty inside) are turned the right way, in all 3 LODs.
- The two face rings along open garment edges round the shoulders, armholes and collar get a lining from behind (reversed copy 0.8 mm under), LOD0 only.
- LOD0 31980 tris (max 32,000); gear trimmed a little where needed to stay under. LOD1/LOD2 unchanged in size.
Weak: some small slits remain under the arms and at the shoulder seam when seen close with backface culling. Setting the cloth materials to render both sides in Unity (Render Face: Both) hides all of them at no triangle cost.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
