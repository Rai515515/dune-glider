# GAME PLAN — Dune Glider (working name)

> Working name only. The final name, creatures and places must be our own.
> Never use names or ideas from the Dune books or films (no "spice", "Arrakis",
> "Fremen", "Shai-Hulud", "stillsuit", "thumper"). Everything here is original.

## The one-line idea
A lone desert traveller slides across giant sand dunes on his legs, hunts to eat,
finds water, and escapes huge burrowing worms. **Beauty of the desert is the main point.**

## Fixed decisions (do not change without Rahul)
| Thing | Decision |
|---|---|
| Engine | Unity 6 LTS, Universal Render Pipeline (URP = Unity's lighter renderer that also runs on phones) |
| Look | Realistic (detailed sand, real light, haze) |
| Camera | Third person, behind the player |
| Movement | Walk, run, and **slide on his legs** down dunes |
| Weapons | Spear first. Bow and sword later |
| Survival | Water + food meters. They can kill you only after a long time at empty. They must never spoil exploring |
| Test on | Linux build made in the cloud (GitHub Actions), played on Rahul's Arch laptop. Unity itself does not run on the laptop (too little RAM). |
| Release on | Android (later) |
| Coding | Free terminal AIs (OpenCode, Freebuff), one small task at a time; every change checked in the cloud |
| Repo | Public GitHub repo (free unlimited cloud builds) |
| 3D art | Claude only. Coders never touch `Assets/Art/` |

---

## SLICE 1 — "The Ember Basin" (the only thing we build now)

A small, finished-feeling piece of the game. If this feels good, the full game will.

| Part | What it is | Numbers |
|---|---|---|
| Map | One desert basin with big dunes, 3 rock outcrops, 1 small oasis | about 1.5 km × 1.5 km |
| Player | Placeholder capsule now, Claude's hero model later | walk 4 m/s, run 7 m/s |
| Sliding | Hold Slide on a slope → gain speed downhill, carve left/right, fly off dune crests | top speed 28 m/s |
| Camera | Orbits behind the player, never goes inside a dune | distance 5 m |
| Day/night | Sun moves across the sky, golden evenings, blue (not black) nights | 1 full day = 20 real minutes |
| Water | One oasis seep in the rocks. Press Interact to drink | +40 water per sip |
| Food | One animal type, the **Sandbuck** (fast grazer). Hunt it, eat its meat | +35 food per meat |
| Weapon | Spear: stab close, or throw and pick it up again | stab 25 dmg, throw 35 dmg |
| Danger | One **Burrower** (giant worm). It hears you on soft sand and hunts you | see below |
| Death | Wake up at camp. Nothing important is lost | meters refill to 60 |

### The Burrower (worm) — how the chase works
1. Sliding is loud, running is medium, walking is quiet, standing still is silent.
2. On **soft sand**, noise builds the worm's alert. On **rock**, you are safe and silent.
3. When alert is full, a dust trail appears far away and races toward you (14 m/s).
4. You run (7 m/s) — too slow. You **slide** (up to 28 m/s) — you can escape. So the worm makes sliding exciting, not optional.
5. If it reaches you on sand, it bursts up and swallows you → respawn at camp.
6. Reach rock and wait 8 seconds → it gives up and sinks.

### Gentle survival rule (Rahul's rule)
| Meter | Empties in | Faster when |
|---|---|---|
| Water | 45 min of play | running or sliding (×1.5) |
| Food | 75 min of play | — |

- Below 25%: a soft warning on screen. Nothing bad happens.
- At 0%: a **2-minute grace period**. Nothing bad happens yet.
- After the grace period: health drops slowly (0.5 per second). About 3 more minutes to find water.
- Health heals by itself while both meters are above 25%.
- Result: you only die if you ignore water/food for a very long time. Exploring stays fun.

### How we keep "realistic" fast on a weak laptop and a phone
Realistic is the heaviest look, so we cheat smartly:
- **Sand detail is painted, not modelled**: ripples come from textures and normal maps (normal map = an image that fakes small bumps in lighting), not millions of triangles.
- **Far dunes are simple** and hidden behind desert haze (fog). Haze also looks beautiful.
- **Short shadows**: real shadows only near the player (about 60 m on laptop, 30 m on phone).
- **Two quality levels**: "Laptop" and "Phone". Same game, fewer effects on the phone.
- The sun must move (day/night), so we use live sunlight with short shadows instead of pre-baked light.
- Target: 30 frames per second on Rahul's laptop at medium settings. Phone target set later.

### Slice 1 is DONE when
- [ ] Rahul can walk, run and slide across the basin with a smooth camera.
- [ ] The sun moves, evening and night look good.
- [ ] Water and food meters work with the gentle rule.
- [ ] Drinking at the oasis works.
- [ ] A Sandbuck can be hunted with the spear and eaten.
- [ ] The Burrower hunts noisy players and can be escaped by sliding to rock.
- [ ] Dying sends you back to camp.
- [ ] Runs at 30 fps on the laptop.
- [ ] Claude's art (hero, worm, Sandbuck, sand materials) is in and looks realistic.

---

## LATER ROADMAP (do not start these yet)
1. Android build + touch controls (on-screen stick, slide button).
2. Bow (aim + arrow drop) and sword (combo fight).
3. More animals: a predator that fights back, birds, small lizards.
4. Monsters besides the worm (night creatures near ruins).
5. Flora: desert plants you can collect (food, water, medicine).
6. A bigger world: several biomes (salt flats, red canyons, glass dunes, ruins), streamed in pieces.
7. Weather: sandstorms that hide you from worms but blind you.
8. Inventory, crafting (spear tips, water skins), a simple map/compass.
9. Story hooks: ruins, journal pages, a reason to travel.
10. Sound: wind, sand hiss while sliding, worm rumble.
11. Save/load.
12. Play Store release.
