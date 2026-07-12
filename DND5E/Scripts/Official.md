# Scripts — Official WotC Content

> **Quick nav:** [MPMB](../10_MPMB.md) · [Community Scripts](Community.md) · [Homebrew Scripts](Homebrew.md) · [README](../README.md)

---

## How to Import These Scripts

See **[10_MPMB.md → Import Steps](../10_MPMB.md#how-to-import-scripts)** for full instructions.
In short: Download the raw `.js` file → Open MPMB in Adobe Acrobat Reader → Import via the Scripts panel.

---

## Primary Collection: safety-orange Imports

The most widely used and maintained collection of official WotC scripts.

**Repository:** https://github.com/safety-orange/Imports-for-MPMB-s-Character-Sheet  
**Latest Release:** v1.10.1 (February 5, 2025)  
**Stars:** 183+ · **Forks:** 110+  
**License:** MIT

### What This Collection Covers

| Script File | Source Book | Content |
|-------------|-------------|---------|
| `PHB Content [v13.2].js` | Player's Handbook (2014) | All PHB classes, races, backgrounds, spells, feats, equipment |
| `XGtE Content.js` | Xanathar's Guide to Everything | Subclasses, spells, racial feats, downtime rules |
| `TCoE Content.js` | Tasha's Cauldron of Everything | Optional class features, subclasses, spells, group patrons |
| `MToF Content.js` | Mordenkainen's Tome of Foes | Races (Gith, Eladrin, Shadar-kai, etc.), monsters-as-players |
| `VGtM Content.js` | Volo's Guide to Monsters | Monstrous races (Bugbear, Firbolg, Goblin, Kobold, etc.) |
| `FToD Content.js` | Fizban's Treasury of Dragons | Draconic races, Dragon subclasses, Dragon items |
| `SCAG Content.js` | Sword Coast Adventurer's Guide | Forgotten Realms subclasses, backgrounds, spells |
| `GGtR Content.js` | Guildmasters' Guide to Ravnica | Guild backgrounds, subclasses, races |
| `ERftLW Content.js` | Eberron: Rising from the Last War | Warforged, Changeling, Kalashtar, Artificer |
| `WDH Content.js` | Waterdeep: Dragon Heist | Background options |
| `AI Content.js` | Acquisitions Incorporated | New backgrounds and class options |

> **Note:** Scripts for content the DM has not approved/purchased should not be enabled in the checkbox dialog — be honest about which books you own.

---

## 2024 PHB Scripts (5.5e / New Rules)

The 2024 Player's Handbook introduced significantly revised rules. These scripts add the new content.

**Repository:** https://github.com/thepokesimmer/2024-PHB  
**Content:** 2024 PHB species, classes, backgrounds, feats, spells

### Key Changes in 2024 PHB

| Area | 2014 Rule | 2024 Rule |
|------|-----------|-----------|
| Ability Score Bonuses | Locked to race | Choose any score (+2/+1 or +1/+1/+1) |
| Racial Features | Tied to specific ASIs | "Species" with flexible bonuses |
| Backgrounds | Give skills/tools | Also give ASIs and one feat at level 1 |
| Weapon Mastery | Not in game | 6 mastery properties (Cleave, Nick, Push, etc.) |
| Feats | Optional rule | Core to character building |

---

## Other Notable Official-Content Repositories

### RayvenWilk/MPMBScripts-v13

**Repository:** https://github.com/RayvenWilk/MPMBScripts-v13  
**Focus:** v13 compatible versions of various WotC sourcebook scripts  
**Use when:** safety-orange doesn't have the specific book or version you need

### Metacomet10/MPMB-Scripts

**Repository:** https://github.com/Metacomet10/MPMB-Scripts  
**Focus:** Additional official content scripts, including some settings-specific content

---

## Complete WotC Sourcebook Reference

This table lists all major WotC sourcebooks and their script availability:

| Sourcebook | Abbreviation | Type | Script Available? |
|------------|:------------:|------|:-----------------:|
| Player's Handbook (2014) | PHB | Core | Yes (safety-orange) |
| Dungeon Master's Guide | DMG | Core | Partial (magic items) |
| Monster Manual | MM | Core | N/A (DM use) |
| Xanathar's Guide to Everything | XGtE | Expansion | Yes (safety-orange) |
| Tasha's Cauldron of Everything | TCoE | Expansion | Yes (safety-orange) |
| Mordenkainen's Tome of Foes | MToF | Expansion | Yes (safety-orange) |
| Volo's Guide to Monsters | VGtM | Expansion | Yes (safety-orange) |
| Fizban's Treasury of Dragons | FToD | Expansion | Yes (safety-orange) |
| The Wild Beyond the Witchlight | WBtW | Adventure | Partial |
| Strixhaven | SCC | Setting | Community |
| Van Richten's Guide to Ravenloft | VRGtR | Setting | Community |
| Sword Coast Adventurer's Guide | SCAG | Setting | Yes (safety-orange) |
| Guildmasters' Guide to Ravnica | GGtR | Setting | Yes (safety-orange) |
| Eberron: Rising from the Last War | ERftLW | Setting | Yes (safety-orange) |
| Explorer's Guide to Wildemount | EGtW | Setting | Community |
| Mythic Odysseys of Theros | MOoT | Setting | Community |
| Spelljammer: Adventures in Space | SAiS | Setting | Community |
| Player's Handbook (2024) | PHB24 | Core 2024 | Yes (thepokesimmer) |
| Dungeon Master's Guide (2024) | DMG24 | Core 2024 | In progress |

---

## How to Use Multiple Script Collections

You can import multiple scripts to the same MPMB sheet — they don't conflict as long as they're not duplicating the same sourcebook. Recommended load order:

1. Import **PHB Content** first (base classes and spells)
2. Import **XGtE** and **TCoE** (expands existing classes)
3. Import setting-specific books (SCAG, GGtR, ERftLW, etc.)
4. Import community or homebrew scripts last

After all imports, go through each script's checkbox dialog and **only enable books you own/have access to**.

---

## Script Version Compatibility

| MPMB Sheet Version | Compatible Script Versions |
|:-----------------:|--------------------------|
| v13.x (current) | Scripts labelled `[v13]` or without version prefix (assumed current) |
| v12.x (older) | Scripts labelled `[v12]` |
| v13 backward compat | Most v12 scripts still work in v13 |

> Always check the script's README for minimum MPMB version requirements.

---

## Finding Script Raw Download Links

For any GitHub-hosted script:

1. Go to the repository URL
2. Navigate to the `.js` file you want
3. Click the **"Raw"** button (top right of the file view)
4. Right-click the page → **"Save as"** → save with `.js` extension
5. Import this saved file into MPMB

> Never copy-paste JavaScript from the GitHub preview into a text file — use the Raw button to ensure proper encoding.
