# TASKS.md — the work queue (do them in order)

Rules: AGENTS.md. One task per session. Each task ends with a commit and `tools/ai.sh cloud` = PASS (the cloud compiles, runs tests, and rebuilds + builds the game).
"Rahul play-tests" = he runs `tools/ai.sh fetch-linux` then `tools/ai.sh play`. Every builder you write must be called from `RebuildAll.cs`, or it never runs.
Status values: `TODO`, `DOING`, `DONE`, `PARTIAL`, `BLOCKED`. Update the status table AND the note.

## Status table
| # | Task | Status | Note |
|---|---|---|---|
| T00 | Project setup (PROMPT_00) | DONE | cloud PASS 2026-12-16 |
| T01 | Input reader | DONE | PlayerInputReader (new Input System) |
| T02 | Walk / run / jump | DONE | walk, run, jump + tests |
| T03 | Third-person camera | DONE | orbit camera |
| T04 | Wire player + camera into the test scene | DONE | player + camera in test scene |
| T05 | Slide math + tests | DONE | slide math |
| T06 | Slide controller (sliding on legs) | DONE | sliding on legs |
| T07 | Desert terrain builder (1.5 km) | DONE | terrain builder |
| T08 | Slice scene builder | DONE | Ember Basin scene, safe rocks, camp |
| T09 | Day / night cycle | DONE | sun, moonlit nights |
| T10 | Health + survival meters | DONE | water/food/health |
| T11 | Simple on-screen meters (HUD) | DONE | HUD |
| T12 | Oasis water source | DONE | drinking |
| T13 | Sandbuck animal (placeholder) | DONE | wander/flee |
| T14 | Spear: stab, throw, meat | DONE | spear + meat |
| T15 | Burrower worm: noise + alert math | DONE | worm math |
| T16 | Burrower worm: chase behaviour | DONE | worm chase + dust |
| T17 | Death + respawn at camp | DONE | respawn |
| T18 | Quality levels (laptop / phone) | DONE | shadow distance per quality level |
| T19 | First Android APK from the cloud | TODO | Rahul starts the cloud build |
| T20 | Swap placeholders for Claude's art | WAIT | only when Assets/Art/IMPORT_GUIDE.md exists |

---

## T00 — Project setup
Use `docs/prompts/PROMPT_00_setup.md`. Do not do it from this file.

---

## T01 — Input reader
**Goal:** one script that reads keyboard, mouse and gamepad using the new Input System, defined fully in code.
**Files:**
- Create `Assets/Scripts/Player/PlayerInputReader.cs` (namespace `DuneGlider.Player`).
- Edit `Assets/Scripts/DuneGlider.Runtime.asmdef`: add `"Unity.InputSystem"` to the `"references"` list.
**What to write:**
- `public class PlayerInputReader : MonoBehaviour`.
- Create `InputAction` objects in `Awake()` with these bindings:
  | Action | Type | Keyboard/mouse | Gamepad |
  |---|---|---|---|
  | Move | Value Vector2 | WASD (composite "2DVector") | `<Gamepad>/leftStick` |
  | Look | Value Vector2 | `<Mouse>/delta` | `<Gamepad>/rightStick` |
  | Jump | Button | `<Keyboard>/space` | `<Gamepad>/buttonSouth` |
  | Sprint | Button | `<Keyboard>/leftShift` | `<Gamepad>/leftStickPress` |
  | Slide | Button | `<Keyboard>/leftCtrl` and `<Keyboard>/c` | `<Gamepad>/buttonEast` |
  | Attack | Button | `<Mouse>/leftButton` | `<Gamepad>/rightTrigger` |
  | Aim | Button | `<Mouse>/rightButton` | `<Gamepad>/leftTrigger` |
  | Interact | Button | `<Keyboard>/e` | `<Gamepad>/buttonWest` |
- Enable all actions in `OnEnable()`, disable in `OnDisable()`, dispose in `OnDestroy()`.
- Public read-only properties: `Vector2 Move`, `Vector2 Look`, `bool SprintHeld`, `bool SlideHeld`, `bool AimHeld`, `bool JumpPressed`, `bool AttackPressed`, `bool InteractPressed`, `bool AimReleased` (the `...Pressed`/`...Released` ones use `WasPressedThisFrame()` / `WasReleasedThisFrame()`).
- Public field `float mouseLookScale = 0.1f;` multiply mouse delta by it. Gamepad look: multiply by `180f * Time.deltaTime`.
- Lock and hide the cursor in `Start()` (`Cursor.lockState = CursorLockMode.Locked`). Escape key unlocks it.
**Done when:** cloud PASS. Commit `T01 [tool]: PlayerInputReader with new Input System`.

---

## T02 — Walk / run / jump
**Files:**
- Create `Assets/Scripts/Player/MovementMath.cs` (static class, no MonoBehaviour).
- Create `Assets/Scripts/Player/PlayerMotor.cs`.
- Create `Assets/Tests/EditMode/MovementMathTests.cs`.
**MovementMath:**
- `public static Vector3 CameraRelative(Vector2 input, float cameraYawDegrees)` → turns stick input into a flat world direction. Input (0,1) with yaw 0 = (0,0,1). Yaw 90 = (1,0,0). Length never above 1.
- `public static float JumpVelocity(float jumpHeight, float gravity)` → `Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(gravity))`.
**PlayerMotor** (`[RequireComponent(typeof(CharacterController))]`):
- Fields: `walkSpeed = 4f` (m/s), `runSpeed = 7f`, `gravity = -20f` (m/s²), `jumpHeight = 1.2f` (m), `turnSpeed = 720f` (deg/s), `Transform cameraTransform` (if null, use `Camera.main.transform` in Start).
- Needs `PlayerInputReader` on the same object.
- Every Update: direction from `CameraRelative(input.Move, cameraTransform.eulerAngles.y)`; speed = run if SprintHeld else walk; rotate the player toward the direction; apply gravity; jump if grounded and JumpPressed; `controller.Move(...)`.
- Public property `Vector3 Velocity` and `bool IsGrounded`, and `public bool externalControl;` — when true, PlayerMotor does nothing (the slide controller will use this later).
- Public property `float CurrentSpeed` (flat speed in m/s).
**Tests:** at least 4 tests for CameraRelative (yaw 0, yaw 90, zero input, diagonal input length ≤ 1) and 1 for JumpVelocity (height 1.2, gravity -20 → about 6.93).
**Done when:** cloud PASS.

---

## T03 — Third-person camera
**Files:** create `Assets/Scripts/CameraRig/ThirdPersonCamera.cs` (namespace `DuneGlider.CameraRig`). Do NOT use Cinemachine.
**What it does:** sits on the Main Camera, orbits around a target.
- Fields: `Transform target`, `PlayerInputReader input`, `distance = 5f` (m), `height = 1.6f` (m, look-at point above target's feet), `minPitch = -20f`, `maxPitch = 70f` (degrees), `followSmooth = 12f`, `collisionRadius = 0.3f`, `LayerMask collisionMask = ~0`.
- `LateUpdate()`: yaw += Look.x, pitch -= Look.y (clamped). Desired position = pivot − rotation·forward·distance. `Physics.SphereCast` from pivot toward desired position; if it hits something that is NOT the target, move the camera to the hit distance minus 0.2 m. Smoothly move toward the final position with `Vector3.Lerp(current, desired, 1 - Mathf.Exp(-followSmooth * Time.deltaTime))`. Look at the pivot.
- Ignore the player's own collider: skip hits whose `transform.root == target.root`. Use `Physics.SphereCastAll` and pick the nearest valid hit.
**Done when:** cloud PASS.

---

## T04 — Wire player + camera into the test scene
**Files:** edit `Assets/Editor/DuneTools/TestSceneBuilder.cs` only.
- After the Player is created: `AddComponent<PlayerInputReader>()`, `AddComponent<PlayerMotor>()`.
- After the camera is created: `AddComponent<ThirdPersonCamera>()` and set its `target` = player transform and `input` = the PlayerInputReader. (Fields must be public or have public setters for this.)
- `TestSceneBuilder` is already called from `RebuildAll.cs`, so the cloud rebuilds the scene by itself. Commit → `tools/ai.sh bg cloud` → PASS.
**Tell Rahul:** "Run `tools/ai.sh fetch-linux` then `tools/ai.sh play`. WASD walk, Shift run, Space jump, mouse look, Esc frees the mouse. Tell me how it feels."

---

## T05 — Slide math + tests
**Files:** create `Assets/Scripts/Player/SlideMath.cs` (static) and `Assets/Tests/EditMode/SlideMathTests.cs`.
**SlideMath:**
- `public static float StepSpeed(float speed, float slopeDegrees, float dt, float friction, float maxSpeed)`
  - `slopeDegrees` > 0 means going DOWNhill, < 0 means uphill.
  - `accel = 9.81f * Mathf.Sin(slopeDegrees * Mathf.Deg2Rad) - friction * 9.81f * Mathf.Cos(slopeDegrees * Mathf.Deg2Rad)`
  - `return Mathf.Clamp(speed + accel * dt, 0f, maxSpeed);`
- `public static bool CanStartSlide(float slopeDegrees, float currentSpeed)` → true if `slopeDegrees >= 8f` OR `currentSpeed >= 5f`.
- `public static bool ShouldStopSlide(float speed)` → true if `speed < 1.5f`.
**Tests (at least 5):** downhill 20° increases speed; flat (0°) decreases speed; uphill decreases faster than flat; speed never goes above maxSpeed; speed never below 0; CanStartSlide true at 10°, false at 3° with speed 2.
**Done when:** cloud PASS.

---

## T06 — Slide controller (sliding on legs)
**Files:** create `Assets/Scripts/Player/SlideController.cs`; edit `TestSceneBuilder.cs` to add it to the Player (the cloud rebuilds the scene).
**Behaviour:**
- Fields: `friction = 0.12f`, `maxSpeed = 28f` (m/s), `steerDegreesPerSecond = 70f`, `crestLaunchBoost = 3f` (m/s upward when jumping during a slide), `groundCheckDistance = 1.5f`.
- Needs PlayerInputReader, PlayerMotor, CharacterController.
- Not sliding + SlideHeld + grounded + `CanStartSlide(slope, motor.CurrentSpeed)` → start sliding: `motor.externalControl = true`, speed = max(motor.CurrentSpeed, 3).
- While sliding: raycast down to get ground normal. Slope angle = `Vector3.Angle(normal, Vector3.up)`. Downhill direction = `Vector3.ProjectOnPlane(Vector3.down, normal).normalized`. Sign the slope: positive if the slide direction points downhill (dot > 0), else negative.
- Steer: rotate the slide direction around world up by `Move.x * steerDegreesPerSecond * dt`. Also pull the direction a little toward downhill (lerp 0.5 * dt) so the player naturally follows the dune.
- Speed = `SlideMath.StepSpeed(...)`. Move with CharacterController along the ground plane + gravity. Off the ground (flying off a crest): keep horizontal speed, apply gravity only.
- Jump during slide: vertical velocity = JumpVelocity + crestLaunchBoost.
- Stop sliding when SlideHeld is released OR `ShouldStopSlide(speed)`: give control back (`externalControl = false`).
- Public `bool IsSliding`, `float SlideSpeed` (the worm and the HUD will read these).
**Tell Rahul:** "Run `tools/ai.sh fetch-linux` then `tools/ai.sh play`. Run up a dune, hold Ctrl (or C) on the way down. A/D to carve. Space to jump off crests. Tell me: too fast? too slow? too slippery?"
**Done when:** cloud PASS.

---

## T07 — Desert terrain builder (1.5 km)
**Files:** create `Assets/Editor/DuneTools/DesertTerrainBuilder.cs` and `Assets/Scripts/World/DuneNoise.cs` (static, pure math) and `Assets/Tests/EditMode/DuneNoiseTests.cs`.
**DuneNoise** (pure math, used by the editor builder):
- `public static float Height01(float x, float z, int seed)` returns 0..1.
  - Wind direction is along X. Dunes are long ridges across the wind.
  - `float warp = Mathf.PerlinNoise(x * 0.002f + seed, z * 0.002f) * 40f;`
  - `float ridge = 1f - Mathf.Abs(Mathf.Sin((x + warp) * 0.012f + Mathf.PerlinNoise(z * 0.004f, seed) * 3f));`
  - `ridge = ridge * ridge;` (sharp dune crests)
  - `float big = Mathf.PerlinNoise(x * 0.0015f + 100 + seed, z * 0.0015f + 100);`
  - `return Mathf.Clamp01(0.55f * ridge * (0.5f + big) + 0.35f * big);`
- Tests: result always between 0 and 1 for 1000 sample points; same input = same output; different seeds give different output.
**DesertTerrainBuilder** (menu `DuneTools/Build Desert Terrain`, method `public static void Build()`):
- Make `TerrainData`: `heightmapResolution = 513`, `size = new Vector3(1536, 140, 1536)`.
- Fill heights with `DuneNoise.Height01(worldX, worldZ, 7)`.
- Flatten 3 round rock plateaus (radius 40 m) at world (400, 400), (1100, 600), (700, 1150): set height to their local max + 6 m (raised flat tops). These are the worm-safe zones.
- Make a gentle dip (oasis, radius 30 m) at (760, 760): lower it by 8 m with a smooth edge.
- Make a `TerrainLayer` whose diffuse texture is a generated 256×256 sand-coloured PNG with light noise, saved to `Assets/Generated/Slice/SandPlaceholder.png` (use `File.WriteAllBytes` + `AssetDatabase.ImportAsset`). Tile size 8 m.
- Save `TerrainData` to `Assets/Generated/Slice/DesertTerrain.asset` and the layer to `Assets/Generated/Slice/SandPlaceholder.terrainlayer`. If they exist, delete with `AssetDatabase.DeleteAsset` first.
- Log `[DuneTools] DESERT TERRAIN OK`.
- In `RebuildAll.cs`, add `DesertTerrainBuilder.Build();` as the FIRST builder line (the slice scene needs the terrain).
**Done when:** cloud PASS (the Linux build job runs RebuildAll, so a crash in your builder turns it red).

---

## T08 — Slice scene builder
**Files:** create `Assets/Editor/DuneTools/SliceSceneBuilder.cs` (menu `DuneTools/Build Slice Scene`, method `Build()`).
- New empty scene. Copy the sun/sky/fog/ambient setup from `TestSceneBuilder.cs` (you may move shared code into a new static `Assets/Editor/DuneTools/SceneCommon.cs` and make TestSceneBuilder use it too).
- Add a Terrain using `Assets/Generated/Slice/DesertTerrain.asset` (`Terrain.CreateTerrainGameObject(data)`). Material: `Shader.Find("Universal Render Pipeline/Terrain/Lit")`; if null, log an error and stop.
- Add a cube (scaled 70×10×70, grey) on each of the 3 rock plateaus, tagged/named `SafeRock_1..3`. Make a new tag `SafeRock`? NO — do not edit tags (that is ProjectSettings). Instead add an empty component `SafeZone` (create `Assets/Scripts/World/SafeZone.cs`, an empty MonoBehaviour) to each rock.
- Player + camera exactly like the test scene (with input, motor, slide, camera), placed at the oasis edge: x 790, z 760, y = terrain height + 2.
- Empty GameObject `Camp` at the same spot (respawn point later).
- Fog: Exponential, density 0.0022, colour (0.86, 0.74, 0.58). Camera far clip 2000.
- Save to `Assets/Scenes/Generated/Slice01.unity` (`public const string ScenePath`).
- In `RebuildAll.cs`: add `SliceSceneBuilder.Build();` after `DesertTerrainBuilder.Build();`, and make the scene list Slice01 FIRST, TestDesert second.
**Tell Rahul:** "Run `tools/ai.sh fetch-linux` then `tools/ai.sh play`. Explore and slide. Is it smooth or choppy?"

---

## T09 — Day / night cycle
**Files:** `Assets/Scripts/World/SunMath.cs` (static), `Assets/Scripts/World/DayNightCycle.cs`, `Assets/Tests/EditMode/SunMathTests.cs`; edit SliceSceneBuilder to add DayNightCycle to an object called `World` and set its `sun` field.
- `SunMath.SunPitch(float time01)` → time 0 = midnight (-90°), 0.25 = sunrise (0°), 0.5 = noon (+90° is too harsh, use max 70°), 0.75 = sunset (0°). Use `Mathf.Sin((time01 - 0.25f) * 2π) * 70f` with the night part going below 0.
- `SunMath.DayFactor(float time01)` → 0 at night, 1 at day, smooth around sunrise/sunset (use `Mathf.SmoothStep` on the sun pitch between -6° and +10°).
- `DayNightCycle` fields: `Light sun`, `dayLengthSeconds = 1200f`, `startTime01 = 0.3f`, `Gradient sunColor`, `AnimationCurve`-free: intensity = `Mathf.Lerp(0.08f, 1.6f, DayFactor)`. Night sun becomes blue moonlight (colour (0.45, 0.55, 0.9)) at low intensity — night must not be pitch black. Fog colour lerps from night blue-grey to day sand colour. `RenderSettings.ambientIntensity` lerps 0.35 → 1.
- Public `float TimeOfDay01` (others will read it).
- Tests: SunPitch(0.5) > 60; SunPitch(0) < -60; DayFactor(0) == 0; DayFactor(0.5) == 1.

---

## T10 — Health + survival meters
**Files:** `Assets/Scripts/Survival/Health.cs`, `Assets/Scripts/Survival/SurvivalMeters.cs`, tests for any new pure math in `SurvivalMath.cs` (that file already exists — add to it, do not break existing tests).
- `Health`: `maxHealth = 100`, `Current`, `TakeDamage(float)`, `Heal(float)`, `Kill()`, `IsDead`, `public event System.Action Died;` Used by player AND animals.
- `SurvivalMeters` (on the Player): water and food 0..100. Rules from GAME_PLAN.md:
  - Water drains 100 → 0 in 45 min (rate = 100/45 per minute); ×1.5 while `SlideController.IsSliding` or sprinting.
  - Food drains 100 → 0 in 75 min.
  - At 0: count seconds at zero. After 120 s grace: health loses 0.5 per second (`SurvivalMath.StarvationDamagePerSecond`).
  - Both meters > 25: heal 1 health per second.
  - Public `Water`, `Food`, `IsWaterLow`, `IsFoodLow`, `Drink(float)`, `Eat(float)`, `SetMeters(float water, float food)`.
- Add SurvivalMeters + Health to the Player in both scene builders (the cloud rebuilds them).

---

## T11 — Simple on-screen meters (HUD)
**Files:** `Assets/Scripts/UI/DebugHud.cs`; add it to the Player in both builders.
- Use `OnGUI()` (simple, temporary). Bottom-left: 3 bars (water blue, food orange, health red) 200×14 px, with numbers. Show "Thirsty" / "Hungry" when low.
- Centre prompt message: add `public static void ShowPrompt(string text)` which stores the text and `Time.frameCount`. In `OnGUI`, draw the text only if `Time.frameCount - storedFrame <= 1`. Other scripts call `DebugHud.ShowPrompt("Press E to drink")` every frame while it applies, so the prompt vanishes by itself when they stop.
- Top-left small text: FPS (smoothed), slide speed in km/h when sliding.
**Tell Rahul:** "Run `tools/ai.sh fetch-linux` then `tools/ai.sh play`. Watch the bars and the FPS number. Sliding should drain water a bit faster."

---

## T12 — Oasis water source
**Files:** `Assets/Scripts/World/WaterSource.cs`; edit SliceSceneBuilder.
- Field `radius = 4f` (m). While the Player (has SurvivalMeters) is inside: call `DebugHud.ShowPrompt("Press E to drink")` every frame; on InteractPressed: `Drink(40)`, 1 s cooldown.
- Builder: at the oasis (760, 760) place a flat blue cylinder (radius 3, height 0.05) as placeholder water, with the WaterSource.
- No trigger colliders. **Use a distance check** in Update (simpler, no physics setup): `Vector3.Distance(player, transform) < radius`.

---

## T13 — Sandbuck animal (placeholder)
**Files:** `Assets/Scripts/Animals/SandbuckAI.cs`, `Assets/Scripts/Animals/AnimalSteering.cs` (static pure math) + tests; edit SliceSceneBuilder.
- No NavMesh. Move on the terrain: each frame set y = `Terrain.activeTerrain.SampleHeight(pos) + terrainY`.
- States: Wander (walk 2 m/s to random points within 60 m of home, pause 2–5 s), Flee (run 9 m/s directly away from the player for 6 s).
- Flee when player is within 15 m and sprinting/sliding, or within 8 m otherwise.
- Has `Health` (maxHealth 30). On death: stop moving, lie on its side (rotate 90° on Z), spawn a Meat pickup (T14 makes Meat; for now just log).
- `AnimalSteering.FleeDirection(Vector3 self, Vector3 threat)` → flat normalized direction away. Tests for it.
- Builder: spawn 4 Sandbucks (brown capsules scaled 0.6,0.5,1.2) around (850, 700).

---

## T14 — Spear: stab, throw, meat
**Files:** `Assets/Scripts/Combat/SpearWeapon.cs`, `Assets/Scripts/Combat/SpearProjectile.cs`, `Assets/Scripts/Survival/MeatPickup.cs`; edit builders + SandbuckAI (spawn meat on death).
- Stab: AttackPressed → `Physics.SphereCast` 0.5 radius, 2.5 m forward from chest; first `Health` found (not the player's own) takes 25 damage; 0.6 s cooldown.
- Throw: hold Aim, release (`AimReleased`) → spawn a thin cylinder (length 2 m) with Rigidbody, velocity = camera forward × 30 m/s + up 2; on collision with a `Health` → 35 damage, then it sticks (isKinematic = true). Player has no spear until picked up again: walk within 2 m + Interact → spear back. HUD prompt "Press E to pick up spear".
- MeatPickup: placeholder red cube 0.3 m; within 2 m + Interact → `Eat(35)` and destroy. Prompt "Press E to eat".
**Tell Rahul:** "Run `tools/ai.sh fetch-linux` then `tools/ai.sh play`. Hunt a Sandbuck: sneak close (walk, don't run), left-click to stab, or hold right-click and release to throw."

---

## T15 — Burrower worm: noise + alert math
**Files:** `Assets/Scripts/Creatures/WormMath.cs` (static) + `Assets/Tests/EditMode/WormMathTests.cs`.
- `PlayerNoise(bool sliding, bool sprinting, float speed)` → sliding 1.0, sprinting 0.6, walking (speed > 0.5) 0.2, still 0.
- `AlertStep(float alert, float noise, bool onRock, float distance, float dt)`:
  - if onRock: alert decreases 0.25 per second.
  - else if distance > 250: alert decreases 0.1 per second.
  - else alert += noise × 0.12 × dt × (1 − distance/250 × 0.5); without noise it decreases 0.05 per second.
  - clamp 0..1.
- `IsCaught(float distance, bool onRock)` → distance < 4 && !onRock.
- Tests: sliding raises alert faster than walking; rock lowers alert; alert stays in 0..1; far away lowers alert.

---

## T16 — Burrower worm: chase behaviour
**Files:** `Assets/Scripts/Creatures/BurrowerAI.cs`; `Assets/Scripts/World/SafeZoneQuery.cs` (static: is a position on/over a SafeZone? use `Physics.Raycast` down 20 m and check `GetComponent<SafeZone>()` on the hit); edit SliceSceneBuilder.
- States: Dormant → Hunting (alert ≥ 1) → Lunge (distance < 6) → Cooldown (30 s) → Dormant.
- Hunting: move underground (y = terrain height − 3) toward the player at 14 m/s. Placeholder visible part: a long dark-brown flattened capsule half-buried + a dust `ParticleSystem` (simple, brownish, emitting while moving).
- Lunge: rise 6 m over 0.8 s at the player's last position; if `WormMath.IsCaught(...)` → player's `Health.Kill()`.
- If player is on a SafeZone for 8 s while Hunting → give up → Cooldown, sink.
- Public `State` and `Alert` (HUD shows "Something stirs beneath the sand…" when alert > 0.5).
- Builder: one Burrower starting at (300, 1200) underground.
**Tell Rahul:** "Run `tools/ai.sh fetch-linux` then `tools/ai.sh play`. Slide around a lot on open sand. When the dust trail comes, slide fast to a rock. Tell me if it's scary, too easy or unfair."

---

## T17 — Death + respawn at camp
**Files:** `Assets/Scripts/Player/RespawnManager.cs`; edit builders.
- Listens to the player's `Health.Died`. Shows a black screen fade (OnGUI full-screen texture with alpha) for 2 s, then: move player to `Camp` (disable CharacterController while moving, then enable), health full, `SetMeters(60, 60)`, stop sliding, worm goes to Cooldown.
- Nothing else is lost.

---

## T18 — Quality levels (laptop / phone)
**Files:** edit `Assets/Editor/DuneTools/ProjectSetup.cs` only.
- The Universal 3D template has quality levels (names usually contain "PC" and "Mobile"). URP keeps shadow distance inside each level's URP asset.
- In `ProjectSetup.Run()`, loop `for (int i = 0; i < QualitySettings.names.Length; i++)`, get `QualitySettings.GetRenderPipelineAssetAt(i) as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset`; if not null: names containing "Mobile" → `shadowDistance = 30f`, all others → `60f`. Then `EditorUtility.SetDirty(asset)`.
- Add `using UnityEngine.Rendering.Universal;` at the top. Editor scripts in `Assets/Editor` can already see URP.
- Log each change: `[DuneTools] quality <name> shadowDistance=<n>`.
- The cloud Linux build already exists (`CiBuild.cs`); do not add another build script.
**Done when:** cloud PASS. Search the cloud log for your `[DuneTools] quality` lines only if PASS but you want proof: `gh run view <id> --log | grep "DuneTools] quality"`.

---

## T19 — First Android APK from the cloud
No code change unless the Android build fails. The workflow `.github/workflows/android.yml` already exists.
- Ask Rahul to run `gh workflow run android.yml` (RULE 8: you don't start it yourself).
- When Rahul says it finished, check it: `gh run list --workflow android.yml -L 1`.
- If it failed: `gh run view <id> --log-failed > Logs/ai-android-failed.log` and search it with grep. Fix C# problems only (for example Android-only code errors). Never edit the workflow file.
- If PROGRESS.md says Android lines were removed from `ProjectSetup.cs` in T00, put them back first (IL2CPP backend, ARM64, min SDK 26, app id).
- Touch controls are NOT part of this task (later roadmap).
**Done when:** the Android run is green and Rahul has the APK (RAHUL_SETUP.md "Get the Android APK").

---

## T20 — Swap placeholders for Claude's art
Only start when `Assets/Art/IMPORT_GUIDE.md` exists. Follow it exactly. Change only the builder scripts so they use the art (models, materials) instead of capsules/cubes. Never edit files inside `Assets/Art/`.
