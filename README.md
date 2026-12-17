<div align="center">

<img src="Branding/logo.png" alt="Gem Kingdom logo" width="460">

### Match Gems. Build Your Kingdom.

A match-3 puzzle game made with Unity 6. It's a side project for learning game development.

![Unity](https://img.shields.io/badge/Unity-6000.7.0f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-.NET-512BD4?logo=csharp&logoColor=white)
![Render Pipeline](https://img.shields.io/badge/URP-2D-blue)
![Status](https://img.shields.io/badge/status-prototype%20v0.3-orange)
![License](https://img.shields.io/badge/license-Apache%202.0-blue)

<img src="Screenshots/pc-title.png" alt="Gem Kingdom title screen" width="720">

</div>

---

## ✨ Features (v0.3)

- **Goal gems fly into their counters** along curved arcs, and each counter ticks down and bounces as they land
- **Level-complete celebration designed in [Rive](docs/RIVE.md)** and played by our own C# timeline code (no Rive splash): a spinning sunburst, a springy ribbon and **1–3 stars** that slam into place, with the score counting up
- **"+80" score popups** where you match, **"Only 3 moves left!"** warning with a heartbeat on the moves counter
- **Hit-stop**: a split-second freeze on "Amazing!" and "Spectacular!" combos
- New gems **slide in from behind the board's edge** (a sprite mask)


- **Endless levels**: every level is generated from its number (no level files), in **Easy, Medium, Hard and Super Hard** on a sawtooth difficulty curve
- **Difficulty measured by a bot**: an auto-play bot plays every level 100 times, and the tiers are tuned to target win rates (**Gem Kingdom → Level Lab** in the editor)
- **Level intro popup** with the goals, the moves and a **HARD LEVEL / SUPER HARD** warning badge
- **Second chance**: +5 moves when you run out, once per attempt; **win streaks**; your **progress is saved**

- **Title screen** with the logo, spinning light rays, drifting gems and a bouncy **Play** button
- **Polished UI skin**: framed panels, a ribbon, glossy buttons that squash and wobble when you press them, and a pop-in end-of-level window
- **Sound on/off button** that is remembered the next time you play
- **8×8 board** with 5 gem types: Ruby, Sapphire, Emerald, Topaz and Amethyst
- **Swap & match**: click two neighbouring gems or drag one onto another
- **Cascades**: falling gems can set off chain reactions, and each chain step multiplies the score
- **Moves, score & goals**: collect a set number of specific gems before you run out of moves
- **Win and lose screens**, plus bonus points for leftover moves
- **Smart board**: shuffles itself when no moves are left, and shows a hint after 5 seconds without a move
- **Responsive layout** that fits both landscape PC screens and portrait phone screens
- **Juicy game feel**: real gravity with bouncy landings, gems that shatter into spinning shards, screen shake on combos, and "Good!" / "Great!" / "Amazing!" / "Spectacular!" callouts
- **Bonus points** for lines of 4 and 5
- **Sound effects** generated in code: chimes rise in pitch with every cascade step
- **Almost everything is made in code**: every gem sprite and every sound is generated at runtime; only the UI skin and logo are images

## 📸 Screenshots

| Playing on PC | Combos & shattering gems |
|:---:|:---:|
| <img src="Screenshots/pc-start.png" width="400"> | <img src="Screenshots/pc-combo.png" width="400"> |
| **Level complete (star celebration)** | **Phone: title & playing** |
| <img src="docs/images/m2/game-win-celebration.png" width="220"> | <img src="Screenshots/phone-title.png" width="180"> <img src="Screenshots/phone-playing.png" width="180"> |
| **Goal gems flying to their counter** | **"Only 3 moves left!"** |
| <img src="docs/images/m2/game-goal-flyers.png" width="220"> | <img src="docs/images/m2/game-moves-warning.png" width="220"> |

---

## 🚀 Getting Started

### Requirements

- [Unity Hub](https://unity.com/download)
- **Unity 6000.7.0f1** (Unity Hub will offer to install it when you open the project)
- Visual Studio or JetBrains Rider, for editing scripts (optional)

### Open and play

1. Clone the repo:
   ```bash
   git clone https://github.com/chris-vaz/Gem-Kingdom.git
   ```
2. In **Unity Hub**, click **Add → Add project from disk** and choose the `Gem-Kingdom` folder.
3. Open the project. The first import takes a minute or two because Unity rebuilds the `Library/` folder.
4. The **Game** scene opens automatically. If it doesn't, open `Assets/Scenes/Game.unity` or use the menu **Gem Kingdom → Open Game Scene**.
5. Press **▶ Play**.

> **Tip:** In the **Game** tab, use the aspect dropdown ("Free Aspect") to try phone resolutions such as 1080×1920. The layout adapts.

### Controls

| Action | Input |
|---|---|
| Swap gems | Click a gem, then click a neighbour, **or** drag a gem towards a neighbour |
| Invalid swap | Gems bounce back and no move is used |
| Hint | Wait 5 seconds and two gems will wobble |
| Start playing | **Play** on the title screen |
| Back to the title screen | **Home** button (bottom bar) |
| Sound on / off | **Speaker** button (bottom bar or title screen) |
| Restart level | **Restart** button (bottom bar) |

---

## 🗂️ Project Structure

```
Branding/                       logo (logo.png 2000×1200 transparent, logo.svg editable source)
docs/GUIDE.md                   📘 beginner's guide: how the whole game works, concept by concept
docs/BIG-PICTURE.md             🧭 how match-3 games keep players, where Gem Kingdom is, and the plan
docs/RIVE.md                    🎞️ Rive from zero: how the win celebration was designed, and copied into C#
docs/images/                    pictures used by the docs
docs/milestones/                what changed in each milestone and why (beginner-friendly notes)
Screenshots/                    images used in this README
.claude/skills/                 game-dev agent skills Claude Code uses on this project
Rive/                           the Rive design: win_stars.rml (the celebration as text), rive.yaml, fonts/
                                (Rive/build/ is generated and not in git)
Assets/
├── Scenes/Game.unity           the only scene: camera, Global Light 2D, GameManager, Board, GameUI
├── Settings/                   URP settings (UniversalRP.asset + Renderer2D.asset)
├── Resources/Fonts/            Lilita One, the logo font used by the UI
├── Resources/UI/               UI skin: 9-sliced panels and buttons, ribbon, icons, logo, sparkles
├── Editor/GemKingdomSetup.cs   editor helper (menu "Gem Kingdom"), not part of the game build
├── Editor/LevelLab.cs          editor menu "Gem Kingdom → Level Lab": bot sweeps and difficulty reports
└── Scripts/
    ├── Core/
    │   ├── GameManager.cs      the referee: menu, level, moves, score, goals, stars, win/lose
    │   ├── GameSettings.cs     player settings saved between sessions (sound on/off)
    │   ├── PlayerProgress.cs   saved progress: current level and win streak
    │   ├── GameInfo.cs         the version number shown on the title screen
    │   └── CameraFitter.cs     fits the board on any screen size and draws the background
    ├── Board/
    │   ├── BoardManager.cs     the board: build, swap, clear, gravity, refill, shuffle, hints
    │   ├── MatchFinder.cs      pure logic: "where are the 3-in-a-rows, and how long are they?"
    │   ├── BoardLayout.cs      starting boards with no matches and at least one move
    │   └── MatchClearInfo.cs   the "news report" sent out when gems are cleared
    ├── Feel/
    │   ├── GemShard.cs         flying, spinning shards when a gem shatters
    │   ├── CameraShake.cs      trauma-based screen shake on combos
    │   ├── HitStop.cs          a tiny freeze on huge combos (the only script that changes Time.timeScale)
    │   └── GameFeelBootstrap.cs adds the sound, shake and hit-stop systems at startup
    ├── Audio/
    │   ├── SoundSynth.cs       makes every sound effect with maths (no audio files)
    │   └── SoundManager.cs     plays sounds when board and game events happen
    ├── Tiles/
    │   ├── GemType.cs          the gem types and their colours
    │   ├── Gem.cs              one gem's visuals and animations (slide, fall + bounce, select, pop)
    │   └── GemSpriteFactory.cs draws the gem shapes in code
    ├── Input/InputHandler.cs   mouse/touch → "swap these two cells"
    ├── Levels/
    │   ├── LevelConfig.cs      level data: number, difficulty, moves, colours, goals
    │   ├── LevelDifficulty.cs  Easy / Medium / Hard / Super Hard, and the badge text
    │   ├── LevelGenerator.cs   builds any level from its number (the sawtooth curve)
    │   ├── SeededRandom.cs     random numbers that repeat for the same seed
    │   ├── BoardSimulator.cs   the board's rules without graphics, for the bot
    │   └── LevelBot.cs         plays levels automatically to measure their difficulty
    └── UI/
        ├── TitleScreen.cs      the landing page: logo, rays, drifting gems, Play button
        ├── GameUI.cs           HUD (moves, goals, score, difficulty badge), bottom buttons, intro and win/lose popups
        ├── UiKit.cs            the UI "toolbox": colours, font, panels, labels, buttons
        ├── UiSpring.cs         springy scale animation (Hooke's law)
        ├── ButtonJuice.cs      squash on press, wobble on release, click sound
        ├── UiPopIn.cs          pop-in animation for windows
        ├── Easing.cs           easing curves (smoothstep, ease-out-back, cubic-bezier, elastic...)
        ├── Bezier.cs           the Bezier curve formula used by flying gems
        ├── GoalFlyer.cs        a goal gem flying on a curve into its counter
        ├── FloatingScore.cs    "+80" popups where matches happen
        ├── MovesWarning.cs     the "Only 3 moves left!" ribbon
        ├── WinCelebration.cs   the win celebration (designed in Rive): builds and plays it
        ├── KeyframeTrack.cs    a tiny timeline: keyframes with hold, linear, cubic and elastic curves
        ├── CelebrationArt.cs   paints the celebration's stars, ribbon and sunburst with SDFs
        └── ComboCallout.cs     the bouncy "Great!" words
```

## 🧠 How It Works

### How the scripts talk to each other

```
 TitleScreen ──"Play"──▶ GameManager.Play() ──uses──▶ LevelGenerator ──▶ LevelConfig

 InputHandler ──"swap A and B"──▶ BoardManager ──uses──▶ MatchFinder (pure logic)
                                     │        │
                                     │        └─ events (SwapStarted, MatchesCleared...) ──▶ SoundManager,
                                     │                                                       CameraShake, GameUI
                                     │ UseMove / CollectGem / AddScore / OnBoardSettled
                                     ▼
                                 GameManager ──"Changed" / "StateChanged" events──▶ GameUI, TitleScreen, SoundManager
```

Each script has one job, so when something breaks you know which file to look in.

### The game loop (`BoardManager.SwapRoutine`)

```
Player swaps two gems
  → no match?  swap them back (no move used)
  → match!     use 1 move
       repeat:
         remove matched gems (count them for goals, add score × cascade number)
         gems above fall down, new gems drop in from the top
         check again: did falling gems make new matches? (a "cascade")
       until no matches
  → no possible moves left? shuffle the board
  → tell GameManager the board settled → it checks win/lose
```

**Data vs visuals.** The `Gem[,] grid` array in `BoardManager` is the source of truth. `MatchFinder` only ever looks at a plain `GemType[,]` array. The GameObjects on screen just *animate* towards where the data says they are, so matching and gravity work even while animations are still playing.

**Coroutines** (`IEnumerator` + `yield return`) let one method run over several frames, for example "swap, *wait until the animation finishes*, then check for matches". Search the code for `yield return` to see them.

---

## 🎛️ Tweaking Without Code

Select an object in the **Hierarchy** and edit it in the **Inspector**:

| Object | What you can change |
|---|---|
| **GameManager** | `Low Moves Warning` (when "Only N moves left!" appears), `Bonus Points Per Move Left`, `Extra Moves On Continue`, `Continues Per Level`, `Debug Start Level` (jump to any level for testing; 0 = normal) |
| **Board** | Board width/height, gem size, cell colours, animation speeds, hint delay, gravity and bounciness, points per gem and 4/5-line bonuses |
| **Main Camera** | Padding around the board, background colours, screen shake intensity (0 = off) |
| **SoundManager** | Volume (mute with the in-game speaker button) |
| **HitStop** | How long "Amazing!" and "Spectacular!" freeze the board, and how frozen (`Frozen Speed`) |

> ⚠️ Changes made **while in Play mode are lost** when you stop. Edit when not playing.

If the scene ever gets messed up, use **Gem Kingdom → Rebuild Game Scene** to recreate it from scratch.

---

## 🗺️ Roadmap

The full plan, with tasks, design goals and what each milestone teaches, is in [**ROADMAP.md**](ROADMAP.md).

| Milestone | Version | Focus | Status |
|---|:---:|---|:---:|
| 0. Playable Prototype | v0.1 | Board, matching, cascades, goals, 3 levels | ✅ |
| 1. Gem Juice | v0.2 | Gravity, bounce, shatter effects, combos, sound | ✅ |
| *Endless Levels (side release)* | v0.2.2 | Generated levels in 4 difficulty tiers, bot-measured; intro popup, second chance, streaks | ✅ |
| 2. Goal Fly-in & Board Polish | v0.3 | Gems fly to goals, score popups, board mask, hit-stop, star celebration (designed in Rive) | ✅ |
| 3. Boosters | v0.4 | Rockets, bombs, rainbow gems, booster combos | ⬜ |
| 4. Levels, Stars & Obstacles | v0.5 | 3-star ratings, ice/stone/chains, board shapes, saving stars | ⬜ |
| 5. Play Anywhere | v0.6 | WebGL + Android builds | ⬜ |
| 6. Shiny Gems | v0.7 | Real art, gem shader, 2D lighting, title screen | ⬜ |
| 7. Kingdom Map | v0.8 | Scrolling level map with themed areas | ⬜ |
| 8. Build Your Kingdom | v0.9 | Spend stars to restore your castle, daily rewards | ⬜ |
| 9. Level Bot & Smart Difficulty | v1.0 | Smarter bot (MCTS), smart hints, fair spawning (basic bot done in v0.2.2) | ⬜ |
| 10. Ready to Sell | v1.1 | Tutorial, settings, haptics, music, Rive polish, store page | ⬜ |

## 📘 New to Game Development?

Read [**docs/GUIDE.md**](docs/GUIDE.md). It explains how Gem Kingdom works from the ground up: Unity basics, the game loop, how gems fall and bounce, how sounds are made from maths, how the UI is built, and every script, in plain language.

For the bigger picture (how match-3 games keep players coming back, and the plan for Gem Kingdom), read [**docs/BIG-PICTURE.md**](docs/BIG-PICTURE.md). For animations, [**docs/RIVE.md**](docs/RIVE.md) explains Rive from zero using the win celebration we built.

## 🎓 Learning Roadmap

This project is also how I'm learning game development. [**LEARNING.md**](LEARNING.md) tracks my progress on the [roadmap.sh Game Developer roadmap](https://roadmap.sh/game-developer), linking each topic to the place in Gem Kingdom where it's used or could be practised, and includes a learning log.

## 📝 Practice Exercises

Each milestone's notes in [docs/milestones/](docs/milestones/) end with hands-on exercises tied to the [learning roadmap](LEARNING.md). Start with [Milestone 1's exercises](docs/milestones/M1-gem-juice.md) (spinning pops, bouncy shards, a landing sound...), then [Endless Levels' exercises](docs/milestones/v0.2.2-endless-levels.md) (your own difficulty curve, a smarter bot...) and [Milestone 2's](docs/milestones/M2-goal-flyin.md) (Bezier curves, clipping, and changing the Rive celebration in the Rive Editor).

Some general warm-ups, roughly from easiest to hardest:

1. Make Easy levels even easier: lower `Tightness` for Easy in `LevelGenerator`, then check it with **Level Lab → Sweep Levels**.
2. Jump to level 40 with **GameManager → Debug Start Level** and try to beat a Super Hard level.
3. Change a gem colour in `GemType.cs` → `GetColor`.
4. Make the board 9×9 (Inspector on **Board**). Does everything still work?
5. Turn the Gem into a **Prefab** with a real sprite instead of the code-drawn one.

---

## 📄 License

This project is licensed under the [Apache License 2.0](LICENSE).

The logo uses the [Lilita One](https://fonts.google.com/specimen/Lilita+One) font by Juan Montoreano, licensed under the [SIL Open Font License](Branding/LilitaOne-OFL.txt).
