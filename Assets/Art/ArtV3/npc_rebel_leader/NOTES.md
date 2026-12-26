# Rebel Leader (NPC 1) — art_v3

Act 1 buyer of the Powder of Petals. Woman, mid-40s, weathered. Shaved sides + one braided crest ending in a brass bead,
long open charcoal duster with a rust woven edge, laced tooled-leather vest over a sand linen shirt, rust sash + belt,
tall boots with buckled straps, sand-grey cowl, left shoulder guard, bracers, rust armband, brass petal pendant,
curved knife, pouch, brass ear cuffs.

## Files
- fbx/RebelLeader.fbx — rig (Unity Humanoid, 55 bones incl. Jaw + eyes, T-pose) + LOD0/1/2 meshes
- blend/RebelLeader.blend — same, for edits
- textures/ — URP Lit sets: Skin 2K, Cloth 2K, Gear 2K, Hair (lashes) 1K, Eye 512
  (Albedo, Normal, MetallicSmoothness, Occlusion)
- renders/ — hero, back, face close-up, 4-view turntable
- build script: ../scripts/npc_rebel_leader.py (build | finish | export | render)

## Triangles
- LOD0 49,951 · LOD1 24,974 · LOD2 10,451
- LOD0 is over the 30k NPC target. Use LOD1 as the normal in-game mesh on Android; keep LOD0 for the Act 1 meeting close-up.
- Face blendshapes: Blink_L/R, Smile, Frown, BrowsUp, Squint, MouthPress.

## Weak spots (honest)
- Coat bunches at the back of the waist where the sash cinches it; the back slits show as dark gaps.
- Cowl edge is ragged / slightly crumpled in close-up.
- Skin still reads a bit smooth up close (pores are fine detail only).
- Braid and all gear are rigid (head / hips bones) — no secondary motion; coat and cowl need cloth or spring bones in Unity to move well.
- Not tested in Unity yet; no animations (use Humanoid mocap).
- The dark band on her cheek in the close-up is the nose's shadow from the low sun, not a texture fault.

## Phase 2.2 (prompt book) - 23 Dec 2026
- Rebuilt from the prompt book: new face (long, square jaw, high cheekbones, hooked nose, deep-set eyes, mouth lines, thin right-cheek scar, dark brown skin with lines and sun spots).
- Hair: shaved skull (3 mm stubble in the skin texture + small fuzz cards at the braid edge), one tight three-strand braid on the skull to the nape, 15 cm tail with a brass bead. Painted hairline removed.
- Outfit: charcoal open duster (one clean shell, rust woven edge on the front and hem, one centre back slit, smooth back fall), coat sleeves, sand shirt, laced leather vest, rust sash with two tails, leather belt with brass buckle, sand-grey soft cowl, left leather shoulder guard with stitched edge, tall boots with two buckled straps, bracers, rust armband, brass petal pendant on a cord, curved knife with bone handle, pouch, brass ear cuffs.
- Sets: RebelLeader_Skin, _Eye, _Hair (cut-out), _Cloth, _Gear. LOD0 30,824 tris (Skin 16,022, Cloth 7,999, Gear 4,183, Hair 2,044, eyes 288 each). LOD1 15.4k, LOD2 6.6k.
- Bones 81: the 55 Humanoid bones unchanged + Swing_Coat1-6_01..03, Swing_Braid_01..03, Swing_Sash_01/02, Swing_SashB_01/02, Swing_Pendant_01. Old Swing_Cowl*, Swing_Skirt*, Pouch_01 removed with the old mesh.
- Face shapes: Blink_L/R, Smile, Frown, BrowsUp, Squint, MouthPress, MouthOpen (new).
- qa_art PASS; pose test (walk, sprint, crouch, arms up, sit, head turn) clean.
- Weak: no cloth sim (coat hem swings on bones only); braid reads as separate beads up close; cowl is thick; skin under the cowl ends in a rough edge (hidden at normal angles).

## _v2 fixes
- v2 (Dec 23): collar gaps fixed. A thin seal ring of cloth now closes the gap between the neck and the collar, wrongly wound faces were flipped, and the collar band is two-sided. These were black gaps with one-sided (culled) faces, as in Unity. Cloth normals are now computed by the importer (custom normals cleared).

## RebelLeader _v3 (24 Dec polish: shoulder slits + collar slivers)
- Cloth and gear faces round the shoulders, collar and chest that were wound the wrong way (they vanish with backface culling and show the empty inside) are turned the right way, in all 3 LODs.
- The two face rings along open garment edges round the shoulders, armholes and collar get a lining from behind (reversed copy 0.8 mm under), LOD0 only.
- LOD0 31980 tris (max 32,000); gear trimmed a little where needed to stay under. LOD1/LOD2 unchanged in size.
Weak: some small slits remain under the arms and at the shoulder seam when seen close with backface culling. Setting the cloth materials to render both sides in Unity (Render Face: Both) hides all of them at no triangle cost.


## Head and hair upgrade (26 Dec)
Head, hair, brows, beard and eyes now come from Quaternius Universal Base Characters (CC0). Body, clothes, gear, skeleton and bone names are unchanged. Blendshape names are unchanged; MouthOpen shows a dark mouth, no teeth. Skin, Hair and Eye textures are new; the other textures are the same files.
