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
| Game Mathematics | 17 | 10 | 0 | 0 |
| Game Physics | 11 | 2 | 0 | 0 |
| Collision Detection | 19 | 3 | 0 | 0 |
| Game Engine & Languages | 9 | 2 | 0 | 0 |
| Computer Graphics | 35 | 7 | 0 | 0 |
| Graphics API | 9 | 1 | 0 | 0 |
| Game AI | 16 | 2 | 0 | 0 |
| Advanced Rendering | 9 | 0 | 0 | 0 |
| **Total** | **125** | **27** | **0** | **0** |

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
| Orientation | ⬜ | **Practise:** make gems spin as they pop |
| Quaternion | ⬜ | **Practise:** use `Quaternion.Euler` / `Quaternion.Slerp` for that spin |
| Euler Angle | ⬜ | Compare Euler angles vs quaternions while building the spin |

### Curves

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Curve | 📖 | Easing curves for gem movement: `t*t` makes falling gems speed up (`Gem.UpdateMovement`) |
| Hermite | 📖 | The swap animation's smoothstep `t*t*(3-2t)` **is** a cubic Hermite curve |
| Bezier | ⬜ | **Practise:** matched gems fly to the goal counter along a Bezier arc |
| Spline | ⬜ | **Practise:** a path linking level nodes on a kingdom map |
| Catmull-Rom | ⬜ | **Practise:** make that map path pass smoothly through each level node |

## 3. Game Physics

The board uses "fake" grid physics. Make it more physical to learn these topics.

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Linear Velocity | 📖 | Falling gems move at a set speed between cells |
| Acceleration | 📖 | The `t*t` fall curve imitates gravity |
| Force | ⬜ | **Practise:** real gravity: `velocity += gravity * dt; position += velocity * dt` |
| Restitution | ⬜ | **Practise:** gems bounce a little when they land (bounciness factor) |
| Friction | ⬜ | **Practise:** a swipeable level map that slides and slows down |
| Angular Velocity | ⬜ | **Practise:** shards spin when a gem shatters |
| Center of Mass | 🧪 | Physics sandbox with `Rigidbody2D` |
| Moment of Inertia | 🧪 | Physics sandbox |
| Joints | 🧪 | `HingeJoint2D`: a swinging castle sign, maybe on the kingdom screen |
| Buoyancy | 🧪 | A water level with floating objects |
| Dynamics | ⬜ | Rigid-body motion overall: covered by the items above |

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
| Texture | 📖 | Gems and the background are `Texture2D` objects created in code |
| Computer Animation | 📖 | Squash on landing, pop, wobble hints, selection pulse (`Gem.cs`) |
| Visual Perception | 📖 | Every gem has a different shape **and** colour (colour-blind friendly) |
| Shader | ⬜ | **Practise:** move the SDF gem drawing into a Shader Graph / HLSL shader |
| Graphics Pipeline | ⬜ | Learn how URP's 2D Renderer draws a frame (Frame Debugger window) |
| Tone Reproduction | ⬜ | The URP Volume profile has Tonemapping: experiment with it |
| Mapping | ⬜ | Umbrella for the texture-mapping rows below |
| Diffuse, Specular | ⬜ | **Practise:** URP 2D lights on gems (there's already a Global Light 2D) |
| Bump | ⬜ | **Practise:** normal maps on gem sprites so they catch the light |
| Parallax | ⬜ | **Practise:** parallax scrolling layers on the kingdom background |
| Horizon, Reflection | 🧪 | 3D topics |
| Rendering Equation | 🧪 | Theory: read about it alongside PBR |
| Ray Tracing | 🧪 | Write a tiny CPU ray tracer ("Ray Tracing in One Weekend") |

### Lighting & Shadow

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Light Source | 📖 | Global Light 2D in the scene |
| Point, Spot, Directional | ⬜ | **Practise:** a point `Light2D` glow under booster gems |
| Shadow Map / 2D shadows | ⬜ | **Practise:** `ShadowCaster2D` on castle props |
| Stencil Shadow | ⬜ | Stencil buffers: see Sprite Mask below |
| Cube, Cascaded, Infinite, 2D shadow types | 🧪 | 3D topics |

### Visibility & Occlusion

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Clipping | ⬜ | **Practise:** a `SpriteMask` so new gems appear from the board's top edge instead of floating above it |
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
| State Machine | 📖 | `GameManager.GameState` (Playing / Won / Lost) is a simple finite-state machine. **Practise:** turn the board's swap → resolve → refill flow into explicit states |
| Decision Tree | ⬜ | **Practise:** a smarter hint: prefer moves that help the level goals |
| Behavior Tree | 🧪 | Fits enemies or NPCs better; maybe kingdom villagers later |
| Fuzzy Logic | ⬜ | **Practise:** a "fairness" helper that quietly adjusts gem spawns when a player is stuck |
| Markov System | ⬜ | **Practise:** gem spawn probabilities that depend on the previous gem |
| Goal Oriented Behavior | 🧪 | NPC planning |

### Board Game AI

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Board Game | 📖 | Match-3 **is** a board game: `MatchFinder.TryFindPossibleMove` searches every swap |
| Minimax | 🧪 | Two-player only: try tic-tac-toe |
| AB Pruning | 🧪 | Comes with minimax |
| MCTS | ⬜ | **Practise:** an auto-play bot that plays each level 1,000 times to measure difficulty (real match-3 studios do this) |

### Learning

| Topic | Status | In Gem Kingdom |
|---|:---:|---|
| Reinforcement Learning | ⬜ | **Practise:** train a bot with Unity ML-Agents to play levels |
| Decision Learning, Decision Tree Learning | ⬜ | Predict level difficulty from bot playtest data |
| Naive Bayes, Deep Learning, Neural Networks | 🧪 | Advanced: come back later |

## 8. Advanced Rendering 🧪

Physically-Based Rendering (microsurface scattering, translucency, conservation of energy, metallicity) and real-time ray tracing (DirectX RT, Vulkan RT, OptiX) are 3D topics. Learn them after Gem Kingdom, or in a 3D side project.

## 9. Server Side ⬜

The roadmap stops at this branch, but it fits the "Kingdom" part of the game: leaderboards, cloud saves and daily events (for example with Unity Gaming Services).

---

## 🧭 Suggested order

Each milestone is a real Gem Kingdom feature that teaches several roadmap topics at once:

1. **Gem juice:** real gravity with a bounce, and spinning shards on pop → Force, Restitution, Angular Velocity, Quaternion
2. **Goal fly-in:** matched gems arc into the goal counter → Bezier curves
3. **Board mask:** new gems slide in from the board's top edge → Clipping, stencil
4. **Boosters:** rockets and bombs from 4- and 5-matches → Intersection, Bounding Volume, State Machine
5. **Shiny gems:** a gem shader with 2D lights and normal maps → Shader, HLSL, Diffuse, Specular, Bump
6. **Play anywhere:** WebGL and Android builds → Graphics APIs
7. **Kingdom map:** a scrolling level map with a smooth path → Spline, Catmull-Rom, Parallax, Friction
8. **Level bot:** an AI that plays levels to tune difficulty → MCTS, Decision Trees, Reinforcement Learning

---

## 📓 Learning log

Newest first. Add a line whenever you learn something.

| Date | What I learned / built | Roadmap topics |
|---|---|---|
| 2026-12-14 | Set up the Gem Kingdom v0.1 prototype and started this tracker | Unity, C#, Client Side |
