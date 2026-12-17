# Runecraft

This is a writing reference for Vandrel, Borim and the player. [Dreamspace canon](../CANON.md) takes precedence. The numbers below refer to the December 17 archive in the order supplied. **#2** is the Runesmith handbook and book layouts. **#3** is the weapon discussion, class revisions and character sheet. Line numbers count blank lines and start at one. Repeated layouts count as one draft.

## What the player can already learn

Vandrel teaches the tradition of the Guardians of Balance. Runes awaken properties in objects. Borim Firebeard has a rune prosthesis. The grimoire develops independently and grants passive benefits. Character, class and profession each have their own progress.

In the [resident dialogue](../../game/UnityNPC/Runtime/NpcStories.cs), Vandrel asks what remains when the blade disappears. Borim supplies the bare hilt. Follow `van_trial` → `bor_hilt` → `van_answer`. Borim gives the same principle a personal meaning when he describes feeling the hammer bounce through the rune in his elbow. Keep that sense of touch in mind when writing about what his arm can do.

The [player creator](../../game/UnityPlayer/Runtime/Traveler.cs) calls the school **Runesmith**. The five paths below come from tabletop notes. Their names are working translations.

## The author's design choices

- **Learning and practice are independent.** An origin explains what someone studied. A class determines how they channel a rune. Either can stand alone. The handbook's initiate found the fallen order's records or studied under an exiled master. They can recognize inscriptions and consult a journal in a library or ruined temple. They carry carving tools and an uncut crystal. (#3 lines 2744–2746, 3540 and 3907, #2 lines 12–23)
- **The object gives the action its shape.** The maker must acquire or craft a suitable object. With a hilt, only the blade appears. A bow is still needed for a shot and wings still need a support. When a later exercise describes a blade in a free hand, preserve the author's explicit requirement for a focus. (#3 lines 2604–2618, 2746 and 3244, #2 line 254)
- **The rune supplies the appearance and effect.** A guided shot can carry different runes. Keep the technique reusable. The author wanted archivists to have their own rune techniques. The handbook includes ways to work outside combat. (#3 lines 3123, 3540, 3907 and 4213–4241, #2 lines 245–281)

## Five paths in the handbook

| Path | Physical object | What changes when the rune wakes | #2 lines |
|---|---|---|---|
| Rune Knight | Bare hilt | An energy blade extends from the grip. The wielder can deflect a shot or extend their reach. | 155–172 |
| Sharpshooter | Bow or crossbow | The weapon supplies its own projectile. A shot can seek a target or burst over an area. | 176–193 |
| Summoner | Carving, statue or totem | An inert object moves and obeys. Two animated objects can share the risk of losing focus. | 197–220 |
| Winged Scout | Shoulder or back support | Wings unfold for controlled descent, diving, gusts or shielding someone nearby. | 224–241 |
| Archivist | Book, grimoire or pendant | The bearer can light the inscription, leave a temporary message, identify magic or apply an effect by touch without damage. | 245–293 |

## Reading the thirteen runes

These are visual and mechanical cues from one tabletop catalogue, in source order. The author requested distinct appearances, histories and effects in #3 line 3123. The catalogue gives two different meanings to light and two to darkness. Keep the differences visible in dialogue and art.

| Rune | Recognition cue | Effect in the draft | #2 line |
|---|---|---|---|
| Radiant | White and gold, drifting gold flecks | The Guardians' light briefly blinds. | 303 |
| Igneous | Red-orange energy with an angry hum | Burns and weakens armor. | 304 |
| Glacial | Cyan crystal and cold mist | Holds the target in place. | 305 |
| Electromagnetic | Snapping violet lightning | Overloads defenses against electricity and interrupts reactions. | 306 |
| Seismic | Bright green with rock fragments | Knocks a target down. The handbook associates it with dwarves and mountain folk. | 307 |
| Shadow | A white rim around a lightless center | Suppresses healing and grants the bearer temporary vigor. | 308 |
| Current | Iridescent bubbles in deep blue | Acid corrosion disrupts the target's next attack. | 309 |
| Telekinetic | A silver edge around a distortion | Pushes a target away. | 310 |
| Venomous | Green vapor | Poisons over time. | 311 |
| Psychic | Translucent blue and violet waves | Confusion disrupts aim and reactions. | 312 |
| Thunder | Visible pressure waves | A sonic impact briefly stuns. | 313 |
| Luminous | Soft light at dawn | Heals an ally in place of dealing damage. | 314 |
| Abyssal | Stars in blackness | Planar corruption inspires fear. | 315 |

## Decisions still open for gameplay

**Focus and recovery.** The author wanted a chance to sustain a faltering rune by spending energy, then another attempt to steady it. A short rest restores some energy and a long rest restores all of it. The handbook also lets a failed rune cool before it can wake again. The dice, timing and point costs belong to the tabletop version. (#3 lines 2616–2618 and 3540, #2 lines 66–84)

**Recall and fusion.** The author asked for a bond that draws an engraved object back and for two runes to work together. In the handbook an inactive object can still answer. Someone holding it can resist. An advanced ritual combines two inscriptions on one object, blends their colors and lets the bearer choose an element and an effect separately. Applying both effects costs extra. (#3 line 3244, #2 lines 86–88 and 317–321)

## Keep the drafts separate

- **Adoneus Kinen** appears on a sample sheet as a human Rune Knight using Thunder. The suggested portrayal gives him gray clothes with pale blue writing and a journal he treasures. He studies inscriptions so intently that danger can pass unnoticed. His trinket was left open. Keep him available as a character concept. The sheet establishes no role in Nytherra. (#3 lines 4587–4602, 4662–4666, 4826 and 4909–4925)
- The old book layouts place Lessinor in volume one and Kleen in volume two. The author explicitly separated that book from the handbook. Use **Vex** for the god in Dreamspace. The shared document establishes no connection between the god and the Guardians. (#2 lines 366, 894, 1024, 1225, 1339 and 6948)
- The approval recorded in #2 line 1504 applies to the tabletop game. Keep the class levels, costs and combat math provisional for Dreamspace.
