# 🗺️ Gem Kingdom Development Roadmap

The plan for growing Gem Kingdom from the v0.1 prototype into a polished match-3 game you can't put down, built step by step, one milestone at a time.

Every milestone does two jobs:
1. 🎮 **Makes the game more fun and engaging** for players.
2. 🎓 **Teaches game-dev topics** from the [learning roadmap](LEARNING.md).

---

## 💎 What makes a match-3 game addictive (design pillars)

Every feature should strengthen at least one of these:

| Pillar | What it means | Where we build it |
|---|---|---|
| **Juice** | Every action feels amazing: bounces, particles, sounds, screen shake | M1, M2, M6 |
| **Surprise rewards** | Cascades and booster combos sometimes clear huge areas: a lucky jackpot feeling | M1, M3 |
| **Clear short goals** | Always know what to do next: "collect 12 more rubies" | M2, M4 |
| **"Just one more"** | Near-misses ("only 2 left!"), quick retries, short levels | M2, M4 |
| **Mastery** | Smart players get rewarded: booster combos, 3-star scores | M3, M4 |
| **Progression** | A visible journey and something to build: map, kingdom, unlocks | M7, M8 |
| **Fair difficulty** | Hard but never cheap: tuned difficulty curve, no impossible boards | M4, M9 |

---

## ✅ Milestone 0: Playable Prototype (v0.1) - **Done**

8×8 board, 5 gems, swapping, matching, cascades, moves, score, goals, 3 levels, win/lose screens, hints, auto-shuffle.

---

## ✅ Milestone 1: Gem Juice (v0.2) - **Done**

> 🎮 **Why it's fun:** Game feel is the #1 reason people keep playing a match-3. The same mechanics feel twice as good with great feedback.

- [x] Real gravity: gems accelerate as they fall (`velocity += gravity * dt`)
- [x] Landing bounce: gems bounce a little when they land
- [x] Gems shatter into spinning shards when matched
- [x] Screen shake on big cascades (gets stronger with each cascade step)
- [x] Combo callouts: "Good!", "Great!", "Amazing!", "Spectacular!" as cascades grow
- [x] Sound effects: swap, invalid swap, match, cascade (pitch rises with each step), win, lose
- [x] Bonus points for matches of 4+

🎓 **Roadmap topics:** Force, Acceleration, Restitution, Angular Velocity, Quaternion, Euler Angle, Computer Animation

🏁 **Done when:** a 3-cascade combo *feels* exciting without any UI changes.

📝 **What changed and why:** [docs/milestones/M1-gem-juice.md](docs/milestones/M1-gem-juice.md)

---

## ⬜ Milestone 2: Goal Fly-in & Board Polish (v0.3)

> 🎮 **Why it's fun:** Watching gems fly into the goal counter makes progress feel real, and "only 2 left!" creates near-miss tension.

- [ ] Matched goal gems fly along a curved arc into the goal counter
- [ ] The goal counter pulses and ticks down as each gem arrives
- [ ] Floating score popups where matches happen
- [ ] Sprite mask, so new gems slide in from the board's top edge instead of appearing above it
- [ ] "Last moves!" warning when 3 moves are left
- [ ] Level intro banner showing the goals before play starts

🎓 **Roadmap topics:** Bezier, Curve, Clipping, Stencil

🏁 **Done when:** you always know how close you are to winning just by glancing at the screen.

---

## ⬜ Milestone 3: Boosters (v0.4)

> 🎮 **Why it's fun:** Boosters are the heart of modern match-3 games. Planning a combo and then watching it explode is the most satisfying moment in the genre.

- [ ] `MatchFinder` reports match **shape and length**, not just cells
- [ ] 🚀 **Rocket** (match 4 in a line): clears a row or column
- [ ] 💣 **Bomb** (L or T shape): clears a 3×3 area
- [ ] 🌈 **Rainbow gem** (match 5 in a line): clears every gem of one colour
- [ ] Booster + booster combos: rocket+rocket = cross, bomb+bomb = 5×5, rainbow+anything = massive
- [ ] End-of-level bonus: leftover moves turn into rockets that fire automatically (a celebration)
- [ ] Board flow refactored into explicit states (Idle → Swapping → Resolving → Refilling → Settled)

🎓 **Roadmap topics:** Intersection, Bounding Volume, State Machine, Board Game

🏁 **Done when:** you catch yourself setting up booster combos on purpose.

---

## ⬜ Milestone 4: Levels, Stars & Obstacles (v0.5)

> 🎮 **Why it's fun:** New challenges keep the game fresh, and stars give good players a reason to replay.

- [ ] Level data stored as ScriptableObjects (one asset per level)
- [ ] 1–3 star rating per level, based on score
- [ ] Obstacles: 🧊 **Ice** (match on top to break it), 🪨 **Stone** (break it with adjacent matches), ⛓️ **Chains** (locked gem)
- [ ] Non-rectangular board shapes (holes in the grid)
- [ ] New goal types: break all ice, collect specific gems, reach a score
- [ ] 20 levels with a deliberate difficulty curve (easy → hard → breather → hard)
- [ ] Progress saved between sessions (unlocked levels and stars)

🎓 **Roadmap topics:** Unity (ScriptableObjects, serialization), Spatial Partitioning (board masks), Game design: difficulty curves

🏁 **Done when:** a friend plays all 20 levels and asks for more.

---

## ⬜ Milestone 5: Play Anywhere (v0.6)

> 🎮 **Why it's fun:** Real players give the best feedback. Get the game onto phones and into browsers early so friends can playtest it.

- [ ] WebGL build, playable in a browser (itch.io or GitHub Pages)
- [ ] Android build (APK) tested on a real phone
- [ ] Touch controls polished for small screens; safe areas for notches
- [ ] Holds 60 FPS on a mid-range phone (Profiler check)
- [ ] App icon and splash screen using the [logo](Branding/logo.png)

🎓 **Roadmap topics:** WebGL, OpenGL ES / Vulkan, Graphics Pipeline (profiling)

🏁 **Done when:** you can send someone a link and they're playing within 10 seconds.

---

## ⬜ Milestone 6: Shiny Gems (v0.7)

> 🎮 **Why it's fun:** Beautiful, sparkly gems are half of the genre's appeal. Players love collecting things that look precious.

- [ ] Gem prefabs with real sprite art (keep shapes distinct for colour-blind players)
- [ ] Custom gem shader: shimmer and sparkle sweeps
- [ ] Normal maps, so gems catch the URP 2D lights
- [ ] Point lights glowing under boosters
- [ ] Particle polish: sparkles, glow trails, a confetti win screen
- [x] Title screen with the logo and a "Play" button (done early, in the v0.2.1 design upgrade)

🎓 **Roadmap topics:** Shader, HLSL, Texture, Diffuse, Specular, Bump, Light Source, Point light, Tone Reproduction

🏁 **Done when:** a screenshot of the game looks like something from an app store.

---

## ⬜ Milestone 7: Kingdom Map (v0.8)

> 🎮 **Why it's fun:** A winding map shows how far you've come and teases what's next. It's the most powerful "just one more level" hook.

- [ ] Scrollable level map with a smooth path through each level node
- [ ] Swipe to scroll, with momentum and friction
- [ ] Parallax background layers (clouds, mountains, castle)
- [ ] Stars earned shown on each level node
- [ ] A new area unlocks every 10 levels, each with its own theme

🎓 **Roadmap topics:** Spline, Catmull-Rom, Parallax, Friction, Linear Velocity

🏁 **Done when:** scrolling the map is fun on its own.

---

## ⬜ Milestone 8: Build Your Kingdom (v0.9)

> 🎮 **Why it's fun:** This is the "Build Your Kingdom" in the tagline. Spending stars on something permanent gives every level a purpose beyond the level itself.

- [ ] Kingdom screen: a castle area to restore and decorate
- [ ] Spend stars to complete building tasks (fix the fountain, build the tower)
- [ ] Each completed area unlocks the next chapter of levels
- [ ] Daily reward chest and daily login streak
- [ ] Small animated touches (swinging signs, waving flags)

🎓 **Roadmap topics:** Joints, Computer Animation, Server Side (optional cloud save)

🏁 **Done when:** you want to beat levels just to see the next castle upgrade.

---

## ⬜ Milestone 9: Level Bot & Smart Difficulty (v1.0)

> 🎮 **Why it's fun:** The best match-3 games feel fair because studios test every level with bots. This keeps players in the "hard but beatable" sweet spot.

- [ ] Auto-play bot that plays a level many times and reports its win rate
- [ ] Tune all levels using bot data (target win rates per level)
- [ ] Smarter hints that favour moves that help the level goals
- [ ] Gentle "fairness" spawning that helps quietly when the player is stuck
- [ ] Gem spawn probabilities that react to recent spawns
- [ ] *(Stretch)* Train a reinforcement learning agent with Unity ML-Agents

🎓 **Roadmap topics:** MCTS, Decision Tree, Fuzzy Logic, Markov System, Reinforcement Learning, Decision Tree Learning

🏁 **Done when:** every level has a measured difficulty, and the curve feels smooth.

---

## 🧑‍💻 Personal development requirements

*Your own goals and requirements go here.*

| # | Requirement | Linked milestone | Status |
|---|---|---|:---:|
| | *(none yet)* | | |

---

## 🔁 How we work (step by step)

1. **Pick** the next unchecked task in the current milestone.
2. **Learn:** go over the roadmap topic behind it (what it is, why it matters) before writing code.
3. **Build:** write the code yourself with guidance (🛠️), or have Claude write it and then study it (📖).
4. **Test** it in Play mode and on the phone aspect ratio.
5. **Track:** tick the task here, update [LEARNING.md](LEARNING.md), and add a learning log entry.
6. **Commit** and push.
7. **Finish a milestone:** write its notes in [docs/milestones/](docs/milestones/) (what changed, why, concepts, exercises), update the beginner's guide [docs/GUIDE.md](docs/GUIDE.md) so it still matches the game, add a [CHANGELOG.md](CHANGELOG.md) entry, tag the release (e.g. `v0.2`), and capture new screenshots.
