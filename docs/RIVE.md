# 🎞️ Rive for Beginners: how Gem Kingdom's celebration was made

This guide explains Rive from zero, using the real thing we built: the **Level Complete celebration** (a spinning sunburst, a ribbon that springs open, and up to three gold stars that slam into their sockets). You don't need any Rive experience. Read it top to bottom once; then use it as a reference while you do the [exercises](#11-exercises-in-the-rive-editor).

> **Status (v0.3):** the win celebration was **designed in Rive** ([`Rive/win_stars.rml`](../Rive/win_stars.rml)), and the game plays **its own C# copy** of it ([`WinCelebration.cs`](../Assets/Scripts/UI/WinCelebration.cs)), so no Rive file or Rive splash ships with the game. Why: [section 9](#9-the-free-plan-splash-and-why-the-game-plays-its-own-copy). How the copy works: [section 10](#10-from-rive-to-unity-how-the-copy-works).

![The finished celebration: three gold stars over a purple ribbon](images/m2/rive-4-three-stars.png)

**Contents**

1. [What Rive is](#1-what-rive-is)
2. [The words you need](#2-the-words-you-need)
3. [Two ways to make a Rive file](#3-two-ways-to-make-a-rive-file)
4. [The command-line workflow](#4-the-command-line-workflow)
5. [The file, piece by piece: drawing](#5-the-file-piece-by-piece-drawing)
6. [The state machine: the brain](#6-the-state-machine-the-brain)
7. [Timelines: making things move](#7-timelines-making-things-move)
8. [Talking to the game: view model, binding, events](#8-talking-to-the-game-view-model-binding-events)
9. [The free-plan splash, and why the game plays its own copy](#9-the-free-plan-splash-and-why-the-game-plays-its-own-copy)
10. [From Rive to Unity: how the copy works](#10-from-rive-to-unity-how-the-copy-works)
11. [Exercises in the Rive Editor](#11-exercises-in-the-rive-editor)
12. [Things to know](#12-things-to-know)

---

## 1. What Rive is

Rive is two things:

1. **A tool to make animations:** the **Rive Editor** (the app you installed) where you *draw* shapes and *animate* them, a bit like Figma plus After Effects. There's also a **command-line tool** (`rive`), which is what Claude used.
2. **A runtime:** a small player library that plays your animations inside a game or app. There's one for Unity. (Gem Kingdom used it in the first version of v0.3, then switched to its own C# copy of the animation; see [section 9](#9-the-free-plan-splash-and-why-the-game-plays-its-own-copy).)

Your work becomes a single **`.riv` file**. Ours is 47 KB for the whole celebration, because it stores *vector shapes and instructions*, not video frames. It stays sharp at any screen size.

### Why it's special: animations that react

A video plays from start to end, the same every time. A Rive file has a **state machine** inside it, so it **reacts to the game**: "show 2 stars, not 3", "the title says LEVEL 12", "hide now". The game only says *what* happened. Rive decides *how it looks*.

### When to use Rive, and when to use code

| Tool | Best for | In Gem Kingdom |
|---|---|---|
| **Code** (Update, easing) | Movement the *game rules* decide: physics, where a gem flies | Falling gems, shards, shake, goal fly-in, score popups |
| **Rive** | Designed moments a designer would draw: celebrations, mascots, animated buttons and icons, logos | The win celebration (v0.3), designed in Rive and copied into C#. Later: title logo, mascot, booster icons (Milestone 10) |

Rule of thumb: **if a designer would draw it, design it in Rive. If the game rules decide where it goes, use code.** The 64 gems stay in code: they follow physics, and 64 separate Rive animations would be slow. (On the free plan we also *play* the designs with our own code; see [section 9](#9-the-free-plan-splash-and-why-the-game-plays-its-own-copy).)

---

## 2. The words you need

| Rive word | Meaning | Like in Unity | In our file |
|---|---|---|---|
| **Artboard** | A canvas holding one animated thing | A prefab | `WinStars`, 720×640 |
| **Shape** | Something you draw: a path (star, rectangle, ellipse) plus a **fill** and/or **stroke** | A sprite | The stars, the ribbon, the rays |
| **Node / group** | An empty container that moves everything inside it together | An empty GameObject | `Star 1` holds its shine, bevel and body |
| **Timeline** (animation) | Keyframes over time | An animation clip | `Reveal`, `Spin`, `Star 1 Pop`… |
| **Keyframe** | "At this frame, this property has this value" | Same | "frame 30: scaleY = 0.8" |
| **Interpolation** | *How* Rive fills the frames between two keyframes | Our `Easing.cs` | `hold`, `linear`, `cubic`, `elastic` |
| **State machine** | States (each plays a timeline) and **transitions** between them | Our `GameState` | `Main` |
| **Layer** | One independent "track" of a state machine. Layers run at the same time | Animator layers | 5 layers: Sunburst, Reveal, Star 1–3 |
| **View model** | Named values the game can read and write | Public properties on a script | `WinScreen`: `stars`, `title`, `show` |
| **Data binding** | Connecting something in the file to a view-model value | — | The ribbon text shows `title` |
| **Event** | A message Rive sends back to the game | A C# event | `starLanded` |
| **`.riv`** | The finished file the runtime plays | A built asset | `gem-kingdom-fx.riv` |

---

## 3. Two ways to make a Rive file

**Way 1: by hand in the Rive Editor.** You draw with the mouse and set keyframes on a timeline. This is how most people use Rive, and it's how you'll do the [exercises](#11-exercises-in-the-rive-editor).

**Way 2: as text, with the command-line tool.** Rive has a text format called **RML** (Rive Markup Language). It looks like HTML: every shape, keyframe and state is a tag. The `rive` tool turns RML into a `.riv`.

We used **Way 2** for the first file, for three reasons:

- **It lives in git as text.** You can see exactly what changed between versions, line by line, like the C# code.
- **Claude can write and test it.** Claude can't move a mouse in the Editor, but it can write RML, compile it, and take screenshots of any frame to check the result.
- **You can read it.** Every part of [`win_stars.rml`](../Rive/win_stars.rml) has a comment saying what it is. This guide walks through it.

The two ways meet in the middle: publishing also makes a **`.rev`** file (a Rive Editor project), so you can open the celebration in the Editor, look at it the normal way, and change it there. See [Making changes](#making-changes).

---

## 4. The command-line workflow

The project lives in the [`Rive/`](../Rive/) folder:

```
Rive/
├── rive.yaml          settings: project name, main artboard, where output goes
├── win_stars.rml      the celebration, as text (the SOURCE, in git)
├── fonts/             Lilita One (the logo font) + its licence
└── build/             made by the tool, NOT in git (.gitignore)
    ├── gem-kingdom-fx.riv   the file the game plays
    ├── gem-kingdom-fx.rev   the same thing as a Rive Editor project
    └── shots/               screenshots of frames
```

The tool is installed at `~/.rive/bin/rive.exe` (in Git Bash; it isn't on the PATH yet, so type the full path or add it). Run these **inside the `Rive/` folder**:

| Step | Command | What it does |
|---|---|---|
| 1. Check | `rive . --verify` | Compiles the RML and reports mistakes, without making a file. Like pressing "build" to see compile errors |
| 2. Inspect | `rive inspect . --summary` | Lists the artboards, state machines, view-model values and events, and any wiring **problems** (e.g. a transition pointing nowhere) |
| 3. Look | `printf 'data stars=3\ndata show=true\nadvance 30\nscreenshot build/shots/a.png\nquit\n' \| rive . --commands` | Plays the file **without a screen**: set values, move time forward by 30 frames (½ s), save a picture. This is how every picture in this guide was made |
| 4. Publish | `rive . --publish --rev=build/gem-kingdom-fx.rev` | Makes the real `.riv` (and the `.rev`). Needs `rive login` once; the free plan allows 50 publishes a month |
| 5. Use | copy the changed numbers into `WinCelebration.cs` / `CelebrationArt.cs` | The game plays its own C# copy, not the `.riv` ([section 10](#10-from-rive-to-unity-how-the-copy-works)) |

**Why step 3 matters:** you can test an animation like code. We checked frame 30 ("is star 1 squashed exactly at impact?"), frame 128 ("is everything back at rest?"), and "show → hide → show again" ("does it replay?"). That last test found a real bug, explained in [section 6](#the-bug-that-taught-us-doorbells-vs-light-switches).

---

## 5. The file, piece by piece: drawing

Open [`win_stars.rml`](../Rive/win_stars.rml) next to this section.

### The artboard

```xml
<Artboard width="720" height="640" clip="false" name="WinStars" ...>
```

A 720×640 canvas. It's bigger than it looks like it needs to be, because the sunburst's rays reach far out. In Unity, the artboard is drawn into a rectangle, and anything outside that rectangle is cut off, so the whole effect must fit inside the artboard.

### Draw order: the first thing is on top ⚠️

In RML (and in the Editor's hierarchy panel), **the first item in the list is drawn on top**. Like a stack of paper seen from above, the list goes **front to back**:

```
1. Burst 1–3      sparkles thrown out when a star lands     (front)
2. Star 1–3       the gold stars
3. Ribbon         purple band + title text
4. Sockets        the dark empty star holes
5. Glow           soft light behind everything
6. Rays           the 16-point sunburst                     (back)
```

Unity's UI is the opposite (later = on top), so this is an easy one to mix up.

### Shapes: path + fill + stroke

Each star body is three ideas stacked:

```xml
<Shape name="Body">
    <Star width="196" height="196" innerRadius="0.5" cornerRadius="13"/>   ← the PATH (outline)
    <Fill>
        <LinearGradient startY="-98" endY="98">                            ← the FILL (inside)
            <GradientStop colorValue="FFFFF27A" position="0"/>     light yellow at the top
            <GradientStop colorValue="FFFFC21C" position="0.55"/>  gold
            <GradientStop colorValue="FFFF8A00" position="1"/>     orange at the bottom
        </LinearGradient>
    </Fill>
    <Stroke thickness="11" join="round"> dark orange </Stroke>             ← the STROKE (outline)
</Shape>
```

- `innerRadius="0.5"`: how deep the star's dents go (0 = spiky, 1 = a circle). `cornerRadius` rounds the points, which makes it look friendly and "toy-like".
- **Colours are ARGB hex**: `FFFFC21C` = alpha `FF` (fully solid), red `FF`, green `C2`, blue `1C`. That's 8 characters, alpha first, not the usual 6.
- **The "candy" look** is a stack of three shapes in one node: a **Shine** (a small white ellipse at 70% opacity, top-left), a **Bevel** (a smaller lighter star), and the **Body** (gradient + thick dark outline). Light from the top-left, dark outline, soft highlight: that's the whole recipe behind most casual-game UI.

The **ribbon** is a rounded rectangle band with a gold trim and two notched **tails** made from a custom path (`PointsPath` with 5 points each). The **glow** is a circle with a **radial gradient** (bright in the middle, fading to transparent), squashed to an oval by scaling it 0.75 tall. The **rays** are one 16-point star with a long thin shape and a radial gradient that fades out before the edge.

### Text with the game's font

```xml
<Text name="Title">
    <TextStylePaint fontSize="50" fontAssetId="0:120"> white fill + dark purple outline </TextStylePaint>
    <TextValueRun text="LEVEL COMPLETE!">
        <DataBindContext sourcePathIds="0:100-0:103" propertyKey="268"/>   ← bound to "title"
    </TextValueRun>
</Text>
...
<FontAsset file="fonts/LilitaOne-Regular.ttf" name="Lilita One"/>
```

The font is **Lilita One**, the same as the logo and the rest of the UI, packed **inside** the `.riv`. The `DataBindContext` line connects the text to the view model's `title`, so the game can change it to "LEVEL 12 COMPLETE!". More in [section 8](#8-talking-to-the-game-view-model-binding-events).

---

## 6. The state machine: the brain

A **state machine** is a set of **states** with **arrows** (transitions) between them. Each state plays one timeline. Each arrow has a **condition**: "go here when…". You already know one: the game's own `GameState` (Menu → LevelIntro → Playing → Won).

Ours, `Main`, has **five layers**. Layers run **at the same time**, like five separate little machines, so the sunburst can spin while a star pops.

```
Layer "Sunburst":  Entry ──▶ [Spin]  (loops forever)

Layer "Reveal":    Entry ──▶ [Hidden] ── show is true ──▶ [Reveal]
                                ▲                            │
                                └────── show is false ───────┘

Layer "Star 1":    Entry ──▶ [Star 1 Off] ── show is true AND stars ≥ 1 ──▶ [Star 1 Pop]
                                  ▲                                            │
                                  └──────────────── show is false ─────────────┘

Layer "Star 2":    the same, with stars ≥ 2 and a later timeline
Layer "Star 3":    the same, with stars ≥ 3 and the latest timeline
```

Read the Star 1 layer as a sentence: *"Start with the star off. When the game says show, and it earned at least one star, pop it in. When the game says hide, go back to off."*

**Why one layer per star?** Each star decides **by itself** whether to appear. If you earned 2 stars, the Star 3 layer's condition (`stars ≥ 3`) is never true, so star 3 stays a dark socket. No code had to say "skip star 3".

**How the stars are staggered:** all three Pop timelines start at the same moment, but each star **waits** inside its own timeline before it moves. Star 1 lands at frame 30, star 2 at 48, star 3 at 66. At 60 frames per second, that's 0.5 s, 0.8 s and 1.1 s.

Here's one transition in RML. It's long, but it's just "show == true AND stars ≥ 1":

```xml
<AnimationState animationId="0:210">                       ← the "Star 1 Off" state
    <StateTransition stateToId="0:322">                    ← arrow to "Star 1 Pop"
        <TransitionViewModelCondition>                     ← condition 1:
            ... BindablePropertyBoolean → show ...
            <TransitionValueBooleanComparator value="true"/>      show == true
        </TransitionViewModelCondition>
        <TransitionViewModelCondition opValue="greaterThanOrEqual">   ← condition 2:
            ... BindablePropertyNumber → stars ...
            <TransitionValueNumberComparator value="1"/>          stars >= 1
        </TransitionViewModelCondition>
    </StateTransition>
</AnimationState>
```

Two conditions on one arrow = both must be true. In the Editor this is a click in the transition's panel.

### The bug that taught us: doorbells vs light switches

The first version used a **trigger** called `play`. A trigger is like a **doorbell**: you press it, it rings once, and it's done. The plan was: on `play`, from *any* state, jump to the Pop state.

It worked the first time. But the **second** win (after "Next level") only popped some stars. Testing with screenshots showed why: if a star was **already** in its Pop state, "jump to Pop" did nothing, because Rive doesn't re-enter a state you're already in. The stars never went back to the start.

The fix was a **boolean** called `show`, which is like a **light switch**: it stays on or off.

- `show = true` → stars pop.
- `show = false` → every layer goes back to Off/Hidden, **rewound**.
- Next win: switch it on again → everything replays from the beginning.

The game switched `show` off when the popup closed, and flicked it off and on again if it was somehow still on when a new win came. After the fix, the replay test popped all three stars again. ✅ (The C# copy keeps the same idea: `Play` always starts from frame 0, and `Stop` resets the hidden pose.)

> 💡 **The lesson works everywhere:** a *trigger* is for "something happened once" (a hit, a click). A *boolean* is for "something is currently true" (the popup is open). Choosing the right one avoids a whole family of bugs, in Rive, in Unity's Animator, and in your own state machines.

---

## 7. Timelines: making things move

Timelines count in **frames at 60 frames per second**: 60 frames = 1 second. Each timeline has **keyed objects** (what moves), **keyed properties** (which property: `scaleX`, `rotation`, `opacity`…), and **keyframes** (values at frames).

| Timeline | Frames | What it does |
|---|:---:|---|
| `Spin` | 240 (loops) | Rotates the rays from 0 to 0.3927 radians (22.5°) |
| `Hidden` | 1 | Everything at scale 0 or invisible |
| `Reveal` | 45 | The ribbon springs open, the sockets and glow fade in |
| `Star N Off` | 1 | Star N at scale 0 |
| `Star N Pop` | 66 / 84 / 102 | Star N slams in, its sparkles burst, it fires `starLanded` |

> 🔁 **A seamless loop trick:** the sunburst has 16 rays, so rays are 360° ÷ 16 = 22.5° apart. Spinning exactly 22.5° makes the last frame look **identical** to the first, so the loop has no visible jump. (Rotation in RML is in **radians**: 22.5° = π/8 ≈ 0.3927.)

### A storyboard of "Star 1 Pop"

| Frame | | What's happening |
|:---:|---|---|
| 0–21 | ![](images/m2/rive-1-ribbon-springs.png) | **Waiting.** Scale 0, invisible. Meanwhile the Reveal layer has opened the ribbon |
| 21–30 | ![](images/m2/rive-2-star-slams.png) | **The slam.** The star appears at **2.2× size**, fades in, and shrinks into its socket while spinning from −86° to −17°. The easing is **cubic ease-in**: slow at first, faster and faster, like something falling towards the camera |
| 30 | ![](images/m2/rive-3-squash.png) | **Impact.** Squashed: 1.15 wide, 0.8 tall (here star 2's impact at frame 48). The sparkles burst outwards. **`starLanded` fires** → the game plays a "ding" |
| 30–56 | ![](images/m2/rive-4-three-stars.png) | **Settle.** An **elastic** ease wobbles it back to 1.0, like jelly |

Each part is an animation principle you can name:

- **Anticipation and timing:** stars wait their turn, so each one gets its own moment.
- **Ease-in for a fall, elastic for the landing:** heavy things speed up as they fall and wobble when they hit.
- **Squash and stretch:** wider and shorter on impact sells the force (the same idea as the landing gems in Milestone 1).
- **Follow-through:** the sparkles keep going after the star has stopped.
- **Contrast:** each star lands a little later, and the stars on the sides are smaller than the middle one.

### Interpolation: how the in-between frames are filled

A keyframe's `interpolationType` says how to travel **from it to the next** keyframe:

| Type | Looks like | Where we used it |
|---|---|---|
| `hold` *(the default)* | No movement, then a jump at the next keyframe | "Stay invisible until frame 21" |
| `linear` | Constant speed (robotic) | The sunburst spin (constant is right for a loop) |
| `cubic` | A smooth curve you shape with 4 numbers (`x1 y1 x2 y2`) | The slam (ease-in), fades (ease-out) |
| `elastic` | Overshoots and wobbles back | The squash settle, the ribbon opening |

The `cubic` numbers **are a cubic Bezier curve**, the same family as the curve the goal gems fly on. `x1="0.55" y1="0" x2="1" y2="0.45"` is an ease-in (starts flat, ends steep). The ribbon's `0.34, 1.56, 0.64, 1` goes **above 1**, which means it overshoots: that's "ease-out-back", the same as `Easing.EaseOutBack` in our C#. In the Editor you see these as a little curve with two handles you can drag.

> ⚠️ Because `hold` is the default, forgetting `interpolationType` makes a value **jump** instead of move. If something in the Editor "teleports", check the keyframe's interpolation first.

---

## 8. Talking to the game: view model, binding, events

### The view model: the file's "public controls"

```xml
<ViewModel name="WinScreen">
    <ViewModelPropertyNumber  name="stars"/>    how many stars (0 to 3)
    <ViewModelPropertyBoolean name="show"/>     true = play, false = hide and rewind
    <ViewModelPropertyString  name="title"/>    the ribbon text
</ViewModel>
```

Think of it as a **remote control** for the animation with three buttons. The game presses them **by name**, so the names are a contract: if you rename `stars` in the Editor, the game can't find it anymore.

The view model is used in two ways inside the file:

- **Conditions** read it: "go to Pop when `show` is true and `stars` ≥ 1" ([section 6](#6-the-state-machine-the-brain)).
- **Bindings** display it: the ribbon text is **bound** to `title`, so it always shows whatever the game wrote.

### Events: the file talks back

```xml
<Event name="starLanded"/>
...
<!-- inside "Star 1 Pop": -->
<KeyedObject objectId="0:130">                                ← the event
    <KeyedProperty property="trigger"><KeyFrameCallback frame="30"/></KeyedProperty>
</KeyedObject>
```

An event is keyed on a timeline like any other property. When playback passes frame 30, Rive reports `starLanded` to the game. That's how the "ding" lands **exactly** on the impact, even if you re-time the animation later: the sound follows the animation, not a guessed delay in code.

This is the **observer pattern** again (Milestone 1's big idea #2), crossing from Rive into C#.

---

## 9. The free-plan splash, and why the game plays its own copy

Files published from a **free** Rive account show a short **Rive splash** (a black box with "RIVE") the first time they play, for about 1.5 seconds. That's Rive's watermark, and it's how the free plan works. Rive's paid **Cadet** plan publishes files without it.

In v0.3 the game played the published `.riv` file, so the splash appeared on the first win. We didn't want to pay for Cadet yet, and **hiding or cutting out the splash would break Rive's terms**, so that was never an option. Instead:

> **Rive is now our design tool, and the game plays its own copy of the animation, written in C#.**

The celebration was designed in Rive, and every number that makes it look and move the way it does is in [`win_stars.rml`](../Rive/win_stars.rml): positions, sizes, colours, keyframes, easing curves. Those numbers are **our** design. We copied them into Unity code ([`WinCelebration.cs`](../Assets/Scripts/UI/WinCelebration.cs)), so the game no longer loads a `.riv` file or Rive's runtime at all. No Rive file, no Rive splash. (It's the same thing as sketching a screen in Figma and then building it in code.)

| | Playing the `.riv` (v0.3) | Our own copy (now) |
|---|---|---|
| Rive splash | Yes, on the free plan | **None**: nothing from Rive is shipped |
| Extra package in the game | Rive's Unity runtime | None |
| Change the design | Edit in Rive, publish, copy the file in | Try it in Rive, then copy the changed numbers into C# |
| What you learn | How to use a Rive file | How an animation tool works **inside** (keyframes, easing, state machines) |

If you ever want Rive's runtime back (for example, for animations that are too complex to copy by hand), the Cadet plan removes the splash. Plans change, so check [rive.app/pricing](https://rive.app/pricing), including what each plan says about commercial use.

---

## 10. From Rive to Unity: how the copy works

Every idea in the Rive file has a small Unity version. This is the most useful part of this guide for learning, because it shows what Rive does **under the hood**.

| Rive | Unity copy | File |
|---|---|---|
| Artboard, 720 × 640 | One `RectTransform` of 720 × 640, scaled 1.25× | `WinCelebration.Create` |
| Shapes, fills, strokes, gradients | Pictures painted pixel by pixel with signed distance functions | [`CelebrationArt.cs`](../Assets/Scripts/UI/CelebrationArt.cs) |
| Node (group) | A parent `RectTransform`; a `CanvasGroup` fades it | `Sockets`, `Burst 1–3` |
| Draw order: **first** = on top | Unity UI: **last** child = on top, so the list is reversed | `WinCelebration.Build` |
| Timeline + keyframes + interpolation | `KeyframeTrack`: same frames, same values, same curves | [`KeyframeTrack.cs`](../Assets/Scripts/UI/KeyframeTrack.cs) |
| `cubic` interpolation | `Easing.CubicBezier(x1, y1, x2, y2, t)` | [`Easing.cs`](../Assets/Scripts/UI/Easing.cs) |
| `elastic` interpolation | `Easing.ElasticOut(t, amplitude, period)` | `Easing.cs` |
| State machine (`show`, `stars ≥ N`) | `Play(stars, title)` and `Stop()`, plus `i < starsToShow` per star | `WinCelebration` |
| Event `starLanded` | C# event `WinCelebration.StarLanded`, fired when a landing frame is passed | `WinCelebration.Update` |
| Text bound to `title` | A `Text` whose `.text` is set in `Play` | `WinCelebration.Play` |

### Timelines become keyframe tracks

Here is star 1's squash in the Rive file:

```xml
<KeyedProperty property="scaleY">
    <KeyFrameDouble value="0"   frame="0"/>
    <KeyFrameDouble value="2.2" frame="21" interpolationType="cubic">
        <CubicEaseInterpolator x1="0.55" y1="0" x2="1" y2="0.45"/>
    </KeyFrameDouble>
    <KeyFrameDouble value="0.8" frame="30" interpolationType="elastic">
        <ElasticInterpolator easingValue="easeOut" amplitude="0.6" period="0.4"/>
    </KeyFrameDouble>
    <KeyFrameDouble value="1"   frame="56"/>
</KeyedProperty>
```

and here it is in C#, number for number:

```csharp
starScaleY[0] = new KeyframeTrack()
    .Hold(0, 0f)                                // hidden until frame 21
    .Cubic(21, 2.2f, 0.55f, 0f, 1f, 0.45f)     // appear big, then fall (ease-in)...
    .Elastic(30, 0.8f, 0.6f, 0.4f)             // ...squash on impact, wobble back...
    .Key(56, 1f);                               // ...to normal size
```

Every frame, `KeyframeTrack.Evaluate(frame)` finds the two keyframes around the current frame, works out how far between them we are (0 to 1), bends that with the first keyframe's curve, and blends the two values. **That is all a timeline is.**

### Three translation traps

Rive and Unity disagree on three things, and each one would flip or warp the animation:

- **y points down in Rive, up in Unity.** Rive's (196, 342) becomes Unity's (196, −342), from the top-left corner. (`WinCelebration.Place`)
- **Rive angles are radians, turning clockwise. Unity's are degrees, turning anticlockwise.** So −0.3 rad in Rive becomes +17.2° in Unity. (`WinCelebration.RiveAngle`)
- **Rive colours are ARGB** (`FF9A4A00` = opaque brown), Unity's `Color` is RGBA. (`CelebrationArt.Argb`)

### The state machine becomes a switch

The five Rive layers come down to: "showing or hidden?" plus "is this star earned?". `Play` sets the time back to 0 and switches on; `Stop` switches off and resets the hidden pose. Because `Play` always starts from 0, the replay bug from [section 6](#the-bug-that-taught-us-doorbells-vs-light-switches) can't happen here.

### Making changes

1. **Experiment in Rive** (the [exercises](#11-exercises-in-the-rive-editor)): it's the fastest way to *see* an idea, with handles to drag and instant playback. To open the design in the Editor, publish once with `rive . --publish --rev=build/gem-kingdom-fx.rev` inside `Rive/` and import the `.rev`. (Publishing from the free plan is fine for this: the file stays on your computer as a sketch.)
2. **Copy the numbers you changed into C#.** Keyframe timings and values go in `WinCelebration.BuildTimelines`; colours and shapes go in `CelebrationArt`. Keep `win_stars.rml` in step if you want git to remember the design.
3. Press Play in Unity, win a level, and compare.

---

## 11. Exercises in the Rive Editor

Do these in the Rive Editor (open the design as described in [Making changes](#making-changes)). Each one teaches one idea. Then, if you like the result, copy your new numbers into the C# version so the game shows it too. When you've done one, say "I did Rive exercise 2" and we'll update [LEARNING.md](../LEARNING.md).

1. **Explore** *(no changes).* Open the `.rev`. Click each of the five layers in the state machine and find the conditions on the arrows. Click a star in the hierarchy and find its Shine, Bevel and Body. Set `show` on and off and `stars` to 1, 2, 3 in the test panel.
2. **Recolour** → *fills and gradients.* Make the stars silver or ruby red by changing the three gradient stops of each star's Body. Keep the top light and the bottom dark so it still looks 3D.
3. **Re-time** → *keyframes and timing.* In `Star 2 Pop` and `Star 3 Pop`, move all the keyframes (and the `starLanded` key) a few frames earlier or later. Does a shorter gap feel more exciting or more rushed?
4. **Change the feel of the slam** → *interpolation.* On star 1's scale keyframe at frame 21, swap the cubic ease-in for `linear`. Then try ease-out. Which one feels heavy? Why?
5. **Bigger squash** → *squash and stretch.* At frame 30, try scaleX 1.3 and scaleY 0.65. Find the most you can do before it looks silly.
6. **Add a sparkle** → *shapes and draw order.* Add a seventh sparkle to `Burst 2`, and key its opacity and scale like the others. Then move it to the bottom of the hierarchy and see it disappear behind the star.
7. **Wobbly ribbon** → *a new looping timeline + a new layer.* Make a looping timeline that rotates the Ribbon node from −0.02 to 0.02 radians and back over 2 seconds (cubic ease-in-out). Add a sixth layer, `Ribbon Idle`, that plays it. *Bonus:* only play it while `show` is true.

---

## 12. Things to know

- **Performance:** the C# copy is ordinary UI images (about 3 MB of textures, painted once at start-up). If you ever bring Rive's runtime back, note that each Rive panel draws into its own texture: a few on screen is fine, dozens isn't. We'll test on a real phone in Milestone 5.
- **Never make the rules wait for an animation.** The `GameManager` decides the win and the stars; the celebration only shows them.
- **The RML format is young.** The command-line tool is version 1.15. Exact names can change between versions, so check Rive's docs when upgrading.
- **Licence:** see [section 9](#9-the-free-plan-splash-and-why-the-game-plays-its-own-copy). The game uses Lilita One under the SIL Open Font License; its licence text is in `Rive/fonts/` and `Assets/Resources/Fonts/`.

### Rive and your learning roadmap

| [LEARNING.md](../LEARNING.md) topic | Where Rive teaches it |
|---|---|
| Computer Animation | Keyframes, timing, squash and stretch, anticipation, follow-through ([section 7](#7-timelines-making-things-move)) |
| Curve, Bezier | Cubic interpolation is a cubic Bezier curve: you'll see the handles in the Editor, and `Easing.CubicBezier` does the same maths in C# ([section 10](#10-from-rive-to-unity-how-the-copy-works)) |
| State Machine | Five layers, states, conditions; triggers vs booleans ([section 6](#6-the-state-machine-the-brain)) |
| *Extra:* UI/UX design | Designing a reward moment that tells the player how well they did |
