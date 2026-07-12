# 05 — Combat

> **Quick nav:** [README](README.md) · [Spells](06_Spells.md) · [DM Tools](08_Dungeon_Master.md)

---

## Combat Flow

```
1. SURPRISE CHECK
   └─ DM determines if any combatants are surprised
      (Surprised creatures can't act/react on their first turn)

2. INITIATIVE
   └─ Everyone rolls d20 + DEX mod (simultaneous, or DM/players separately)
      └─ Ties: higher DEX wins; still tied = flip a coin / DM decides

3. ROUND STARTS (6 seconds of in-game time)
   └─ Each combatant takes a TURN in initiative order:
       ├─ MOVEMENT (up to Speed; can split around actions)
       ├─ ACTION (one per turn)
       ├─ BONUS ACTION (if available)
       └─ FREE OBJECT INTERACTION (1 per turn: draw/stow weapon, open door)

4. REACTIONS (triggered off-turn; 1 per round, resets at start of YOUR turn)

5. ROUND ENDS → Next round begins

END CONDITIONS: All enemies dead/incapacitated, surrender, escape, DM call
```

---

## Actions Menu

| Action | What It Does |
|--------|-------------|
| **Attack** | Make one melee or ranged weapon attack (more with Extra Attack) |
| **Cast a Spell** | Cast a spell with a casting time of 1 action |
| **Dash** | Double your movement speed this turn |
| **Disengage** | Movement this turn doesn't provoke opportunity attacks |
| **Dodge** | Until next turn: attackers have disadvantage, you have advantage on DEX saves |
| **Help** | Give one ally advantage on next attack or ability check |
| **Hide** | Roll Stealth (DEX) vs passive Perception of enemies (must be obscured) |
| **Ready** | Set up a reaction for a specified trigger (hold your action) |
| **Search** | Devote attention to finding something (Perception or Investigation) |
| **Use an Object** | Interact with an object beyond the free action (e.g., administer potion) |
| **Grapple** | Special attack: STR (Athletics) vs STR/DEX (Athletics/Acrobatics) → Grappled condition |
| **Shove** | Special attack: STR (Athletics) vs STR/DEX (Athletics/Acrobatics) → knock prone OR push 5 ft |
| **Improvise** | Anything else (DM decides the mechanic) |

---

## Bonus Actions

Bonus actions can only be used when a feature/spell specifically says so. They are **not** a "free action."

| Common Source | Bonus Action |
|---------------|-------------|
| Two-Weapon Fighting | Off-hand weapon attack (no ability modifier to damage unless negative) |
| Cunning Action (Rogue) | Dash, Disengage, or Hide |
| Flurry of Blows (Monk) | Two unarmed strikes |
| Wild Shape (Druid) | Transform into beast form |
| Bonus Action Spells | e.g., Healing Word, Shield of Faith, Hex, Hunter's Mark |
| Quickened Spell (Sorcerer) | Cast an action-spell as bonus action (costs 2 sorcery points) |
| Second Wind (Fighter) | Heal 1d10 + Fighter level HP |
| Bardic Inspiration (Bard) | Grant a d6–d12 to an ally |

---

## Reactions

| Common Reaction | Trigger | Effect |
|----------------|---------|--------|
| **Opportunity Attack** | Enemy leaves your reach without Disengaging | Make one melee weapon attack |
| **Shield spell** | You are hit by attack roll | +5 AC until start of next turn |
| **Counterspell** | Enemy casts a spell within 60 ft | Cancel the spell (auto for ≤3rd, check for higher) |
| **Hellish Rebuke** | You take damage | 2d10 (+ upcast) fire damage to attacker (DEX save) |
| **Uncanny Dodge (Rogue)** | Attacker hits you | Halve the attack's damage |
| **Absorb Elements** | Take acid/cold/fire/lightning/thunder | Resistance to that damage; stored damage added to next melee hit |
| **Sentinel feat** | Enemy attacks ally within 5 ft of you | Opportunity attack on that enemy |
| **Readied action** | Your chosen trigger occurs | Execute the readied action |

---

## Movement

| Situation | Rule |
|-----------|------|
| Base speed | Racial value (usually 30 ft); can split around actions |
| Difficult terrain | Costs 2 ft of movement per 1 ft moved |
| Standing from prone | Costs half your speed |
| Crawling | Costs 1 ft per 1 ft (plus terrain penalty if applicable) |
| Forced movement (push/pull) | Doesn't cost the mover any movement |
| Flying | Must end turn in the air or fall; some creatures hover |
| Swimming | Costs 2 ft per ft (no swim speed); 1:1 if you have swim speed |
| Climbing | Costs 2 ft per ft (no climb speed); 1:1 if you have climb speed |
| Jumping (long) | STR score in feet (running start); half without |
| Jumping (high) | 3 + STR modifier (running start); half without |

---

## Cover

| Cover Type | AC & DEX Save Bonus | Granted By |
|:-----------:|:------------------:|------------|
| Half | +2 | Low walls, large furniture, another creature |
| Three-Quarters | +5 | Portcullis, arrow slits, thick tree trunk |
| Total | Untargetable | Fully behind an obstacle |

---

## Attack Rolls

```
d20 + Ability Modifier + Proficiency Bonus (if proficient) vs. Target's AC

Critical Hit:  Natural 20 → Automatic hit; double all damage dice
Critical Miss: Natural 1  → Automatic miss (no other effect)
```

**Which ability modifier to use:**
- Melee weapon attack: STR (or DEX for Finesse weapons)
- Ranged weapon attack: DEX (or STR for thrown weapons)
- Spell attack: Spellcasting ability modifier

---

## Damage Types

| Type | Common Sources |
|------|---------------|
| Acid | Black dragon breath, Vitriolic Sphere |
| Bludgeoning | Maces, clubs, Thunderwave (blunt) |
| Cold | White/silver dragon, Ice Storm, Cone of Cold |
| Fire | Red/gold dragon, Fireball, Burning Hands |
| Force | Magic Missile, Eldritch Blast (pure magic) |
| Lightning | Blue/bronze dragon, Lightning Bolt, Call Lightning |
| Necrotic | Vampires, Inflict Wounds, Disintegrate (partial) |
| Piercing | Bows, crossbows, spears, fangs |
| Poison | Poisons, Green Dragon breath, Cloudkill |
| Psychic | Mind Flayers, Dissonant Whispers |
| Radiant | Holy Smite, Spirit Guardians, Sunbeam |
| Slashing | Swords, axes, claws |
| Thunder | Thunderwave, Shatter, Thunderous Smite |

---

## Conditions Reference

| Condition | Key Mechanical Effects |
|-----------|----------------------|
| **Blinded** | Can't see; auto-fail sight checks; attackers have adv; you have disadv |
| **Charmed** | Can't attack charmer; charmer has adv on social checks vs you |
| **Deafened** | Can't hear; auto-fail sound checks |
| **Exhaustion** | Cumulative penalties (see table below) |
| **Frightened** | Disadvantage on attacks/checks when source is in sight; can't move closer |
| **Grappled** | Speed = 0; ends if grappler is incapacitated or you move out of reach |
| **Incapacitated** | Can't take actions or reactions |
| **Invisible** | Can't be seen; attacks against you have disadv; your attacks have adv |
| **Paralyzed** | Incapacitated; auto-fail STR/DEX saves; melee attacks within 5 ft auto-crit |
| **Petrified** | Incapacitated + weight ×10; resistance to all damage; immune poison/disease |
| **Poisoned** | Disadvantage on attack rolls and ability checks |
| **Prone** | Melee attacks against you have adv; ranged attacks have disadv; costs half speed to stand |
| **Restrained** | Speed 0; attacks against you have adv; your attacks have disadv; disadv on DEX saves |
| **Stunned** | Incapacitated; auto-fail STR/DEX saves; attacks against you have adv |
| **Unconscious** | Incapacitated + prone; auto-fail STR/DEX saves; melee within 5 ft auto-crits |

---

## Exhaustion Levels

| Level | Effect |
|:-----:|--------|
| 1 | Disadvantage on ability checks |
| 2 | Speed halved |
| 3 | Disadvantage on attack rolls and saving throws |
| 4 | HP maximum halved |
| 5 | Speed reduced to 0 |
| 6 | Death |

**Recovery:** 1 level removed per long rest (if food and water consumed).

---

## Death & Dying

```
DROP TO 0 HP
   └─ UNCONSCIOUS + begin Death Saving Throws (start of each of your turns)
       ├─ Roll d20 (no modifiers)
       ├─ 10+  = SUCCESS (3 successes = STABLE, unconscious at 0 HP)
       ├─ 1–9  = FAILURE (3 failures = DEAD)
       ├─ Nat 20 = SUCCESS + regain 1 HP (wake up, prone)
       └─ Nat 1  = counts as 2 FAILURES
       
TAKING DAMAGE WHILE AT 0 HP:
   └─ 1 failure (any damage); 2 failures (critical hit)
   └─ Damage ≥ remaining HP max = instant death

STABILIZING:
   └─ Medicine check DC 10 (uses action)
   └─ Any healing spell/potion brings back to > 0 HP
   └─ Stable creature regains 1 HP after 1d4 hours
```

---

## Concentration

- Only one Concentration spell active at a time — new one ends the old one
- Taking damage: CON saving throw, DC = max(10, half damage taken)
- Failing the save ends concentration
- **Maintaining:** Must stay conscious; being incapacitated/dying ends it
- **Tips:** War Caster feat (adv on saves), Resilient (CON), Aura of Protection (Paladin)

---

## Encounter Difficulty Calculator

### Step 1 — XP Thresholds per Player Character Level

| PC Level | Easy | Medium | Hard | Deadly |
|:--------:|:----:|:------:|:----:|:------:|
| 1 | 25 | 50 | 75 | 100 |
| 2 | 50 | 100 | 150 | 200 |
| 3 | 75 | 150 | 225 | 400 |
| 4 | 125 | 250 | 375 | 500 |
| 5 | 250 | 500 | 750 | 1,100 |
| 6 | 300 | 600 | 900 | 1,400 |
| 7 | 350 | 750 | 1,100 | 1,700 |
| 8 | 450 | 900 | 1,400 | 2,100 |
| 9 | 550 | 1,100 | 1,600 | 2,400 |
| 10 | 600 | 1,200 | 1,900 | 2,800 |
| 11 | 800 | 1,600 | 2,400 | 3,600 |
| 12 | 1,000 | 2,000 | 3,000 | 4,500 |
| 13 | 1,100 | 2,200 | 3,400 | 5,100 |
| 14 | 1,250 | 2,500 | 3,800 | 5,700 |
| 15 | 1,400 | 2,800 | 4,300 | 6,400 |
| 16 | 1,600 | 3,200 | 4,800 | 7,200 |
| 17 | 2,000 | 3,900 | 5,900 | 8,800 |
| 18 | 2,100 | 4,200 | 6,300 | 9,500 |
| 19 | 2,400 | 4,900 | 7,300 | 10,900 |
| 20 | 2,800 | 5,700 | 8,500 | 12,700 |

**Sum thresholds across all players** to get party thresholds for each difficulty tier.

### Step 2 — Monster XP by Challenge Rating

| CR | XP | CR | XP | CR | XP |
|:--:|:--:|:--:|:--:|:--:|:--:|
| 0 | 10 | 4 | 1,100 | 12 | 8,400 |
| 1/8 | 25 | 5 | 1,800 | 13 | 10,000 |
| 1/4 | 50 | 6 | 2,300 | 14 | 11,500 |
| 1/2 | 100 | 7 | 2,900 | 15 | 13,000 |
| 1 | 200 | 8 | 3,900 | 16 | 15,000 |
| 2 | 450 | 9 | 5,000 | 17 | 18,000 |
| 3 | 700 | 10 | 5,900 | 18 | 20,000 |
| — | — | 11 | 7,200 | 19 | 22,000 |
| — | — | — | — | 20 | 25,000 |

CR 21: 33,000 · CR 22: 41,000 · CR 23: 50,000 · CR 24: 62,000 · CR 30: 155,000

### Step 3 — Monster Multiplier

| # Monsters | Multiplier |
|:----------:|:----------:|
| 1 | ×1 |
| 2 | ×1.5 |
| 3–6 | ×2 |
| 7–10 | ×2.5 |
| 11–14 | ×3 |
| 15+ | ×4 |

> For parties of ≤2 PCs: go up one multiplier tier. For ≥6 PCs: go down one tier.

### Step 4 — Calculate

```
Adjusted XP = Sum(Monster XP values) × Multiplier

Compare to party's thresholds:
  < Easy threshold    → Trivial
  Easy–Medium         → Easy
  Medium–Hard         → Medium
  Hard–Deadly         → Hard
  > Deadly threshold  → Deadly (risk of PC death)
```

**Example:** 4 level-5 players vs 3 Ogres (CR 2, 450 XP each)
- Raw XP: 3 × 450 = 1,350
- Multiplier (3 monsters): ×2 → Adjusted: 2,700
- Party Hard threshold (4 × 750): 3,000
- Party Deadly threshold (4 × 1,100): 4,400
- Result: **Hard encounter**

---

## Quick Combat Reminders

- **Flanking (optional rule):** Two attackers on opposite sides of target → both get advantage
- **Mounted combat:** Mount acts on your initiative; you can control it with bonus action
- **Underwater:** Without swim speed → disadvantage on melee weapon attacks; fire damage resistance for target; range weapons auto-miss past normal range
- **Falling damage:** 1d6 bludgeoning per 10 ft (max 20d6); avoid with Feather Fall
- **Improvised weapons:** 1d4 damage; not proficient unless DM says so
