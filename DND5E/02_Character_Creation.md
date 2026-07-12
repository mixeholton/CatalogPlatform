# 02 — Character Creation

> **Quick nav:** [README](README.md) · [Classes](03_Classes.md) · [Races](04_Races.md) · [Getting Started](01_Getting_Started.md)

---

## The 9-Step Checklist

- [ ] **1. Choose a Race** → [04_Races.md](04_Races.md)
- [ ] **2. Choose a Class** → [03_Classes.md](03_Classes.md)
- [ ] **3. Determine Ability Scores** (see below)
- [ ] **4. Describe Your Character** (name, appearance, backstory)
- [ ] **5. Choose a Background** (see table below)
- [ ] **6. Equip Your Character** (class starting equipment or roll GP) → [07_Equipment.md](07_Equipment.md)
- [ ] **7. Calculate Derived Stats** (AC, HP, initiative, saving throws, skill modifiers)
- [ ] **8. Choose Spells** (if applicable) → [06_Spells.md](06_Spells.md)
- [ ] **9. Fill In Your Sheet** (MPMB recommended → [10_MPMB.md](10_MPMB.md))

---

## Ability Score Generation Methods

| Method | How | Pros | Cons |
|--------|-----|------|------|
| **Standard Array** | Use `15 14 13 12 10 8` distributed freely | Balanced, fast, fair | Less narrative flavour |
| **Point Buy** | 27 points, scores 8–15 | Full control, balanced | No chance of high scores |
| **4d6 Drop Lowest** | Roll 4d6, discard lowest, sum remaining | Exciting, higher average | RNG — can be very weak |
| **Array Roll (6×3d6)** | Roll 3d6 six times in order | Old-school feel | Characters may be very weak |

### Point Buy Table

| Score | Cost | Score | Cost |
|:-----:|:----:|:-----:|:----:|
| 8 | 0 | 12 | 4 |
| 9 | 1 | 13 | 5 |
| 10 | 2 | 14 | 7 |
| 11 | 3 | 15 | 9 |

Budget: **27 points**. All scores start at 8. Max score before racial bonus: 15.

---

## Ability Score Modifier Table

| Score | Modifier | Score | Modifier | Score | Modifier |
|:-----:|:--------:|:-----:|:--------:|:-----:|:--------:|
| 1 | −5 | 11 | +0 | 21 | +5 |
| 2–3 | −4 | 12–13 | +1 | 22–23 | +6 |
| 4–5 | −3 | 14–15 | +2 | 24–25 | +7 |
| 6–7 | −2 | 16–17 | +3 | 26–27 | +8 |
| 8–9 | −1 | 18–19 | +4 | 28–29 | +9 |
| 10 | +0 | 20 | +5 | 30 | +10 |

---

## Hit Points at Level 1

| Class | Hit Die | HP at Lvl 1 | Average HP per lvl after 1 |
|-------|:-------:|:-----------:|:------------------------:|
| Barbarian | d12 | 12 + CON mod | 7 + CON mod |
| Fighter, Paladin, Ranger | d10 | 10 + CON mod | 6 + CON mod |
| Bard, Cleric, Druid, Monk, Rogue, Warlock | d8 | 8 + CON mod | 5 + CON mod |
| Sorcerer, Wizard | d6 | 6 + CON mod | 4 + CON mod |

> At levels 2+: roll Hit Die (or take average shown) + CON modifier.

---

## Derived Stats Calculator

```
Passive Perception  = 10 + WIS modifier + Proficiency (if proficient)
Initiative          = DEX modifier
Spell Save DC       = 8 + Proficiency Bonus + Spellcasting Modifier
Spell Attack Bonus  = Proficiency Bonus + Spellcasting Modifier
Saving Throws       = Ability Modifier + Proficiency Bonus (only for proficient saves)
Skill Check         = Ability Modifier + Proficiency Bonus (if proficient) + Expertise (if applicable)
```

### Armour Class by Armour Type

| Armour Type | AC Formula |
|-------------|-----------|
| Unarmoured (Barbarian) | 10 + DEX + CON |
| Unarmoured (Monk) | 10 + DEX + WIS |
| Unarmoured (others) | 10 + DEX |
| Light Armour | Armour AC + DEX (full) |
| Medium Armour | Armour AC + DEX (max +2) |
| Heavy Armour | Fixed armour AC (no DEX) |
| Shield | +2 to any of the above |

---

## Backgrounds

| Background | Skills | Tool/Language | Feature |
|------------|--------|---------------|---------|
| Acolyte | Insight, Religion | 2 languages | Shelter of the Faithful |
| Charlatan | Deception, Sleight of Hand | Disguise kit, Forgery kit | False Identity |
| Criminal | Deception, Stealth | Thieves' tools, Gaming set | Criminal Contact |
| Entertainer | Acrobatics, Performance | Disguise kit, 1 instrument | By Popular Demand |
| Folk Hero | Animal Handling, Survival | Vehicles (land), Artisan tools | Define the People |
| Guild Artisan | Insight, Persuasion | Artisan tools, 1 language | Guild Membership |
| Hermit | Medicine, Religion | Herbalism kit, 1 language | Discovery |
| Noble | History, Persuasion | Gaming set, 1 language | Position of Privilege |
| Outlander | Athletics, Survival | Musical instrument, 1 language | Wanderer |
| Sage | Arcana, History | 2 languages | Researcher |
| Sailor | Athletics, Perception | Navigator's tools, Vehicles (water) | Ship's Passage |
| Soldier | Athletics, Intimidation | Vehicles (land), Gaming set | Military Rank |

---

## Familiars, Companions & Special Bonds

### Find Familiar (Wizard, some Warlocks via Pact of the Chain)

| Form | Type | Speed | Senses |
|------|------|-------|--------|
| Bat | Beast | 5 ft, fly 30 ft | Blindsight 60 ft |
| Cat | Beast | 40 ft | Darkvision 60 ft |
| Crab | Beast | 20 ft, swim 20 ft | Blindsight 30 ft |
| Frog | Beast | 20 ft, swim 20 ft | Darkvision 30 ft |
| Hawk | Beast | 10 ft, fly 60 ft | Keen Sight (advantage Perception) |
| Lizard | Beast | 20 ft, climb 20 ft | Darkvision 30 ft |
| Octopus | Beast | 5 ft, swim 30 ft | Darkvision 30 ft |
| Owl | Beast | 5 ft, fly 60 ft | Darkvision 120 ft, Flyby |
| Poisonous Snake | Beast | 30 ft, swim 30 ft | Blindsight 10 ft, Darkvision 60 ft |
| Quipper | Beast | swim 40 ft | Darkvision 60 ft |
| Rat | Beast | 20 ft | Darkvision 30 ft |
| Raven | Beast | 10 ft, fly 50 ft | Mimicry |
| Sea Horse | Beast | swim 20 ft | — |
| Spider | Beast | 20 ft, climb 20 ft | Darkvision 30 ft, Web Walker |
| Weasel | Beast | 30 ft | Keen Hearing & Smell |

**Pact of the Chain (Warlock)** — can also choose: Imp, Pseudodragon, Quasit, or Sprite (all stronger than standard familiars).

### Ranger Animal Companion (Beast Master — PHB)

- CR ≤ 1/4 or beast form per Primal Companion (TCoE)
- Acts on your turn using your bonus action
- Uses your proficiency bonus for attack and AC

### Druid Wildshape Forms

| Level | Max CR | Example Forms |
|:-----:|:------:|---------------|
| 2 | 1/4 | Wolf, Bear (black), Giant Badger |
| 4 | 1/2 | Crocodile, Giant Spider, Ape |
| 8 | 1 | Giant Hyena, Dire Wolf, Brown Bear |
| 10 (with Moon) | 3 | Killer Whale, Polar Bear |
| 14 (with Moon) | 5 | Triceratops |
| 18 (with Moon) | 6 | Mammoth |

> Circle of the Moon doubles wildshape CR limits.

### Warlock Pact of the Tome / Blade / Chain

| Pact | Benefit |
|------|---------|
| Chain | Superior familiar (Imp, Pseudodragon, etc.); familiar can make attacks |
| Blade | Summon a Pact Weapon in any form; CHA for attacks with it |
| Tome | Book of Shadows — 3 cantrips from any spell list |

---

## Personality & Backstory Framework

Fill in these fields when creating your character:

```markdown
## Character Notes: [Name]

**Race:** ___          **Class:** ___          **Background:** ___
**Age:** ___           **Height/Weight:** ___  **Eyes/Hair/Skin:** ___

### Personality Traits (2)
1. 
2. 

### Ideal (what drives you)

### Bond (what you care about most)

### Flaw (what holds you back)

### Backstory (3–5 sentences)

### Connections
- Ally:
- Rival/Enemy:
- Family:

### Goals
- Short-term:
- Long-term:

### Notes / Session Log
| Session | Date | Key Events |
|---------|------|-----------|
| 1 | | |
```

---

## XP Progression Table

| Level | XP Required | Proficiency Bonus | Feature Highlight |
|:-----:|:-----------:|:-----------------:|-------------------|
| 1 | 0 | +2 | Class features, racial traits |
| 2 | 300 | +2 | Class feature |
| 3 | 900 | +2 | Subclass choice |
| 4 | 2,700 | +2 | **ASI / Feat** |
| 5 | 6,500 | +3 | Extra Attack (most martials) |
| 6 | 14,000 | +3 | Class/subclass feature |
| 7 | 23,000 | +3 | Class/subclass feature |
| 8 | 34,000 | +3 | **ASI / Feat** |
| 9 | 48,000 | +4 | Class feature (e.g. 5th-level spells) |
| 10 | 64,000 | +4 | Subclass feature |
| 11 | 85,000 | +4 | 3rd attack (some classes), 6th-level spells |
| 12 | 100,000 | +4 | **ASI / Feat** |
| 13 | 120,000 | +5 | 7th-level spells |
| 14 | 140,000 | +5 | Subclass feature |
| 15 | 165,000 | +5 | 8th-level spells |
| 16 | 195,000 | +5 | **ASI / Feat** |
| 17 | 225,000 | +6 | 9th-level spells |
| 18 | 265,000 | +6 | Class capstone feature |
| 19 | 305,000 | +6 | **ASI / Feat** |
| 20 | 355,000 | +6 | Class capstone (e.g. Timeless Body) |

> **Milestone leveling:** DM decides when the party levels up based on story progress. Many groups prefer this over tracking XP.

---

## Ability Score Improvements (ASI) & Feats

At levels 4, 8, 12, 16, 19 (more for Fighters & Rogues):
- Add **+2 to one score** OR **+1 to two scores** (max 20 without magic), OR
- Take a **Feat** (optional rule — check with DM)

### Popular Feats Quick Reference

| Feat | Effect |
|------|--------|
| Alert | +5 initiative, can't be surprised, no hidden attacker advantage |
| Crossbow Expert | Ignore loading, no disadvantage at melee range, bonus action attack |
| Great Weapon Master | −5 to attack for +10 damage; bonus attack on crit/kill |
| Lucky | 3 luck points/day — reroll attack, check, or save (yours or opponent's) |
| Magic Initiate | 2 cantrips + 1 1st-level spell from another class |
| Polearm Master | Bonus action butt-end attack; reaction attack when enemy enters reach |
| Resilient | +1 to score, gain proficiency in that score's saving throw |
| Sentinel | Opp. attacks stop movement; can react to opp. attacks on allies |
| Sharpshooter | −5 attack / +10 damage; ignore cover; no long range disadvantage |
| Shield Master | Shove as bonus action; add shield AC to DEX saves; no damage on DEX saves |
| Spell Sniper | Double spell range; ignore cover; +1 cantrip |
| War Caster | Advantage on CON saves for concentration; somatic spells in armour; opp. attacks can be spells |

---

## Level-Up Checklist

When you gain a level, check all of the following:

- [ ] Increase max HP (roll hit die or take average + CON mod)
- [ ] Update Proficiency Bonus (check table above)
- [ ] Add new class features from your level
- [ ] If subclass level — add subclass features
- [ ] If ASI level — choose +2/+1 to scores or a feat; update all modifiers
- [ ] Update spell slots (if a caster)
- [ ] Learn new spells (if applicable)
- [ ] Update saving throws and skill modifiers if scores changed
- [ ] Check if any equipment proficiencies changed (e.g., Paladin at level 1)

---

## Useful Tools

| Tool | Use | URL |
|------|-----|-----|
| D&D 5e SRD API | Lookup any SRD element | https://www.dnd5eapi.co/api/2014/ |
| Open5e Spells | Spell search with filters | https://api.open5e.com/v2/spells/ |
| D&D Beyond | Free character builder | https://www.dndbeyond.com |
| MPMB PDF Sheet | Fillable auto-calculating PDF | [10_MPMB.md](10_MPMB.md) |
