# Sora, realistic face (30 Dec). NOT approved, not tested in Unity
Asked for by Rahul ("Rebuild face"). The older Sora files are untouched (art_chars_v2/sora).
- Head: Microsoft Rocketbox Male_Adult_10 (MIT licence, file beside this note; keep the notice with the game). The first sample used Male_Adult_02; 10 is slimmer and younger, so closer to Sora.
- Fitted to Sora: same eye bones, face width, nose tip, lips, ears and skull line. Skin tone, freckles and brow scar kept.
- Hands and chest: from the old skin. Body, clothes, gear, head cloth, goggles: unchanged.
- Teeth come with the base head. Hair: the same locks, drawn with a new strand texture; no face moves on the hair any more.
- Same 90 bones and mesh names. Face moves on Skin_LOD0: Blink_L, Blink_R, Smile, Frown, BrowsUp, Squint, MouthPress, MouthOpen.
- Triangles LOD0/1/2: 30,389 / 15,190 / 6,365 (limit 32,000; the older Sora was 36,438).
- Unity: import the FBX and the new Skin, Eye and Hair textures together. Hair needs alpha clip, as before.
- Weak: small gaps at the collar base seen from behind; lower teeth hardly show; loose hair locks are blunt if the head cloth is ever removed.
