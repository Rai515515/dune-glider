# creature_bird - 23 Dec 2026

## 3.9 DesertBird (prompt book)
- fbx/DesertBird.fbx: rig DesertBird_Rig, 10 bones (Body, Neck, Head, Tail, Wing1/2/3_L, Wing1/2/3_R), feet on Z = 0, front -Y.
- Meshes DesertBird_Body_LOD0/1/2 (set DesertBird_Body, 1024) and BirdHair_DesertBird_LOD0/1/2 (cut-out set BirdHair, 1024: primaries, trailing-edge secondaries, tail fan).
- Triangles LOD0 495, LOD1 249, LOD2 79. Wingspan 0.46 m, beak to tail 0.29 m (body 0.25 m without the tail feathers).
- Clips at 30 fps (NLA strips in the FBX): TakeOff 0.8 s (crouch, steep jump 0.65 m up and 0.4 m forward with 5 deep beats), Flap_Loop 0.4 s (fast downstroke, wings fold on the way up, body bobs opposite), Glide_Loop 2 s, Ground_Peck_Loop 3 s (three uneven pecks, look around).
- Bind pose has the wings spread. Weak: in Ground_Peck_Loop and the TakeOff crouch the folded wings look spiky (feather tips stick out above the back); legs have no bones and stay down in flight.
- DELETE OLD FILES: last night's fx_birds/DesertBird.fbx and its set DesertBird (one-mesh model).

## DesertBird _v2 (24 Dec polish)
- Neck: the head now runs into the body through a short tapered neck (was a ball stuck on the breast).
- Folded wings (Ground_Peck_Loop, start of TakeOff): the wing turns flat against the side of the body and points back and down, hand and forearm tucked in (bone scale 0.5 on Wing2/Wing3 while folded; flying clips are unchanged at scale 1). Make sure scale curves are imported.
- Fixed: two outer tail feathers were moved by the wing bones (that was the spike over the back). They now follow Tail.
- 519 / 250 / 80 tris, same 10 bones and 4 clips.
Weak: one thin primary tip still pokes out behind the folded wing.
