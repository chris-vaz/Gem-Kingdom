# 🎓 Game Developer Learning Roadmap

This file tracks my progress on the [roadmap.sh Game Developer roadmap](https://roadmap.sh/game-developer) while building Gem Kingdom. Each topic is linked to the place where it shows up in this game, or to a feature I could build to practise it.

## Status legend

| Icon | Meaning |
|:---:|---|
| ⬜ | Not started |
| 📖 | **In the code**: it's used in Gem Kingdom; read and understand it |
| 🛠️ | **Built it**: I wrote or changed this myself |
| ✅ | **Confident**: I can explain it and rebuild it from scratch |
| 🧪 | **Side quest**: doesn't fit a 2D match-3, so practise it in a small separate project |

> Gem Kingdom's v0.1 prototype was written with AI help, so topics found in it start at 📖, not 🛠️.
> Move a topic up only once you've actually done the work.

---

## Progress overview

| Area | Topics | 📖 | 🛠️ | ✅ |
|---|:---:|:---:|:---:|:---:|
| Game Mathematics | 17 | 14 | 0 | 0 |
| Game Physics | 11 | 6 | 0 | 0 |
| Collision Detection | 19 | 3 | 0 | 0 |
| Game Engine & Languages | 9 | 2 | 0 | 0 |
| Computer Graphics | 35 | 9 | 0 | 0 |
| Graphics API | 9 | 1 | 0 | 0 |
| Game AI | 16 | 2 | 0 | 0 |
| Advanced Rendering | 9 | 0 | 0 | 0 |
| **Total** | **125** | **37** | **0** | **0** |

---

## 1. Client Side Development 📖

Everything in this repo is client-side: the game runs entirely on the player's device.

## 2. Game Mathematics

### Linear Algebra

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Vector | 📖 | `Vector2Int` grid cells and `Vector3` world positions everywhere. See `BoardManager.CellToWorld` |
| Matrix | 📖 | The diamond gem rotates points 45° using rotation-matrix maths, written out by hand (`GemSpriteFactory.ShapeDistance`, Emerald). **Practise:** rewrite `CellToWorld` using `Matrix4x4.TRS` |
| Linear Transformation | 📖 | The same 45° rotation is a linear transformation |
| Geometry | 📖 | Gem shapes are signed distance functions: box, hexagon, star (`GemSpriteFactory`) |
| Affine Space | 📖 | Board cells (grid space) vs world positions vs screen pixels: three coordinate spaces |
| Affine Transformation | 📖 | `CellToWorld` / `TryWorldToCell` = scale + translate between grid and world |

### Projection & Orientation

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Projection | 📖 | `InputHandler` turns a screen tap into a world point with `ScreenToWorldPoint` |
| Orthographic | 📖 | The 2D camera is orthographic; `CameraFitter` sizes it to fit the board |
| Perspective | 🧪 | Try a 3D scene, or a perspective "kingdom map" camera later |
| Orientation | 📖 | Shards spin and the camera tilts while shaking (`GemShard.Update`, `CameraShake.LateUpdate`) |
| Quaternion | 📖 | `transform.rotation *= Quaternion.Euler(...)` combines rotations to spin shards (`GemShard.Update`). **Practise:** M1 exercise 2 (spinning pop) |
| Euler Angle | 📖 | `Quaternion.Euler(0, 0, angle)` turns degrees into a rotation (`GemShard`, `CameraShake`, `ComboCallout`) |

### Curves

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Curve | 📖 | Easing curves, collected in `Easing.cs`: smoothstep for swaps (`Gem.UpdateSlide`) and goal flights (`GoalFlyer.Update`), ease-out-back overshoot for callouts and pop-ups (`Easing.EaseOutBack`, used by `ComboCallout`, `UiPopIn`, `MovesWarning`), ease-in-cubic for things leaving (`MovesWarning`), ease-out-cubic for fades and the win score count-up. In Rive: `cubic` and `elastic` interpolators on keyframes (`Rive/win_stars.rml`, see [RIVE.md § 7](docs/RIVE.md#7-timelines-making-things-move)), and the same two curves in C#: `Easing.CubicBezier` (solves the curve with Newton's method) and `Easing.ElasticOut`, used by `KeyframeTrack` |
| Hermite | 📖 | The swap animation's smoothstep `t*t*(3-2t)` **is** a cubic Hermite curve |
| Bezier | 📖 | Goal gems fly to their counter along a quadratic Bezier arc: `Bezier.Quadratic`, used by `GoalFlyer.Update` with a random sideways "magnet". Rive's `cubic` interpolators are cubic Bezier curves, rebuilt in C# as `Easing.CubicBezier`. **Practise:** [M2 exercises 2–3](docs/milestones/M2-goal-flyin.md) (draw the curve, write `Bezier.Cubic`) |
| Spline | ⬜ | **Practise:** a path linking level nodes on a kingdom map |
| Catmull-Rom | ⬜ | **Practise:** make that map path pass smoothly through each level node |

## 3. Game Physics

The board uses "fake" grid physics. Make it more physical to learn these topics.

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Linear Velocity | 📖 | Falling gems have a real speed (`Gem.fallSpeed`), and shards fly with a velocity vector (`GemShard.velocity`) |
| Acceleration | 📖 | Gravity speeds falling gems up every frame: `fallSpeed += gravity * dt` (`Gem.UpdateFall`) |
| Force | 📖 | Gravity and air drag act on gems and shards (`Gem.UpdateFall`, `GemShard.Update`). Buttons and HUD panels wobble on a spring: Hooke's law `force = stiffness × stretch` plus damping (`UiSpring.Update`) |
| Restitution | 📖 | Gems bounce when they land: `bounceSpeed = impactSpeed * bounciness` (`Gem.UpdateFall`). **Practise:** M1 exercise 3 (bouncy shards) |
| Friction | ⬜ | **Practise:** a swipeable level map that slides and slows down |
| Angular Velocity | 📖 | Shards spin at a random degrees-per-second that slows with drag (`GemShard.Update`) |
| Center of Mass | 🧪 | Physics sandbox with `Rigidbody2D` |
| Moment of Inertia | 🧪 | Physics sandbox |
| Joints | 🧪 | `HingeJoint2D`: a swinging castle sign, maybe on the kingdom screen |
| Buoyancy | 🧪 | A water level with floating objects |
| Dynamics | 📖 | Forces → velocity → position, every frame (Euler integration) in `Gem.UpdateFall` and `GemShard.Update` |

### Collision Detection

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Spatial Partitioning | 📖 | The board **is** a uniform grid: `TryWorldToCell` finds the touched gem in O(1) |
| Broad Phase | 📖 | Grid lookup = the cheapest possible broad phase |
| AABB | 📖 | "Is this point inside the board rectangle?" (`IsInside`, `TryWorldToCell`) |
| Bounding Volume | ⬜ | **Practise:** boosters that hit everything inside a radius |
| Narrow Phase | 🧪 | Physics sandbox |
| Intersection | ⬜ | **Practise:** rocket booster path vs gems |
| OBB | 🧪 | Physics sandbox |
| Sort & Sweep | 🧪 | Implement it yourself for many moving objects |
| DBVT, BVH | 🧪 | Advanced: read how Box2D / Unity physics use them |
| SAT, GJK, EPA | 🧪 | Write a tiny SAT collision demo for convex polygons |
| Convexity, Convex, Concave | 🧪 | Comes with SAT |
| Convex Hull, Convex Decomposition | 🧪 | Comes with SAT / collider generation |
| CCD | 🧪 | Fast bullets passing through walls; physics sandbox |

## 4. Game Engine & Programming Languages

| Topic | Status | Notes |
|---|:---:|---|
| Unity 3D | 📖 | Gem Kingdom runs on Unity 6 + URP 2D |
| Godot | 🧪 | Optional: remake one small mechanic for comparison |
| Unreal Engine | 🧪 | Optional |
| Native | 🧪 | Optional: SDL / raylib from scratch |
| C# | 📖 | All game code. Key ideas: classes, enums, events, coroutines, `out` parameters |
| C/C++ | 🧪 | Optional |
| Rust, Python, GDScript | 🧪 | Optional |

## 5. Computer Graphics

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Rasterization | 📖 | `GemSpriteFactory` rasterizes shapes into pixels itself |
| Sampling | 📖 | Its anti-aliased edges: alpha fades over one pixel at the shape's edge |
| Color | 📖 | Gem shading = `Color.Lerp` between dark, base, light and gloss |
| Texture | 📖 | Gems and the background are `Texture2D` objects created in code. All five gems share **one texture, a sprite atlas** (`GemSpriteFactory.CreateGemAtlas`), so the board draws in one batch; it also fixed the all-green board bug ([M2 notes](docs/milestones/M2-goal-flyin.md)). UI panels and buttons are PNG sprites with **9-slice** borders, so corners stay sharp at any size (`Assets/Resources/UI`, `UiKit.AddImage`) |
| Computer Animation | 📖 | Squash and stretch on falls and landings, shard bursts, bouncy combo callouts, screen shake (`Gem.cs`, `GemShard.cs`, `ComboCallout.cs`, `CameraShake.cs`). Title screen: logo intro, bob and breathe, spinning light rays, twinkling sparkles (`TitleScreen.Update`). Intro popup goals pop in one after another (`GameUI.RefreshIntroPopup`). Milestone 2: goal gems lift then fly (`GoalFlyer`), "+80" popups (`FloatingScore`), the warning ribbon and heartbeat (`MovesWarning`, `GameUI.Update`), hit-stop timing (`HitStop`). The win celebration, **designed in Rive** (`Rive/win_stars.rml`, [RIVE.md § 7](docs/RIVE.md#7-timelines-making-things-move)) and **played by keyframe tracks in C#** (`KeyframeTrack.Evaluate`, `WinCelebration.BuildTimelines` / `ApplyPose`): keyframes, squash on impact, elastic settle, staggered stars, a seamless spinning loop. **Practise:** the Rive Editor exercises in [RIVE.md § 11](docs/RIVE.md#11-exercises-in-the-rive-editor), and [M2 exercises 8–9](docs/milestones/M2-goal-flyin.md) (re-time the stars in C#, write your own keyframe track) |
| Visual Perception | 📖 | Every gem has a different shape **and** colour (colour-blind friendly) |
| Shader | ⬜ | **Practise:** move the SDF gem drawing into a Shader Graph / HLSL shader |
| Graphics Pipeline | ⬜ | Learn how URP's 2D Renderer draws a frame (Frame Debugger window) |
| Tone Reproduction | ⬜ | The URP Volume profile has Tonemapping: experiment with it |
| Mapping | ⬜ | Umbrella for the texture-mapping rows below |
| Diffuse, Specular | ⬜ | **Practise:** URP 2D lights on gems (there's already a Global Light 2D) |
| Bump | ⬜ | **Practise:** normal maps on gem sprites so they catch the light |
| Parallax | 📖 | Title screen: small gems drift slower and fainter than big ones, so they look further away (`TitleScreen.Build`, the `depth` value). **Practise:** parallax scrolling layers on the kingdom map background |
| Horizon, Reflection | 🧪 | 3D topics |
| Rendering Equation | 🧪 | Theory: read about it alongside PBR |
| Ray Tracing | 🧪 | Write a tiny CPU ray tracer ("Ray Tracing in One Weekend") |

### Lighting & Shadow

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Light Source | 📖 | Global Light 2D in the scene |
| Point, Spot, Directional | ⬜ | **Practise:** a point `Light2D` glow under booster gems |
| Shadow Map / 2D shadows | ⬜ | **Practise:** `ShadowCaster2D` on castle props |
| Stencil Shadow | ⬜ | The **stencil buffer** is now used for the board's `SpriteMask` (see Clipping below). Stencil *shadows* use the same buffer for 3D shadow volumes: a side quest |
| Cube, Cascaded, Infinite, 2D shadow types | 🧪 | 3D topics |

### Visibility & Occlusion

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Clipping | 📖 | A `SpriteMask` writes the board's shape into the stencil buffer, and gems are drawn only inside it, so new gems slide in from the board's top edge (`BoardManager.CreateGemMask`, `Gem.Init` → `maskInteraction`). **Practise:** M2 exercise 4 (`VisibleOutsideMask`) |
| Culling | ⬜ | Unity culls off-screen sprites automatically; find out how |
| Frustum | ⬜ | The camera's visible box, which matters with an orthographic camera too |
| Occluder, Fog, Polygon, Polyhedron | 🧪 | 3D topics |

## 6. Graphics API

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| HLSL | ⬜ | Comes with the shader exercise above |
| GLSL, SPIR-V | 🧪 | Optional |
| WebGL | ⬜ | **Practise:** a WebGL build of Gem Kingdom, playable in a browser (itch.io / GitHub Pages) |
| OpenGL ES / Vulkan | ⬜ | **Practise:** an Android build |
| Metal | ⬜ | An iOS build (needs a Mac) |
| DirectX | 📖 | The Windows editor renders with DirectX by default |
| OpenGL | 🧪 | Optional |

## 7. Game AI

### Decision Making

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| State Machine | 📖 | `GameManager.GameState` (Menu / LevelIntro / Playing / Won / Lost) is a finite-state machine, with a diagram in the `GameManager` header comment. `LevelIntro` blocks input while the intro popup is up; `Lost → Playing` is the +5 moves second chance (`ContinueWithExtraMoves`). The Rive celebration design has its own state machine with 5 layers running side by side (its C# copy boils it down to `WinCelebration.Play` / `Stop` plus "is this star earned?"), and taught the trigger-vs-boolean lesson ([RIVE.md § 6](docs/RIVE.md#6-the-state-machine-the-brain)). **Practise:** turn the board's swap → resolve → refill flow into explicit states (Milestone 3); Rive exercise 7 (a new layer) |
| Decision Tree | ⬜ | **Practise:** a smarter hint that prefers moves that help the level goals ([v0.2.2 exercise 6](docs/milestones/v0.2.2-endless-levels.md)) |
| Behavior Tree | 🧪 | Fits enemies or NPCs better; maybe kingdom villagers later |
| Fuzzy Logic | ⬜ | **Practise:** a "fairness" helper that quietly adjusts gem spawns when a player is stuck |
| Markov System | ⬜ | **Practise:** gem spawn probabilities that depend on the previous gem |
| Goal Oriented Behavior | 🧪 | NPC planning |

### Board Game AI

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Board Game | 📖 | Match-3 **is** a board game: `MatchFinder.FindMatchLines` finds every line and its length, and `TryFindPossibleMove` searches every swap. `BoardSimulator` replays the rules without graphics, and `LevelBot.Play` scores every valid swap and plays the best one (a greedy player) |
| Minimax | 🧪 | Two-player only: try tic-tac-toe |
| AB Pruning | 🧪 | Comes with minimax |
| MCTS | ⬜ | A greedy auto-play bot already measures every level's win rate (`LevelBot`, `Editor/LevelLab.cs`). **Practise:** make it look ahead ([v0.2.2 exercise 5](docs/milestones/v0.2.2-endless-levels.md)), then try real Monte Carlo Tree Search |

### Learning

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Reinforcement Learning | ⬜ | **Practise:** train a bot with Unity ML-Agents to play levels |
| Decision Learning, Decision Tree Learning | ⬜ | Predict level difficulty from bot playtest data |
| Naive Bayes, Deep Learning, Neural Networks | 🧪 | Advanced: come back later |

## 8. Advanced Rendering 🧪

Physically-Based Rendering (microsurface scattering, translucency, conservation of energy, metallicity) and real-time ray tracing (DirectX RT, Vulkan RT, OptiX) are 3D topics. Learn them after Gem Kingdom, or in a 3D side project.

## 9. Extra topics (not on the roadmap.sh chart)

Topics that Gem Kingdom teaches but roadmap.sh doesn't list. They aren't counted in the Progress overview.

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Procedural generation | 📖 | Any level is built from its number (`LevelGenerator.Generate`) |
| Seeded random numbers & determinism | 📖 | `SeededRandom` (SplitMix64): the same seed gives the same level everywhere; the Level Lab checks it |
| Difficulty curves & pacing | 📖 | The 10-level sawtooth in `LevelGenerator.DifficultyFor`, with breather levels after hard ones |
| Simulation-based balancing | 📖 | `LevelLab.SweepLevels`: 20,000 bot games tune the `Tightness` numbers to target win rates |
| Retention design | 📖 | Intro popup, second chance, honest near-miss text, win streak ([docs/BIG-PICTURE.md](docs/BIG-PICTURE.md)) |
| Rive animation | 📖 | The level-complete celebration: artboard, shapes and gradients, timelines, a 5-layer state machine, a view model (`stars`, `title`, `show`), data-bound text and a `starLanded` event. The game plays its own C# copy (`WinCelebration`), so no Rive splash ships; how the copy maps onto Rive is in [RIVE.md § 10](docs/RIVE.md#10-from-rive-to-unity-how-the-copy-works). **Practise:** RIVE.md § 11 exercises |
| Game feel: hit-stop and time scale | 📖 | `HitStop`: one owner of `Time.timeScale`, freezes measured in real time, UI on unscaled time (from the game-feel skill) |

## 10. Server Side ⬜

The roadmap stops at this branch, but it fits the "Kingdom" part of the game: leaderboards, cloud saves and daily events (for example with Unity Gaming Services).

---

## 🧭 Suggested order

Topics are learned by building the milestones in [ROADMAP.md](ROADMAP.md). Each milestone lists the topics it teaches:

| Milestone | Main topics |
|---|---|
| 1. Gem Juice | Force, Acceleration, Restitution, Angular Velocity, Quaternion, Euler Angle |
| *v0.2.2 Endless Levels* | State Machine, Board Game, procedural generation, determinism, difficulty curves |
| 2. Goal Fly-in & Board Polish | Bezier, Curve, Clipping, Stencil, Computer Animation (Rive), State Machine (Rive) |
| 3. Boosters | Intersection, Bounding Volume, State Machine |
| 4. Levels, Stars & Obstacles | Unity ScriptableObjects, Spatial Partitioning |
| 5. Play Anywhere | WebGL, OpenGL ES / Vulkan, Graphics Pipeline |
| 6. Shiny Gems | Shader, HLSL, Diffuse, Specular, Bump, Light Source |
| 7. Kingdom Map | Spline, Catmull-Rom, Parallax, Friction |
| 8. Build Your Kingdom | Joints, Computer Animation, Server Side |
| 9. Level Bot & Smart Difficulty | MCTS, Decision Tree, Fuzzy Logic, Markov System, Reinforcement Learning |

---

## 📓 Learning log

Newest first. Add a line whenever you learn something.

| Date | What I learned / built | Roadmap topics |
|---|---|---|
| 2026-12-17 | **Rive design → our own C# animation.** The free Rive plan shows a "RIVE" splash in published files, so the win celebration is now played by our code instead of Rive's runtime: same shapes (painted with SDFs), same keyframes and curves (`KeyframeTrack`, `Easing.CubicBezier`, `Easing.ElasticOut`), same star timing (frames 30, 48, 66). Learned what a timeline really is: keyframes + a curve between each pair ([RIVE.md § 9–10](docs/RIVE.md#9-the-free-plan-splash-and-why-the-game-plays-its-own-copy)) | Computer Animation, Curve, Bezier, State Machine, *extra:* Rive |
| 2026-12-17 | **Found a bug: an all-green board in the editor.** The game data was right (logged in Play mode) but the Unity 6.7 editor drew every masked gem with one texture. Fixed by packing all gems into one sprite atlas; learned to ask "is the data wrong, or only the picture?" ([notes](docs/milestones/M2-goal-flyin.md#-the-all-green-board-a-bug-you-found)) | Texture, Clipping |
| 2026-12-17 | **Milestone 2: Goal Fly-in & Board Polish (v0.3), and Gem Kingdom's first Rive animation.** Claude built it and I study it. Goal gems fly on a Bezier arc into their counters (which tick as each gem lands), "+80" score popups, a sprite mask so new gems slide in from the board edge (stencil clipping), "Only 3 moves left!" plus a heartbeat, hit-stop on huge combos, and a Rive level-complete celebration (sunburst, ribbon, 1–3 stars, `starLanded` event → star sounds) with a score count-up. Rive basics to study: artboards, timelines, interpolation, state machine layers, view models, events, and why a boolean beats a trigger for replays ([notes](docs/milestones/M2-goal-flyin.md), [Rive walkthrough](docs/RIVE.md)) | Bezier, Curve, Clipping, Stencil, Computer Animation, State Machine, *extra:* Rive, hit-stop |
| 2026-12-16 | **Endless Levels (v0.2.2).** Seeded level generator with Easy/Medium/Hard/Super Hard on a sawtooth curve, a greedy bot + Level Lab that measured and tuned difficulty (first guess: Easy levels won 12% of the time!), level intro popup, +5 moves second chance, win streak, saved progress. Added 5 game-dev agent skills. Started learning Rive ([notes](docs/milestones/v0.2.2-endless-levels.md), [big picture](docs/BIG-PICTURE.md), [Rive guide](docs/RIVE.md)) | State Machine, Board Game, MCTS (groundwork), *extra:* procedural generation, determinism, difficulty curves, simulation |
| 2026-12-15 | **Design upgrade (v0.2.1).** Title screen with the logo, a 9-sliced UI skin, springy buttons, pop-in end screen, sound toggle that is remembered ([guide](docs/GUIDE.md)) | Parallax, Force (springs), Curve, Texture, Computer Animation, State Machine |
| 2026-12-15 | **Milestone 1: Gem Juice.** Real gravity and bounce, shattering shards, screen shake, combo callouts, generated sounds, 4/5-line bonus ([notes](docs/milestones/M1-gem-juice.md)) | Force, Acceleration, Linear Velocity, Restitution, Dynamics, Angular Velocity, Quaternion, Euler Angle, Orientation, Computer Animation, Curve |
| 2026-12-14 | Set up the Gem Kingdom v0.1 prototype and started this tracker | Unity, C#, Client Side |
