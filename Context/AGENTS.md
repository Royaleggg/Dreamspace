# Dreamspace — Pair Development

Read [CANON.md](CANON.md) and the files involved in the task. The game and its dialogue are in Brazilian Portuguese. Reply to the collaborator in the language they use. The old conversation is a creative reference. Claims about code completed in other tools do not prove that it exists in this repository.

## Parallel work

- Agree on one task per pair with an observable result. Use one branch per task from the same revision, for example `codex/village` and `codex/chronicles`. Check `git status` before editing.
- One pair handles the game, interface, and integration. The other may write encounters in `game/content/`, one per file following [the template](content/MODELO.md). This is a suggested division; the task agreed on by the authors takes precedence.
- If two changes require the same file, agree on who integrates them. Avoid renaming character, world, or save keys without handling compatibility. Do not undo someone else’s edits.
- Keep story hypotheses separate from the authors’ decisions. Record approved changes in CANON.md.
- Run the relevant checks described in the README. Deliver the branch with a short summary, test steps, observed result, and limitations. For visual changes, include a spoiler-free screenshot.

## References

The prototype uses JavaScript and Three.js. The content is in `src/lore.js`. Edit the source files and generate the package with the build script. Do not commit node_modules or credentials. Preserve credits for sources and libraries.
