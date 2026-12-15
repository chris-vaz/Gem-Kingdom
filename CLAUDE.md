# Gem Kingdom: notes for Claude

A personal side project: a Unity 6 (6000.7.0f1) match-3 game built to **learn game development**. The owner is new to game dev, so explain the concepts behind changes, not just the code.

## Development plan: ROADMAP.md

Work follows the milestones in [ROADMAP.md](ROADMAP.md), **one task at a time**, using its "How we work" loop. The goal is a polished, genuinely engaging match-3 game, so check each feature against the design pillars.

- Work on the current milestone (the first one that isn't done) unless the owner picks something else.
- **Milestone notes:** while working on a milestone, keep `docs/milestones/M<n>-<name>.md` up to date for the owner. It covers what changed, why it was done that way, the game-dev concepts in plain language, which ROADMAP and LEARNING items can be ticked, and exercises that turn 📖 topics into 🛠️. Follow [M1-gem-juice.md](docs/milestones/M1-gem-juice.md) as the template.
- **Beginner's guide:** [docs/GUIDE.md](docs/GUIDE.md) explains how the whole game works, chapter by chapter, for a beginner. When a change adds or alters a system (new script, new mechanic, changed flow), update the matching chapter, the "Every script at a glance" table and the glossary in the same piece of work. Keep it simple and accurate to the real code.
- **Verify in a real build:** Unity 6000.7.0f1 is installed. When the editor is closed, compile in batch mode and play-test with a temporary auto-play harness (build a Windows player, capture screenshots and logs). Delete the harness afterwards and never commit it. Revert unrelated asset re-serialization (e.g. `Assets/Settings/*.asset`) before committing.
- When a task is finished, tick its checkbox. When a whole milestone is done, mark it ✅ in ROADMAP.md and in the README's roadmap table, add a CHANGELOG entry, and suggest tagging the version.
- **Personal development requirements:** when the owner shares goals or requirements in chat, add them to the table in ROADMAP.md, linked to a milestone where one fits, and take them into account from then on.

## Learning roadmap: keep LEARNING.md up to date

The owner is following the roadmap.sh Game Developer roadmap, tracked in [LEARNING.md](LEARNING.md). With every feature or change:

1. **Connect it to the roadmap.** Before building, say which roadmap topics the feature teaches (e.g. "this booster uses Intersection + State Machine"). The milestone order lives in ROADMAP.md.
2. **Update statuses honestly.**
   - Code Claude writes → at most 📖 (in the code, study it).
   - 🛠️ only when the owner wrote or changed it themselves.
   - ✅ only when the owner says they can explain or rebuild it. Never set it on their behalf.
   - Update the "In Gem Kingdom" column to point at the real file and method, and keep the Progress overview counts correct.
3. **Add a Learning log row** (newest first, absolute date) for each meaningful step.
4. When a topic gets used, offer a short explanation or a small exercise so the owner can move it to 🛠️ / ✅.

## Git

- Personal account only: remote `https://chris-vaz@github.com/chris-vaz/Gem-Kingdom.git`, and the repo-local `user.email` is the chris-vaz GitHub no-reply address.
- Never change the global git config. The owner's work account (`chrisvaz-spectro`) is the machine's default.
