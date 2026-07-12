# Combat Tracker

> Print or use digitally to track initiatives, HP, conditions, and concentrations during a fight.
> **See also:** [Combat Rules](../05_Combat.md) · [DM Screen](../Quick_Reference/DM_Screen.md)

---

## Initiative Tracker Template

```
SESSION: ___    ENCOUNTER: ___

┌────────────────────────────────────────────────────────────────┐
│ INIT  │ NAME              │ HP (Max)    │ AC │ CONDITIONS      │
├───────┼───────────────────┼─────────────┼────┼─────────────────┤
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
│       │                   │      /      │    │                 │
├───────┴───────────────────┴─────────────┴────┴─────────────────┤
│ LEGENDARY ACTIONS: [ ] [ ] [ ]    LAIR ACTION ON INIT 20: ___  │
│ CONCENTRATION: [PC ___: spell ___]  [PC ___: spell ___]        │
│ ROUND: 1  2  3  4  5  6  7  8  9  10                          │
└────────────────────────────────────────────────────────────────┘
```

---

## Condition Shorthand

Use these abbreviations in the CONDITIONS column:

| Code | Condition | Code | Condition |
|:----:|-----------|:----:|-----------|
| BLI | Blinded | INC | Incapacitated |
| CHM | Charmed | INV | Invisible |
| DEF | Deafened | PAR | Paralyzed |
| EXH# | Exhaustion (level) | PET | Petrified |
| FRI | Frightened | POI | Poisoned |
| GRP | Grappled | PRN | Prone |
| RST | Restrained | STN | Stunned |
| UNC | Unconscious | CON | Concentrating |

**Add turn count:** e.g., `PAR(3)` = paralyzed for 3 more turns; `CHM(1h)` = charmed 1 hour

---

## Concentration Tracker

```
CONCENTRATION SPELLS ACTIVE:
┌────────────────┬─────────────────────────┬────────┬─────────────┐
│ Caster         │ Spell                   │ Ends   │ CON DC      │
├────────────────┼─────────────────────────┼────────┼─────────────┤
│                │                         │        │             │
│                │                         │        │             │
│                │                         │        │             │
└────────────────┴─────────────────────────┴────────┴─────────────┘

CON SAVE DC = max(10, ½ damage taken)
Proficiency in CON saves helps: War Caster = advantage
```

---

## Recharge / Ability Tracker

For monsters with recharge abilities (e.g., Dragon Breath, Beholder Eye Rays):

```
MONSTER RECHARGE TRACKER:
┌─────────────────┬────────────────────┬─────────────────────────┐
│ Monster         │ Ability            │ Status                  │
├─────────────────┼────────────────────┼─────────────────────────┤
│                 │                    │ USED [ ]  Recharge ____ │
│                 │                    │ USED [ ]  Recharge ____ │
│                 │                    │ USED [ ]  Recharge ____ │
└─────────────────┴────────────────────┴─────────────────────────┘

"Recharge X": Roll d6 at start of monster's turn; on X or higher, ability recharges
Common: Recharge 5-6 = 33% chance per turn
```

---

## Death Save Tracker

```
DEATH SAVES:
┌──────────────────┬────────────────────────────────────────────┐
│ PC Name          │ Successes ○○○    Failures ○○○             │
├──────────────────┼────────────────────────────────────────────┤
│                  │ Successes ○○○    Failures ○○○             │
│                  │ Successes ○○○    Failures ○○○             │
│                  │ Successes ○○○    Failures ○○○             │
│                  │ Successes ○○○    Failures ○○○             │
└──────────────────┴────────────────────────────────────────────┘
  3 successes = STABLE    3 failures = DEAD
  Nat 20 = wake at 1 HP  Nat 1 = 2 failures
  Damage at 0 HP = 1 failure  Crit damage = 2 failures
```

---

## Quick Turn Checklist

### Player's Turn
1. ☐ Start of turn effects (Regeneration, poison damage, repeated saves to end conditions)
2. ☐ Movement (up to Speed; can split movement)
3. ☐ Action
4. ☐ Bonus Action (if available)
5. ☐ Free Object Interaction
6. ☐ Reaction opportunity (if triggered this turn)

### DM Monster Turn
1. ☐ Recharge rolls (roll d6 for abilities that say "Recharge X-Y")
2. ☐ Legendary Resistance decisions (save for important saves)
3. ☐ Lair Action (on Initiative 20, before all other turns)
4. ☐ Move
5. ☐ Action (Multiattack if applicable)
6. ☐ Bonus Action
7. ☐ Legendary Actions at end of each player's turn (choose wisely)

---

## Status Effects Duration Quick Reference

| Duration | When It Ends |
|----------|-------------|
| "Until end of your next turn" | Clears at end of the affected creature's very next turn |
| "Until end of your turn" | Clears at end of the CURRENT turn (very brief) |
| "1 minute (C)" | After 10 rounds, or when concentration breaks |
| "1 minute (no C)" | After 10 rounds; can't be dispelled early |
| "1 hour" | 60 rounds (~60 minutes in-world) |
| "Until dispelled" | Requires Dispel Magic or specific counter |
| "Repeat save (end of turn)" | Affected creature rolls save at end of each of their turns |
| "Repeat save (start of turn)" | Affected creature rolls save at START of each of their turns |

---

## XP Tracking

```
ENCOUNTER XP:
  Monster XP total (before multiplier): ___
  Multiplier (# monsters):              ___
  Adjusted XP:                          ___

TOTAL SESSION XP:
  Combat:           ___
  Quest/Objective:  ___
  Roleplay:         ___
  TOTAL:            ___

XP per player (divide by party size): ___

RUNNING XP TOTAL:
  [PC 1]: ___     Next level at: ___
  [PC 2]: ___     Next level at: ___
  [PC 3]: ___     Next level at: ___
  [PC 4]: ___     Next level at: ___
```

---

## Monster Tactics Quick Reference

| Monster Type | Default Tactic | Use Against |
|-------------|---------------|-------------|
| Brute (Ogre, Troll) | Move toward nearest enemy, attack biggest threat | Frontline PCs |
| Skirmisher (Goblin, Kobold) | Nimble Escape / Hide; attack from range or flanks | Isolated or squishy PCs |
| Spellcaster (Mage, Lich) | Stay at max range; use concentration spells first turn | Whole party (AoE) |
| Flyer (Harpy, Wyvern) | Hover out of melee range; dive-bomb if outnumbered | Party without ranged options |
| Pack Predator (Wolf, Gnoll) | Surround isolated targets; use Pack Tactics | Separated PC |
| Controller (Beholder, Mind Flayer) | Disable highest threat first; protect melee weak spot | The damage dealer |
| Tank (Golem, Animated Armor) | Block choke points; intercept movement toward allies | Pathways |
