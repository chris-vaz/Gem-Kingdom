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

## ✅ Side release: Endless Levels (v0.2.2) - **Done**

> 🎮 **Why it's fun:** unlimited levels on a fair, measured difficulty curve, a clear goal before every level, and a second chance when you're *this* close. Requested by the owner (requirements 1 and 3 below), so it was built before Milestone 2.

- [x] Seeded random generator, so every level is identical every time without being stored (`SeededRandom`)
- [x] Level generator: any level from its number, in Easy / Medium / Hard / Super Hard tiers on a sawtooth curve (`LevelGenerator`)
- [x] Board simulator + greedy bot that measures each level's win rate (`BoardSimulator`, `LevelBot`)
- [x] Level Lab editor tools: measure, sweep 200 levels, check determinism (`Editor/LevelLab.cs`)
- [x] Level intro popup with goals, moves and a HARD / SUPER HARD badge (`LevelIntro` state)
- [x] Second chance: +5 moves once per attempt; honest near-miss text
- [x] Win streak, and saved progress (current level) between sessions (`PlayerProgress`)
- [x] Five game-dev agent skills added to `.claude/skills/` (puzzle, procedural-gen, level-design, game-feel, game-ui-ux)

🎓 **Roadmap topics:** State Machine, Board Game, *extra:* procedural generation, determinism, difficulty curves, simulation

🏁 **Done when:** the Level Lab shows every tier on target and the levels are deterministic. ✅ (Easy 94%, Medium 72%, Hard 36%, Super Hard 22%)

📝 **What changed and why:** [docs/milestones/v0.2.2-endless-levels.md](docs/milestones/v0.2.2-endless-levels.md) · the full plan: [docs/BIG-PICTURE.md](docs/BIG-PICTURE.md)

---

## ✅ Milestone 2: Goal Fly-in & Board Polish (v0.3) - **Done**

> 🎮 **Why it's fun:** Watching gems fly into the goal counter makes progress feel real, and "only 2 left!" creates near-miss tension.

- [x] Matched goal gems fly along a curved arc into the goal counter (`GoalFlyer`, `Bezier`)
- [x] The goal counter pulses and ticks down as each gem arrives (shows remaining + in flight)
- [x] Floating score popups where matches happen (`FloatingScore`)
- [x] Sprite mask, so new gems slide in from the board's top edge instead of appearing above it (`BoardManager.CreateGemMask`)
- [x] "Last moves!" warning when 3 moves are left, plus a heartbeat on the moves counter (`MovesWarning`)
- [x] Level intro banner showing the goals before play starts *(done early, in v0.2.2)*
- [x] Level-complete celebration: stars burst in one by one, reward count-up. **The first Rive design**, played by our own C# copy so there is no Rive splash (`Rive/win_stars.rml` → `WinCelebration`, `KeyframeTrack`; walkthrough in [docs/RIVE.md](docs/RIVE.md))
- [x] Tiny hit-stop (≈0.05 s freeze) on "Amazing!" and "Spectacular!" combos (`HitStop`, game-feel skill)

🎓 **Roadmap topics:** Bezier, Curve, Clipping, Stencil, Computer Animation (Rive design, keyframe tracks), State Machine (Rive)

🏁 **Done when:** you always know how close you are to winning just by glancing at the screen. *(Your call: play a few levels and say whether it passes.)*

⚠️ **Notes for later:**
- The star rule is provisional (moves left: 25% = 3 stars, 10% = 2, otherwise 1; a second chance caps it at 1). Milestone 4 replaces it with bot-measured score targets.
- The celebration first played a published Rive file, which shows Rive's free-plan splash. It now plays our own C# copy of the design instead, so there is no splash and no paid plan is needed (requirement 8).

📝 **What changed and why:** [docs/milestones/M2-goal-flyin.md](docs/milestones/M2-goal-flyin.md) · **Rive from zero:** [docs/RIVE.md](docs/RIVE.md)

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

- [ ] Generator settings (tightness, difficulty pattern, obstacle rules) stored in a ScriptableObject, so they can be tuned in the Inspector *(was: one asset per level, which generated levels made unnecessary)*
- [ ] 1–3 star rating per level, based on score *(a simple moves-left rule and the star celebration arrived in M2; this replaces the rule)*
- [ ] Obstacles: 🧊 **Ice** (match on top to break it), 🪨 **Stone** (break it with adjacent matches), ⛓️ **Chains** (locked gem), placed by the generator and measured by the bot
- [ ] Non-rectangular board shapes (holes in the grid)
- [ ] New goal types: break all ice, collect specific gems, reach a score
- [x] Levels with a deliberate difficulty curve (easy → hard → breather → hard) *(done early in v0.2.2: endless generated levels, measured by a bot)*
- [ ] Progress saved between sessions *(level and win streak done in v0.2.2; stars still to do, probably in a save file)*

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

- [x] Auto-play bot that plays a level many times and reports its win rate *(done early in v0.2.2: a greedy `LevelBot`)*
- [x] Tune all levels using bot data (target win rates per level) *(v0.2.2: target win rate per tier, Level Lab sweep)*
- [ ] Upgrade the bot to look ahead (MCTS), so it plays more like a skilled human
- [ ] Smarter hints that favour moves that help the level goals
- [ ] Gentle "fairness" spawning that helps quietly when the player is stuck
- [ ] Gem spawn probabilities that react to recent spawns
- [ ] *(Stretch)* Train a reinforcement learning agent with Unity ML-Agents

🎓 **Roadmap topics:** MCTS, Decision Tree, Fuzzy Logic, Markov System, Reinforcement Learning, Decision Tree Learning

🏁 **Done when:** every level has a measured difficulty, and the curve feels smooth.

---

## ⬜ Milestone 10: Ready to Sell (v1.1)

> 🎮 **Why it's fun:** the last 10% that separates a good prototype from a game in the store: a smooth first five minutes, settings, haptics, music, and animation everywhere it matters.

- [ ] First-time experience: a hands-on tutorial in the first 3 levels ("swap these two gems")
- [ ] Settings screen: sound, music, vibration, **reduce screen shake** and **reduce flashing / hit-stop** (accessibility, from the game-feel skill)
- [ ] Haptics on phones for matches and boosters
- [ ] Music that gets more intense in the last 5 moves
- [ ] Rive polish: animated title logo, a reacting mascot, animated booster icons and badges (designed in Rive, played by our own code like the win celebration)
- [ ] Analytics: where do players quit? (plus a privacy policy)
- [ ] Decide the business model (one-time purchase, optional rewarded ads, cosmetics) following the "engaging, not manipulative" rules in [docs/BIG-PICTURE.md](docs/BIG-PICTURE.md#3-engaging-vs-manipulative-where-the-line-is)
- [ ] Store page: icon, screenshots, a short video of a big cascade

🎓 **Roadmap topics:** Computer Animation (Rive), Client Side, Server Side (analytics)

🏁 **Done when:** a stranger installs it from a store page and plays 10 levels without asking you anything.

---

## 🧑‍💻 Personal development requirements

*Your own goals and requirements go here.*

| # | Requirement | Linked milestone | Status |
|---|---|---|:---:|
| 1 | **Endless levels**, auto-generated in easy, medium and hard, like big match-3 games (no file per level) | v0.2.2, M4, M9 | ✅ v0.2.2 |
| 2 | **More fluid animation and playability**, using **Rive** for designed animations | M2, M6, M10 | 🟡 M2: goal fly-in, hit-stop, first Rive design (win celebration) |
| 3 | **More "addictive" session flow**: popups that set goals, celebrate and offer second chances (engaging, not manipulative) | v0.2.2, M2, M8, M10 | 🟡 intro, second chance, streak, star celebration |
| 4 | **Commercial-quality UI/UX**, good enough to sell | M5, M6, M10 | ⬜ |
| 5 | **Use the game-dev agent skills** ([awesome-gamedev-agent-skills](https://github.com/gamedev-skills/awesome-gamedev-agent-skills)) wherever they help | all | 🟡 5 installed; game-feel used for M2 hit-stop |
| 6 | **Beginner-friendly explanations** of every change, including Rive (owner is new to game dev and to Rive) | all | 🟡 ongoing ([RIVE.md](docs/RIVE.md) walkthrough) |
| 7 | **Use Rive effectively across the game** (celebrations, then more animation around the whole game) for a **commercial look on par with top match-3 games**, in Gem Kingdom's own style (no copying another game's art) | M2, M6, M7, M10 | 🟡 M2: win celebration |
| 8 | **No paid Rive plan and no Rive branding in the game**: design animations in Rive, then play them with our own code (no Rive runtime or `.riv` files shipped) | M2, M6, M10 | 🟡 M2: win celebration ported to C# (`WinCelebration`) |

---

## 🔁 How we work (step by step)

1. **Pick** the next unchecked task in the current milestone.
2. **Learn:** go over the roadmap topic behind it (what it is, why it matters) before writing code.
3. **Build:** write the code yourself with guidance (🛠️), or have Claude write it and then study it (📖).
4. **Test** it in Play mode and on the phone aspect ratio.
5. **Track:** tick the task here, update [LEARNING.md](LEARNING.md), and add a learning log entry.
6. **Commit** and push.
7. **Finish a milestone:** write its notes in [docs/milestones/](docs/milestones/) (what changed, why, concepts, exercises), update the beginner's guide [docs/GUIDE.md](docs/GUIDE.md) so it still matches the game, add a [CHANGELOG.md](CHANGELOG.md) entry, tag the release (e.g. `v0.2`), and capture new screenshots.
