# Milestone 1: Gem Juice (v0.2): what changed, and why

> **In one sentence:** the rules of the game didn't change at all, but every action now *feels* better: gems fall with real gravity and bounce, shatter into spinning shards, the camera shakes on big combos, "Great!" words pop up, and everything makes a sound.

This file explains what was built, **why** it was built that way, and the game-dev ideas behind it, written for someone new to game development. At the end you'll find **What you can tick** and **Exercises** for turning 📖 topics into 🛠️.

---

## 🎮 Try it first

1. Open the project in Unity and press **▶ Play**.
2. Watch and listen for:
   - Gems **raining in** at the start. They speed up as they fall, stretch a little, then **squash and bounce** when they land.
   - Make a match: the gems **burst into spinning shards** and you hear a **chime**.
   - Make a line of **4 or 5**, or set off a **chain reaction**: a "**Good!**" / "**Great!**" / "**Amazing!**" / "**Spectacular!**" word pops up, the **camera shakes**, and each cascade step's chime is **one note higher**.
   - Try a swap that doesn't match: you hear a soft "nuh-uh".
   - Win or lose a level: a happy or sad little tune.
3. While playing, click **Board**, **Main Camera** or **SoundManager** in the Hierarchy to tweak values (gravity, bounciness, shake intensity, volume) **live**.

> ⚠️ Changes made in Play mode are lost when you stop. Note down the values you like, then set them again after stopping.
>
> 💡 `SoundManager` and the camera's `CameraShake` are added automatically when the game starts (see [GameFeelBootstrap](#extra-2-gamefeelbootstrap)). To have them in the scene permanently, so you can edit them outside Play mode, use the menu **Gem Kingdom → Rebuild Game Scene**.

---

## 🧠 Big idea #1: "juice" (game feel)

**Juice** means extra feedback that makes an action feel satisfying, without changing the rules. Match-3 games are mostly juice: matching three gems is simple, but the *sparkle, sound and shake* make you want to do it again.

Here is the Milestone 1 recipe. Every big moment gets feedback through **several senses at once**:

| You do… | You see | You hear | You feel |
|---|---|---|---|
| A normal match | Shards burst | Chime | n/a |
| A 4-line or a cascade | Shards + **"Good!"** | Chime + sparkle | Small shake |
| A huge chain | Shards + **"Amazing!"** | Rising chimes | Big shake |

Notice that **normal matches don't get the big effects**. If every match got fireworks, none of them would feel special. Giving the most feedback to the biggest moments is called *contrast* (or *restraint*), and it's one of the most important game-feel rules.

## 🧠 Big idea #2: events (the observer pattern)

The **BoardManager** doesn't play sounds, shake the camera or show text. It only **announces** what happened, through C# `event`s:

```
                        ┌──▶ SoundManager   (plays chimes)
BoardManager ── "MatchesCleared!" ──┼──▶ CameraShake    (shakes on combos)
                        └──▶ GameUI         (shows "Great!")
```

Each listener **subscribes** with `+=` when it's enabled and **unsubscribes** with `-=` when it's disabled:

```csharp
void OnEnable()  { board.MatchesCleared += OnMatchesCleared; }
void OnDisable() { board.MatchesCleared -= OnMatchesCleared; }
```

**Why this matters:** you can add or remove effects without touching the board. Delete `CameraShake` and the game still works, just without shaking. This is called *decoupling*, and it keeps big games from turning into spaghetti.

The "news report" that gets sent is [`MatchClearInfo`](../../Assets/Scripts/Board/MatchClearInfo.cs): which cascade step it was, how many gems, the longest line, the points, and a `ComboLevel` from 0 to 4 that says *how exciting* the moment was.

---

## 1. Real gravity and bounce 🪂

**What you'll see:** gems speed up as they fall, stretch while falling fast, then squash and bounce a little when they land.

**Why:** the old code used a fixed-time animation. It *looked* like gravity, but a gem couldn't bounce, because the animation didn't know how fast the gem was moving. Now each gem runs a tiny **physics simulation**, and bouncing comes almost for free.

**How it works.** Every frame, two lines of code do the physics ([`Gem.UpdateFall`](../../Assets/Scripts/Tiles/Gem.cs)):

```csharp
fallSpeed += gravity * dt;        // 1. gravity (a force) changes the SPEED
position.y -= fallSpeed * dt;     // 2. the speed changes the POSITION
```

`dt` (`Time.deltaTime`) is the time since the last frame, about 0.016 seconds at 60 FPS. Multiplying by it means the game behaves the same on fast and slow computers. This step-by-step method is called **Euler integration**, and almost every game physics engine is built on the same idea.

**Bouncing (restitution):** when a gem hits its cell, its speed flips upwards and only a fraction survives:

```csharp
float bounceSpeed = impactSpeed * bounciness;   // bounciness = 0.25 → keeps 25% of the speed
```

That fraction is the **coefficient of restitution**: 0 = a lump of clay, 1 = a perfect superball. Very small bounces are ignored so gems don't jitter forever.

**Capping the bounce with real physics:** a gem must never bounce into the gem above it. Physics says something thrown up at speed *v* rises to a height of *v² / 2g*. Turned around, the speed that reaches a height *h* is *v = √(2gh)*. That's exactly what `FallTo` calculates for `maxBounceSpeed`.

**Squash and stretch:** fast gems get taller and thinner, and landing gems get wider and flatter for a moment. This is one of Disney's *12 principles of animation*, and it makes solid objects feel bouncy and alive.

🎓 **Roadmap topics:** Force, Acceleration, Linear Velocity, Restitution, Dynamics, Computer Animation

🎛️ **Try in the Inspector (Board → Gravity):** set `Bounciness` to 0.5, set `Gravity` to 30 (moon gravity!), or set `Max Bounce Height` to 0.3.

---

## 2. Shattering gems 💥

**What you'll see:** matched gems swell for a split second, then burst into 7 spinning triangle shards in the gem's colour (plus a few white "sparkle" ones).

**Why:** a gem that just shrinks away feels like it *vanished*. Shards make it feel like it *broke*, and breaking things is satisfying.

**How it works.** Each shard ([`GemShard.cs`](../../Assets/Scripts/Feel/GemShard.cs)) is a mini physics object with:

| Property | Meaning | Roadmap topic |
|---|---|---|
| `velocity` | Which way and how fast it flies (a vector) | Linear Velocity |
| `gravity` | Pulls it down over time | Force, Acceleration |
| `drag` | Air resistance: slows it down a little each frame | Dynamics |
| `angularVelocity` | How fast it **spins**, in degrees per second | Angular Velocity |

The spin uses **quaternions**, which is how Unity stores every rotation:

```csharp
transform.rotation *= Quaternion.Euler(0f, 0f, angularVelocity * dt);
```

- `Quaternion.Euler(x, y, z)` turns plain angles (**Euler angles**, in degrees) into a quaternion.
- **Multiplying** two quaternions **combines** the rotations: "the current rotation, then turn a bit more".
- In 2D we only spin around **Z**, the axis that points into the screen.

Why not just store an angle? In 2D you could. But in 3D, Euler angles can get stuck when two axes line up (a problem called *gimbal lock*). Quaternions avoid that, so Unity uses them everywhere. Learning them on easy 2D spins is the best way in.

> 💡 Unity has a built-in **ParticleSystem** that does all of this with no code, and that's what you'd normally use. We wrote it by hand to learn what a particle system does inside.

🎓 **Roadmap topics:** Linear Velocity, Angular Velocity, Quaternion, Euler Angle, Orientation

---

## 3. Screen shake 📳

**What you'll see:** the camera rattles on combos, and harder for bigger combos.

**Why:** shake makes impacts feel *physical*, as if the whole world felt the hit. But too much shake is tiring, so it only happens on combos.

**How it works** ([`CameraShake.cs`](../../Assets/Scripts/Feel/CameraShake.cs)) uses the **trauma** technique, which is common in professional games:

1. Big events **add trauma**, a number from 0 to 1.
2. Trauma **fades** a little every second.
3. The shake strength is **trauma squared**. That keeps small events subtle (0.3² = 0.09) while big ones really shake (0.9² = 0.81).
4. The movement comes from **Perlin noise**, a *smooth* random wave. Pure `Random.Range` jumps around too wildly, while Perlin noise sways like a real camera.

**Execution order:** `CameraFitter` places the camera every frame, then `CameraShake` adds its wobble on top. `[DefaultExecutionOrder(100)]` makes sure the shake runs **after** the fitter. Otherwise the fitter would undo the shake straight away.

♿ **Accessibility:** some players get motion sick. `Intensity` (on Main Camera → CameraShake) set to 0 turns shake off. A real game should put this in a settings menu.

🎓 **Roadmap topics:** Computer Animation, Orientation (the tilt uses `Quaternion.Euler`)

---

## 4. Combo callouts ✨

**What you'll see:** big words in the logo's font pop up with a bounce, hold for a moment, then float up and fade out.

| Combo level | Word | When |
|:---:|---|---|
| 1 | **Good!** | A 4-line, or the first chain reaction |
| 2 | **Great!** | A 5-line, or a bigger chain |
| 3 | **Amazing!** | A long chain reaction |
| 4+ | **Spectacular!** | A huge chain |

**How the bounce works** ([`ComboCallout.cs`](../../Assets/Scripts/UI/ComboCallout.cs)): the pop-in uses an **easing function** called *ease out back*. It grows from 0 to about 110%, then settles back to 100%. That small **overshoot** is what makes UI feel springy and fun instead of stiff. Easing functions are just maths curves that bend how a value changes over time. See [easings.net](https://easings.net) for pictures of them all.

🎓 **Roadmap topics:** Computer Animation, Curve

---

## 5. Sound effects 🔊

**What you'll hear:** a swap "whip", a "nuh-uh" for invalid swaps, a bell chime for matches (higher for each cascade step), a sparkle for combos, a whoosh when the board shuffles, and win and lose tunes.

**Surprise: there are no audio files.** [`SoundSynth.cs`](../../Assets/Scripts/Audio/SoundSynth.cs) *generates* every sound with maths, the same way `GemSpriteFactory` draws the gems with maths.

**How digital sound works, in 30 seconds:**

- A sound is a long list of numbers between -1 and 1 (**samples**). We play **44,100** of them per second.
- A smooth wave that repeats 440 times a second sounds like the note A. **Frequency = pitch.**
- **Envelope:** a note's volume over time. A quick start and a fade-out turn a flat "beeeep" into a "ding".
- **Harmonics:** a bell rings at several frequencies at once (1×, 2×, 3× the note). Adding quieter copies at those frequencies makes a sine wave sound like a chime.

**Why each cascade sounds higher:** [`SoundManager`](../../Assets/Scripts/Audio/SoundManager.cs) changes the chime's pitch by musical steps. One semitone multiplies the frequency by ¹²√2, so `pitch = 2^(semitones/12)`. It climbs a **pentatonic scale**, five notes that always sound good together, so a long chain plays a little rising melody. Rising pitch = rising excitement.

**Why 8 AudioSources?** One `AudioSource` can only play at one pitch at a time. Cascades overlap chimes at different pitches, so we keep 8 "voices" and take turns. That's a tiny **object pool**: reusing objects instead of creating new ones.

🎓 **Roadmap topics:** none directly; sound isn't on the roadmap. It's still essential game-dev knowledge.

---

## 6. Bonus points for 4+ matches ➕

**What changed:** [`MatchFinder.FindMatchLines`](../../Assets/Scripts/Board/MatchFinder.cs) now reports every **line** it finds (type, start cell, **length**, direction) instead of just a pile of cells. The board uses that to score:

```
points = (gems × 10  +  60 per line of 4  +  150 per line of 5+)  ×  cascade number
```

An L or T shape is two lines that share a corner. A **HashSet** stores each cell only once, so the corner gem isn't counted twice.

**Why it matters for later:** Milestone 3's boosters (a rocket for 4, a rainbow gem for 5) need exactly this line information, so this is groundwork too.

🎓 **Roadmap topics:** Board Game

---

## Extra 1: the logo font in the UI

All the UI text now uses **Lilita One**, the font from the logo, so the game and the logo feel like one brand. It lives in `Assets/Resources/Fonts/`. Anything inside a folder named **Resources** can be loaded by name with `Resources.Load<Font>("Fonts/LilitaOne-Regular")`. Its license file sits next to it, because the font's license (SIL OFL) asks for that.

## Extra 2: GameFeelBootstrap

Your saved scene was made before `SoundManager` and `CameraShake` existed. Instead of editing the scene file by hand, [`GameFeelBootstrap`](../../Assets/Scripts/Feel/GameFeelBootstrap.cs) uses `[RuntimeInitializeOnLoadMethod]`, which tells Unity "run this method automatically after a scene loads". It adds any missing systems. The **Rebuild Game Scene** menu now adds them to the scene properly as well.

---

## 🧪 How this was tested

Claude couldn't watch the game, so it built a real Windows copy of the game and ran it with a temporary **bot** that played by itself and recorded everything:

- **Gravity:** a gem's height was logged every frame. It accelerated, stretched, landed at exactly its cell, bounced 0.055 units (under the 0.12 limit), squashed, and settled. ✅
- **Events:** the invalid swap was rejected, 4-lines and 5-lines scored their bonuses (100 and 200 points), cascades multiplied the score, and combo levels reached "Amazing!". ✅
- **Sounds:** all 7 generated sounds contained audio, and every one starts and ends at exactly 0 (no clicks). ✅
- **Result:** the bot won Level 1 with 3,800 points and 9 moves to spare, with no errors. ✅

This is a mini version of Milestone 9's **level bot**. Real match-3 studios test their levels exactly like this.

---

## ✅ What you can tick

**In [ROADMAP.md](../../ROADMAP.md):** all Milestone 1 tasks are ticked, because the bot test showed them working. The last check is yours: the milestone's *done when* test is "a 3-cascade combo **feels** exciting". Play for 5 minutes and decide. If something feels off (too shaky, too quiet, too bouncy), say so and we'll tune it.

**In [LEARNING.md](../../LEARNING.md)**, these topics are now in the code (📖):

| Topic | Where to read it |
|---|---|
| Force, Acceleration, Linear Velocity | `Gem.UpdateFall`, `GemShard.Update` |
| Restitution | `Gem.UpdateFall` (bounce) |
| Dynamics | `GemShard.Update` (forces → velocity → position) |
| Angular Velocity | `GemShard.Update` |
| Quaternion, Euler Angle, Orientation | `GemShard`, `CameraShake.LateUpdate` |
| Computer Animation | squash and stretch, ease-out-back, shake |
| Board Game | `MatchFinder.FindMatchLines` |

They're 📖, not 🛠️, because Claude wrote them. Do the exercises below to earn 🛠️.

---

## 🏋️ Exercises: earn your 🛠️

Start at the top; each one is small.

1. **Moon gravity** *(Inspector only, warm-up).* Set Board → `Gravity` to 30 and `Bounciness` to 0.5. Play. Then find values you like better than the defaults.
2. **Spinning pop** → *Quaternion, Euler Angle.* In `Gem.UpdatePop`, make the gem spin while it shrinks: `transform.rotation = Quaternion.Euler(0, 0, t * 180f);`
3. **Bouncy shards** → *Restitution.* In `GemShard.Update`, when a shard falls below the board (the bottom row is at y = -3.5, so try `y < -4.5`), flip its `velocity.y` and multiply it by 0.5 so it bounces once.
4. **"Nope" shake** → *events.* Make `CameraShake` subscribe to `board.SwapRejected` and add a tiny trauma (0.15) so invalid swaps give a small rattle.
5. **Landing sound** → *events + sound.* Add a soft "tock" in `SoundSynth` (try a short sine at 200 Hz with `sharpness: 4`). Then add an event in `Gem` or `BoardManager` for when gems land, and play it from `SoundManager` at a low volume. *Hint: many gems land at once, so play it only once per frame.*
6. **New combo word** → *arrays.* Add level 5, "Sensational!", in `ComboCallout` with its own colour.

When you finish one, say "I did exercise 3" and we'll move the topic to 🛠️ in LEARNING.md.

---

## 📖 Glossary

| Word | Meaning |
|---|---|
| **Juice** | Extra feedback (effects, sound, shake) that makes actions feel good |
| **Frame** | One picture of the game. Unity runs `Update()` once per frame, about 60 times a second |
| **`Time.deltaTime`** | Seconds since the last frame. Multiply speeds by it so the game runs the same at any FPS |
| **Euler integration** | Updating speed and then position a little bit each frame |
| **Restitution** | How bouncy a collision is (0 = no bounce, 1 = perfect bounce) |
| **Angular velocity** | How fast something spins |
| **Quaternion** | How Unity stores rotations (avoids gimbal lock) |
| **Euler angles** | Rotations as three plain angles (x, y, z) in degrees |
| **Perlin noise** | Smooth randomness, great for natural-looking wobble |
| **Easing** | A curve that shapes how an animation moves (slow-in, overshoot...) |
| **Event / observer** | One script announces "this happened", and others listen and react |
| **Object pool** | Reusing a fixed set of objects instead of creating and destroying them |
| **Sample** | One number in a sound wave. 44,100 per second here |
