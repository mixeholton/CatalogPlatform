# 08 — Dungeon Master Tools

> **Quick nav:** [README](README.md) · [Combat](05_Combat.md) · [Spells](06_Spells.md) · [Online Resources](09_Online_Resources.md)

---

## DM Screen Quick Reference

### Difficulty Classes (DCs)

| Difficulty | DC | Example |
|-----------|:--:|---------|
| Very Easy | 5 | Notice something in plain sight |
| Easy | 10 | Climb a knotted rope |
| Medium | 15 | Pick a typical lock |
| Hard | 20 | Swim against a strong current |
| Very Hard | 25 | Break down a reinforced door |
| Nearly Impossible | 30 | Track a creature through running water |

### Travel Pace

| Pace | Speed | Mile/Hour | Mile/Day | Effect |
|------|:-----:|:---------:|:--------:|--------|
| Fast | — | 4 miles | 30 miles | −5 Passive Perception |
| Normal | — | 3 miles | 24 miles | — |
| Slow | — | 2 miles | 18 miles | Can use Stealth |

### Light & Vision

| Condition | Effect |
|-----------|--------|
| Bright light | Normal vision |
| Dim light | Lightly obscured (disadvantage on Perception) |
| Darkness | Heavily obscured (effectively blind without Darkvision/Truesight) |
| Darkvision in darkness | Treat as dim light (see in greyscale, no colour) |
| Darkvision in dim | Treat as bright light |
| Blindsight | Perceive within range without sight |
| Truesight | See invisibility, illusions, true forms; see into Ethereal |

### Common Object AC & HP

| Object | AC | HP |
|--------|:--:|:--:|
| Padlock | 15 | 5 |
| Wooden door | 15 | 18 |
| Iron door | 19 | 27 |
| Rope (1 in.) | 11 | 2 |
| Chain | 19 | 10 |
| Manacles | 19 | 15 |
| Glass window | 13 | 4 |
| Tavern table | 15 | 12 |

---

## NPC Creation Checklist

A memorable NPC needs only 3 things well-defined:

```markdown
## NPC: [Name]

**Role:** [Guard captain / merchant / cult leader / etc.]
**CR / Level:** [if combat-relevant]
**Stat Block Tier:** 
  □ Commoner (AC 10, HP 4, +0 to everything)
  □ Thug (AC 11, HP 32, Multiattack)
  □ Veteran (AC 17, HP 112)
  □ Custom (see DMG p.274)

**Personality (one memorable trait):**
**Motivation (what they want):**
**Secret (something they hide):**
**Flaw (what gets them in trouble):**
**Voice note (accent, verbal tic, speech pattern):**

**Combat Behaviour:** [Flees at half HP / fights to the death / surrenders if outmatched]
**Roleplaying Hook:** [Why would PCs interact with this NPC again?]
**Loot / Information:** [What do they carry or know?]
```

### NPC Attitude Table (Social Interaction)

| Attitude | Disposition | Default Behaviour |
|----------|------------|-------------------|
| Hostile | −2 or more | Won't help; may attack |
| Unfriendly | −1 | Won't help without significant persuasion |
| Indifferent | 0 | Will help for payment or favour |
| Friendly | +1 | Will help if asked reasonably |
| Helpful | +2 or more | Goes out of their way to assist |

**Shifting Attitude:** Persuasion (DC = 10 + attitude modifier × 5) or roleplay can shift by one step. Intimidation can shift to Hostile (even if "succeeding").

---

## Encounter Building

### Step-by-Step

1. **Know your party:** Count players, note their level
2. **Calculate XP thresholds** (from [05_Combat.md](05_Combat.md) tables), sum across players
3. **Pick monsters:** Look up their XP (CR table in 05_Combat.md)
4. **Apply multiplier** (3–6 monsters = ×2, etc.)
5. **Compare adjusted XP** to party's Easy/Medium/Hard/Deadly thresholds
6. **Check HP and damage:** Even a "Medium" encounter can be lethal if monsters deal high burst damage

### XP Thresholds (Party Totals — 4 Players)

| PC Level | Easy | Medium | Hard | Deadly |
|:--------:|:----:|:------:|:----:|:------:|
| 1 | 100 | 200 | 300 | 400 |
| 2 | 200 | 400 | 600 | 800 |
| 3 | 300 | 600 | 900 | 1,600 |
| 4 | 500 | 1,000 | 1,500 | 2,000 |
| 5 | 1,000 | 2,000 | 3,000 | 4,400 |
| 6 | 1,200 | 2,400 | 3,600 | 5,600 |
| 8 | 1,800 | 3,600 | 5,600 | 8,400 |
| 10 | 2,400 | 4,800 | 7,600 | 11,200 |
| 12 | 4,000 | 8,000 | 12,000 | 18,000 |
| 15 | 5,600 | 11,200 | 17,200 | 25,600 |
| 20 | 11,200 | 22,800 | 34,000 | 50,800 |

### Encounter Design Tips

- **Action economy wins fights:** 3 monsters vs 4 players = players usually win. 6 monsters vs 4 players = much harder.
- **Legendary Actions / Resistance:** Bosses need these to be threatening solo. A CR 10 with 3 Legendary Actions ≠ 3 CR 10 encounters.
- **Environment matters:** Fog, choke points, elevation, difficult terrain can dramatically shift difficulty.
- **Don't metagame for or against PCs** — play monsters intelligently but not omnisciently.
- **"Deadly" ≠ "TPK"** — Deadly means there's a real chance of PC death, not a guaranteed wipe.

---

## Treasure Tables

### Individual Monster Treasure by CR

| CR | Copper | Silver | Electrum | Gold | Platinum |
|----|:------:|:------:|:--------:|:----:|:--------:|
| 0–4 | 5d6 cp | 3d6 sp | — | — | — |
| 5–10 | — | 4d6 × 10 sp | 1d6 × 10 ep | 2d6 × 10 gp | — |
| 11–16 | — | — | — | 4d6 × 100 gp | 1d6 × 10 pp |
| 17+ | — | — | — | 12d6 × 1,000 gp | 8d6 × 100 pp |

### Hoard Treasure by CR (Full Loot Cache)

| CR | Base GP | Magic Items (roll on tables) |
|----|---------|-----------------------------|
| 0–4 | 6d6 × 10 gp + minor items | Roll 1d6: 1–4 roll Table A; 5–6 Table B |
| 5–10 | 2d6 × 100 gp | Roll 1d6: 1–4 Table B; 5–6 Table C |
| 11–16 | 2d6 × 1,000 gp | Roll 1d8: 1–5 Table C; 6–7 Table D; 8 Table E |
| 17+ | 2d6 × 10,000 gp | Roll 1d8: 1–2 Table E; 3–5 Table F; 6–7 Table G; 8 Table H |

> Magic item tables (A through I) are in DMG pp. 144–149.

---

## Exploration Rules

### Navigation & Getting Lost

| Situation | Check |
|-----------|-------|
| Navigate familiar terrain | No check needed |
| Navigate unfamiliar terrain | WIS (Survival) DC 10–20 |
| Navigate at Fast pace | Disadvantage on check |
| Navigating with map | Advantage on check |

**Getting Lost:** On failure, party moves in wrong direction (DM determines). Recover on successful check next check.

### Foraging

- Requires one character devoted to Foraging during travel
- WIS (Survival) check, DC set by terrain:

| Terrain | DC |
|---------|:--:|
| Abundant (forest near water) | 10 |
| Limited (grasslands, hills) | 15 |
| Scarce (desert, wasteland) | 20 |

On success: character finds 1d6 + WIS modifier pounds of food and water.

### Exhaustion Triggers

| Situation | Effect |
|-----------|--------|
| No food for 1 day | After day+CON days without food → gain 1 exhaustion/day |
| Lack of water | After half CON days → gain 1 exhaustion/day (or 2 if hot) |
| Forced march (beyond 8 hrs) | CON save DC 10+1/hr of marching → fail = 1 exhaustion |
| Environmental extremes | CON save each hour or gain exhaustion |

---

## Social Interaction

### Framework

```
1. Determine NPC's INITIAL ATTITUDE (Hostile/Unfriendly/Indifferent/Friendly/Helpful)
2. PCs roleplay their approach
3. DM decides if a check is warranted (always better to reward good roleplay without a check)
4. If check needed:
   ├─ Persuasion (CHA) — honest appeal, logic, bribery
   ├─ Deception (CHA) — lies, misdirection
   ├─ Intimidation (CHA/STR) — threats; shifts attitude to Hostile even on success
   └─ Performance (CHA) — entertain, perform to win over a crowd
5. Success shifts attitude UP one step; Failure may shift DOWN or trigger hostility
```

### Interrogation / Information Extraction

| Method | Mechanic | Risk |
|--------|----------|------|
| Bribery | Trade item/gold for info | None (NPC may take gold and lie) |
| Persuasion | DC 10–25 based on risk to NPC | None |
| Deception | DC = NPC's Insight check | NPC may realize deception |
| Intimidation | DC = NPC's Insight | NPC may become hostile/flee after |
| Zone of Truth | WIS save or can't lie (can stay silent) | Requires spell slot |

---

## Downtime Activities

| Activity | Time | Cost | Outcome |
|----------|:----:|:----:|---------|
| Carousing | 1 week | 25 gp | Roll for social consequences (good or bad); contacts |
| Crafting | 1 day/5 gp value | Materials = half price | Nonmagical items |
| Crafting Magic Item | By rarity (see Equipment) | By rarity | Magic item (requires proficiency + spells) |
| Practicing a Profession | 1 week | — | Maintain modest lifestyle |
| Recovering | 3 days | — | Advantage on saves vs disease/poison |
| Research | 1 week | 50+ gp | Uncover lore (DM sets DC and quality of info) |
| Scribing a Scroll | Days by spell level | 25–5,000 gp | Scroll of a spell you can cast |
| Training | 10 weeks | 250 gp | New language or tool proficiency |
| Training (Class Feature) | Varies | — | Some class features unlock via downtime |
| Running a Business | 1 week | — | Roll: profit or loss |

---

## Session Notes Template

```markdown
## Session [#] — [Date]

**Location:** 
**Players Present:** 
**PCs:** 

### What Happened
(3–5 bullet points of key events)
- 
- 
- 

### NPCs Met / Revisited
| NPC | Location | Relationship | Key Info Shared |
|-----|----------|-------------|----------------|
| | | | |

### Combat Summary
| Encounter | Difficulty | Outcome | XP Awarded |
|-----------|-----------|---------|-----------|
| | | | |

### Loot / Resources Gained
- GP: 
- Items: 
- Information: 

### Plot Threads / Open Hooks
- [ ] 
- [ ] 

### Next Session Setup / Cliffhanger

### DM Notes (private)
```

---

## Random Quest Hook Generator (d20)

| d20 | Hook |
|:---:|------|
| 1 | A child's pet (unusual creature) has been stolen by a local gang |
| 2 | A merchant's caravan hasn't returned from a routine trade route |
| 3 | Strange lights have been seen in the old abandoned mine |
| 4 | The town well has been poisoned; tracks lead into the woods |
| 5 | A noble hires the party to escort a prisoner to the capital |
| 6 | Someone has been impersonating the local lord — badly |
| 7 | An ancient tomb has been opened; the grave robbers haven't come back |
| 8 | A letter arrives addressed to a PC from someone claiming to be their dead relative |
| 9 | The local thieves' guild wants the party to steal something from the temple |
| 10 | The temple wants the party to recover something from the thieves' guild |
| 11 | A creature known to be hunted to extinction has been spotted |
| 12 | Two rival families hire the party — unknowingly — for opposite sides of a dispute |
| 13 | A map to legendary treasure washes up with a dead sailor |
| 14 | A portal has appeared in the town square; things are coming through |
| 15 | The annual festival has been cancelled because the high priest has gone mad |
| 16 | A famous bard offers to write a song about the party in exchange for a "small" favour |
| 17 | Strange weather (blizzard in summer / drought) is linked to an ancient ritual |
| 18 | An imprisoned archmage offers power in exchange for escape |
| 19 | The local militia wants help dealing with bandits who are "too well-organized" |
| 20 | A dying adventurer presses a key and a map into a PC's hand with their last breath |

---

## Weather Table (d20)

| d20 | Weather |
|:---:|---------|
| 1–6 | Clear / Sunny |
| 7–10 | Overcast |
| 11–12 | Fog (lightly obscured beyond 30 ft) |
| 13–14 | Light rain / drizzle |
| 15–16 | Heavy rain (disadvantage on Perception that relies on sight) |
| 17 | Thunderstorm (lightning every 1d6 rounds: creatures in open, DEX DC 13 or 4d10 lightning) |
| 18 | Hail (difficult terrain outdoors; 1 bludgeoning dmg per round unprotected) |
| 19 | Strong wind (disadvantage on ranged attacks; flying costs double) |
| 20 | Extreme condition (roll separately: tornado, blizzard, sandstorm, heat wave) |

---

## Wandering Monster Encounter Frequency

| Environment | Check Interval | Check Die |
|-------------|:--------------:|:---------:|
| Dungeon | Every 10 min travel | 1-in-6 (d6) |
| Urban (dangerous district) | Every hour | 1-in-6 |
| Wilderness (road) | Every 4 hours | 1-in-6 |
| Wilderness (off-road) | Every hour | 1-in-6 |
| Wilderness (dense jungle/swamp) | Every hour | 2-in-6 |

**Encounter Reaction (d12 if no context):**

| d12 | Reaction |
|:---:|---------|
| 1–2 | Immediate attack |
| 3–5 | Hostile — threatening, readying weapons |
| 6–8 | Cautious — watching from distance |
| 9–10 | Indifferent — minding their own business |
| 11–12 | Friendly — curious or helpful |

---

## Monster Quick Stats (Common Encounters)

| Monster | CR | HP | AC | Speed | Key Attacks | Notes |
|---------|:--:|:--:|:--:|:-----:|-------------|-------|
| Goblin | 1/4 | 7 | 15 | 30 | Scimitar +4 (1d6+2) | Nimble Escape (Disengage/Hide BA) |
| Kobold | 1/8 | 5 | 12 | 30 | Dagger +4 (1d4+2) | Pack Tactics, Sunlight Sensitivity |
| Skeleton | 1/4 | 13 | 13 | 30 | Shortsword ×2 | Vuln: bludgeoning; immune: poison/charm |
| Zombie | 1/4 | 22 | 8 | 20 | Slam +3 (1d6+1) | Undead Fortitude (CON save vs death) |
| Wolf | 1/4 | 11 | 13 | 40 | Bite +4 (2d4+2) | Pack Tactics, Trip (STR DC 11) |
| Orc | 1/2 | 15 | 13 | 30 | Greataxe +5 (1d12+3) | Aggressive (BA move toward enemy) |
| Bugbear | 1 | 27 | 16 | 30 | Morningstar +4 (2d8+2) | Surprise Attack (+2d6 first turn) |
| Ogre | 2 | 59 | 11 | 40 | Greatclub +6 (2d8+4) | Large creature |
| Gnoll | 1/2 | 22 | 15 | 30 | Spear +3 (1d6+1) | Rampage (bite as BA after kill) |
| Ghoul | 1 | 22 | 12 | 30 | Claws +2 (2d4) | Paralysis (CON DC 10, 1 min) |
| Troll | 5 | 84 | 15 | 30 | Multiattack (claws+bite) | Regenerate 10/turn; vuln acid/fire |
| Vampire Spawn | 5 | 82 | 15 | 30 | Multiattack (claws+bite) | Bite drains max HP |
| Young Dragon (Red) | 10 | 178 | 18 | 40 (80 fly) | Multiattack + Fire Breath (7d6 DEX DC 17) | Frightful Presence |
| Adult Dragon (Red) | 17 | 256 | 19 | 40 (80 fly) | Multiattack × 3, Fire Breath (16d6 DEX DC 21) | Legendary Actions (3) |
| Ancient Dragon (Red) | 24 | 546 | 22 | 40 (80 fly) | Multiattack × 3, Fire Breath (26d6 DEX DC 24) | Legendary Resistance (3) |

---

## Common Rule Clarifications

| Question | Answer |
|----------|--------|
| Can I take two bonus actions? | No — exactly one bonus action per turn if you have one available |
| Does Dash double Dash? | Yes — each Dash action adds your speed. So 30-ft speed + 2× Dash = 90 ft total |
| Does readying a spell expend the slot? | Yes — the slot is spent when you cast it (the readied action) |
| Does readied action use your reaction? | Yes — you used your action to Ready; spending the readied action uses your reaction |
| Does a familiar make saving throws? | Yes — using its own stats |
| Can Bonus Action healing be combined with Action attack? | Yes — Healing Word (BA) + Attack (Action) is legal |
| Does Eldritch Blast push count as forced movement? | Yes — Repelling Blast invocation is forced movement |
| Can a spell cause opportunity attacks? | No — spells do not trigger OAs unless they also move the caster physically |
| Does a natural 20 crit when incapacitated? | No — you can't make attacks when incapacitated, so crits don't apply |
| Can you attack and cast a cantrip in the same turn? | No — casting any spell (action cantrip) uses your Action, which is your attack action |
| EXCEPTION to above: | If you have Extra Attack AND cast a cantrip as your action — RAW you can't make weapon attacks. But bonus action spells + action attacks work fine |
