# Claude skills for Gem Kingdom

These folders are **agent skills**: instruction files that Claude Code loads when a task matches them (for example "make the levels harder" loads `puzzle` and `level-design`). They come from [gamedev-skills/awesome-gamedev-agent-skills](https://github.com/gamedev-skills/awesome-gamedev-agent-skills) (commit `d929391`, Apache-2.0, see [LICENSE](LICENSE) and [NOTICE](NOTICE)).

| Skill | Used for in Gem Kingdom |
|---|---|
| [puzzle](puzzle/SKILL.md) | Match-3 rules, solver/bot, "no free matches, always a move", level ordering by measured difficulty |
| [procedural-gen](procedural-gen/SKILL.md) | Seeded random numbers (`SeededRandom`), generators that validate their output, seed sweeps |
| [level-design](level-design/SKILL.md) | The sawtooth difficulty curve, teaching one thing at a time, breather levels |
| [game-feel](game-feel/SKILL.md) | Juice: trauma shake, hit-stop, squash and stretch, easing, accessibility toggles |
| [game-ui-ux](game-ui-ux/SKILL.md) | HUD and popups, scaling, safe areas, screen stack, event-driven UI |

Only these five were copied, because they fit a 2D match-3. The source repo has 82 more (Unity build pipeline, save systems, audio design...). To add one, copy its folder here.

What each skill taught us is explained in [docs/BIG-PICTURE.md](../../docs/BIG-PICTURE.md).
