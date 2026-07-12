# 10 — MPMB Character Sheet

> **Quick nav:** [README](README.md) · [Scripts: Official](Scripts/Official.md) · [Scripts: Community](Scripts/Community.md) · [Scripts: Homebrew](Scripts/Homebrew.md) · [Online Resources](09_Online_Resources.md)

---

## What Is MPMB?

**MPMB's Character Record Sheet** (MorePurpleMoreBetter) is a fillable, auto-calculating PDF character sheet for D&D 5E. It is the gold standard for players who want:

- **Automatic calculations** — hit points, modifiers, spell slots, proficiency bonuses all update when you fill in your class/level/ability scores
- **Import scripts** — third-party JavaScript files that add any sourcebook (official WotC, 3rd party, or homebrew) to the dropdown menus
- **Complete automation** — adding a class level auto-populates its features; picking a spell adds its description; combat math is handled for you
- **Offline use** — the PDF works entirely in Adobe Acrobat Reader; no internet required after initial download

---

## Requirements

| Requirement | Where to Get It | Notes |
|-------------|----------------|-------|
| **MPMB PDF** | https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet/releases | Latest: v13.2.3 (Dec 2024) |
| **Adobe Acrobat Reader DC** | https://get.adobe.com/reader/ | Version 12.999 or higher; **NOT** Adobe Acrobat Pro or browser PDF viewers |
| **Scripts (optional)** | See [Scripts/Official.md](Scripts/Official.md) | Adds non-SRD content to the sheet |

> **Important:** The MPMB sheet does NOT work in browser PDF viewers (Chrome, Firefox, Edge built-in), Preview on macOS, or Foxit/other readers. **Adobe Acrobat Reader DC only.**

---

## Initial Setup

1. Download the latest MPMB PDF from GitHub releases
2. Open with **Adobe Acrobat Reader DC** (File → Open, do NOT double-click if your system opens PDFs in the browser)
3. If prompted about JavaScript, click **Enable** — the entire sheet runs on PDF JavaScript
4. If you see a yellow security bar, click **Options → Trust this document always**
5. Fill in your character information starting from the first page

---

## How to Import Scripts

Scripts are JavaScript files (`.js`) that add sourcebook content (spells, classes, races, subclasses, feats, magic items, backgrounds, monsters) to MPMB's dropdown menus.

### Import Steps

1. **Download the script file** from GitHub (see Scripts pages)
   - Open the repository → find the `.js` file → click **Raw** → save as `.js` file
   - OR right-click Raw → "Save link as"

2. **Open your MPMB sheet** in Adobe Acrobat Reader DC

3. Navigate to: **Navigation menu → Scripts** (or press `Ctrl+Shift+I`)
   - In older versions: look for the purple bookmark or sidebar icon

4. Click **"Import a Script"** (button varies by PDF version — sometimes found under a purple "Magic Hat" icon or the Functions tab)

5. **Select your downloaded `.js` file**

6. A dialog box appears: configure which sources are active (check boxes for which books you have)

7. The sheet updates immediately; new options appear in class/race/spell dropdowns

### Import Best Practices

- **Import to a fresh sheet** (blank character) when possible — importing mid-character can cause issues
- **Back up your PDF before importing** — save a copy before adding untested scripts
- **Import one script at a time** — if something breaks, it's easier to identify the culprit
- **Check script version** — scripts may specify a minimum MPMB version (e.g., requires v13.x)
- **Read the script README** — most GitHub repos include instructions for the specific script

---

## Script Categories

| Category | What It Contains | Where to Find |
|----------|-----------------|---------------|
| **Official WotC** | PHB, XGtE, TCoE, MToF, VGtM, FToD, SCAG, etc. | [Scripts/Official.md](Scripts/Official.md) |
| **Community** | 3rd party publishers (Kobold Press, MCDM, etc.) | [Scripts/Community.md](Scripts/Community.md) |
| **Homebrew** | Fan-made content, custom subclasses/races | [Scripts/Homebrew.md](Scripts/Homebrew.md) |

---

## Official Resources

| Resource | URL |
|----------|-----|
| MPMB Official Website | https://www.flapkan.com/ |
| GitHub Repository | https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet |
| Latest Release | https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet/releases/latest |
| How to Add Content | https://www.flapkan.com/how-to/add-more-content |
| Script Syntax Docs | https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet/tree/master/additional%20content%20syntax |

---

## Community Script Index

The community maintains a comprehensive Google Sheets index of all known MPMB scripts:

**Community Script Index:** https://docs.google.com/spreadsheets/d/15xq5gP3MujE7nc7POGngFWKLhabkun9BoUW7vvrhkTY/edit

### Index Tabs (Categories)

| Tab | Contents |
|-----|----------|
| 5e SRD | System Reference Document content |
| 5e WotC | Wizards of the Coast official books |
| 5.5e WotC | 2024 Player's Handbook and newer releases |
| 3rd Party | Third-party publishers (Kobold Press, MCDM, etc.) |
| DMsGuild | DMs Guild community content |
| Homebrew | Fan-made homebrew content |
| D&D Wiki | Content from dandwiki.com |
| Unpublished | Work in progress / beta scripts |

---

## Community & Support

| Platform | Channel | Purpose |
|----------|---------|---------|
| Reddit | r/mpmb (https://www.reddit.com/r/mpmb) | Help, script sharing, bug reports |
| MPMB Discord | Link via r/mpmb sidebar | Real-time support, #scripts-index channel |
| GitHub Issues | https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet/issues | Official bug reports |

---

## Troubleshooting

| Problem | Solution |
|---------|----------|
| Sheet doesn't calculate | Enable JavaScript in Acrobat (Edit → Preferences → JavaScript → Enable) |
| Script not appearing after import | Restart Acrobat, reopen PDF |
| "JavaScript Error" on open | Script may be incompatible with your MPMB version; check script requirements |
| Dropdowns missing options | Script not imported; check Functions tab for imported script list |
| Sheet corrupted after import | Restore from backup; try importing scripts one at a time |
| Can't find Import button | Look for purple hat icon, or go to: JS Console (Ctrl+J) and type `AddScript()` |
| PDF opens in browser instead | Right-click PDF → Open with → Adobe Acrobat Reader DC |

---

## MPMB vs Other Character Sheets

| Sheet | Auto-calc | Scripts | Offline | Platform | Best For |
|-------|:---------:|:-------:|:-------:|----------|---------|
| **MPMB PDF** | Yes | Yes | Yes | Adobe Reader | Power users with many sourcebooks |
| **D&D Beyond** | Yes | No | No | Web/App | Beginners; fast entry |
| **Pathbuilder 5e** | Yes | No | Yes | Mobile | Mobile-first players |
| **Roll20 Sheet** | Partial | No | No | Web | Players using Roll20 VTT |
| **Paper Character Sheet** | No | No | Yes | Physical | Traditionalists |
| **Google Sheets Custom** | Yes | Custom | No | Web | Tech-savvy; full customisation |
