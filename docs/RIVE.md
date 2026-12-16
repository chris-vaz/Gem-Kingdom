# 🎞️ Rive for Beginners (and how it fits into Gem Kingdom)

You've installed Rive. This guide explains what it is, the handful of ideas you need, how to make your first animation, and how we'll connect it to Gem Kingdom. No Rive experience needed.

> **Status:** Gem Kingdom doesn't use Rive yet. The Unity package gets installed when you've made your first `.riv` file (step 4 below), so we never add a dependency the game doesn't use.

---

## 1. What Rive is

Rive is two things:

1. **The Rive editor** (the app you installed): you *draw* shapes and *animate* them, a bit like Figma plus After Effects.
2. **The Rive runtime**: a small player library that plays your animations inside a game or app. There's one for Unity.

You export your work as a single **`.riv` file**. It's tiny (often a few kilobytes) because it stores *vector shapes and instructions*, not video frames. It stays sharp at any screen size.

### Why it's special: animations that react

A normal animation is a video: it plays from start to end. A Rive animation has a **state machine** inside it, so it can *react*:

```
            press                     release
  ┌──────┐ ───────▶ ┌─────────┐ ─────────────▶ ┌────────┐
  │ Idle │          │ Pressed │                │ Bounce │ ──▶ back to Idle
  └──────┘ ◀─────── └─────────┘                └────────┘
 (gently breathing)  (squashed)              (springs back)
```

Your game code just says "the button was pressed". Rive decides what the animation does. Gem Kingdom's `GameManager` works the same way (Menu → LevelIntro → Playing → Won), so you already know the idea.

### Rive vs the other ways to animate

| Tool | Best for | In Gem Kingdom |
|---|---|---|
| **Code** (Update, easing) | Movement driven by game rules: physics, gravity, gems flying to a counter | Falling gems, shards, shake, springy buttons (all Milestone 1) |
| **Unity Animator** | 3D characters, sprite sheets, things built inside Unity | Not used |
| **Rive** | Rich designed UI animation: celebrations, mascots, animated buttons and icons, logos | Planned: level-complete stars, title logo, mascot, booster icons |

Rule of thumb: **if a designer would draw it, use Rive. If the game rules decide where it goes, use code.** The 64 gems stay in code: they follow physics, and 64 separate Rive animations would be slow.

---

## 2. The words you need

| Rive word | Meaning | Like in Unity |
|---|---|---|
| **Artboard** | A canvas holding one animated thing (a button, a mascot, a celebration) | A prefab |
| **Shapes, groups** | What you draw: rectangles, ellipses, paths, images | Sprites |
| **Design mode / Animate mode** | Two modes in the editor: draw things, or animate them | Scene view vs Animation window |
| **Timeline** | One animation: keyframes over time ("at 0.2 s the star is big") | An animation clip |
| **Keyframe** | "At this moment, this property has this value". Rive fills in the frames between | Same |
| **Interpolation / easing** | *How* Rive fills in between keyframes: linear, ease out, cubic curves | Our `Easing.EaseOutBack` |
| **Bones** | A skeleton that bends shapes (for characters) | Rigging |
| **State machine** | States (each plays a timeline) and **transitions** between them, triggered by conditions | Our `GameState` + `StateChanged` |
| **View model / data binding** | Named values the game can set, like `stars = 3` or a trigger `play`. Transitions and text react to them | Public properties on a script |
| **Listeners** | Pointer events handled inside Rive (hover, click) | `ButtonJuice` |
| **Events** | Messages Rive sends back to the game ("the stars finished") | C# events |

---

## 3. Your first Rive projects (in the editor)

Rive's editor changes often, so for exact clicks follow Rive's own short tutorials (Help menu → Learn, or [rive.app/docs](https://rive.app/docs)). Here is *what* to build, in an order that teaches one idea at a time.

### Project 1: a breathing gem (timeline + easing), about 20 minutes

1. Create an artboard about 256×256. Draw a gem: a hexagon or diamond with a lighter shine shape on top.
2. Switch to **Animate** mode. Make a timeline called `idle`, 2 seconds, **looping**.
3. Keyframe the gem's scale: 1.0 at 0 s, 1.06 at 1 s, 1.0 at 2 s. Play it: it breathes.
4. Select the keyframes and try different **interpolation** curves. Compare linear (robotic) with an ease-in-out (alive). This is the same lesson as `Easing.cs` in the guide's chapter 15.

### Project 2: a juicy button (state machine), about 40 minutes

1. Draw a green rounded button with the text "Play!".
2. Make three timelines: `idle` (gentle pulse, looping), `pressed` (scale X 1.1 and Y 0.9, i.e. a **squash**), `release` (overshoot back to 1.0).
3. Create a **state machine**. Entry → `idle`. Add transitions to `pressed` and `release`, triggered by a pointer **Listener** on the button (pointer down / pointer up).
4. Press play in the editor and click the button. That's interactivity with zero code.

Compare it with our code version in `ButtonJuice.cs` + `UiSpring.cs`: same idea, different tool.

### Project 3: the level-complete stars (data binding), the one we'll put in the game

This is the target for Milestone 2. Use these exact names, so the C# side can find them:

| Thing | Name |
|---|---|
| Artboard | `WinStars` |
| State machine | `Main` |
| View model | `WinScreen` |
| Number property | `stars` (0, 1, 2 or 3) |
| Trigger property | `play` |

1. Draw a ribbon and three empty star outlines, and three filled stars on top of them (hidden at first: scale 0).
2. Timelines: `star1`, `star2`, `star3`, each popping one filled star in with an overshoot (scale 0 → 1.3 → 1.0) and a small sparkle burst.
3. In the **Data** panel create the view model `WinScreen` with `stars` and `play`, and bind it to the artboard.
4. In the state machine: on `play`, go to `star1`; then on to `star2` only **if `stars` ≥ 2**; then `star3` only **if `stars` ≥ 3**. The game decides the number, and Rive decides how it looks.
5. **Export for runtime** to get `WinStars.riv`.

> 💡 Making it feel good: stagger the stars (each one a little later), make each pop slightly bigger than the last, and let the third one shake the ribbon. The same contrast rule as Milestone 1 applies: the biggest moment gets the biggest feedback.

---

## 4. Getting it into Unity (we'll do this together)

When `WinStars.riv` exists, tell Claude and we'll do these steps together. They're listed here so you know what's coming.

**Install the Rive package** (close Unity first; Rive's docs warn that upgrading the package with the editor open can crash it). Add one line to `Packages/manifest.json`:

```json
"app.rive.rive-unity": "https://github.com/rive-app/rive-unity.git?path=package#vX.Y.Z"
```

Replace `vX.Y.Z` with the latest release tag from [the rive-unity releases page](https://github.com/rive-app/rive-unity/releases). It's also on the Unity Asset Store as "Rive for Unity". It supports Unity 6, and the platforms we care about: Windows, Android, iOS and WebGL.

**Show it on screen:** drag `WinStars.riv` into `Assets/`, and Unity turns it into a Rive asset. Under the UI canvas you add a **Rive Panel**, and inside it a **Rive Widget** that points at the file, the `WinStars` artboard and the `Main` state machine.

**Drive it from C#:** Rive's runtime exposes your view model, so game code can set values and fire triggers. A sketch of what our `RiveCelebration` script will look like (check the exact names against Rive's Unity docs for the installed version, because the API is still evolving):

```csharp
// When the level is won: tell the Rive file how many stars, then fire "play".
void OnStateChanged(GameState state)
{
    if (state != GameState.Won || riveWidget.Status != WidgetStatus.Loaded)
        return;

    var vm = riveWidget.StateMachine.ViewModelInstance;
    vm.GetNumberProperty("stars").Value = starsEarned;   // decided by the game
    vm.GetTriggerProperty("play").Trigger();             // Rive does the rest
}
```

This is the **same observer pattern** as everything else in Gem Kingdom: `GameManager` announces `StateChanged`, and the Rive script listens. If the `.riv` file is ever missing, the game falls back to the current code popup, the same way `UiKit.Sprite` falls back to a plain square.

---

## 5. Things to know before you rely on it

- **Check the licence for selling.** Read [rive.app/pricing](https://rive.app/pricing) for what the free plan allows when exporting files for a commercial game. Plans and terms change, so check before release.
- **Performance:** each Rive Panel draws into its own texture. A few on screen at once is fine; dozens isn't. Test on a real phone (Milestone 5).
- **Keep the game playable without it:** never make the rules depend on an animation finishing. Animations *show* what happened; the game logic has already decided (the "model vs view" idea from GUIDE chapter 6).
- **AI-made Rive files:** Rive has started offering tools that let AI agents build simple `.riv` files from text. It's new, and coverage compared with the editor isn't clear yet. For now, make them by hand: it's the best way to learn Rive anyway.

---

## 6. Rive and your learning roadmap

Rive work counts towards these [LEARNING.md](../LEARNING.md) topics:

| Topic | How Rive teaches it |
|---|---|
| Computer Animation | Keyframes, interpolation, squash and stretch, anticipation, follow-through |
| Curve, Bezier | Rive's interpolation curves *are* cubic Bezier curves. You'll see the handles |
| State Machine | Rive state machines with transitions and conditions |
| *Extra:* UI/UX design | Designing feedback that tells the player what happened |

Suggested pace: Projects 1 and 2 this week alongside the code exercises, then Project 3 when we start Milestone 2.
