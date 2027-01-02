# CHANGELOG.md — one line per AI session, newest at the TOP

Format (copy it exactly):
`YYYY-MM-DD | tool | T<n> | what changed in a few words | cloud PASS/FAIL/RUNNING | status DONE/PARTIAL/BLOCKED`

Example:
`2026-12-17 | opencode | T02 | PlayerMotor walk/run + MovementMath tests | cloud PASS | DONE`

## Sessions
<!-- add new lines directly below this line -->
2027-01-02 | chatgpt | P5 | arrival-based payment, dialogue fallback, visible tent roofs, regression gate; candidate only | cloud NOT RUN | PARTIAL
2026-12-31 | claude | T88 | P4: bot routing fix, tent cutaway, fragile/urgent/rescue jobs, carve kick, rock warning, ambience, landmarks, battle staging, before/after filming | cloud RUNNING | in review
2026-12-31 | claude | P3 | payment check reads job pay, not coin balance | cloud FAIL: real-speed 32/32 steps, 3/35 trips stuck, tent view 24/240 | status PARTIAL
2026-12-31 | claude | P3 | tent camera roof, face fill, listener eyelines, acceptance bot, probes | cloud FAIL: real-speed 30/32, tent view still partly blocked; fixes running | status PARTIAL
2026-12-31 | claude (chat) | P2 | battle cast placed, blinking reaches the face, CI fails on bad exit, checks for speakers, materials and blocked faces | cloud PASS | PARTIAL
2026-12-31 | claude (chat) | T85 | candidate 593ee8c: 130/130 EditMode, bot 48/48 (32/32 story steps), save 10/10, restart stages pass; not merged | cloud PASS | DONE (engineering), review pending
2026-12-30 | claude (chat) | art | Rahul's yes: polished scenery + lighting, Sora's new face, camel and lizard v2, new desert rat and scorpion, photo tour close-ups | cloud PASS | DONE
2026-12-30 | claude (chat) | T85 | ending survives closing; story + save bots, runtime CI job | cloud NOT RUN | PARTIAL
2026-12-30 | claude (chat) | T85 | story code read, ledger, families stay at gate after loading (not compiled) | cloud NOT RUN | BLOCKED
2026-12-26 | claude (chat) | T83+T86-T88 | all finished Duet packs (15 people, 21 scenery and item packs); inside of Sora's home, own camp site, parcel and lantern on Sora | cloud PASS | DONE
2026-12-25 | claude (chat) | T83+T84 | Healer and repaired people; families, patrols, changing settlements, filmed ending | cloud PASS | DONE
2026-12-25 | claude (chat) | T82 | final story: new names, Sora speaks, scenes, six chapters, war and last-shipment deliveries, new places | cloud PASS | DONE
2026-12-24 | claude (chat) | T80+T81 | four townspeople; new interface, title screen, pause and settings, compass, worm meter, talking close-ups, loading page | web build live and checked | DONE
2026-12-24 | claude (chat) | T74-T79 | engine board, follow camera, worm you can see, trip events, engines, bonus, sound; about 100 Duet packs; lamps, campfires, storm | cloud PASS for T76, web builds live and checked up to T78 | DONE
2026-12-23 | claude (chat) | T72+T73 | test helper; played the web build from first job to ending; fixed pool, cape, spray, sand patches, respawn spot, menus, map, text, lantern | cloud PASS, web build live and checked | DONE
2026-12-23 | claude (chat) | T64-T71 | Duet's 7 new people, half-size web/Android textures, jobs + trust + chapters 2-3 + ending, shops, items, bag, saving, sleeping, camp, night cold, map | cloud PASS, not yet seen in the running game | DONE
2026-12-23 | claude (chat) | T59-T63 | fuller city, trapdoor, real safe rocks, riding stance, climbable dunes, models at ground level (guild hall no longer floats), dressed guild room | cloud PASS, not yet seen in the running game | DONE
2026-12-23 | claude (chat) | T57+T58 | solid walls/houses/rocks, no wall gaps, worm strike seen before the fade, soft sand patches/puffs/birds (found by playing the web build) | cloud PASS | DONE
2026-12-23 | claude (chat) | T51-T55 | new HouseSmall + City sets, blinking/head turns/swing bones, real sandworm strike, slots for rock shelf, guild room, house versions, board clips | cloud PASS | DONE
2026-12-23 | claude-code | T50+T56 | import rules for Duet art + tools/install_art.sh | cloud PASS | DONE
2026-12-22 | opencode | T48 | -playtest bot drives real game 10/10 PASS in one run + report/10 shots | cloud PASS | DONE
2026-12-22 | opencode | T47 | smooth accel/turn, anim blends, camera FOV speed feel, look-while-moving, board gap 0, slide spray | cloud PASS | DONE
2026-12-22 | opencode | T46 | oasis pool blue surface, rock clusters + safe edge, scatter, home yard, camp props; grounding PASS | cloud PASS | DONE
2026-12-22 | opencode | T45 | sky tint scattering fix, dawn/noon/dusk/night palettes, ACES/bloom/warm grade, SSAO report, two sand layers, 69-photo tour PASS | cloud PASS | DONE
2026-12-21 | opencode | T44 | data-driven plateau city, 170 m wall ring, gate to home, 56 houses, 4 stalls, guild, city photo tour | cloud PASS | DONE
2026-12-21 | opencode | T43 | fix T42 review: occlusion maps off, grounding, sand patches, loop clips, board stance, jump, guild room, terrain 1025, mouse look, photo-tour text | cloud PASS | DONE
2026-12-20 | opencode | T42 | real body animation from Quaternius UAL for Sora + NPCs, code-built controllers, motion sequences | cloud PASS | DONE
2026-12-20 | claude | T40+T41 | photo tour + art_v3 materials + Humanoid character rigs | cloud PASS | DONE
2026-12-20 | claude | T39 | Android APK + Web cloud builds, web page published | cloud PASS | DONE
2026-12-18 | opencode | T38 | slice polish fixes + playtest checklist | cloud PASS | DONE
2026-12-18 | opencode | T37 | touch USE button + dialogue tap, no combat | cloud PASS | DONE
2026-12-18 | opencode | T36 | checkpoint respawn + 120 s time cost + notice | cloud PASS | DONE
2026-12-18 | opencode | T35b | worm territory + 4 warnings + final strike | cloud PASS | DONE
2026-12-18 | opencode | T35a | worm territory math + tests | cloud PASS | DONE
2026-12-18 | opencode | T34 | guild job -> rebel hand-in -> Act 1 card | cloud PASS | DONE
2026-12-18 | opencode | T33 | courier delivery job math/state + tests + HUD | cloud PASS | DONE
2026-12-18 | opencode | T32 | underground guild room + teleporter stairs | cloud PASS | DONE
2026-12-18 | opencode | T31 | world builder + NPCs + safe zones, spawn at home | cloud PASS | DONE
2026-12-18 | opencode | T30 | dialogue box + NpcTalk | cloud PASS | DONE
2026-12-18 | opencode | T29 | interact system + oasis drink | cloud PASS | DONE
2026-12-18 | opencode | T28 | Sora + board visuals with BoardPose and SimpleWalkBob | cloud PASS | DONE
2026-12-18 | opencode | T27 | slide lean, carve drag, crouch | cloud PASS | DONE
2026-12-18 | opencode | T26 | copy art_v3 fbx/textures + importer + ArtLookup paths | cloud PASS | DONE
2026-12-18 | opencode | T25 | ArtLookup editor helper + placeholders | cloud PASS | DONE
2026-12-18 | opencode | T24 | wire 25+6 min clock into sun + HUD | cloud PASS | DONE
2026-12-18 | opencode | T23 | DayClock math + tests | cloud PASS | DONE
2026-12-18 | opencode | T22 | remove spear, sandbuck and meat code | cloud PASS | DONE
2026-12-18 | opencode | T21 | install courier plan v3 docs | cloud PASS | DONE
2026-12-18 | claude (chat) | T21 | courier plan v3: GAME_PLAN, TASKS, PROMPT_AUTOPILOT | cloud not run (docs only) | DONE
2026-12-16 | claude-code | T18 | shadow distance per quality level | cloud RUNNING | DONE
2026-12-16 | claude-code | T17 | respawn | cloud PASS | DONE
2026-12-16 | claude-code | T16 | worm chase + dust | cloud PASS | DONE
2026-12-16 | claude-code | T15 | worm math | cloud PASS | DONE
2026-12-16 | claude-code | T14 | spear + meat | cloud PASS | DONE
2026-12-16 | claude-code | T13 | wander/flee | cloud PASS | DONE
2026-12-16 | claude-code | T12 | drinking | cloud PASS | DONE
2026-12-16 | claude-code | T11 | HUD | cloud PASS | DONE
2026-12-16 | claude-code | T10 | water/food/health | cloud PASS | DONE
2026-12-16 | claude-code | T09 | sun, moonlit nights | cloud PASS | DONE
2026-12-16 | claude-code | T08 | Ember Basin scene, safe rocks, camp | cloud PASS | DONE
2026-12-16 | claude-code | T07 | terrain builder | cloud PASS | DONE
2026-12-16 | claude-code | T06 | sliding on legs | cloud PASS | DONE
2026-12-16 | claude-code | T05 | slide math | cloud PASS | DONE
2026-12-16 | claude-code | T04T | touch stick, buttons, look-drag | cloud PASS | DONE
2026-12-16 | claude-code | T04 | player + camera in test scene | cloud PASS | DONE
2026-12-16 | claude-code | T03 | orbit camera | cloud PASS | DONE
2026-12-16 | claude-code | T02 | walk, run, jump + tests | cloud PASS | DONE
2026-12-16 | claude-code | T01 | PlayerInputReader (new Input System) | cloud PASS | DONE
2026-12-16 | claude-code | T00 | fixed Linux build success message; setup complete | cloud PASS | DONE
2026-12-16 | claude-code | T00 | repo + cloud project; tests 7/7; Linux job fails after good build | cloud FAIL | PARTIAL
