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
