# Dreamspace collaboration

Write all game text, dialogue, code comments, documentation and handoffs in English. Read [the continuity guide](../Context/CANON.md) and the files involved in the change before editing. Treat the creative notes as lore. Verify implemented behavior against the current checkout.

- Work in a branch for one agreed task. Inspect `git status` first and preserve unrelated edits.
- The character team owns `game/UnityNPC` and `game/UnityPlayer`. The map team owns scenes, placement, navigation, terrain and lighting. Coordinate before editing a shared file or the Unity project manifest.
- Keep resident IDs, choices, flags and save formats compatible. Record approved story changes in `Context/CANON.md`. Keep proposals separate.
- Run the checks in the relevant package README. Include a short handoff with the observable outcome, how to reproduce it, limitations and a spoiler-free capture for visual changes.
- Keep credentials, Unity caches, personal paths, saved games and private conversations out of the repository. Keep Unity `.meta` files with their assets.
