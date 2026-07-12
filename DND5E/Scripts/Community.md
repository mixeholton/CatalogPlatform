# Scripts — Community & Third-Party Content

> **Quick nav:** [MPMB](../10_MPMB.md) · [Official Scripts](Official.md) · [Homebrew Scripts](Homebrew.md) · [README](../README.md)

---

## Overview

Community scripts add content from:
- **Third-party publishers** (Kobold Press, MCDM, Ghostfire Gaming, etc.)
- **DMs Guild** publications
- **Unearthed Arcana** (official WotC playtest content — not final rules)
- **Settings-specific content** not covered by the safety-orange collection

The master index for all community scripts is the **Google Sheets Community Index:**  
https://docs.google.com/spreadsheets/d/15xq5gP3MujE7nc7POGngFWKLhabkun9BoUW7vvrhkTY/edit

---

## Community Repository Index

### AelarTheElfRogue/MPMB

**Repository:** https://github.com/AelarTheElfRogue/MPMB  
**Focus:** Various community content  
**Contains:** Multiple sourcebook scripts, including some harder-to-find content

---

### Alcatraz077/D_and_D_Scripts

**Repository:** https://github.com/Alcatraz077/D_and_D_Scripts  
**Focus:** Varied D&D scripts collection  
**Contains:** Mix of sourcebook additions and utility scripts

---

### warpaltarpers/MPMB-scripts

**Repository:** https://github.com/warpaltarpers/MPMB-scripts  
**Focus:** Specific content additions  
**Contains:** Various spells, subclasses, and race additions

---

### Metacomet10/MPMB-Scripts

**Repository:** https://github.com/Metacomet10/MPMB-Scripts  
**Focus:** Comprehensive script collection  
**Contains:** Both official content backfills and third-party content

---

## Third-Party Publisher Scripts

These scripts require the matching physical or digital sourcebook to use legitimately.

| Publisher | Sourcebook | Script Notes |
|-----------|-----------|-------------|
| **Kobold Press** | Tome of Beasts (monsters) | Community scripted |
| **Kobold Press** | Midgard Heroes (races/backgrounds) | Community scripted |
| **MCDM** | Arcadia Magazine content | Search #scripts-index on MPMB Discord |
| **Ghostfire Gaming** | Grim Hollow Player's Guide | Community scripted |
| **Hit Point Press** | Humblewood | Community scripted |
| **EN Publishing** | Level Up: Advanced 5e | Script Index: search "A5e" |
| **Jetpack7** | Monstrous Compendium | Community scripted |
| **Nord Games** | Ultimate Guide to Alchemy, Crafting & Brewing | Search community index |

> **Finding scripts:** Use Ctrl+F on the Google Sheets index and search by publisher or book name.

---

## Unearthed Arcana (UA) Scripts

Unearthed Arcana is WotC's official playtest content — useful for playtesting upcoming content before it's finalized.

| UA Document | Status | Notes |
|-------------|:------:|-------|
| Various Class Feature Variants | Most finalized in TCoE | Use TCoE scripts instead |
| Artificer (original UA) | Finalized in ERftLW | Use ERftLW script instead |
| Psionics | Partially in TCoE (Psi Warrior/Soulknife) | Use TCoE for final versions |
| 2024 Playtest Packets | Now PHB 2024 | Use 2024 PHB scripts |
| New Ranger (UA) | Not finalized | Some community UA scripts exist |

> UA content changes frequently during development. Always prefer final published versions when they exist.

---

## DMs Guild Community Content

DMs Guild content is sold through https://www.dmsguild.com — it's community-made content using the D&D 5e system.

| Type | How to Find Scripts |
|------|-------------------|
| Popular DMs Guild subclasses/races | Search Google Sheets community index |
| Partnered creators | Often release their own MPMB scripts alongside PDF purchases |
| Self-search | Search Reddit r/mpmb with the product name |

---

## Settings & Adventure Path Scripts

| Setting/Adventure | Script Source |
|------------------|--------------|
| Curse of Strahd (content expansion) | r/mpmb search |
| Waterdeep: Dragon Heist (backgrounds) | safety-orange collection |
| Explorer's Guide to Wildemount | Community (EGtW scripts) |
| Mythic Odysseys of Theros | Community (MOoT scripts) |
| Spelljammer: Adventures in Space | Community (SAiS scripts) |
| Strixhaven | Community |
| Van Richten's Guide to Ravenloft | Community |
| Critical Role: Tal'Dorei Reborn | Community |
| Exandria content (4-Sided Fantasy) | Search r/mpmb |

---

## How to Find Community Scripts

### Method 1: Google Sheets Index (Best)
1. Open https://docs.google.com/spreadsheets/d/15xq5gP3MujE7nc7POGngFWKLhabkun9BoUW7vvrhkTY
2. Use Ctrl+F to search by book name, publisher, or content type
3. Click the GitHub link for verified scripts

### Method 2: Reddit r/mpmb
1. Go to https://www.reddit.com/r/mpmb
2. Use the search: `site:reddit.com/r/mpmb [book name]`
3. Look for posts with links to GitHub or Google Drive

### Method 3: MPMB Discord
1. Join via the link in the r/mpmb sidebar
2. Browse `#scripts-index` channel
3. Search with Ctrl+F in Discord

### Method 4: GitHub Search
```
site:github.com "MPMB" "[book name]"
```

---

## Quality Evaluation Checklist

Before importing any community script:

- [ ] Script has recent commits (last updated within 2 years)
- [ ] Repository has README with instructions
- [ ] Issues tab shows responsiveness from author (or few unresolved issues)
- [ ] Listed in the community Google Sheets index (peer-reviewed)
- [ ] Specifies MPMB version compatibility
- [ ] You have the corresponding sourcebook

**Red flags to watch for:**
- Last commit 3+ years ago (may break on newer MPMB versions)
- No README or documentation
- Very few stars/forks with no community feedback
- Uses outdated MPMB API calls (check script syntax docs for current methods)

---

## Reporting Script Issues

If you find a bug in a community script:
1. Check if it's already reported in the repository's Issues tab
2. If not, open a new Issue with: MPMB version, script version, what you did, what happened
3. Post in r/mpmb with `[bug]` tag for community help
4. Never edit the raw `.js` files yourself unless you know what you're doing
