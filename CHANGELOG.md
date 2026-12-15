# Changelog

All notable changes to Gem Kingdom are listed here.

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
