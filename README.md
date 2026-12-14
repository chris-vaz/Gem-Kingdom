<div align="center">

<img src="Branding/logo.png" alt="Gem Kingdom logo" width="460">

### Match Gems. Build Your Kingdom.

A match-3 puzzle game made with Unity 6. It's a side project for learning game development.

![Unity](https://img.shields.io/badge/Unity-6000.7.0f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-.NET-512BD4?logo=csharp&logoColor=white)
![Render Pipeline](https://img.shields.io/badge/URP-2D-blue)
![Status](https://img.shields.io/badge/status-prototype%20v0.1-orange)
![License](https://img.shields.io/badge/license-Apache%202.0-blue)

<img src="Screenshots/pc-start.png" alt="Gem Kingdom gameplay on PC" width="720">

</div>

---

## ✨ Features (v0.1, the playable prototype)

- **8×8 board** with 5 gem types: Ruby, Sapphire, Emerald, Topaz and Amethyst
- **Swap & match**: click two neighbouring gems or drag one onto another
- **Cascades**: falling gems can set off chain reactions, and each chain step multiplies the score
- **Moves, score & goals**: collect a set number of specific gems before you run out of moves
- **3 handcrafted levels** with win and lose screens, plus bonus points for leftover moves
- **Smart board**: shuffles itself when no moves are left, and shows a hint after 5 seconds without a move
- **Responsive layout** that fits both landscape PC screens and portrait phone screens
- **No art files needed yet**: every gem sprite is drawn in code

## 📸 Screenshots

| PC | Phone | Level complete |
|:---:|:---:|:---:|
| <img src="Screenshots/pc-start.png" width="320"> | <img src="Screenshots/phone-playing.png" width="160"> | <img src="Screenshots/pc-level-complete.png" width="320"> |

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
| Restart level | **Restart** button |

---

## 🗂️ Project Structure

```
Branding/                       logo (logo.png 2000×1200 transparent, logo.svg editable source)
Screenshots/                    images used in this README
Assets/
├── Scenes/Game.unity           the only scene: camera, Global Light 2D, GameManager, Board, GameUI
├── Settings/                   URP settings (UniversalRP.asset + Renderer2D.asset)
├── Editor/GemKingdomSetup.cs   editor helper (menu "Gem Kingdom"), not part of the game build
└── Scripts/
    ├── Core/
    │   ├── GameManager.cs      the referee: level, moves, score, goals, win/lose
    │   └── CameraFitter.cs     fits the board on any screen size and draws the background
    ├── Board/
    │   ├── BoardManager.cs     the board: build, swap, clear, gravity, refill, shuffle, hints
    │   └── MatchFinder.cs      pure logic: "where are the 3-in-a-rows?"
    ├── Tiles/
    │   ├── GemType.cs          the gem types and their colours
    │   ├── Gem.cs              one gem's visuals and animations (move, select, pop)
    │   └── GemSpriteFactory.cs draws the gem shapes in code
    ├── Input/InputHandler.cs   mouse/touch → "swap these two cells"
    ├── Levels/LevelConfig.cs   level data: moves and goals ("collect 20 Ruby")
    └── UI/GameUI.cs            top bar, restart button, win/lose popup
```

## 🧠 How It Works

### How the scripts talk to each other

```
 InputHandler ──"swap A and B"──▶ BoardManager ──uses──▶ MatchFinder (pure logic)
                                     │
                                     │ UseMove / CollectGem / AddScore / OnBoardSettled
                                     ▼
                                 GameManager ──"Changed" event──▶ GameUI (redraws)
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
| **GameManager** | `Levels` (add levels, change moves and goals), `Bonus Points Per Move Left` |
| **Board** | Board width/height, gem size, cell colours, animation speeds, hint delay, points per gem |
| **Main Camera** | Padding around the board, background colours |

> ⚠️ Changes made **while in Play mode are lost** when you stop. Edit when not playing.

If the scene ever gets messed up, use **Gem Kingdom → Rebuild Game Scene** to recreate it from scratch.

---

## 🗺️ Roadmap

The full plan, with tasks, design goals and what each milestone teaches, is in [**ROADMAP.md**](ROADMAP.md).

| Milestone | Version | Focus | Status |
|---|:---:|---|:---:|
| 0. Playable Prototype | v0.1 | Board, matching, cascades, goals, 3 levels | ✅ |
| 1. Gem Juice | v0.2 | Gravity, bounce, shatter effects, combos, sound | ⬜ |
| 2. Goal Fly-in & Board Polish | v0.3 | Gems fly to goals, score popups, board mask | ⬜ |
| 3. Boosters | v0.4 | Rockets, bombs, rainbow gems, booster combos | ⬜ |
| 4. Levels, Stars & Obstacles | v0.5 | 20 levels, 3-star ratings, ice/stone/chains, saving | ⬜ |
| 5. Play Anywhere | v0.6 | WebGL + Android builds | ⬜ |
| 6. Shiny Gems | v0.7 | Real art, gem shader, 2D lighting, title screen | ⬜ |
| 7. Kingdom Map | v0.8 | Scrolling level map with themed areas | ⬜ |
| 8. Build Your Kingdom | v0.9 | Spend stars to restore your castle, daily rewards | ⬜ |
| 9. Level Bot & Smart Difficulty | v1.0 | AI playtesting, fair difficulty tuning | ⬜ |

## 🎓 Learning Roadmap

This project is also how I'm learning game development. [**LEARNING.md**](LEARNING.md) tracks my progress on the [roadmap.sh Game Developer roadmap](https://roadmap.sh/game-developer), linking each topic to the place in Gem Kingdom where it's used or could be practised, and includes a learning log.

## 📝 Practice Exercises

These are learning exercises, roughly from easiest to hardest:

1. Make Level 1 easier: 30 moves instead of 25 (Inspector only).
2. Add a Level 4 in the Inspector with your own goals.
3. Change a gem colour in `GemType.cs` → `GetColor`.
4. Make the board 9×9 (Inspector on **Board**). Does everything still work?
5. Give bonus points for matches of 4+ (hint: `ResolveMatchesRoutine` in `BoardManager`).
6. Add a sound when gems pop (`AudioSource.PlayOneShot` in `Gem.Pop`).
7. Turn the Gem into a **Prefab** with a real sprite instead of the code-drawn one.
8. **Boosters:** when a match of 4 happens, spawn a "rocket" that clears a row.
   Start by teaching `MatchFinder` to report the *length* of each match, not just the cells.

---

## 📄 License

This project is licensed under the [Apache License 2.0](LICENSE).

The logo uses the [Lilita One](https://fonts.google.com/specimen/Lilita+One) font by Juan Montoreano, licensed under the [SIL Open Font License](Branding/LilitaOne-OFL.txt).
