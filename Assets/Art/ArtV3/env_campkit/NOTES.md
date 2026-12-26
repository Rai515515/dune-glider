# Camp kit (prompt 8.5), env_campkit

- Five FBX in fbx/, all on the SHARED Camp sets from env_camp/textures (no new textures): meshes CampCloth_<Name>_LOD0/1/2 and
  CampProps_<Name>_LOD0/1/2 -> materials CampCloth and CampProps. Ground Z = 0, front -Y, pivot at the ground centre.
- TentPacked: 0.76 m roll of canvas, felt spiral ends, 2 leather straps with brass buckles, carry strap, poles inside. 720 tris (limit 1,200).
- TentSmall: one-person ridge tent, 2.2 m long, 1.1 wide, 1.1 m with the poles; canvas roof that sags between the poles, closed back,
  front flaps (left one tied open), groundsheet, 2 poles, ridge rope to stones, 6 guy ropes to wooden pegs, 2 sand bags. 1,920 tris (limit 4,500).
- BedrollOpen: felt mat 1.55 x 0.70 m, goat-hair blanket rolled at the head with straps, sack pillow. 864 tris (limit 900).
- CookPot: iron pot with lid and bail on a chain from a lashed wooden tripod, ash bed, 5 charred ring stones, 3 burnt logs. 1,168 tris (limit 1,200).
- CampStool: folding X stool, wooden legs and rails, brass pins, leather seat sling, 0.42 m seat. 304 tris (limit 700).
- qa_art (checked with the Camp sets beside it): all PASS except TentSmall WEAK (shadow map check only; occlusion maps are not delivered).
  2 fix rounds: cloth UVs at true scale (the roof texture was stretched into lines), pot and stand trimmed under 1,200, ground lifted to Z = 0.
- Weak: the shared canvas has dark mottled stains that read strongly on the big tent roof; guy ropes are thin and vanish beyond ~15 m.
