# DesertRat (new)
Made 30 Dec. NOT approved, not tested in Unity or on a phone. Unity: import the FBX with its three textures; front is -Y in Blender, pivot on the ground, clips at 30 fps, in place.
- Base mesh and skin weights: rodent skin from google-deepmind/dm_control (Apache 2.0, licence in LICENSE_dm_control.txt; keep it with the game). Changed: mouth closed, scaled, 65 bones merged to 26, eyes, whiskers, fur colour and normal textures, LODs and clips added.
- Material M_DesertRat, clips Idle 4 s, Walk 0.5 s, Run 0.28 s.
- Triangles LOD0/1/2: 6,325 / 3,448 / 1,493. Length 33 cm with tail.
- Weak: fur is painted, no fur cards; no ear or blink movement. Not in the game code yet.
