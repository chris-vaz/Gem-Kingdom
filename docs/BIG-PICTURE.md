# 🧭 The Big Picture: from a fun prototype to a game people can't put down

This document is the map. [GUIDE.md](GUIDE.md) explains how each part of the code works; this one explains **how a commercial match-3 game is put together**, **what makes players stay**, **where Gem Kingdom is today**, and **what to build next and why**. It's written for a beginner, so every idea is explained before it's used.

**Contents**

1. [The three loops of a match-3 game](#1-the-three-loops-of-a-match-3-game)
2. [Why people keep playing (the psychology)](#2-why-people-keep-playing-the-psychology)
3. [Engaging vs manipulative: where the line is](#3-engaging-vs-manipulative-where-the-line-is)
4. [Where Gem Kingdom is today](#4-where-gem-kingdom-is-today)
5. [The improvement plan](#5-the-improvement-plan)
6. [The agent skills: what they are and how we use them](#6-the-agent-skills-what-they-are-and-how-we-use-them)
7. [Rive: where it fits](#7-rive-where-it-fits)
8. [Your learning path](#8-your-learning-path)

---

## 1. The three loops of a match-3 game

Every successful match-3 is built from three loops, each on a different time scale. A game that only has the first one is a toy; all three together make a game people return to for months.

```
┌─────────────────────────────────────────────────────────────────────────┐
│ META LOOP (days, weeks)                                                 │
│   progress on a map, build/restore your kingdom, daily rewards, events  │
│  ┌───────────────────────────────────────────────────────────────────┐  │
│  │ SESSION LOOP (2-3 minutes per level)                              │  │
│  │   intro popup → play → win / near-miss → reward → next level      │  │
│  │  ┌─────────────────────────────────────────────────────────────┐  │  │
│  │  │ CORE LOOP (1-2 seconds)                                     │  │  │
│  │  │   look → swap → match → cascade → juice (sound, shake, pop) │  │  │
│  │  └─────────────────────────────────────────────────────────────┘  │  │
│  └───────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────┘
```

| Loop | Question it answers | Gem Kingdom today |
|---|---|---|
| **Core** | "Does one move feel good?" | ✅ Strong: gravity, bounce, shards, shake, rising chimes (Milestone 1) |
| **Session** | "Do I want to finish this level, and then play another?" | 🟡 Getting there: goals, intro popup, second chance, streaks, endless levels (v0.2.2). Missing: boosters, stars, obstacles |
| **Meta** | "Why come back tomorrow?" | ⬜ Not yet: no map, no kingdom, no daily reward (Milestones 7 and 8) |

**The lesson:** polish the inner loop first (done), then deepen the session loop (next), then build the meta loop. A beautiful kingdom map can't save a level that feels dull to play.

---

## 2. Why people keep playing (the psychology)

These are the forces that make match-3 games hard to put down, and where each one lives in Gem Kingdom.

| Force | What it means | In Gem Kingdom |
|---|---|---|
| **Clear, short goals** | You always know what to do next, and it's achievable in minutes | Goal counters, the level intro popup |
| **Variable rewards** | Most moves are ordinary, but sometimes a cascade clears half the board. Unpredictable rewards are far more exciting than predictable ones | Cascades, combo callouts; boosters will amplify this a lot (Milestone 3) |
| **Near miss** | Losing by 2 gems feels like "I almost had it", which makes you try again | Honest "So close! Only 4 left!" text, the +5 moves second chance |
| **Mastery** | Getting better and noticing it: setting up combos on purpose, earning 3 stars | Booster combos (M3), stars (M4) |
| **Progression** | A visible journey: level 57 of a long winding path, a castle being rebuilt | Saved level number now; map and kingdom later (M7, M8) |
| **Streaks** | Something to protect ("my 6-win streak!") | Win streak counter (v0.2.2); streak rewards later |
| **Pacing** | Hard levels followed by easy breathers, so tension and relief alternate | The sawtooth difficulty curve (v0.2.2) |
| **Juice** | Every action gives satisfying feedback | Milestone 1, and more to come (goal fly-in, celebrations) |
| **Short sessions** | A level fits in a bus ride, so "one more" is always affordable | Levels of about 20–25 moves |

Notice that **most of these are about respect for the player's time and intelligence**: clear goals, fair difficulty, real mastery. That's also what makes a game *good*, not just sticky.

---

## 3. Engaging vs manipulative: where the line is

You asked for popups and features that keep players from leaving. That's a normal goal for any game, but there's a line worth knowing about **before** you sell anything, for three reasons: players notice and leave bad reviews, app stores have rules, and it's simply the kind of game you'd want to make.

| ✅ Engaging (do this) | ⚠️ Manipulative (avoid) |
|---|---|
| A popup that shows a **new goal**, a **reward** or **progress** | Popups that block play to push a purchase or an ad |
| "So close! Only 3 left" **when it's true** | Fake near-misses, rigged boards that make you *almost* win to sell boosters |
| A second chance, free or for coins **earned by playing** | Second chances that only real money can buy, priced to exploit frustration |
| A daily reward that's a nice bonus | Streaks that punish you harshly for missing a day ("you lost everything!") |
| Difficulty measured by a bot to be **fair** | Difficulty secretly raised to push payments |
| Clear prices, real money shown as real money | Confusing currencies designed to hide what things cost |

Rules worth knowing when you get to selling (Milestone 5 and later):

- **Apple and Google** require games with random paid rewards ("loot boxes") to show the odds before purchase. Some countries, such as Belgium, restrict them further.
- If children might play, there are extra rules about ads and data (for example COPPA in the US and GDPR-K in Europe).
- You'll need a **privacy policy** as soon as you add ads, analytics or accounts.

**Gem Kingdom's rule of thumb:** every popup should either *help the player* (a goal, a reward, a hint) or *celebrate the player*. If a popup exists only to stop someone leaving, it's probably the wrong popup.

---

## 4. Where Gem Kingdom is today

Scored against the [design pillars in ROADMAP.md](../ROADMAP.md#-what-makes-a-match-3-game-addictive-design-pillars):

| Pillar | Score | Why |
|---|:---:|---|
| Juice | ⭐⭐⭐⭐ | Gravity, bounce, shards, shake, rising chimes, springy UI. Missing: goal fly-in, score popups, a big win celebration |
| Surprise rewards | ⭐⭐ | Cascades only. **Boosters are the biggest missing piece** |
| Clear short goals | ⭐⭐⭐⭐ | Goal counters, intro popup. Missing: gems flying into the counter |
| "Just one more" | ⭐⭐⭐ | Second chance, streaks, quick restart, endless levels |
| Mastery | ⭐ | No boosters or stars yet, so skill isn't rewarded much beyond score |
| Progression | ⭐⭐ | Saved level number. No map or kingdom yet |
| Fair difficulty | ⭐⭐⭐⭐ | Bot-measured tiers, sawtooth curve, never stuck (auto-shuffle) |

**Biggest gaps, in order of impact:** boosters (M3) → stars and obstacles (M4) → celebration and fly-in animations (M2) → a level map (M7).

---

## 5. The improvement plan

This is the existing [ROADMAP.md](../ROADMAP.md) with your new requirements folded in. The order matters: each step makes the next one more valuable.

### ✅ Done in v0.3: Milestone 2, "Goal Fly-in & Board Polish" (+ celebrations)
*Makes every match visibly move you towards the goal.*
- Matched goal gems **fly along a curve** into the goal counter, which pulses as each arrives
- **Floating score numbers** where matches happen
- A **sprite mask** so new gems slide in from the board's top edge
- "**Only 3 moves left!**" warning, with a heartbeat on the moves counter
- A **level-complete celebration**: stars burst in, a reward count-up. *Built in Rive* (section 7, and [RIVE.md](RIVE.md))
- Small **hit-stop** (a 0.05 s freeze) on huge combos, from the game-feel skill, to make them land harder

### Next up: Milestone 3, "Boosters": the heart of the genre
Rockets (match 4), bombs (L/T shapes), rainbow gems (match 5), and booster + booster combos. This is where *surprise rewards* and *mastery* come from. The puzzle skill's advice applies directly: decide the special piece **before** clearing, from the match shape and the swapped cell.

### Milestone 4, "Levels, Stars & Obstacles"
1–3 stars per level, ice, stone and chains, non-rectangular boards. The generator from v0.2.2 grows to place obstacles, and the bot measures them, so new mechanics stay fair. The level-design skill's "**teach, then test**" rule decides when each obstacle first appears: alone on an easy level, then mixed in later.

### Milestone 5, "Play Anywhere": real players
Android and WebGL builds, safe areas for phone notches, touch polish, 60 FPS. **Watch 3–5 people play without helping them.** That's the most valuable test there is; it tells you how the bot's win rates map to humans.

### Milestones 6–8: shine, map, kingdom
Shiny gem art and shaders, a scrolling level map, the kingdom to rebuild with stars, and a daily reward. This is the **meta loop**.

### Milestone 9: smart difficulty
Partly done already (the bot and tuning). Still to do: smarter hints, quiet "fairness" help when a player is stuck, and an MCTS bot.

### Later: commercial polish (before selling)
- **First-time experience:** a short, hands-on tutorial ("swap these two gems") in the first 3 levels
- **Settings screen:** sound, music, vibration, reduce screen shake (the game-feel skill says to ship this for accessibility)
- **Haptics** on phones for matches and boosters
- **Music** that gets more intense in the last 5 moves
- **Analytics** (where do players quit?) and a **privacy policy**
- **Monetization**, if you want it: the gentlest models are a one-time purchase, optional rewarded ads ("watch an ad for +5 moves"), or cosmetic purchases. Decide this late; the game has to be fun first.
- Store page: icon, screenshots, a short video of a big cascade

---

## 6. The agent skills: what they are and how we use them

**What a skill is:** a folder with a `SKILL.md` file of expert instructions. When you ask Claude for something that matches a skill (say, "make the levels harder"), Claude loads that skill and follows its checklists, numbers and warnings, a bit like a senior game developer looking over its shoulder.

The [awesome-gamedev-agent-skills](https://github.com/gamedev-skills/awesome-gamedev-agent-skills) repo has 82 skills for 12 engines. Five fit Gem Kingdom and are now in [.claude/skills/](../.claude/skills/README.md), so every future session can use them:

| Skill | What it taught us | Where it shows up |
|---|---|---|
| **puzzle** | "Write a solver early; it validates levels, measures difficulty and powers hints." "Order levels by measured difficulty." Board as plain data, view animates events | `LevelBot`, `BoardSimulator`, `BoardLayout`, the Level Lab |
| **procedural-gen** | "Own the randomness": one seeded generator per system; a PRNG whose sequence you control (SplitMix64); validate every result; sweep many seeds and report numbers | `SeededRandom`, `LevelGenerator`, the determinism check |
| **level-design** | Sawtooth pacing with a rest after each spike; teach a mechanic before testing it | `LevelGenerator.DifficultyFor`, the easy first levels |
| **game-feel** | Feedback tiers (small/medium/large), trauma shake, hit-stop, overshoot easing, accessibility toggles | Already matched by Milestone 1; hit-stop and a "reduce shake" setting are on the plan |
| **game-ui-ux** | Drive the HUD from events, screens as a stack, safe areas, colour is never the only signal | The intro popup listens to `StateChanged`; badges use text *and* colour |

**How to use them yourself:** just ask normally, e.g. *"Use the game-feel skill to add hit-stop on Spectacular combos"*, or *"Check the level curve with the level-design skill"*. Claude will load the right one.

Some skills in that repo are worth adding later: `save-systems` (Milestone 4's save file), `unity-build-pipeline` and `performance-optimization` (Milestone 5), `audio-design` (music), `shader-programming` (Milestone 6). None of them covers Rive or monetization.

---

## 7. Rive: where it fits

**Rive** is a tool for making smooth, interactive vector animations (an *editor* where you draw and animate) plus a small *runtime* that plays them inside Unity. Its superpower is the **state machine**: an animation that reacts to the game (idle → pressed → celebrate) without you writing animation code.

**Where Rive is great in Gem Kingdom:**
- The **level-complete celebration** (stars bursting in one by one, a ribbon unrolling): ✅ designed in v0.3
- **Animated buttons** and the logo on the title screen
- A **mascot** character that reacts (cheers on big combos, looks worried at 3 moves left)
- **Booster icons** and **badges** that feel alive
- The **level map**'s animated nodes (Milestone 7)

**Where it isn't the right tool:** the 64 gems on the board. Their falling, bouncing and shattering are driven by game physics in code (Milestone 1), which is more flexible and much cheaper than 64 separate Rive animations.

**How we use it (no paid plan):** on Rive's free plan, a published Rive file shows a "RIVE" splash when it plays. So we use Rive to **design** and test animations, then play them with **our own C# code** (the win celebration's copy is `WinCelebration`). No Rive file or runtime ships with the game, so there is no splash. The cost: each design is copied into code by hand, which suits a handful of polished moments, not hundreds.

Rive is new to you as well, so it has its own beginner's guide: **[RIVE.md](RIVE.md)**. It explains every part of the celebration we designed, how it was copied into C#, and exercises to try in the Rive Editor.

---

## 8. Your learning path

Here's a suggested order that keeps you building, not just reading:

1. **Understand what exists.** Read GUIDE.md chapters 5, 6, 12 and 22. Then do v0.2.2 [exercises](milestones/v0.2.2-endless-levels.md) 1 and 2 (no new code, just experiments).
2. **Change something small.** M1 exercises 1–4 and v0.2.2 exercise 3. This is where 📖 becomes 🛠️.
3. **Learn Rive basics** in parallel ([RIVE.md](RIVE.md), then its exercises in the Rive Editor): it's a different, visual skill, a nice break from code.
4. **Study Milestone 2** (done in v0.3): Bezier curves for the fly-in, clipping with a mask, and the celebration (designed in Rive, played by keyframe tracks in C#). Its [exercises](milestones/M2-goal-flyin.md) turn them into 🛠️.
5. **Build boosters (Milestone 3).** This is the biggest jump in fun, and it teaches state machines and intersection tests properly.
6. **Get it on a phone (Milestone 5)** and watch real people play.

Each step is tracked in [LEARNING.md](../LEARNING.md). Mark a topic 🛠️ when you've changed the code yourself, and ✅ when you can explain it without looking.
