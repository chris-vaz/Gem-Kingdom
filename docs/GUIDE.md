# 📘 How Gem Kingdom Works: a Beginner's Guide

This guide explains Gem Kingdom from the ground up. It assumes you are new to game development. Each idea is explained in plain words, then shown in the real code, so you can open the file and see it for yourself.

**How to read it**

- **Part 1** covers game-development basics that apply to every game.
- **Part 2** walks through Gem Kingdom one system at a time, in the order things happen when you play.
- **Part 3** is for looking things up: one frame traced step by step, where to look when something breaks, a list of every script, and a glossary.

Take it one chapter at a time. After each chapter, open the file it mentions and find the code it talks about. You learn far more from reading the real thing than from any explanation.

> 💡 Boxes like this one are **"try it"** ideas: small, safe changes that show you a concept in action. Edit values when you are *not* in Play mode, or Unity throws the changes away when you stop.

---

## Contents

**Part 1: Game development basics**
1. [What a game really is: the game loop](#1-what-a-game-really-is-the-game-loop)
2. [Unity in ten minutes](#2-unity-in-ten-minutes)
3. [Coordinates: four kinds of "where"](#3-coordinates-four-kinds-of-where)
4. [The C# you'll see in this project](#4-the-c-youll-see-in-this-project)

**Part 2: How Gem Kingdom works**

5. [The big picture](#5-the-big-picture)
6. [Data vs visuals: the most important idea](#6-data-vs-visuals-the-most-important-idea)
7. [Building the board](#7-building-the-board)
8. [Input: from your finger to a swap](#8-input-from-your-finger-to-a-swap)
9. [The swap and the cascade loop](#9-the-swap-and-the-cascade-loop)
10. [Finding matches](#10-finding-matches)
11. [Gravity, bouncing and refilling](#11-gravity-bouncing-and-refilling)
12. [Score, goals, winning and losing](#12-score-goals-winning-and-losing)
13. [Shuffles and hints](#13-shuffles-and-hints)
14. [Drawing gems without image files](#14-drawing-gems-without-image-files)
15. [Juice: shards, shake, callouts and easing](#15-juice-shards-shake-callouts-and-easing)
16. [Sound made from maths](#16-sound-made-from-maths)
17. [The camera](#17-the-camera)
18. [The UI: HUD, buttons and pop-ups](#18-the-ui-hud-buttons-and-pop-ups)
19. [The title screen](#19-the-title-screen)
20. [Saving settings](#20-saving-settings)
21. [Editor helpers and startup tricks](#21-editor-helpers-and-startup-tricks)
22. [Endless levels: the generator, the bot and the popups](#22-endless-levels-the-generator-the-bot-and-the-popups)
23. [Goal fly-in, tension and the win celebration](#23-goal-fly-in-tension-and-the-win-celebration)

**Part 3: Reference**

24. [One move, frame by frame](#24-one-move-frame-by-frame)
25. [Where to look when…](#25-where-to-look-when)
26. [Every script at a glance](#26-every-script-at-a-glance)
27. [Glossary](#27-glossary)
28. [What next?](#28-what-next)

---

# Part 1: Game development basics

## 1. What a game really is: the game loop

A film is a series of still pictures shown quickly, about 24 per second. A game works the same way, except the game has to **calculate** each picture just before showing it, because it depends on what the player is doing.

Each picture is called a **frame**. The number of frames per second is the **frame rate** (FPS). Gem Kingdom typically runs at 60 FPS or more.

Every frame, the game does the same three things, over and over, until you quit:

```
        ┌──────────────────────────────────────────────┐
        ▼                                              │
  1. READ INPUT     "Is the mouse pressed? Where?"     │
        │                                              │
  2. UPDATE         move gems, check matches,          │
                    count down timers, change score    │
        │                                              │
  3. DRAW           show everything at its new place   │
        └──────────────────────────────────────────────┘
```

This is the **game loop**. It is the heart of every game ever made, from Pong to Royal Match. Unity runs the loop for you; your job is to write what happens in step 2.

### Delta time: why the clock matters

Frames don't all take the same time. A fast PC might draw 144 frames a second, a slow phone 30. If you move a gem "0.1 units per frame", it moves almost 5× faster on the fast PC. That is a bug.

The fix: multiply movement by **delta time** (`Time.deltaTime`), the number of seconds since the last frame.

```csharp
position.y -= fallSpeed * Time.deltaTime;   // units per SECOND, not per frame
```

Now a gem falls at the same speed on every device. You'll see `Time.deltaTime` (or `dt`) all over Gem Kingdom. Whenever something moves or changes over time, look for it.

---

## 2. Unity in ten minutes

### Scenes, GameObjects and Components

- A **Scene** is one "level" or "screen" of your game, saved as a file. Gem Kingdom has one: `Assets/Scenes/Game.unity`.
- A scene contains **GameObjects**. A GameObject on its own is an empty box with a name and a position.
- You give a GameObject abilities by attaching **Components** to it. A `Camera` component makes it a camera. A `SpriteRenderer` component makes it draw a picture. Your own scripts are components too.

Think of a GameObject as a LEGO base plate and components as the bricks you click onto it.

Every GameObject always has one component you cannot remove: the **Transform**. It holds the object's **position**, **rotation** and **scale**. Transforms can be **parented**: a child moves, turns and scales along with its parent. That's how every gem moves along with the board.

### The windows you'll use

| Window | What it shows |
|---|---|
| **Hierarchy** | Every GameObject in the scene, as a tree (parents and children) |
| **Inspector** | The components of the selected GameObject, and their settings |
| **Scene** view | A free camera for looking around while you build |
| **Game** view | What the player sees |
| **Project** | All files in `Assets/` |
| **Console** | Log messages, warnings and errors (`Debug.Log` writes here) |

### MonoBehaviour: how your scripts plug into the loop

A script that can be attached to a GameObject is a class that **inherits from `MonoBehaviour`**:

```csharp
public class Gem : MonoBehaviour { ... }
```

Unity then calls special methods on it at the right moments. You never call these yourself; you just write them and Unity finds them by name. In the order they happen:

| Method | When Unity calls it | Gem Kingdom uses it for |
|---|---|---|
| `Awake()` | Once, the moment the object is created | Setting things up: `BoardManager.Awake` creates the grid array and the board background |
| `OnEnable()` | Every time the object is switched on | Subscribing to events (`SoundManager.OnEnable`) |
| `Start()` | Once, just before its first `Update` (after **every** object has run `Awake`) | `GameManager.Start` opens the title screen |
| `Update()` | **Every frame** | Animation and timers: `Gem.Update`, `TitleScreen.Update` |
| `LateUpdate()` | Every frame, after **all** `Update`s are done | The camera: `CameraFitter` and `CameraShake` move the camera only after everything else has moved |
| `OnDisable()` | When the object is switched off or destroyed | Unsubscribing from events |

**Why `Awake` and then `Start`?** In `Awake` an object should only set *itself* up. By the time any `Start` runs, every object has finished `Awake`, so it is safe to talk to other objects.

### The Inspector and `[SerializeField]`

```csharp
[SerializeField] float gravity = 110f;
```

`[SerializeField]` makes a private field show up in the Inspector, so you can tweak it without touching code. Unity saves the value in the scene file. **The number in the Inspector wins over the number in the code.** If you change `110f` in the code but the scene saved `110`, you won't see a difference until you also change it in the Inspector.

### Play mode

Pressing ▶ runs the game inside the editor. You can change Inspector values while playing to experiment, but **everything resets when you stop**. That is a safety net: you can't break your scene by experimenting.

### Prefabs and assets (and why we mostly don't use them yet)

Most Unity games build objects in the editor and save them as **prefabs** (reusable templates), with art made in other programs. Gem Kingdom builds almost everything **from code** at runtime: gems, the board, the UI, even the sounds. That makes every detail readable in a `.cs` file, which suits learning. Milestone 6 swaps some of it for real art.

---

## 3. Coordinates: four kinds of "where"

The same gem has a position in four different "spaces". Most confusing bugs in games come from mixing them up.

| Space | Unit | Example | Who uses it |
|---|---|---|---|
| **Grid space** | Cells (whole numbers) | `(3, 5)` = 4th column, 6th row | The game rules: `grid[x, y]`, `MatchFinder` |
| **World space** | Unity units (decimals) | `(-0.5, 1.5, 0)` | Where sprites are drawn; physics |
| **Screen space** | Pixels | `(812, 430)` | Mouse and touch positions |
| **UI (canvas) space** | Canvas pixels, relative to anchors | "40 px below the top centre" | The HUD, buttons and title screen |

Gem Kingdom converts between them in a few key places:

- **Grid → world:** `BoardManager.CellToWorld(x, y)` = scale by cell size, then shift so the board is centred.
- **World → grid:** `BoardManager.TryWorldToCell` is the reverse. It returns `false` if the point is outside the board.
- **Screen → world:** `InputHandler.Update` calls `cam.ScreenToWorldPoint(...)`. The camera knows how pixels map onto the world.

In grid space **y goes up**: row 0 is the bottom row. That's also why gravity means "lower y".

---

## 4. The C# you'll see in this project

You don't need to know all of C# to read Gem Kingdom. These are the pieces it uses, with where to find them.

| Idea | What it means | Example in Gem Kingdom |
|---|---|---|
| **class** | A blueprint for objects with data and behaviour | `Gem`, `BoardManager` |
| **static class** | A toolbox of functions with no object needed | `MatchFinder`, `SoundSynth`, `UiKit`, `Easing` |
| **enum** | A fixed list of named options | `GemType { None, Ruby, Sapphire, ... }`, `GameState { Menu, LevelIntro, Playing, Won, Lost }` |
| **struct** | A small "value" type, copied rather than shared | `MatchLine`, `MatchClearInfo`, `Vector2Int` |
| **property** | A field with rules about reading and writing | `public int Score { get; private set; }`: anyone can read it, only `GameManager` can change it |
| **`=>`** | A one-line method or property | `public void Play() => StartLevel(SavedLevel);` |
| **2D array** | A grid of values | `Gem[,] grid`; `grid[x, y]` |
| **`List<T>` / `HashSet<T>` / `Dictionary<K,V>`** | Collections: a growable list, a set with no duplicates, a lookup table | `List<MatchLine>`, `HashSet<Vector2Int>` of matched cells, cached sprites in `UiKit` |
| **`out` parameter** | A method that returns extra results | `TryWorldToCell(world, out Vector2Int cell)` |
| **nullable `T?`** | "a value, or nothing" | `Vector2Int? selectedCell` in `InputHandler` |
| **event** | "Tell everyone who is listening that X happened" | `BoardManager.MatchesCleared`, see below |
| **lambda** | A tiny unnamed function | `button.onClick.AddListener(() => Clicked?.Invoke());` |
| **coroutine** | A method that pauses and continues in a later frame | `IEnumerator SwapRoutine(...)` with `yield return` |
| **namespace** | A "folder" for class names | `namespace GemKingdom` at the top of each file |

### Events: the observer pattern

This one is so important it gets its own section.

`BoardManager` must not need to know about sound, screen shake or the score display. If it did, every new feature would mean editing the board. Instead, the board **announces** what happened, and anyone interested **listens**:

```csharp
// BoardManager: the announcer
public event Action<MatchClearInfo> MatchesCleared;
...
MatchesCleared?.Invoke(new MatchClearInfo(...));   // "?." = only if someone is listening

// SoundManager: a listener
void OnEnable()  { board.MatchesCleared += OnMatchesCleared; }   // start listening
void OnDisable() { board.MatchesCleared -= OnMatchesCleared; }   // stop listening
void OnMatchesCleared(MatchClearInfo info) { /* play a chime */ }
```

This is the **observer pattern**. You could add a new effect tomorrow, like confetti on big combos, without changing a single line of `BoardManager`. Always unsubscribe in `OnDisable`; otherwise a destroyed object can still get calls and cause errors.

### Coroutines: doing things over time

Normal methods run from start to finish in one frame. A **coroutine** can pause:

```csharp
IEnumerator SwapRoutine(Vector2Int a, Vector2Int b)
{
    SwapGems(a, b);                       // start the slide animation
    yield return WaitForGemsToSettle();    // ⏸ pause here, frame after frame, until gems stop
    var matches = MatchFinder.FindMatchLines(...);  // ▶ continues once they've stopped
    ...
}
```

- `yield return null` means "wait one frame".
- `yield return new WaitForSeconds(0.2f)` means "wait 0.2 seconds".
- `yield return OtherRoutine()` means "run that coroutine and wait until it finishes".

You start one with `StartCoroutine(SwapRoutine(a, b))`. Without coroutines you'd need a pile of timers and "what step am I on?" variables. Search the code for `yield return` to find them all.

---

# Part 2: How Gem Kingdom works

## 5. The big picture

### What's in the scene

Open `Game.unity` and look at the Hierarchy:

| GameObject | Components (scripts) | Job |
|---|---|---|
| **Main Camera** | `Camera`, `CameraFitter`, `CameraShake`, `AudioListener` | Frames the board on any screen; shakes on combos |
| **Global Light 2D** | `Light2D` | Lights the 2D scene (URP) |
| **GameManager** | `GameManager` | The referee: menu, moves, score, goals, win/lose |
| **Board** | `BoardManager`, `InputHandler` | The board and its gems; turns taps into swaps |
| **GameUI** | `GameUI` | Builds all the UI: HUD, buttons, level intro popup, end window, title screen |
| **SoundManager** | `SoundManager` | Makes and plays every sound |
| **HitStop** | `HitStop` | Freezes the board for a blink on huge combos (chapter 23) |

During play you'll also see objects created by code: `Gems` and a `GemMask` (under Board), `Shards`, and a `Canvas` full of UI (including the win celebration inside the end window).

### Who talks to whom

```
                   ┌──────────────── TitleScreen ── "PLAY" ──┐
                   │                                          ▼
 InputHandler ── "swap A and B" ──▶ BoardManager ◀── BuildBoard / ClearBoard ── GameManager
                                     │   │                                          ▲   │
                                     │   └── UseMove, CollectGem, AddScore,         │   │
                                     │       OnBoardSettled ─────────────────────────┘   │
                                     │                                                   │
                 events: SwapStarted, SwapRejected,                 events: Changed, StateChanged,
                 MatchesCleared, BoardShuffled                      GoalGemCollected, LowMovesReached
                                     │                                                   │
                                     ▼                                                   ▼
                     SoundManager, CameraShake, GameUI            GameUI, TitleScreen, SoundManager
```

Solid commands go **down** (the manager tells the board what to do). News goes **up and out** through events (the board tells whoever cares what happened). Each script has one job, so when something breaks you know which file to open.

### What happens when you press ▶

1. Unity creates every GameObject and runs all the `Awake`s. The board makes an empty grid and draws its frame. `GameManager` reads your saved level from `PlayerProgress` and generates it (chapter 22), so the title screen can show its number. `GameUI` builds the HUD, the buttons, the hidden popups and the title screen.
2. `GameFeelBootstrap` checks that a `SoundManager`, `CameraShake` and `HitStop` exist and adds them if they're missing (chapter 21).
3. All the `Start`s run. `GameManager.Start` calls `ShowMenu()`: the state becomes **Menu** and the `StateChanged` event fires.
4. `TitleScreen` hears `StateChanged(Menu)` and fades itself in. You see the logo.
5. You press **PLAY**. That calls `GameManager.Play()` → `StartLevel(savedLevel)`: `LevelGenerator` builds the level, moves and score reset, `board.BuildBoard(gemColors)` makes gems rain in, and the state becomes **LevelIntro**.
6. `TitleScreen` hears the state change and fades out. `SoundManager` plays a whoosh. `GameUI` shows the **level intro popup** (goals, moves, a "HARD LEVEL" badge if it's hard).
7. You press **Play!** on the popup. `GameManager.BeginPlay()` switches to **Playing**, the popup closes, and the board accepts your swaps.

---

## 6. Data vs visuals: the most important idea

There are two versions of the board:

1. **The data**: `Gem[,] grid` in `BoardManager`, an 8×8 array saying which gem is in which cell. `MatchFinder` uses an even simpler copy, a `GemType[,]` that only stores the *types* (`GetTypeGrid()` makes it).
2. **The visuals**: the gem GameObjects you see, which **animate towards** where the data says they belong.

When two gems swap, the data changes **instantly**. The pictures then take 0.15 s to slide. When gems fall, the array is updated at once and the sprites catch up with gravity.

**Why?** Rules are much easier to get right on a plain grid of numbers than on moving pictures. "Is there a match?" is a simple question about an array; it would be a nightmare to answer by looking at sprites mid-animation. The rules never have to wait for or care about animation.

This split (a **model** for the rules, a **view** for the looks) is used in nearly every game. Keep it in mind for every feature you add.

---

## 7. Building the board

📄 `BoardManager.BuildBoard`, `FillBoardRoutine`, `Board/BoardLayout.cs` (`Generate`, `WouldMakeMatch`)

A fresh board must follow two rules:

1. **No ready-made matches.** Otherwise gems would vanish before the player did anything.
2. **At least one possible move.** Otherwise the player is stuck from the start.

`BoardLayout.Generate` fills the grid left to right, bottom to top. For each cell it picks a random gem type, and if that type **would** make three in a row, it picks again:

```csharp
do { type = (GemType)randomBelow(colors); }
while (WouldMakeMatch(layout, x, y, type));
```

`colors` comes from the level: the first levels use only **4** gem types instead of 5, which makes matches and cascades much more common (an easy, exciting start). `randomBelow` is "a function that gives a random number below n". The real board passes Unity's random generator; the level bot passes its own seeded one (chapter 22). Sharing this code means the bot is tested on exactly the boards players get.

`WouldMakeMatch` only checks the two cells to the left and the two below. Because we fill in order, those are the only neighbours that exist yet. That's a nice example of using what you know to skip work.

Then it asks `MatchFinder.HasPossibleMove(layout)`. If the answer is no, it throws the layout away and tries again (up to 100 times).

Finally, `FillBoardRoutine` spawns each gem **above** the board and lets it fall into place, so the board "rains in".

> 💡 **Try it:** select **Board** in the Hierarchy and set Width to 6. Press Play. Everything still works, because no code assumes 8.

---

## 8. Input: from your finger to a swap

📄 `Input/InputHandler.cs`

Every frame, `InputHandler.Update`:

1. **Checks it may act.** `board.CanAcceptInput` is false while gems are moving, or when you're not playing. Taps during a cascade are ignored, which prevents a whole class of bugs.
2. **Reads the pointer** (`ReadPointer`). It works with mouse *and* touch via the **Input System** package.
3. **Converts screen → world** with `ScreenToWorldPoint`, then **world → grid** with `TryWorldToCell`.
4. Supports two ways to swap:
   - **Tap, tap:** the first tap selects a gem (it grows slightly); tapping a **neighbour** swaps them.
   - **Drag:** press a gem and move your finger more than `dragThreshold` (0.4 cells). It looks at whichever direction you moved most (left/right or up/down) and swaps with that neighbour.

```csharp
Vector2Int direction = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
    ? new Vector2Int((int)Mathf.Sign(delta.x), 0)   // mostly sideways
    : new Vector2Int(0, (int)Mathf.Sign(delta.y));  // mostly up/down
```

Notice that `InputHandler` doesn't know anything about matching. It just says "please swap these two cells" (`board.TrySwap`). One job per script.

---

## 9. The swap and the cascade loop

📄 `BoardManager.SwapRoutine`, `ResolveMatchesRoutine`

This is the game's main loop, written as coroutines:

```
SwapRoutine
 ├─ isBusy = true                       (blocks input)
 ├─ swap the two gems in the data, start the slide animation
 ├─ announce SwapStarted                (swish sound)
 ├─ wait until the gems stop sliding
 ├─ any match?  NO → announce SwapRejected (boop), swap back, wait, done. No move used.
 │              YES ↓
 ├─ gameManager.UseMove()
 ├─ ResolveMatchesRoutine ─┐
 │                         │  cascade = 0
 │                         │  repeat while there are matches:
 │                         │    cascade++
 │                         │    1. pop every matched gem, tell GameManager what was collected
 │                         │    2. score it, announce MatchesCleared (sound, shake, "Great!")
 │                         │    3. wait 0.2 s, then gravity + refill, wait until gems land
 │                         │    4. look for new matches made by the falling gems
 ├─ ShuffleIfStuckRoutine  (if there's no possible move left)
 ├─ isBusy = false
 └─ gameManager.OnBoardSettled()       (→ won? lost?)
```

A **cascade** is when falling gems land in a new match by themselves. Each extra round of the loop is one more cascade step. Cascades feel great because the player gets something for free, so the game rewards them: points are multiplied by the cascade number, the chime goes up in pitch, and the screen shakes.

The `isBusy` flag is a simple **lock**. While it's true, input is ignored and the hint timer stops. Without it, a player could swap gems that are in mid-air.

---

## 10. Finding matches

📄 `Board/MatchFinder.cs`

`MatchFinder` is a **pure logic** class: it takes a grid of gem types and answers questions about it. No GameObjects, no animation, no Unity magic. That makes it easy to understand and to test.

### Finding lines: `FindMatchLines`

It walks along each row, measuring **runs** of the same type:

```
Row:   🔴 🔴 🔴 🔵 🟢 🟢 🟢 🟢
       └─ run 3 ─┘ └1┘ └── run 4 ──┘
       match!          match! (a "line of 4", worth a bonus)
```

Then it does the same up each column. Each run of 3 or more becomes a `MatchLine` (type, start cell, length, horizontal or vertical).

`CellsOf(lines)` turns the lines into a `HashSet` of cells. A set stores each cell only once, so the corner of an **L** or **T** shape (part of two lines) isn't popped or counted twice.

### Is there any move at all? `TryFindPossibleMove`

It tries every possible swap with the right neighbour and the neighbour above, on the plain grid of gem types. After each swap it checks for a match with `HasMatchAt` (only looking around the two swapped cells, which is much cheaper than a full search) and swaps back. The first swap that works is the answer. It's used for the hint and to decide whether the board needs shuffling.

This is **brute force**: try everything. For 8×8 that's only about 112 swaps, which a computer does in a blink, so it's the right tool here.

---

## 11. Gravity, bouncing and refilling

### Moving gems down in the data: `CollapseAndRefill`

📄 `BoardManager.CollapseAndRefill`

For each column, it walks from the bottom up with a "write position" `writeY`, the lowest cell that still needs a gem:

```
Before      After collapse     After refill
 🟢           ·                  🆕   ← new gems spawn above
 ·            🟢                  🆕      the board and fall in
 🔵    →      🔵         →        🟢
 ·            🔴                  🔵
 🔴           🟡                  🔴
 🟡                               🟡
```

Every existing gem moves down to `writeY`, and `writeY` goes up by one. Whatever is left above `writeY` is empty, so new random gems are spawned **above** the board for those cells. You don't see them up there: a **sprite mask** hides everything outside the board, so they seem to slide in from behind its top edge (chapter 23).

### Making them fall like real objects: `Gem.UpdateFall`

📄 `Tiles/Gem.cs`, `UpdateFall`

Instead of sliding at a fixed speed, each gem has a **speed** that gravity increases every frame. This is real (simplified) physics:

```csharp
fallSpeed += gravity * dt;          // gravity is an ACCELERATION: it changes speed
position.y -= fallSpeed * dt;       // speed changes position
```

These two lines are called **Euler integration**: acceleration → velocity → position, a small step each frame. Almost every physics engine is a cleverer version of this.

When the gem reaches (or passes) its target cell:

- **Bounce (restitution):** the speed is flipped upwards and only a fraction is kept: `bounceSpeed = impactSpeed * bounciness` (0.25). A bounciness of 1 would bounce forever; 0 wouldn't bounce at all. The bounce is also capped (`maxBounceSpeed`) so gems that fall a long way don't fly off.
- **Stop:** when the bounce would be tiny, the gem just stops. Very small bounces look like jitter, not like a bounce.
- **Squash and stretch:** while falling fast, the gem stretches slightly tall and thin; on impact it squashes wide and flat, then springs back (`Gem.UpdateScale`). This is one of Disney's classic **12 principles of animation**. It makes things feel like they have weight.

> 💡 **Try it:** set **Board → Bounciness** to 0.6 and press Play. Then try 0. Feel the difference.

---

## 12. Score, goals, winning and losing

📄 `Core/GameManager.cs`, `Levels/LevelConfig.cs`, `BoardManager.ScoreFor`

### Levels

A `LevelConfig` is plain data: the level number and name, its difficulty (Easy, Medium, Hard or Super Hard), the number of moves, how many gem colours are on the board, and a list of goals like "collect 28 Ruby". Nobody types these in: `LevelGenerator.Generate(levelNumber)` builds one from the level number, so the game has as many levels as you like. Chapter 22 explains how.

### Score

```
points = (gems × 10  +  60 per line of 4  +  150 per line of 5+)  ×  cascade number
```

So the second step of a chain reaction is worth double, the third triple, and so on. When you win, each move you didn't use adds a **bonus** of 100. Rewarding leftover moves encourages efficient play.

### The state machine

`GameManager` is always in exactly one **state**:

```
          PLAY            "Play!"                goals done
 ┌──────┐ ───▶ ┌────────────┐ ───▶ ┌─────────┐ ───────────▶ ┌─────┐
 │ Menu │      │ LevelIntro │      │ Playing │              │ Won │ ── Next Level → LevelIntro
 └──────┘      └────────────┘      └─────────┘              └─────┘    Home → Menu
     ▲               ▲               │     ▲
     │               │  out of moves │     │ +5 Moves (once per attempt)
     │               │               ▼     │
     │               └── Try Again ─ ┌──────┐
     └────────────────── Home ────── │ Lost │
                                     └──────┘
```

This is a **finite-state machine**: a fixed list of states, and clear rules for moving between them. The state decides what's allowed. For example, input only works in `Playing` (so you can't swap gems while the intro popup is up), and the title screen is only visible in `Menu`. Every time the state changes, `GameManager` raises `StateChanged`, so the UI, the title screen and the sound all react without `GameManager` knowing they exist.

### When is the game won or lost?

Only when the board has **settled** (`OnBoardSettled`, called at the end of `SwapRoutine`). If we checked as soon as moves hit 0, a cascade that was still falling might have completed the goals, and you'd lose a game you actually won. Checking only when everything has stopped is fair to the player.

---

## 13. Shuffles and hints

📄 `BoardManager.ShuffleIfStuckRoutine`, `Update`, `ShowHint`

- **Shuffle:** after every move, if `MatchFinder.HasPossibleMove` says no swap could ever make a match, the board pops every gem (without shards), announces `BoardShuffled`, and deals a fresh board. The player never gets stuck.
- **Hint:** `BoardManager.Update` counts the seconds since your last action (`idleTimer`). After 5 seconds (`hintDelay`), it asks `TryFindPossibleMove` for a valid swap and makes those two gems wobble. Any tap resets the timer (`ResetIdleTimer`).

Both exist because a stuck or confused player quits. Good games quietly help.

---

## 14. Drawing gems without image files

📄 `Tiles/GemSpriteFactory.cs`

Every gem picture is **painted pixel by pixel in code** when the game starts. Here's how.

### Signed distance functions (SDFs)

For each shape there is a function that answers: *"How far is this point from the edge of the shape?"*

- negative → inside the shape
- zero → exactly on the edge
- positive → outside

```csharp
static float ShapeDistance(GemType type, Vector2 p)   // e.g. a hexagon, a star, a box...
```

A circle's SDF is just `distance from centre − radius`. The box, hexagon, star and triangle use a bit more geometry, but the idea is the same.

### Painting the pixels: `DrawGem`

For every pixel of a 128×128 block:

1. Work out the pixel's position `p` from −1 to 1.
2. Ask the SDF for the distance to the edge.
3. **Transparency (anti-aliasing):** fully opaque inside, fully transparent outside, with a **one-pixel fade** at the edge. That fade is what stops edges from looking jagged.
4. **Colour:** a gradient from dark (bottom) to light (top); a slightly darker "facet" on one half; a dark **outline** near the edge (the distance tells us how near); and a white **gloss** highlight in the top-left.

### One texture for all gems: the sprite atlas (`CreateGemAtlas`)

The five painted gems are copied **side by side into one wide texture**, with a 2-pixel empty gap around each:

```
[ Ruby ][ Sapphire ][ Emerald ][ Topaz ][ Amethyst ]   ← one Texture2D, 660 × 132 pixels
```

Each gem's `Sprite` is just **a rectangle of that texture** (`Sprite.Create(texture, rect, ...)`). A texture packed like this is called a **sprite atlas**. It's built once, the first time `GetGemSprite` is called, and kept in an array.

Why bother?

- **Speed:** the GPU can only draw sprites together ("batch" them) when they use the same texture. With an atlas, the whole board shares one texture.
- **A real bug it fixed:** in Milestone 2 the gems started using a SpriteMask (chapter 23). In the Unity 6.7 editor, masked sprites that each had their **own** texture were all drawn with the same one, so the board showed only green gems (or only stars), even though the game data was correct. With one shared texture there's nothing to mix up. The Windows build never had the problem; it was an editor rendering bug, and the atlas avoids it everywhere.
- **The gap:** gems are drawn with smooth (bilinear) filtering, which blends each pixel with its neighbours. Without the empty gap, a sliver of the next gem could bleed into the edge of this one.

When you swap in real artwork later, Unity's **Sprite Atlas** asset does this packing for you.

Each gem type has a different **shape and** colour (square Ruby, round Sapphire, diamond Emerald, star Topaz, hexagon Amethyst). Players who can't tell red from green can still tell a star from a square. That's an accessibility choice, and also good design.

The **UI** is the exception: its panels, buttons and logo are PNG images in `Assets/Resources/UI/` (chapter 18).

---

## 15. Juice: shards, shake, callouts and easing

"**Juice**" is game-design slang for the extra feedback that makes actions feel good: effects, sounds, bounces. A match-3 with no juice is a spreadsheet. Milestone 1 was all about juice; its notes ([M1-gem-juice.md](milestones/M1-gem-juice.md)) go into more depth.

### Shattering shards

📄 `Feel/GemShard.cs`

When a gem pops, `GemShard.SpawnBurst` creates 7 small triangles spread around a circle. Each gets:

- a **velocity** (outward, plus a little upward "pop"),
- an **angular velocity** (how fast it spins, in degrees per second),
- **gravity** and **drag** (air resistance that slows it down).

`GemShard.Update` moves and spins each shard with the same Euler integration as the falling gems, shrinks and fades it, and destroys it after about half a second. This is a hand-made **particle system**; Unity also has a built-in one we may use later.

### Screen shake

📄 `Feel/CameraShake.cs`

Shaking uses a value called **trauma** (0 to 1):

- A combo adds trauma (`AddTrauma`); a bigger combo adds more.
- The shake strength is **trauma²**. Squaring makes small trauma very gentle and big trauma dramatic.
- Trauma drains a little every second, so the shake fades out by itself.
- The direction comes from **Perlin noise**, a smooth kind of randomness. Plain `Random` makes the camera jitter; Perlin noise makes it wobble.

Ordinary matches don't shake at all. Shaking constantly is tiring, so it's saved for moments that deserve it.

### Combo callouts

📄 `UI/ComboCallout.cs`, `MatchClearInfo.ComboLevel`

`ComboLevel` is (cascade − 1), plus 1 for a line of 4 or 2 for a line of 5+. Level 1 shows "Good!", up to level 4 "Spectacular!". The word pops in with an overshoot, holds, then floats up and fades.

### Hit-stop and floating scores

Milestone 2 added two more: a tiny **freeze** on "Amazing!" and "Spectacular!" (`Feel/HitStop.cs`), and **"+80" score popups** where matches happen (`UI/FloatingScore.cs`). Chapter 23 explains both, including why the freeze must be measured in real time.

### Easing: why things don't move in straight lines

📄 `UI/Easing.cs`

If you move something from A to B at a constant speed, it looks robotic. Real objects speed up and slow down. An **easing curve** takes a progress value `t` from 0 to 1 and bends it:

| Curve | Formula (roughly) | Feels like | Used for |
|---|---|---|---|
| Linear | `t` | A robot | — |
| SmoothStep | `t²(3 − 2t)` | Gentle start and stop | Gem swaps, goal gems flying to their counter |
| EaseInCubic | `t³` | Slow start, then faster and faster | Things leaving: the moves warning sliding away |
| EaseInOutCubic | ease-in, then ease-out | Smooth and deliberate | — (available) |
| EaseOutCubic | `1 − (1 − t)³` | Fast start, soft landing | Fades, the win score counting up |
| EaseOutBack | goes past 1, then settles | A bounce: "boing!" | Callouts, pop-up windows, the logo, the moves warning |
| CubicBezier | a curve bent by two handles (x1, y1, x2, y2) | Any ease you can draw; the same curve as Rive, CSS and After Effects | The celebration: the stars' slam (ease-in), fades (ease-out), the ribbon's overshoot |
| ElasticOut | overshoots, then wobbles back | A spring or jelly | The celebration: stars settling after the squash, the ribbon opening |

```
 1.0 ┤            ╭──╮__        ← EaseOutBack overshoots, then settles
     │         ╭─╯              
     │      ╭─╯   ╭────────     ← SmoothStep
     │    ╭╯   ╭─╯              
 0.0 ┼───╯__╭─╯                
     0                   1  t →
```

---

## 16. Sound made from maths

📄 `Audio/SoundSynth.cs`, `Audio/SoundManager.cs`

There are no audio files in Gem Kingdom. Every sound is **calculated** when the game starts.

### What a sound is, to a computer

Sound is air vibrating. A digital sound is a long list of numbers between −1 and 1 (**samples**), describing where the speaker cone should be, 44,100 times per second (the **sample rate**).

### Making a note: `AddTone`

1. **Pick a wave shape**: a sine wave sounds pure, a triangle soft like a flute, a square buzzy and retro, and random **noise** hisses.
2. **Pick a frequency**: how many waves per second. More waves = higher pitch. 440 waves/second is the note A.
3. **Shape the volume over time** (an **envelope**): a 5 ms fade-in so it doesn't click, then a fade-out. A fast fade-out sounds like a pluck; a slow one like a bell.
4. Add each note into a buffer (several notes added together = a chord), clamp to −1..1, and turn it into an `AudioClip` with `AudioClip.Create`.

Each sound in `SoundSynth` (Swap, Invalid, Match, Combo, Win, Lose, Shuffle, Click, GoalTick, Star, Warning) is just a few `AddTone` calls with different settings.

### Playing them: `SoundManager`

`SoundManager` listens to events (observer pattern again) and plays the right clip. It keeps 8 `AudioSource`s ("voices") and uses them in turn, so several sounds can overlap.

The nicest trick: **each cascade step plays the match chime higher**, following a musical **pentatonic scale** (notes that always sound good together). Going up 12 semitones doubles the frequency, so:

```csharp
float pitch = Mathf.Pow(2f, semitones / 12f);
```

A long chain reaction plays a little rising melody. That's why big cascades feel so rewarding.

The same trick is used twice more. When goal gems land in their counter less than 0.25 s apart, each **tick** is one step higher on the scale (`OnGoalGemArrived`). And the three win **stars** play 0, +4 and +7 semitones, the three notes of a major chord (`OnStarLanded`, triggered by the Rive file's `starLanded` event).

---

## 17. The camera

📄 `Core/CameraFitter.cs`

Gem Kingdom uses an **orthographic** camera: no perspective, things don't shrink with distance. That's what you want for 2D.

An orthographic camera's `orthographicSize` is **half the height** of what it sees, in world units. `CameraFitter.LateUpdate` works out the size every frame:

1. How big is the board, plus some padding?
2. How much of the screen is free (minus space reserved for the HUD at the top and the buttons at the bottom)?
3. Choose a size big enough to fit the board's **height and** its **width** at the current screen shape (`cam.aspect` = width ÷ height).
4. Move the camera so the board sits in the middle of the free area, and stretch the gradient background to fill the view.

Because this runs every frame, the game fits a wide PC monitor and a tall phone, and adapts if you resize the window.

It runs in `LateUpdate`, and `CameraShake` runs after it (`[DefaultExecutionOrder(100)]`). The fitter first puts the camera in the right place, then the shake nudges it. If they ran the other way round, the fitter would erase the shake.

---

## 18. The UI: HUD, buttons and pop-ups

📄 `UI/GameUI.cs`, `UI/UiKit.cs`, `UI/UiSpring.cs`, `UI/ButtonJuice.cs`, `UI/UiPopIn.cs`

### How Unity UI works (UGUI)

Game objects like gems live in the **world**. UI lives on a **Canvas**, a flat layer drawn on top of the screen.

- **Screen Space - Overlay:** the canvas always covers the screen, whatever the camera does. Screen shake doesn't move the HUD.
- **RectTransform:** UI objects use this instead of a plain Transform. It has **anchors**: points on the parent (0..1) that the element sticks to. Anchor `(0.5, 1)` = top centre. An element anchored there stays at the top centre on any screen.
- **CanvasScaler:** the UI is designed for a **reference resolution** of 1080×1920, and the scaler resizes it to the real screen. `matchWidthOrHeight = 1` scales by **height**, so the HUD is always the same share of the screen.
- **Image**, **Text**, **Button**: the building blocks. `GameUI` makes all of them in code.
- **EventSystem + GraphicRaycaster:** these find which UI element is under your finger. Without them, buttons don't react. `GameUI.EnsureEventSystem` creates one if needed.
- **Draw order:** later children draw **on top**. That's why the title screen is created last.

### The UI skin and 9-slicing

The panels, ribbon, buttons and icons are PNG images in `Assets/Resources/UI/`, styled to match the logo.

Panels are **9-sliced**: the image is cut into a 3×3 grid. The four corners never stretch; the edges stretch in one direction; the middle stretches in both. One small image can then make a panel of any size, and its rounded corners and border always stay crisp.

```
┌───┬─────────┬───┐
│ ◜ │  ─────  │ ◝ │   corners: never stretched
├───┼─────────┼───┤
│ │ │ (fills) │ │ │   edges: stretched one way
├───┼─────────┼───┤
│ ◟ │  ─────  │ ◞ │   centre: stretched both ways
└───┴─────────┴───┘
```

The slice lines (the "border") are stored in each PNG's `.meta` file.

**`Resources` folder:** anything inside a folder named `Resources` can be loaded by name at runtime: `Resources.Load<Sprite>("UI/panel")`. `UiKit.Sprite(name)` does this and remembers each sprite after the first load. If a sprite is missing, it logs a warning and falls back to a plain rounded square, so the game still runs.

### UiKit: the toolbox

Building UI in code needs many lines per element. `UiKit` wraps the common patterns into one-liners:

| Helper | Makes |
|---|---|
| `UiKit.Box(...)` | An empty RectTransform at an anchor, with a size |
| `UiKit.Panel(...)` | A 9-sliced panel |
| `UiKit.Label(...)` | Text in the logo font (Lilita One), with a dark outline and drop shadow so it's readable on anything |
| `UiKit.TextButton(...)` | A green, purple or gold button with a label |
| `UiKit.IconButton(...)` | A round button with an icon (home, sound, restart) |

It also defines the **palette** (Ink, Gold, Cream, Danger). Using the same few colours everywhere makes the UI look designed rather than assembled.

### The HUD

`GameUI.BuildHud` makes three panels at the top: **Moves**, **Goals** (with a red ribbon showing the level name, and one icon + counter per goal) and **Score**. The bottom bar has **Home**, **Sound** and **Restart** buttons.

`GameUI.Refresh` runs whenever `GameManager.Changed` fires and updates the numbers. Details worth noticing:

- **Moves** turn red at 5 or fewer, to create a little tension. At 3, an "Only 3 moves left!" ribbon slides in and the counter starts beating like a heart (chapter 23).
- Each goal counter shows **remaining + gems still flying to it**, so it ticks down as each flying gem lands (chapter 23).
- A finished goal swaps its number for a green tick.
- **Rolling score:** the score counts up towards the real number instead of jumping:

  ```csharp
  displayedScore = Mathf.Lerp(displayedScore, target, 1f - Mathf.Exp(-8f * dt));
  ```

  Each frame it closes part of the gap. Using `Exp(-speed × dt)` makes it frame-rate independent (chapter 1): it rolls at the same speed at 30 or 144 FPS.

### Springs: why the buttons feel alive

📄 `UI/UiSpring.cs`

When a number changes, its panel "punches" (briefly grows and wobbles back). When you press a button, it squashes, and on release it boings. Both use a **spring**, simulated with **Hooke's law**:

```csharp
float acceleration = stiffness * (Target - scale) - damping * velocity;
velocity += acceleration * dt;
scale    += velocity * dt;
```

- The further the scale is from its `Target`, the harder the spring pulls it back (**stiffness**).
- **Damping** is friction: it slows the wobble so it settles.
- `Kick(impulse)` gives it a sudden push, the "punch".

It's the same Euler integration as the falling gems, applied to a size instead of a position. Springs are popular in game UI because they react naturally to being interrupted. Press a button twice quickly and the wobble just continues smoothly.

### Button juice

📄 `UI/ButtonJuice.cs`

`ButtonJuice` listens for pointer events from Unity's EventSystem:

- **Pointer down** → spring target 0.9 (the button squashes).
- **Pointer up** → target back to 1, plus a `Kick` for the boing.
- **Pointer exit** (finger slides off) → back to 1.

It also raises a **static** event, `ButtonJuice.Clicked`, whenever any button is clicked. `SoundManager` listens and plays a click. One listener covers every button in the game.

### The end window

When the state becomes **Won** or **Lost**, `GameUI.RefreshEndPopup` shows a darkened overlay and a window:

- **Won:** a star celebration on top, designed in Rive (a sunburst, a "LEVEL N COMPLETE!" ribbon and 1–3 stars), the score **counting up** from 0, the move bonus and your **win streak** (from 2 wins in a row), with a **Level N** button for the next level and **Home**. It opens only after every flying goal gem has landed (chapter 23).
- **Lost, first time:** "Out of Moves", how many gems are still needed, and a **+5 Moves** button (the second chance) or **Try Again**. It only says "So close!" when you really are close. If you're on a streak, it reminds you that continuing keeps it.
- **Lost, after the second chance:** "Nice try!", with **Try Again** and **Home**.

The `switch` in `RefreshEndPopup` uses a **case guard**, `case GameState.Lost when gameManager.CanContinue:`, to pick between the two "lost" windows. Chapter 22 explains why these windows matter so much for keeping players.

### The level intro popup

`BuildIntroPopup` makes the window shown in the **LevelIntro** state: the level number on a ribbon, a red **HARD LEVEL** or purple **SUPER HARD** badge on hard levels (it wobbles with a `UiSpring` kick), the goal gems popping in one after another (each has its own `UiPopIn` with a slightly bigger delay), the move count, and a **Play!** button that calls `GameManager.BeginPlay()`. The same badge, smaller, hangs under the goals in the HUD while you play (`ApplyBadge`).

The window has a `UiPopIn` component. Every time it's switched on (`OnEnable`), it starts small and transparent, then scales up with `EaseOutBack`, overshooting slightly, and fades in. It uses a **CanvasGroup**, a component that fades a whole UI branch (window, text and buttons) with a single `alpha` value.

---

## 19. The title screen

📄 `UI/TitleScreen.cs`

The title screen is the first thing a player sees, so it has to sell the game in two seconds. It's built in layers, back to front:

1. **Background gradient**, which also blocks taps from reaching the board behind it.
2. **Floating gems**: 16 gem sprites drifting upwards and spinning. When one leaves the top, it wraps around to the bottom at a random spot.
3. **Light rays**: a sunburst slowly rotating behind the logo, plus a soft glow that "breathes".
4. **The logo**: pops in with `EaseOutBack`, then bobs up and down and gently breathes (scales by ±1.5%).
5. **Tagline**, the **PLAY** button (pulsing slightly: "press me!") and the current level.
6. A **sound** button and the **version number** (`GameInfo.Version`).
7. **Sparkles**: each one twinkles on its own rhythm using `|sin(time)|³`, which stays near 0 most of the time and flashes briefly to 1.

### Parallax: faking depth

Smaller floating gems are **fainter and slower**. Your brain reads "small, faint and slow" as "far away", so a flat screen gets a sense of depth. This trick is called **parallax**. It's how old 2D games made backgrounds feel deep.

```csharp
float depth = Mathf.InverseLerp(70f, 170f, size);   // 0 = small (far), 1 = big (near)
alpha       = Mathf.Lerp(0.18f, 0.45f, depth);      // far = fainter
speed       = Mathf.Lerp(0.015f, 0.045f, depth);    // far = slower
```

### Showing and hiding

`TitleScreen` listens to `GameManager.StateChanged`: in **Menu** it fades in, in any other state it fades out (a CanvasGroup's alpha moving over 0.35 s). While invisible, its `Update` stops early and skips all the animation work. Its animations use `Time.unscaledDeltaTime`, so they'd keep running even if the game were paused with `Time.timeScale = 0`.

### A real bug, and the lesson in it

The first version of the title screen **never hid**. The cause is a Unity rule worth remembering:

> **`AddComponent` runs the new component's `Awake` and `OnEnable` immediately**, before the next line of your code.

The code added `TitleScreen`, then set its `gameManager` field on the next line. But `OnEnable`, which subscribes to `gameManager.StateChanged`, had already run while `gameManager` was still empty, so it never subscribed and never heard "Playing".

The fix (`TitleScreen.Create`): add the component to an **inactive** GameObject, fill in its fields, *then* switch the object on:

```csharp
root.gameObject.SetActive(false);                    // OnEnable can't run yet
var title = root.gameObject.AddComponent<TitleScreen>();
title.gameManager = gameManager;                     // set everything up first
...
root.gameObject.SetActive(true);                     // NOW OnEnable runs, with everything ready
```

This was found by an automatic test that played the game and took screenshots: the "playing" screenshot still showed the title. Always look at the result, not just the absence of errors.

---

## 20. Saving settings

📄 `Core/GameSettings.cs`

The sound on/off choice is remembered between sessions using **PlayerPrefs**, Unity's simple key-value storage (on Windows it lives in the registry; on phones in the app's preferences):

```csharp
public static bool SoundOn
{
    get => PlayerPrefs.GetInt("GemKingdom.SoundOn", 1) == 1;   // default: on
    set { PlayerPrefs.SetInt("GemKingdom.SoundOn", value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
}
```

PlayerPrefs only stores ints, floats and strings, so the bool is stored as 1 or 0. The `Changed` event tells both sound buttons (title screen and bottom bar) to update their icon.

### Saving progress: `PlayerProgress`

📄 `Core/PlayerProgress.cs`

Your progress is saved the same way, with just three numbers: the **level you're on**, your **win streak** and your **best streak**. `GameManager` calls `PlayerProgress.RecordWin(level)` when you win (unlocks the next level, streak + 1) and `RecordLoss()` when you leave a lost level (streak back to 0).

Why is one number enough to save your whole journey? Because levels are *generated* from their number (chapter 22), the game doesn't need to store them, only where you are. When stars and a level map arrive (Milestones 4 and 7), there'll be more to save, and a proper save file will make more sense than PlayerPrefs.

> 💡 **Try it:** in the Inspector, set **GameManager → Debug Start Level** to 40 and press Play to jump straight to the first Super Hard level. Set it back to 0 afterwards.

---

## 21. Editor helpers and startup tricks

- **`Editor/GemKingdomSetup.cs`** adds a **Gem Kingdom** menu to the Unity editor. **Rebuild Game Scene** recreates the whole scene from code and wires the references together. Scripts inside a folder named `Editor` only run in the editor and are never included in the built game.
- **`Feel/GameFeelBootstrap.cs`** uses `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]`. Unity calls this method automatically right after the scene loads. It adds a `SoundManager`, `CameraShake` and `HitStop` if the scene doesn't have them, so an older scene still gets sound, shake and hit-stop without being rebuilt.
- **`Core/GameInfo.cs`** holds the version number shown on the title screen. Update it when you release a new version.
- **`Editor/LevelLab.cs`** adds **Gem Kingdom → Level Lab**: tools that let a bot play the generated levels thousands of times and print the win rates (chapter 22).

---

## 22. Endless levels: the generator, the bot and the popups

📄 `Levels/LevelGenerator.cs`, `Levels/SeededRandom.cs`, `Levels/LevelBot.cs`, `Levels/BoardSimulator.cs`, `Editor/LevelLab.cs`

Big match-3 games have thousands of levels. Gem Kingdom now has **as many as you like**, and none of them is stored in a file. This chapter explains how, in four steps.

### Step 1: a random generator you control (`SeededRandom`)

Normal random numbers are different every time. A **seeded** generator is different: give it the same starting number (the **seed**) and it produces the same "random" sequence every time, on every computer.

```csharp
var rng = new SeededRandom(seed);
rng.Range(20, 25);   // with the same seed, ALWAYS the same answer
```

So if each level uses its own number as the seed, level 37 always comes out the same, for everyone, without being saved anywhere. That property is called **determinism**. `SeededRandom` uses an algorithm called SplitMix64: it adds a big constant to its state, then scrambles the bits with shifts and multiplications. We wrote our own instead of using `UnityEngine.Random` because that one is shared by the whole game (a shard flying off would change your levels) and `System.Random` may change between .NET versions.

### Step 2: the recipe (`LevelGenerator.Generate`)

`Generate(levelNumber)` turns a number into a `LevelConfig`:

1. **Difficulty** comes from the level's position in a repeating 10-level pattern (`DifficultyFor`):

   ```
   position:  1  2  3  4  5  6  7  8  9  10
   tier:      E  M  M  E  H  E  M  M  M  H      (every 20th level from 40 on: SUPER HARD)
   ```

   This is a **sawtooth** difficulty curve: tension builds, peaks on a hard level, then an easy "breather" gives a quick win. A flat curve gets boring; a curve that only goes up makes people quit. Levels 1–9 are almost all easy, because new players must feel clever before they feel challenged.
2. **Number of colours:** levels 1–3 use 4 colours (lots of cascades); the rest use 5.
3. **Moves and number of goals:** picked with the seeded random generator, within ranges that depend on the tier (for example, Hard levels have 2–3 goals).
4. **How many gems each goal asks for:**

   ```
   total gems = moves × (gems the bot collects per move) × tightness × goal-count factor
   ```

   **Tightness** is the difficulty dial: Easy asks for 70% of what an average game collects, Hard for 105%, Super Hard for 117%. The **goal-count factor** asks for a bit less when there are more goals, because *every* goal must be finished, so one unlucky colour is enough to lose.

### Step 3: measuring difficulty with a bot (`BoardSimulator`, `LevelBot`)

How do we know "Hard" is really hard? We **measure** it, like professional studios do.

- `BoardSimulator` is a copy of the board's **rules** with no graphics: a `GemType[,]` array, plus swap, match, gravity, refill and shuffle. A move that takes the real board a second to animate takes it a few microseconds.
- `LevelBot` plays a level on the simulator. It's **greedy**: each turn it tries every valid swap and picks the one that clears the most gems the goals still need. It doesn't plan ahead, so it plays roughly like a casual player.
- Play a level 100 times with different seeds and you get a **win rate**. That's the level's measured difficulty.

This is the "model vs view" idea from chapter 6 paying off. Because the rules (`MatchFinder`, `BoardLayout`) never depended on sprites, a bot can reuse them.

### Step 4: tuning with the Level Lab

**Gem Kingdom → Level Lab** in the editor menu runs the bot and prints a report to the Console:

- **Measure Gems Per Move** measures the "gems per move" numbers used by the formula. With 5 colours the bot averages about 1.55 goal gems per move with 1 goal, 3.09 with 2 goals and 4.71 with 3.
- **Sweep Levels 1-200** plays every level 100 times and checks each tier against its target win rate. It also checks that every level generates identically twice (determinism).

The result when this chapter was written:

| Tier | Levels (of 200) | Bot win rate | Target |
|---|:---:|:---:|:---:|
| Easy | 64 | 94% | 88–100% |
| Medium | 97 | 72% | 60–85% |
| Hard | 30 | 36% | 30–55% |
| Super Hard | 9 | 22% | 15–35% |

The first guesses were way off: the first sweep had Easy levels at 12%. Measuring instead of guessing is the whole lesson here.

> ⚠️ Changing anything in `LevelGenerator` changes **every** level for every player. That's the price of generated levels. Bump `LevelGenerator.Version` and re-run the sweep whenever you change it.

### The popups that keep players playing

Three small features, all in `GameManager` and `GameUI`, each based on how players feel:

| Feature | What it does | Why it works |
|---|---|---|
| **Level intro popup** | Shows the goals and moves before you start, with a warning badge on hard levels | A **clear, short goal** before you begin. The warning turns a hard level into a challenge you chose, not an unfair wall |
| **Second chance (+5 moves)** | Once per attempt, when you run out of moves, you can keep going | "I lost" becomes "I can still do this!" In commercial games this costs coins; here it's free |
| **Win streak** | Counts wins in a row; shown when you win and when you're about to lose | Gives you something to protect: "just one more" to keep it going |

Notice the **honesty rule** in the "out of moves" popup: it only says "So close!" when you really are close (within a fifth of the goal, or 6 gems). Players notice when a game exaggerates, and it erodes trust. [BIG-PICTURE.md](BIG-PICTURE.md) talks more about where the line is between *engaging* and *manipulative*.

> 💡 **Try it:** in `LevelGenerator.Tightness`, change Easy from `0.70f` to `0.95f`, then run **Level Lab → Sweep Levels 1-200**. Watch the Easy win rate drop and the "ok?" column say NO. Change it back afterwards.

---

## 23. Goal fly-in, tension and the win celebration

📄 `UI/GoalFlyer.cs`, `UI/Bezier.cs`, `UI/FloatingScore.cs`, `UI/MovesWarning.cs`, `Feel/HitStop.cs`, `UI/WinCelebration.cs`, `BoardManager.CreateGemMask`

Milestone 2 made it possible to *see* how close you are to winning. Its notes ([M2-goal-flyin.md](milestones/M2-goal-flyin.md)) go into more depth, and [RIVE.md](RIVE.md) explains the Rive part from zero.

### Two new announcements from GameManager

Following the observer pattern (chapter 4), `GameManager` gained two events. It still doesn't know who listens:

| Event | Fired when | Who listens |
|---|---|---|
| `GoalGemCollected(type, worldPosition)` | A matched gem counted towards a goal (and the goal still needed it) | `GameUI`, to launch a flying gem |
| `LowMovesReached(movesLeft)` | Moves drop to `lowMovesWarning` (3), once per level | `GameUI` (the warning ribbon), `SoundManager` (the warning sound) |

It also works out **`StarsEarned`** when you win (`StarsFor`): 3 stars with at least a quarter of your moves left, 2 with a tenth, otherwise 1 (and always 1 if you used the +5 moves). Milestone 4 will replace this simple rule with score targets.

### Gems that fly into the goal counter

When `GoalGemCollected` arrives, `GameUI.OnGoalGemCollected`:

1. Converts the gem's **world** position to a **canvas** position (`WorldToCanvas`, chapter 3's "kinds of where" in action).
2. Calls `GoalFlyer.Launch`, which makes a UI copy of the gem on a top "Effects" layer.
3. Adds 1 to that goal's `InFlight` count.

`GoalFlyer.Update` swells the gem for 0.1 s, then moves it along a **quadratic Bezier curve**:

```csharp
Vector2 middle = (start + end) * 0.5f + bend;                     // a "magnet" pushed to one side
rect.anchoredPosition = Bezier.Quadratic(start, middle, end, eased); // B(t) = (1-t)²·p0 + 2(1-t)t·p1 + t²·p2
```

The curve starts at the gem, ends at the counter, and is pulled towards the magnet without touching it. The random `bend` gives every gem its own arc.

**The counter shows `remaining + InFlight`.** The rules count the gems at once, but the number only ticks down as each gem *arrives*, so the picture always matches what you see. This is chapter 6's "data vs visuals" idea again: the data is already right, and the visuals catch up.

### Floating score

`FloatingScore.Show` puts "+80" where the match happened. It pops in, rises and fades with a `CanvasGroup`, then destroys itself. Later cascade steps get bigger text and new colours.

### Clipping new gems: the sprite mask

New gems used to be visible above the board before they fell in. `BoardManager.CreateGemMask` adds a **SpriteMask** the size of the board, and `Gem.Init` sets every gem's `maskInteraction` to **VisibleInsideMask**. All gem sprites share one texture (a sprite atlas, chapter 14); that matters here, because masked sprites with separate textures were drawn wrongly in the Unity 6.7 editor.

How it works: the GPU keeps a hidden per-pixel layer of numbers, the **stencil buffer**. The mask writes "1" into it where the board is (without drawing any colour). When a gem is drawn, each pixel checks the stencil: no "1" here, no pixel. That's **clipping**, and it's also how scroll views, portals and mirrors are made.

### Tension: the warning and the heartbeat

On `LowMovesReached`, `MovesWarning.Show` slides in a ribbon ("Only 3 moves left!", or "Last move!") with ease-out-back, holds it for a second, and slides it out with ease-in-cubic. While you're on your last few moves, `GameUI.Update` also kicks the moves counter's `UiSpring` every 0.65 s, so it beats like a heart.

### Hit-stop: a tiny freeze on big combos

📄 `Feel/HitStop.cs`

On "Amazing!" (`ComboLevel` 3) the game freezes for 0.05 s, and on "Spectacular!" for 0.08 s. It does this with **`Time.timeScale`**, Unity's global game speed (1 = normal, 0 = stopped): everything that moves with `Time.deltaTime` slows down.

Changing the game speed is risky: if anything goes wrong, the game stays frozen. So `HitStop` follows four rules from the game-feel skill:

- It's the **only** script that changes `Time.timeScale`.
- It counts the freeze in **real** time (`Time.realtimeSinceStartupAsDouble`), because game time barely moves while frozen.
- Two quick big combos **share one deadline** instead of the first one ending the second one's freeze early.
- `OnDisable` **always restores** the speed.

Things that should keep moving during the freeze use **unscaled time** (`Time.unscaledDeltaTime`): the camera shake, the callouts, the flying gems and the UI. So only the board pauses.

### The win celebration: designed in Rive, played by our code

📄 `UI/WinCelebration.cs`, `UI/KeyframeTrack.cs`, `UI/CelebrationArt.cs`, design: `Rive/win_stars.rml`

The "Level Complete" popup shows a celebration: a spinning sunburst, a ribbon that springs open with "LEVEL 5 COMPLETE!", and up to three gold stars that slam into their sockets. It was **designed in Rive**, a tool for interactive vector animation, and the game plays **its own C# copy** of that design. (Playing the Rive file itself would show Rive's free-plan "RIVE" splash; see [RIVE.md § 9](RIVE.md#9-the-free-plan-splash-and-why-the-game-plays-its-own-copy).)

The copy has three parts:

- **`CelebrationArt`** paints the pictures (star, socket, sparkle, sunburst, glow, ribbon) once at start-up, with signed distance functions like the gems (chapter 14), using the sizes and colours from the Rive file.
- **`KeyframeTrack`** is a tiny timeline for one number: "at frame 21 the scale is 2.2, then ease in to 1.15 at frame 30, then wobble (elastic) to 1 at frame 56". Frames count at 60 per second, exactly like Rive, so the numbers are copied straight from `win_stars.rml`. The curves are `Easing.CubicBezier` and `Easing.ElasticOut`.
- **`WinCelebration`** builds the pieces and, every frame, turns the time since `Play` into a frame number and asks each track for its value:

```csharp
celebration.Play(gameManager.StarsEarned, "LEVEL 5 COMPLETE!");   // from GameUI.ShowPopup
...
stars[i].localScale = new Vector3(starScaleX[i].Evaluate(frame), starScaleY[i].Evaluate(frame), 1f);
```

When a star's landing frame (30, 48 or 66) passes, it fires the C# event `WinCelebration.StarLanded`, and `SoundManager` plays a "ding" (three stars play the three notes of a major chord). It runs on **unscaled time**, so a hit-stop can't pause it.

`GameUI` waits until every flying gem has landed before it opens the popup, then counts the score up from 0 with `EaseOutCubic`.

> 💡 **Try it:** on the **GameManager**, set **Low Moves Warning** to 6 and play: the warning and heartbeat start earlier. On **HitStop**, set **Amazing Duration** to 0.3 to feel why real hit-stops are so short. Change them back afterwards.

---

# Part 3: Reference

## 24. One move, frame by frame

Here's everything that happens when you drag a Ruby to the right to make a line of four, and the falling gems make one more match:

| When | What happens | Where |
|---|---|---|
| Frame 1 | Finger goes down on a Ruby. Converted screen → world → cell `(2, 3)`. Gem is selected and grows slightly. | `InputHandler.OnPress` |
| Frames 2–6 | Finger moves right. Once it's moved 0.4 cells, direction = right. | `InputHandler.OnDrag` |
| Frame 6 | `board.TrySwap((2,3), (3,3))` starts `SwapRoutine`. Data swapped instantly; both gems start sliding. `SwapStarted` → swish sound. | `BoardManager.SwapRoutine` |
| 0.15 s | Gems finish sliding. `FindMatchLines` finds a horizontal line of 4 Rubies. `UseMove()` → moves 25 → 24 → `Changed` → HUD moves panel punches. | `MatchFinder`, `GameManager`, `GameUI` |
| Same frame | Cascade 1: 4 gems pop and shatter into shards. `CollectGem(Ruby)` × 4 → `GoalGemCollected` × 4 → four Ruby copies start flying towards the goal counter, 0.035 s apart. Score = (4×10 + 60) × 1 = 100. `MatchesCleared` → chime, "Good!" callout (line of 4 = combo level 1), "+100" floats up, small screen shake. | `ResolveMatchesRoutine`, `GameUI.OnGoalGemCollected` |
| +0.2 s | `CollapseAndRefill`: gems above drop into the gaps; 4 new gems spawn above the board (hidden by the mask until they cross its edge). Gravity takes over. | `BoardManager`, `Gem.UpdateFall` |
| Next ~0.4 s | Gems accelerate down, land, squash, bounce a little and settle. Meanwhile the flying Rubies land one by one: the counter ticks down and bounces, with a rising "tick" each time. | `Gem.UpdateFall`, `UpdateScale`, `GoalFlyer`, `SoundManager` |
| Landed | A new match of 3 is found → cascade 2: points × 2, chime one note higher, "Good!" again (cascade 2 = combo level 1). | `ResolveMatchesRoutine` |
| … | No more matches. `HasPossibleMove` = yes, so no shuffle. | `ShuffleIfStuckRoutine` |
| End | `isBusy = false`, input works again. `OnBoardSettled()`: goals not done, moves left → keep playing. | `GameManager.OnBoardSettled` |
| Every frame | The score label rolls up to the new total; the camera fits the board; shake fades. | `GameUI.Update`, `CameraFitter`, `CameraShake` |

---

## 25. Where to look when…

| Problem or question | Look in |
|---|---|
| Taps don't do anything | `InputHandler.Update` (is `CanAcceptInput` false?), `BoardManager.isBusy` |
| A match isn't detected, or the wrong gems pop | `MatchFinder.FindMatchLines`, `CellsOf` |
| Gems fall weirdly, too fast or too bouncy | `Gem.UpdateFall`; Inspector: Board → Gravity, Bounciness |
| Gems visible outside the board, or cut off inside it | `BoardManager.CreateGemMask` (mask size), `Gem.Init` (`maskInteraction`) |
| Goal counter ticks too early, too late, or gets stuck | `GameUI.OnGoalGemCollected` (`InFlight`), `GoalFlyer.Update` |
| The game feels frozen after a big combo | `HitStop` (is `Time.timeScale` back to 1?); is something else changing `timeScale`? |
| The win celebration doesn't show, or a star looks wrong | `GameUI.ShowPopup` (is `celebrate` true?), `WinCelebration.BuildTimelines` (the keyframes), `CelebrationArt` (the pictures) |
| A star "ding" is missing or early | `WinCelebration.Update` (landing frames), `SoundManager.OnStarLanded` |
| Score seems wrong | `BoardManager.ScoreFor`, `GameManager.AddScore` / `OnBoardSettled` |
| Level too hard or easy | `LevelGenerator.Tightness` and `DifficultyFor`; check with **Level Lab → Sweep Levels** |
| Want to test a particular level | Inspector: GameManager → Debug Start Level |
| Progress or win streak looks wrong | `PlayerProgress.RecordWin` / `RecordLoss`, `GameManager.RecordLossIfLost` |
| Popup doesn't appear or shows the wrong text | `GameUI.RefreshIntroPopup` / `RefreshEndPopup`, and the current `GameManager.State` |
| Won/lost too early or too late | `GameManager.OnBoardSettled`, `AreObjectivesComplete` |
| Board doesn't fit the screen | `CameraFitter.LateUpdate`, padding in the Inspector |
| UI in the wrong place | Anchors and offsets in `GameUI.BuildHud` / `BuildBottomBar` |
| Button doesn't react | Is something on top blocking it? Is there an EventSystem? (`GameUI.EnsureEventSystem`) |
| UI image looks like a plain rounded square | The sprite name in `UiKit.Sprite(...)` doesn't exist in `Resources/UI`; check the Console warning |
| No sound | Sound button / `GameSettings.SoundOn`; volume on SoundManager |
| A new effect should happen on matches | Subscribe to `BoardManager.MatchesCleared` (don't edit the board) |
| Something happens on win/lose/menu | Subscribe to `GameManager.StateChanged` |

---

## 26. Every script at a glance

| Script | Folder | One job | Key methods |
|---|---|---|---|
| `GameManager` | Core | The referee: states, moves, score, goals, stars, second chance | `ShowMenu`, `Play`, `StartLevel`, `BeginPlay`, `ContinueWithExtraMoves`, `UseMove`, `CollectGem`, `OnBoardSettled`, `StarsFor` |
| `GameSettings` | Core | Saved player settings | `SoundOn`, `Changed` |
| `PlayerProgress` | Core | Saved progress: current level, win streak | `Level`, `WinStreak`, `RecordWin`, `RecordLoss` |
| `GameInfo` | Core | Version number | `Version` |
| `CameraFitter` | Core | Fits the board on any screen; background | `LateUpdate` |
| `BoardManager` | Board | The board: build, swap, cascade, gravity, shuffle, hints, gem mask | `BuildBoard`, `ClearBoard`, `TrySwap`, `SwapRoutine`, `ResolveMatchesRoutine`, `CollapseAndRefill`, `CellToWorld`, `CreateGemMask` |
| `MatchFinder` | Board | Pure rules: find matches and possible moves | `FindMatchLines`, `CellsOf`, `TryFindPossibleMove` |
| `BoardLayout` | Board | Starting boards: no matches, at least one move (shared by board and bot) | `Generate` |
| `MatchClearInfo` | Board | The "news report" sent with `MatchesCleared` | `ComboLevel` |
| `Gem` | Tiles | One gem's looks and movement | `SlideTo`, `FallTo`, `Pop`, `UpdateFall`, `UpdateScale` |
| `GemType` | Tiles | The gem types and their colours | `GemTypes.Random`, `GetColor` |
| `GemSpriteFactory` | Tiles | Paints sprites with SDFs; packs the gems into one sprite atlas | `GetGemSprite`, `CreateGemAtlas`, `DrawGem`, `ShapeDistance`, `CreateVerticalGradient` |
| `InputHandler` | Input | Pointer → "swap these two cells" | `Update`, `OnPress`, `OnDrag` |
| `LevelConfig` | Levels | Level data: number, difficulty, moves, colours, goals | `TotalGoalGems` |
| `LevelDifficulty` | Levels | Easy / Medium / Hard / Super Hard, and the badge text | `LevelDifficultyInfo.Label` |
| `LevelGenerator` | Levels | Builds any level from its number | `Generate`, `DifficultyFor` |
| `SeededRandom` | Levels | Random numbers that repeat for the same seed | `Below`, `Range`, `Value`, `Mix` |
| `BoardSimulator` | Levels | The board's rules without graphics, for the bot | `ValidMoves`, `ApplyMove` |
| `LevelBot` | Levels | Plays levels automatically to measure difficulty | `Play`, `WinRate` |
| `GemShard` | Feel | Spinning, falling shard particles | `SpawnBurst`, `Update` |
| `CameraShake` | Feel | Trauma-based screen shake | `AddTrauma`, `LateUpdate` |
| `HitStop` | Feel | A tiny freeze on huge combos; the only script that changes `Time.timeScale` | `Freeze`, `Restore` |
| `GameFeelBootstrap` | Feel | Adds missing sound/shake/hit-stop systems at startup | `AddMissingSystems` |
| `SoundSynth` | Audio | Builds every sound from waves | `AddTone`, `Match`, `Win`, `GoalTick`, `Star`, `Warning`, ... |
| `SoundManager` | Audio | Plays sounds when events happen | `OnMatchesCleared`, `OnStateChanged`, `OnGoalGemArrived`, `OnStarLanded`, `Play` |
| `GameUI` | UI | HUD, bottom bar, intro popup, end window, effects layer; creates the title screen | `BuildHud`, `Refresh`, `RefreshIntroPopup`, `RefreshEndPopup`, `ShowPopup`, `OnGoalGemCollected`, `WorldToCanvas`, `ApplyBadge` |
| `TitleScreen` | UI | The landing page | `Create`, `Build`, `Show`, `Hide`, `Update` |
| `UiKit` | UI | UI building blocks, colours, font, sprites | `Panel`, `Label`, `TextButton`, `IconButton`, `Sprite` |
| `UiSpring` | UI | Spring-based scale wobble | `Kick`, `Target` |
| `ButtonJuice` | UI | Squash/boing on buttons; click event | `OnPointerDown`, `OnPointerUp` |
| `UiPopIn` | UI | Pop-in animation when shown | `Configure`, `OnEnable` |
| `Easing` | UI | Easing curves | `SmoothStep`, `EaseInCubic`, `EaseInOutCubic`, `EaseOutCubic`, `EaseOutBack`, `CubicBezier`, `ElasticOut` |
| `Bezier` | UI | The quadratic Bezier curve formula | `Quadratic` |
| `ComboCallout` | UI | "Good!" … "Spectacular!" | `Show` |
| `GoalFlyer` | UI | A goal gem flying on a curve into its counter | `Launch`, `Update`, `Arrived` |
| `FloatingScore` | UI | "+80" rising where a match happened | `Show` |
| `MovesWarning` | UI | The "Only 3 moves left!" ribbon | `Show`, `Hide` |
| `WinCelebration` | UI | The win celebration (designed in Rive): builds it, plays its timelines, announces star landings | `Create`, `Play`, `Stop`, `BuildTimelines`, `ApplyPose`, `StarLanded` |
| `KeyframeTrack` | UI | A timeline for one number: keyframes with hold, linear, cubic and elastic curves | `Hold`, `Linear`, `Cubic`, `EaseOut`, `Elastic`, `Evaluate` |
| `CelebrationArt` | UI | Paints the celebration's star, socket, sparkle, sunburst, glow and ribbon with SDFs | `Star`, `Socket`, `Sparkle`, `Sunburst`, `Glow`, `Ribbon` |
| `GemKingdomSetup` | Editor | Editor menu: rebuild the scene | — |
| `LevelLab` | Editor | Editor menu: bot sweeps and difficulty reports | `MeasureGemsPerMove`, `SweepLevels`, `PrintLevels`, `RunAll` |

---

## 27. Glossary

| Word | Meaning |
|---|---|
| **Anchor** | The point on a parent (0..1) that a UI element sticks to |
| **Anti-aliasing** | Softening jagged edges by fading the edge pixels |
| **Artboard (Rive)** | One canvas in a Rive file holding one animated thing (ours: `WinStars`) |
| **AudioClip / AudioSource** | A sound / a "speaker" component that plays one |
| **Bezier curve** | A smooth curve from a start to an end, pulled towards "magnet" control points |
| **Cascade** | Falling gems making new matches on their own |
| **Clipping** | Not drawing the parts of something outside an area (the board's mask) |
| **Canvas** | The surface all UI is drawn on |
| **CanvasGroup** | A component that fades or disables a whole branch of UI |
| **Component** | A piece of behaviour attached to a GameObject |
| **Coroutine** | A method that can pause (`yield return`) and continue later |
| **Damping** | Friction that makes a wobble or spring settle |
| **Data binding (Rive)** | Connecting part of a Rive file (like the ribbon text) to a view-model value |
| **Delta time** | Seconds since the last frame; multiply movement by it |
| **Determinism** | Same input, same result, every time. Generated levels rely on it |
| **Difficulty curve** | How hard each level is compared with the ones around it; ours is a sawtooth |
| **Easing** | A curve that makes movement speed up or slow down naturally |
| **Envelope** | How a sound's volume changes over time |
| **Euler integration** | Updating velocity from acceleration, then position from velocity, each frame |
| **Event** | A message that any number of listeners can subscribe to |
| **Finite-state machine** | Something that is always in one of a fixed set of states |
| **Frame** | One picture of the game; the loop runs once per frame |
| **GameObject** | A thing in a scene; holds components |
| **Greedy algorithm** | Always picks the best-looking choice right now, without planning ahead (our level bot) |
| **Hit-stop** | A very short freeze on a big impact, so it feels heavy |
| **Hooke's law** | Spring force grows with how far it's stretched |
| **Juice** | Extra feedback (effects, sound, bounce) that makes actions feel good |
| **Keyframe** | "At this frame, this value": an animation is keyframes plus a curve between each pair |
| **9-slice** | Cutting an image into 9 parts so it stretches without distorting corners |
| **MonoBehaviour** | The base class for scripts you attach to GameObjects |
| **Near miss** | Losing by a little. Feels like "I almost had it", which makes people try again |
| **Observer pattern** | Announcing events instead of calling listeners directly |
| **Orthographic** | A camera without perspective; the usual choice for 2D |
| **Parallax** | Faking depth: far things move slower (and look fainter) |
| **Particle** | A small, short-lived visual (spark, shard) moved by simple physics |
| **Perlin noise** | Smooth, natural-looking randomness |
| **PlayerPrefs** | Unity's simple saved key-value storage |
| **Prefab** | A saved, reusable GameObject template |
| **Procedural generation** | Making content (levels, maps) from rules and random numbers instead of by hand |
| **Retention** | How many players come back to a game the next day, week or month |
| **RectTransform** | The Transform used by UI elements |
| **Restitution** | How much speed survives a bounce (bounciness) |
| **Rive** | A tool and runtime for interactive vector animations; files end in `.riv`. We use it to design, and play the designs with our own code |
| **Sample / sample rate** | One number in a digital sound / how many per second |
| **SDF (signed distance function)** | A function giving the distance to a shape's edge; negative inside |
| **Seed** | The starting number for a random generator; the same seed gives the same numbers |
| **Simulation** | Running the game's rules without graphics, very fast (the bot's `BoardSimulator`) |
| **`[SerializeField]`** | Show a private field in the Inspector and save it |
| **Sprite** | A 2D image ready to draw in the world or UI |
| **Sprite atlas** | One texture holding many sprites side by side; each sprite is a rectangle of it, so they can be drawn in one batch |
| **SpriteMask** | A 2D component that hides sprites outside (or inside) its shape, using the stencil buffer |
| **Squash and stretch** | Deforming an object to show speed and impact |
| **State machine layer (Rive)** | One of several state machines running side by side inside a Rive file |
| **Stencil buffer** | A hidden per-pixel layer of numbers the GPU uses to decide which pixels to draw |
| **`Time.timeScale`** | Unity's global game speed: 1 normal, 0 frozen |
| **Trauma** | A 0..1 value driving screen-shake strength |
| **Transform** | Position, rotation and scale of a GameObject |
| **Unscaled time** | Real time that ignores `Time.timeScale`; used by UI that must keep moving during a freeze |
| **View model (Rive)** | The named values a Rive file exposes to the game, like a remote control (`stars`, `title`, `show`) |
| **Win rate** | The share of games won, e.g. the bot wins a Hard level about 36% of the time |
| **World space** | The shared coordinate system of the scene |

---

## 28. What next?

- **Practise:** each milestone's notes end with exercises. Start with [Milestone 1's](milestones/M1-gem-juice.md), then [Milestone 2's](milestones/M2-goal-flyin.md).
- **Track it:** when you can explain a chapter in your own words, mark its topics in [LEARNING.md](../LEARNING.md): 🛠️ once you've changed the code yourself, ✅ once you could rebuild it from scratch.
- **Experiment safely:** change Inspector values in Play mode. Nothing you do there is saved.
- **Break things on purpose:** comment out a line (say, `fallSpeed += gravity * dt;`) and predict what will happen before pressing Play. Being able to predict the result is the best test of understanding.
- **Plan ahead:** [ROADMAP.md](../ROADMAP.md) lists what comes next and which concepts each milestone teaches.
- **See the whole picture:** [BIG-PICTURE.md](BIG-PICTURE.md) explains how commercial match-3 games keep players coming back, and the plan for Gem Kingdom. [RIVE.md](RIVE.md) explains Rive from zero, using the win celebration we designed, how it was copied into C#, and exercises for the Rive Editor.

*This guide is updated whenever the game changes. If something here doesn't match the code, the code is right. Please point it out so the guide gets fixed.*
