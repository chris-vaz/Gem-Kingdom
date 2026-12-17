# Changelog

All notable changes to Gem Kingdom are listed here.

## [0.3.0] - 2026-12-17: Milestone 2, Goal Fly-in & Board Polish

You can see how close you are to winning at a glance, and winning plays a celebration designed in Rive. See [docs/milestones/M2-goal-flyin.md](docs/milestones/M2-goal-flyin.md) and, for Rive, [docs/RIVE.md](docs/RIVE.md).

### Added
- Goal gems fly along a curved quadratic Bezier arc into their goal counter (`GoalFlyer`, `Bezier`); the counter shows remaining + in-flight gems, so it ticks down and bounces as each one lands, with a rising tick sound
- Floating "+N" score popups where matches happen, coloured by cascade step (`FloatingScore`)
- A `SpriteMask` over the board, so new gems slide in from behind its top edge (`BoardManager.CreateGemMask`)
- "Only 3 moves left!" / "Last move!" warning ribbon and sound, and a heartbeat pulse on the moves counter (`MovesWarning`, `GameManager.LowMovesReached`, Inspector: Low Moves Warning)
- Hit-stop: a 0.05 s freeze on "Amazing!" and 0.08 s on "Spectacular!" combos (`HitStop`, the only script that changes `Time.timeScale`)
- Level-complete celebration: sunburst, springy ribbon with the level number, and 1–3 stars that slam into their sockets. **Designed in Rive** (`Rive/win_stars.rml`) and **played by our own C# copy** (`WinCelebration`, with keyframe tracks in `KeyframeTrack` and art painted by `CelebrationArt`), so the game ships no Rive runtime and shows no Rive splash. Each landing star fires `WinCelebration.StarLanded`, which plays a chord note
- Star rating on win (`GameManager.StarsEarned`): a provisional moves-left rule, to be replaced in Milestone 4
- The win popup's score counts up from 0 (ease-out-cubic), and the popup waits for flying gems to land
- `GameManager` events `GoalGemCollected` and `LowMovesReached`; sounds `GoalTick`, `Star`, `Warning`; easing `EaseInCubic`, `EaseInOutCubic`, `CubicBezier`, `ElasticOut`
- The `Rive/` design project for the Rive command-line tool (not used by the game build)
- `docs/milestones/M2-goal-flyin.md`, a rewritten beginner's `docs/RIVE.md` (including how the design was copied into C#), GUIDE chapter 23, and pictures in `docs/images/m2/`

### Changed
- Camera shake, combo callouts and all new UI effects run on unscaled time, so they keep moving during hit-stop
- GUIDE chapters 23–27 are now 24–28

### Fixed
- In the Unity editor, every board gem could be drawn with the same picture (for example an all-green board) once gems used the SpriteMask. A Unity 6.7 editor rendering bug; avoided by packing all five gems into one sprite atlas (`GemSpriteFactory.CreateGemAtlas`)
- The celebration no longer shows Rive's free-plan "RIVE" splash: it first played a published `.riv` file through Rive's Unity runtime, and now plays our own C# copy of the same design (the Rive package was removed)

## [0.2.2] - 2026-12-16: Endless Levels

Unlimited generated levels with bot-measured difficulty, plus a session flow that keeps players going. See [docs/milestones/v0.2.2-endless-levels.md](docs/milestones/v0.2.2-endless-levels.md).

### Added
- `LevelGenerator`: any level from its number, in Easy / Medium / Hard / Super Hard tiers on a repeating 10-level sawtooth curve; levels 1–3 use 4 gem colours
- `SeededRandom` (SplitMix64): deterministic random numbers, so each level is identical every time without being stored
- `BoardSimulator` and `LevelBot`: a graphics-free copy of the rules and a greedy bot that measures each level's win rate
- **Gem Kingdom → Level Lab** editor menu (`Editor/LevelLab.cs`): measure gems per move, sweep levels 1–200 against target win rates, determinism check, print levels; also runs in batch mode
- `GameState.LevelIntro` and a level intro popup (goals, moves, HARD LEVEL / SUPER HARD badge); the badge also shows under the HUD goals
- Second chance: +5 moves once per attempt when out of moves (`GameManager.ContinueWithExtraMoves`), with near-miss text that only says "So close!" when it's true
- Win streak, shown on the win and lose popups; current level and streak are saved between sessions (`PlayerProgress`)
- `GameManager` Inspector settings: Extra Moves On Continue, Continues Per Level, Debug Start Level
- `BoardLayout`: starting-board generation shared by the board and the bot
- Five game-dev agent skills in `.claude/skills/` (puzzle, procedural-gen, level-design, game-feel, game-ui-ux; Apache-2.0)
- `docs/BIG-PICTURE.md` (how match-3 games keep players, and the plan) and `docs/RIVE.md` (Rive for beginners)

### Changed
- The 3 hand-made levels are replaced by generated ones (`LevelConfig.CreateDefaultLevels` and the GameManager `Levels` list are gone)
- The win popup's buttons are **Level N** and **Home**; the lose popup offers **+5 Moves** or **Try Again** first
- The board-fill "whoosh" plays when the level intro opens
- ROADMAP: new Milestone 10 (Ready to Sell), owner requirements table filled in, tasks done early ticked in Milestones 2, 4 and 9

## [0.2.1] - 2026-12-15: Design Upgrade

A new look built from the project's own assets (the logo, the Lilita One font and the gem sprites). The game rules are unchanged.

### Added
- Title screen: the logo with an intro bounce, spinning light rays, drifting gems, twinkling sparkles, a pulsing **Play** button, the current level and the version number
- UI skin (`Assets/Resources/UI`): 9-sliced panels, ribbon, board frame, green/purple/gold buttons, round icon buttons and icons
- Springy buttons that squash when pressed and wobble when released, with a click sound (`UiSpring`, `ButtonJuice`)
- The end-of-level window pops in with an overshoot (`UiPopIn`)
- Home and sound buttons in the bottom bar; the sound setting is remembered between sessions (`GameSettings`)
- HUD panels punch when the numbers change; the moves counter turns red at 5 moves or fewer; goals show a tick when complete
- `docs/GUIDE.md`: a beginner's guide to how the whole game works

### Changed
- The game opens on the title screen (`GameState.Menu`) instead of starting Level 1 straight away
- The end window has two buttons: Next Level / Replay after a win, Try Again / Home after a loss
- `SoundManager` no longer has its own mute checkbox; it follows the sound button

## [0.2.0] - 2026-12-15: Gem Juice

Milestone 1: the same rules, but every action now feels better. See [docs/milestones/M1-gem-juice.md](docs/milestones/M1-gem-juice.md).

### Added
- Real gravity for falling gems (velocity integration), with bouncy landings and squash and stretch
- Matched gems shatter into spinning, colour-tinted shards
- Trauma-based screen shake on combos (intensity setting; 0 turns it off)
- Combo callouts: "Good!", "Great!", "Amazing!", "Spectacular!"
- Sound effects generated in code: swap, invalid swap, match chime (rising pitch per cascade step), combo sparkle, shuffle, win and lose
- Bonus points for lines of 4 (+60) and 5 or more (+150)
- Board events (`SwapStarted`, `SwapRejected`, `MatchesCleared`, `BoardShuffled`) and a `GameManager.StateChanged` event
- `MatchFinder.FindMatchLines` reports each match line and its length
- UI uses the logo font (Lilita One)

## [0.1.0] - 2026-12-14

The first playable prototype.

### Added
- 8×8 match-3 board with 5 gem types (Ruby, Sapphire, Emerald, Topaz, Amethyst)
- Click-to-swap and drag-to-swap input for mouse and touch
- Match detection, gravity, refill and cascade chains with a cascade score multiplier
- Automatic shuffle when no moves are left, and an idle hint after 5 seconds
- Moves, score and gem-collection goals, with a bonus for moves left over
- 3 levels with win and lose popups (Next Level, Replay, Restart)
- Responsive camera and UI layout for PC and phone aspect ratios
- Gem sprites drawn in code (no art assets needed)
- Editor menu **Gem Kingdom** to open or rebuild the game scene
- Game logo (`Branding/logo.png` and editable `Branding/logo.svg`)
