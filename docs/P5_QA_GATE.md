# P5 candidate release gate (2 Jan 2027)

Baseline: `b83149afd83eb1208c6513739d8d96caa5114c0e`, CI run [52968878265](https://github.com/Rai515515/dune-glider/actions/runs/52968878265). Candidate remains local until owner authorises a cloud-test branch. Do not publish/move `main` or live Pages as part of this gate.

## 1. Technical regression gate (blocking)

- [ ] Exact candidate ref builds using Unity 6000.7.0f1; all 136 baseline EditMode checks plus candidate-specific checks run and pass.
- [ ] Manual CI runtime jobs pass without exceptions: story 32/32, accelerated suite 55/55, save 10/10 and restart suites 2/2, 3/3, 4/4 (or explicitly audited changes to test counts).
- [ ] Normal-speed acceptance maintains all story steps, all route legs, zero rescue teleports, zero exceptions; compare 84/84 baseline, 35 legs, 38 game minutes, 1 death and minimum water 0. Investigate survival/travel friction, rather than making tests easier. Record new values.
- [ ] Clip probe reports 3/3 checks and no control regressions in board handling; verify both runs reach all 3 rocks.
- [ ] Every new persistent rule or altered reward has an isolated deterministic EditMode test and no incompatible old save.

## 2. Playable benefit gate (blocking for each affected change)

Use matching scene, location, yaw, time of day, build settings and input script on both commits; collect actual video, including audio, at normal game speed. Keep original raw outputs and labelled before/after shots.

- [ ] Tents: never lose Sora through cloth, never see a full-screen black/cloth-only obstruction during a 360-degree sweep or approach/exit, roof stays spatially coherent. Baseline probe: six tents × eight yaw angles × five positions; 2/240 obscured after mitigation, 63/240 cutaway, 17/240 closer than 1.2m. Candidate gate: obscured ratio <=2/240, close ratio <=17/240 and zero forced-off cloth views; visual target is zero obscured views. Old PASS alone is insufficient.
- [ ] Corners: baseline 0/48 hidden. No visible regression; inspect close geometry during normal movement, not only probe points.
- [ ] Lighting: compare face-meter 38 samples (with fill mean 0.34, 2 dim, 0 washed out; baseline 0/38 cloth-blocked), plus broad interior views including shade and night. Readable faces, retained fabric/detail and directional mood; avoid flooding everything with bright ambient light.
- [ ] Cinematics: no off-camera speakers, awkward occlusion or unreadable caption; character staging visibly follows the spoken intent. Before/after evidence, not an assertion that camera moved.
- [ ] Delivery: same success, failure, retry and restart path; differences in mission rules actually change route/decision/action, not only payout or text.

## 3. Phone black-frame investigation (not yet a confirmed device bug)

Reported 10 black frames in 9 seconds in software-rendered mobile emulation; desktop none. Original Drive clip currently inaccessible to this account. No code patch should assert a cause. Browser emulation, touch layout and true mobile rendering are distinct; Unity picks mobile quality using `Application.isMobilePlatform`, while the WebGL template independently matches phone user-agent and caps DPR at 2.

- [ ] Use the exact same baseline build and route with desktop viewport, mobile viewport only, mobile user-agent/touch only, and both together; repeat each three times at DPR 1 and 2. Capture both browser screen and Unity/canvas output with timestamps, canvas dimensions, frame intervals, context-lost/restored events, console and graphics renderer identity. Record capture method. Do not enable preserve-drawing-buffer to hide a symptom without testing its performance cost.
- [ ] Classify near-black frames by luminance AND visible content; exclude intentional fades/loading and dark but legible scenes. Determine whether HUD remains (world render issue) or whole canvas vanishes (compositor/capture/context issue). Use identical capture cadence for all runs.
- [ ] Reproduce candidate on an actual iPhone/Android device and one supported desktop GPU. Actual-device gate: zero unexpected black frames or crashes across three ten-minute traversals using movement, menus, camera, dialogue, takeoff/landing and entering tents.
- [ ] Actual-device FPS and touch usability measured separately: baseline software renderer p95 683ms at home and 714ms at ending is not real performance. Owner's 30 FPS device target must be tested; record temperature, frame time p50/p95, memory, draw calls and triangle count. Baseline rendering samples: home 1077 draws/954554 tris; ending 1420 draws/1440086 tris.

## 4. Decision

Pass, revise or revert each scoped change from paired evidence. Passing computer checks proves code paths, not game feel or player enjoyment. Do not merge until the owner has a playable candidate, device results and concise evidence of user-visible value.
