# Milestone 2: Goal Fly-in & Board Polish (v0.3): what changed, and why

> **In one sentence:** you can now *see* yourself getting closer to winning. Goal gems fly into their counters, points pop up where you matched, the game warns you when moves are running out, big combos hit with a tiny freeze, and winning plays a real designed celebration, designed in **Rive** and played by our own code.

This file explains what was built, **why** it was built that way, and the game-dev ideas behind it, written for someone new to game development. For Rive itself, there's a separate full walkthrough: **[docs/RIVE.md](../RIVE.md)**. At the end of this file you'll find **What you can tick** and **Exercises** for turning 📖 topics into 🛠️.

---

## 🎮 Try it first

1. Open the project in Unity and press **▶ Play**.
2. Watch and listen for:
   - Match a gem that's in your **goal**: the gem lifts, then **flies on a curve** into its counter at the top. The counter **bounces and ticks down** the moment it arrives, with a little rising "tick".
   - Every match shows **"+30"**, "+80"… floating up from where it happened. Cascades use brighter colours and bigger numbers.
   - Watch the **top edge of the board**: new gems now **slide in from behind the edge** instead of appearing in mid-air above it.
   - Get down to **3 moves**: a ribbon says **"Only 3 moves left!"**, a warning sound plays, and the moves counter starts to **beat like a heart**.
   - Make an **"Amazing!"** combo: the board **freezes for a blink** (0.05 s) before carrying on.
   - **Win a level:** a sunburst spins up, a purple ribbon springs open with **"LEVEL 5 COMPLETE!"**, and up to **three gold stars slam into their sockets** one by one, each with a "ding" a step higher. The score **counts up** from 0.
3. While playing, click **HitStop** in the Hierarchy to change the freeze lengths live.

> 💡 **No "RIVE" box any more.** The first version of the celebration played a published Rive file, which on Rive's free plan shows a black "RIVE" splash. The celebration is now played by our own C# code, built from the same Rive design, so nothing from Rive ships with the game (see section 7 below).

---

## 🧠 Big idea #1: "always know how close you are"

The milestone's *done when* test was: **you always know how close you are to winning just by glancing at the screen.** Everything in this milestone serves that:

| Question in the player's head | What answers it now |
|---|---|
| "Did that match count towards my goal?" | The gem **physically flies** into the counter |
| "How many do I still need?" | The counter **bounces** on every change, and becomes a ✔ when done |
| "Was that a good move?" | **"+80"** at the spot, bigger for cascades |
| "Am I running out?" | **"Only 3 moves left!"** + the heartbeat |
| "How well did I do?" | **1 to 3 stars**, and the score counting up |

This is the **"Clear short goals"** and **"Just one more"** pillars from the roadmap. "Only 2 left!" makes the player lean in. That near-miss tension is what makes match-3 games hard to put down. (We keep it honest: the warning tells the truth, and nothing is hidden or faked.)

## 🧠 Big idea #2: the model decides, the view catches up

There's a tricky problem with flying gems. When you match 3 rubies, the **GameManager** (the *model*, the rules) counts them **instantly**. But the gems take about half a second to fly to the counter. If the counter changed instantly, it would tick down **before** the gem arrives, which looks wrong.

The fix: the counter shows **what's left + what's still flying**.

```
shown = remaining + inFlight
```

- The match happens: `remaining` drops by 3, `inFlight` goes up by 3, so `shown` doesn't change yet.
- Each gem arrives: `inFlight` drops by 1, so `shown` ticks down by 1, and the counter bounces.

The **rules** never wait for animations: the GameManager already knows you have 3 more rubies, and it can declare a win straight away. Only the **picture** (the view) catches up. That's why the win popup waits until every flying gem has landed: the game had already won, but we let the show finish first. This "model vs view" split is the same idea as in [GUIDE chapter 6](../GUIDE.md).

---

## 1. Goal gems fly on a curve 🪄

![Three red gems mid-flight towards the goal counter](../images/m2/game-goal-flyers.png)

**What you'll see:** each matched goal gem swells up for a moment, then flies along a **curved arc** into its counter, shrinking and tilting as it goes.

**Why a curve?** A straight line looks mechanical, like a robot moving it. Real thrown things travel in arcs. A curve also lets several gems fly at once without stacking on top of each other: each one gets a slightly different bend.

**How it works: the quadratic Bezier curve.** A Bezier curve needs three points:

```
                    p1  (the "magnet")
                   ·
                ·     ·
             ·           ·
          ·                 ·
   p0  ●                       ● p2
 (start)                     (end)
```

The curve starts at `p0`, ends at `p2`, and gets **pulled towards** `p1` without touching it. The formula ([`Bezier.Quadratic`](../../Assets/Scripts/UI/Bezier.cs)):

```
B(t) = (1-t)²·p0  +  2(1-t)t·p1  +  t²·p2        t goes from 0 to 1
```

At `t = 0` only `p0` counts; at `t = 1` only `p2` counts; in between, all three blend. That's it. Rive's easing curves, Photoshop's pen tool, and fonts are all made of Bezier curves.

**The flight has two beats** ([`GoalFlyer.Update`](../../Assets/Scripts/UI/GoalFlyer.cs)):

1. **Lift (0.1 s):** the gem swells to 130% with an ease-out-back overshoot. This is *anticipation*: the eye notices it before it moves.
2. **Travel:** it moves along the curve. The magnet `p1` is the midpoint pushed **sideways by a random 25–45% of the distance**, to a random side. The trip takes **0.38–0.6 s depending on distance**, so nearby gems don't crawl and far ones don't teleport. It uses **SmoothStep** easing: quick to get going, then it glides in.

Several gems matched in the same frame **leave 0.035 s apart**, so they look like a stream instead of a clump.

**From the board to the UI.** The gems live in the *world* (units), but the counter lives on the *UI canvas* (pixels). [`GameUI.WorldToCanvas`](../../Assets/Scripts/UI/GameUI.cs) converts: world → screen (with the camera) → canvas position. The flying gem is a UI copy; the real gem has already shattered.

🎓 **Roadmap topics:** Bezier, Curve, Computer Animation

🎛️ **Try:** in `GoalFlyer.Launch`, change `0.25f, 0.45f` to `0.8f, 1.0f`. The arcs become wild loops.

---

## 2. The counter bounces and ticks 🎯

**What you'll see:** each time a gem lands, the counter's number drops by 1 and the counter **punches** bigger, then springs back. When it hits 0 it turns into a ✔ with a bigger punch.

**How it works:** this re-uses `UiSpring` from the title screen work: a tiny spring simulation. `Kick(4)` gives it a shove, and the spring wobbles back to rest by itself. The goal-complete kick is `9`, so the end of a goal feels bigger (the **contrast** rule from Milestone 1).

**The tick sound** ([`SoundManager.OnGoalGemArrived`](../../Assets/Scripts/Audio/SoundManager.cs)): if gems arrive within 0.25 s of each other, each tick is **one step higher on the pentatonic scale**. A stream of 5 gems plays a little rising run, the same trick as the cascade chimes in Milestone 1.

---

## 3. Floating score popups ➕

**What you'll see:** "+30" rises and fades where you matched. Cascade steps get bigger text and different colours (cream, gold, sky blue, pink).

**How it works** ([`FloatingScore.Show`](../../Assets/Scripts/UI/FloatingScore.cs)): a text pops in (0.18 s, ease-out-back), rises 130 pixels and fades out over 0.95 s, then destroys itself. It fades with a **CanvasGroup**, a component that sets the transparency of a whole UI object and its children at once.

**Why:** score went up in the corner before, but your eyes were on the board. Putting the feedback **where you're looking** is a key UI rule.

---

## 4. Sprite mask: gems slide in from the edge ✂️

![A new gem half-hidden as it slides in under the board's top edge](../images/m2/game-sprite-mask.png)

**What you'll see:** new gems used to appear above the board and fall in, floating over the background. Now they **appear from behind the board's top edge**, as if the board were a window.

**How it works: clipping with the stencil buffer.** [`BoardManager.CreateGemMask`](../../Assets/Scripts/Board/BoardManager.cs) adds a **SpriteMask** the size of the board. Each gem's `SpriteRenderer` is set to **Visible Inside Mask** ([`Gem.Init`](../../Assets/Scripts/Tiles/Gem.cs)).

Under the hood, the graphics card has a hidden extra image the size of the screen called the **stencil buffer**. It doesn't hold colours, only small numbers, one per pixel:

1. The mask is drawn **first**, but invisibly: it only writes "1" into the stencil buffer where the board is.
2. Each gem pixel is then **checked**: "is the stencil 1 here?" If not, the pixel is thrown away.

So a gem above the board is simply not drawn, pixel by pixel. That's **clipping**. Stencils are how games do portals, mirrors, scroll views and "see the player through walls" outlines.

> 💡 The mask uses Unity's built-in 1×1 white texture stretched to the board size, so no new image file was needed.

### 🐞 The all-green board: a bug you found

After the milestone was finished, you pressed Play in the Unity editor and got a board where **every gem was a green diamond**. Here's how it was tracked down. The same steps work for most "it looks wrong" bugs:

1. **Is the data wrong, or only the picture?** The board generator *can't* make an all-green board: it rerolls any gem that would complete a line of three. A temporary script logged every gem's type and sprite in Play mode. The data was fine (Rubies, Topazes, Sapphires…), so the **drawing** was wrong.
2. **Where does it happen?** The Windows build drew the gems correctly; only the **editor** got it wrong, and a fresh editor reproduced it every time (all stars once, all red squares another time).
3. **What changed?** The only new thing on board gems in this milestone was the mask. With `maskInteraction` switched off, the colours came back. So: **in the Unity 6.7 editor, masked sprites that each use a different texture are all drawn with one of those textures.** That's a bug in Unity's rendering, not in the game's rules.
4. **The fix:** keep the mask, and give the gems **one shared texture**. [`GemSpriteFactory.CreateGemAtlas`](../../Assets/Scripts/Tiles/GemSpriteFactory.cs) paints all five gems side by side into a single texture (a **sprite atlas**), and each gem sprite is a rectangle of it. With only one texture there's nothing to mix up. Atlases are what commercial games use anyway, because the GPU can draw sprites that share a texture in one batch ([GUIDE ch. 14](../GUIDE.md#14-drawing-gems-without-image-files)).

Checked afterwards in the editor, two Play sessions in a row with the mask on: every gem showed its own colour and shape.

🎓 **Roadmap topics:** Clipping, Stencil, Texture (atlas)

---

## 5. "Only 3 moves left!" and the heartbeat 💓

![The "Only 3 moves left!" ribbon over the board](../images/m2/game-moves-warning.png)

**What you'll see:** when you reach 3 moves, a ribbon slides in saying **"Only 3 moves left!"** (or **"Last move!"** at 1), with a warning sound. The moves counter then **pulses every 0.65 s**, like a heartbeat, until the level ends.

**How it works:**

- [`GameManager.UseMove`](../../Assets/Scripts/Core/GameManager.cs) fires a new event, `LowMovesReached`, exactly once, when `MovesLeft` reaches `lowMovesWarning` (3, editable in the Inspector under **Tension**).
- [`MovesWarning.Show`](../../Assets/Scripts/UI/MovesWarning.cs) slides the ribbon in with ease-out-back, holds it for 1 second, then slides it out with **ease-in-cubic** (slow start, fast exit: things *leaving* should accelerate away).
- The heartbeat is in `GameUI.Update`: every 0.65 s it kicks the moves counter's spring.

**Why:** tension. The heartbeat is subtle on purpose: it nags without shouting, the way a ticking clock does.

---

## 6. Hit-stop: a tiny freeze on big combos ⏸️

**What you'll see:** on "Amazing!" the board freezes for 0.05 s; on "Spectacular!" for 0.08 s. You barely notice it, but the combo feels **heavier**.

**Why:** fighting games freeze for a few frames on every heavy punch. The brain reads the pause as *impact*. It came from the **game-feel skill** installed in v0.2.2.

**How it works** ([`HitStop.cs`](../../Assets/Scripts/Feel/HitStop.cs)): Unity has a global game speed, `Time.timeScale` (1 = normal, 0 = frozen). Anything that moves using `Time.deltaTime` slows with it. HitStop sets it to 0.05 for a moment.

That sounds simple, but it's easy to get **stuck frozen**. The skill's rules, and how we follow them:

| Rule | Why | In the code |
|---|---|---|
| **One owner** of `timeScale` | Two scripts changing game speed would fight | Only `HitStop` touches it |
| Count the freeze in **real time** | A timer counting *game* time barely moves while the game is frozen | `Time.realtimeSinceStartupAsDouble` |
| Overlapping hits **share one deadline** | Otherwise hit #1 ends the freeze in the middle of hit #2 | `until = Max(until, now + duration)` |
| **Always restore** | If the object is disabled mid-freeze, the game must not stay frozen | `Restore()` in `OnDisable` |

**And the opposite side:** things that *should* keep moving during a freeze now use **unscaled time** (`Time.unscaledDeltaTime`): camera shake (so it doesn't freeze off-centre), combo callouts, flying gems, score popups, the warning ribbon. That's why the UI stays smooth while the board pauses.

🎓 **Roadmap topics:** Computer Animation (timing), *extra:* game feel

---

## 7. The level-complete celebration: designed in Rive, played by our code ⭐

![The celebration on the win popup: three gold stars over a purple ribbon](../images/m2/game-win-celebration.png)

**What you'll see:** a golden sunburst fades in and turns slowly; a purple ribbon springs open with the level number; then each earned star **falls from above, spinning, slams into its socket with a squash**, and throws a ring of sparkles. Stars you didn't earn stay as dark sockets.

![Star 1 at the moment of impact, sparkles flying](../images/m2/game-star-slam.png)

*Half a second in: star 1 has just slammed into its socket (squashed, sparkles flying); stars 2 and 3 are still on their way.*

**Why design it in Rive?** Rule of thumb from RIVE.md: *if a designer would draw it, design it in Rive; if the game rules decide where it goes, use code.* The flying gems go where the rules say, so they're code. The celebration is a designed moment, so it was designed in Rive ([`Rive/win_stars.rml`](../../Rive/win_stars.rml)): shapes, colours, keyframes and easing, tested frame by frame with Rive's tools.

**Why does the game play its own copy?** At first the game played the published Rive file. On Rive's free plan that file shows a black "RIVE" splash the first time it plays, and the paid Cadet plan is the only allowed way to remove it. So we **rebuilt the same animation in C#**, using the numbers from our Rive design. The game no longer ships any Rive file or Rive runtime, so there's no splash, and you get to see how an animation tool works on the inside. Full story: [RIVE.md § 9–10](../RIVE.md#9-the-free-plan-splash-and-why-the-game-plays-its-own-copy).

**How it works:**

```
 GameManager ── "Won! 2 stars" ──▶ GameUI.ShowPopup
                                       │
                                       ▼
                         WinCelebration.Play(2, "LEVEL 2 COMPLETE!")
                                       │  every frame, time → frame number (60 per second)
                                       ▼
              KeyframeTrack.Evaluate(frame) for each scale, angle and fade
              (the same keyframes and easing curves as the Rive timelines)
                                       │  ribbon springs open, star 1 slams, star 2 slams
                                       ▼  a landing frame (30, 48, 66) has just passed
          WinCelebration.StarLanded ──▶ SoundManager: ding!
```

- **The game decides** how many stars. **The celebration decides** how it looks.
- Losing doesn't use the celebration: a lost level keeps the plain ribbon and the "gems to go" message. A celebration should only celebrate.
- It runs on **unscaled time**, so a hit-stop freeze can't pause it.

**Where the files live:**

| File | What it is |
|---|---|
| [`Rive/win_stars.rml`](../../Rive/win_stars.rml) | The **design**: the celebration written as Rive text (shapes, timelines, state machine) |
| [`WinCelebration.cs`](../../Assets/Scripts/UI/WinCelebration.cs) | Builds the pieces and plays the timelines; fires `StarLanded` |
| [`KeyframeTrack.cs`](../../Assets/Scripts/UI/KeyframeTrack.cs) | A tiny timeline: keyframes with hold, linear, cubic and elastic curves |
| [`CelebrationArt.cs`](../../Assets/Scripts/UI/CelebrationArt.cs) | Paints the star, socket, sparkle, sunburst, glow and ribbon from the Rive shapes |
| [`Easing.cs`](../../Assets/Scripts/UI/Easing.cs) | `CubicBezier` and `ElasticOut`, Rive's two curves |

🎓 **Roadmap topics:** Computer Animation (keyframes, squash and stretch), Curve and Bezier (cubic-bezier easing), State Machine (show / hidden), Geometry (signed distance functions)

---

## 8. Star rating and the score count-up 🏆

**Stars:** [`GameManager.StarsFor`](../../Assets/Scripts/Core/GameManager.cs) uses a simple first rule:

| You won with… | Stars |
|---|:---:|
| at least **25%** of your moves left | ⭐⭐⭐ |
| at least **10%** | ⭐⭐ |
| less, **or** you used the "+5 moves" second chance | ⭐ |

This is **provisional**: Milestone 4 replaces it with score targets measured by the level bot. It's here now so the celebration has something real to show.

**Count-up:** the score in the popup counts from 0 up to your score over 1.1 s, starting 0.4 s after the popup opens. It uses **ease-out-cubic**: fast at first, slowing as it reaches the total, so the final number "lands". Watching a number grow is one of the oldest reward tricks in games (and in slot machines, which is why we keep it short and only use it for real scores).

---

## 9. New sounds 🔊

All still generated with maths in [`SoundSynth.cs`](../../Assets/Scripts/Audio/SoundSynth.cs), no audio files:

| Sound | When | Trick |
|---|---|---|
| `GoalTick` | A goal gem lands in its counter | Climbs the pentatonic scale in a stream |
| `Star` | Each celebration star lands (`WinCelebration.StarLanded`) | Pitches 0, +4, +7 semitones: the three notes of a **major chord**, so the three stars play a happy chord one note at a time |
| `Warning` | "Only 3 moves left!" | Two falling notes, like a gentle "uh-oh" |

---

## 🧪 How this was tested

Claude built a real Windows copy of the game and let a temporary bot play it, taking screenshots and logging events (the bot was deleted afterwards, as always):

- **Goal fly-in:** 105–111 gems arrived per run; screenshots caught them mid-arc; counters only ticked as each gem arrived. ✅
- **Hit-stop:** 15–28 combos of "Amazing!" or more per run; the longest freeze measured 83 ms (one 0.08 s freeze plus a frame); after every freeze, the game speed was exactly back to 1. ✅
- **Rive design:** in the Rive tool, show → hide → show replayed all three stars from the start (this caught a real bug, see [RIVE.md § 6](../RIVE.md#6-the-state-machine-the-brain)). ✅
- **The C# celebration** (after it replaced the Rive file): two wins in a row, then 1 and 2 stars played directly. Stars landed at 0.50, 0.80 and 1.10 s, the Rive design's frames 30, 48 and 66. Each win fired exactly as many `StarLanded` events as stars; the replay started from the beginning; "LEVEL 123 COMPLETE!" fitted the ribbon; no "RIVE" splash; game speed back to 1 at the end. ✅
- **Count-up:** the popup's score read 4 → 7,360 → 8,648 → 8,650 over time. ✅
- **Mask, warning, lose screen:** checked by screenshot. ✅
- **No errors** in any log. ✅
- **Editor check (added after the all-green bug):** the bot didn't run the game *inside the editor*, which is how the bug slipped through. After the atlas fix, the game was played twice in a fresh editor with the mask on: correct gems both times. ✅

One thing the bot found that isn't a bug: a Windows build **pauses when its window loses focus** (Unity's "Run In Background" setting is off). The test switched it on just for itself, so that stray clicks elsewhere couldn't freeze the test.

---

## ✅ What you can tick

**In [ROADMAP.md](../../ROADMAP.md):** all Milestone 2 tasks are ticked. The last check is yours: play three levels and ask yourself the *done when* question, "do I always know how close I am to winning just by glancing?" If anything feels too slow, too fast or too loud, say so and we'll tune it.

**In [LEARNING.md](../../LEARNING.md)**, these topics are now in the code (📖):

| Topic | Where to read it |
|---|---|
| Bezier | `Bezier.Quadratic`, used by `GoalFlyer.Update` |
| Curve | `Easing.cs` (SmoothStep, EaseInCubic, EaseOutCubic, **CubicBezier**, **ElasticOut**), used by `KeyframeTrack` |
| Clipping, Stencil | `BoardManager.CreateGemMask`, `Gem.Init` (`maskInteraction`) |
| Computer Animation | `GoalFlyer`, `FloatingScore`, `MovesWarning`, `HitStop`, `KeyframeTrack`, `WinCelebration`, and the Rive design |
| State Machine | `Rive/win_stars.rml`: the `Main` state machine with five layers; its C# version is `WinCelebration.Play` / `Stop` |

They're 📖, not 🛠️, because Claude wrote them. Do the exercises below (and the Rive ones in [RIVE.md § 11](../RIVE.md#11-exercises-in-the-rive-editor)) to earn 🛠️.

---

## 🏋️ Exercises: earn your 🛠️

1. **Wild arcs** *(warm-up).* In `GoalFlyer.Launch`, make the bend bigger (`0.8f, 1.0f`). Then make it 0. Which do you like? Why does 0 look worse?
2. **Draw the curve** → *Bezier.* In `GoalFlyer`, add `Debug.DrawLine` calls between 10 points of `Bezier.Quadratic(start, middle, end, i / 10f)` and watch the Scene view during Play mode.
3. **Cubic Bezier** → *Bezier, Curve.* Add `Bezier.Cubic(p0, p1, p2, p3, t)` to `Bezier.cs`. *Hint:* `(1-t)³p0 + 3(1-t)²t p1 + 3(1-t)t² p2 + t³ p3`. Use it with two magnets for S-shaped flights.
4. **Peek outside the window** → *Clipping, Stencil.* In `Gem.Init`, change `VisibleInsideMask` to `VisibleOutsideMask`. Play. What do you see, and why?
5. **Earlier warning** *(Inspector).* On the GameManager, set **Low Moves Warning** to 5. Then look at `UseMove` and explain why the warning fires only once.
6. **Feel the freeze** → *timing.* On **HitStop**, set Amazing Duration to 0.3. Play until "Amazing!". Too much? Find the longest freeze that still feels good.
7. **Rive exercises:** see [RIVE.md § 11](../RIVE.md#11-exercises-in-the-rive-editor) (change the star colours, add a sparkle, re-time the stars).
8. **Re-time the stars in C#** → *Computer Animation, Curve.* In `WinCelebration`, change `StarStagger` from 18 to 10, then to 30. Which gap feels most exciting? Then, in `BuildTimelines`, swap star 1's `.Cubic(appear, 2.2f, 0.55f, 0f, 1f, 0.45f)` for `.Linear(appear, 2.2f)`. Why does the slam lose its weight?
9. **Your own keyframe track** → *Computer Animation.* Make the ribbon wobble forever after it opens: build a `KeyframeTrack` from −0.02 to 0.02 and back over 120 frames (use `EaseOut`), and in `ApplyPose` set the ribbon's rotation from it, using `frame % 120`. (This is RIVE.md exercise 7, done in code.)

When you finish one, say "I did exercise 3" and we'll move the topic to 🛠️ in LEARNING.md.

---

## 📖 Glossary

| Word | Meaning |
|---|---|
| **Bezier curve** | A smooth curve defined by a start, an end, and "magnet" points that pull it |
| **Control point** | A Bezier magnet: the curve bends towards it but doesn't touch it |
| **Interpolate** | Fill in the in-between values from A to B (`t` from 0 to 1) |
| **Anticipation** | A small move *before* the main move, so the eye is ready (the gem's lift) |
| **Clipping** | Not drawing the parts of something that are outside an area |
| **Stencil buffer** | A hidden per-pixel layer of numbers the GPU uses to decide which pixels to keep |
| **SpriteMask** | Unity's 2D component that writes a shape into the stencil buffer |
| **Sprite atlas** | One texture holding many sprites side by side; each sprite is a rectangle of it |
| **Batch** | A group of sprites the GPU draws in one go; they must share a texture and material |
| **Hit-stop** | A very short freeze on impact, to make it feel heavy |
| **`Time.timeScale`** | Unity's global game speed: 1 normal, 0 frozen |
| **Unscaled time** | Real time that ignores `timeScale`; for UI that must keep moving |
| **CanvasGroup** | A UI component that fades (or blocks taps on) a whole group at once |
| **Model / view** | The rules (model) decide; the picture (view) shows it, and may lag a little behind |
| **Rive view model** | The named values a Rive file exposes to the game (`stars`, `title`, `show`) |
| **Rive event** | A message the Rive file sends back to the game (`starLanded`) |
| **Watermark (Rive)** | The "RIVE" splash the free plan adds to published files; why the game plays its own copy |
| **Keyframe track** | One animated number: a list of "at frame F, value V" plus how to travel between them |
| **Cubic-bezier ease** | An easing curve shaped by two handles (x1, y1, x2, y2), as in Rive, CSS and After Effects |
| **Elastic ease** | An easing curve that overshoots and wobbles back like a spring |
| **Port** | Rebuilding something made for one tool or platform in another (our Rive design → C#) |
