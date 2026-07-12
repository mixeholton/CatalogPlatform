# D&D 5E Playroom

A self-contained, offline interactive toolkit for running Dungeons & Dragons 5th Edition. No install, no server, no internet — just open `index.html` in any modern browser. All data auto-saves in your browser's local storage.

## Open it

Double-click **`index.html`** (or right-click → Open with → your browser).

## What's inside

| Tab | What it does |
|-----|--------------|
| **Dashboard** | At-a-glance counts, quick actions, active campaign, resume-combat banner. |
| **Characters** | Full player-character builder: 47 races, all 12 classes + level, ability scores (Standard Array / roll 4d6 / manual), automatic racial bonuses, and **live derived stats** — AC, HP, initiative, proficiency, saves, skill modifiers, passive Perception, spell save DC & attack. Printable-style character sheet view. |
| **NPCs** | One-click **NPC generator** (name, race, role, alignment, personality trait, quirk, bond, secret) plus a full manual editor. Reroll any field. |
| **Enemies** | 60+ SRD monster stat blocks (CR 0–30, Commoner to Tarrasque) with search & CR filter, plus a **homebrew monster** builder. Add any monster to combat — singly or in bulk (×N). |
| **Items** | 110+ SRD items — weapons, armor, adventuring gear, tools, potions, and magic items across all rarities — with category/rarity filters, search, one-click damage rolls, and a **homebrew item** builder. |
| **Combat** | Initiative tracker with turn/round advancement, HP bars, damage/heal, 16 conditions, PC death-save tracker, and one-click "roll all initiative." |
| **Battle Map** | Grid battle-map editor with a 60+ object palette (terrain, props, hazards, markers, and labelled tokens). Paint by click-drag, fill terrain, place tokens with labels, and save/load named maps. |
| **Campaigns** | Multiple campaigns, party assignment, DM notes, and a numbered **session log** (recap, loot, XP). |
| **Tools** | **Encounter difficulty calculator** (party size × level vs adjusted monster XP), attack & damage roller (with advantage + auto crit doubling), and quick generators: quest hooks, tavern names, weather, treasure. |
| **Dice** (floating) | Roll any die, advantage/disadvantage, or custom expressions like `2d6+3`, `4d6k3` (keep highest 3), `2d20kl1`. Crit/fumble highlighting and a running log. |

## Save & Load

The **☰** menu (top-right) exports all your data to a JSON file for backup or moving between devices, and imports it back. Everything is otherwise saved automatically as you work.

## Files

```
Playroom/
├── index.html    ← open this
├── styles.css    ← dark fantasy theme
├── data.js       ← SRD reference data + generators
├── dice.js       ← dice expression engine
├── store.js      ← localStorage persistence
└── app.js        ← all views & logic
```

All rules content is drawn from the D&D 5E System Reference Document (SRD 5.1, CC-BY-4.0).
