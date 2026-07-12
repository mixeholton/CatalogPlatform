# Scripts — Homebrew Content & Script Writing

> **Quick nav:** [MPMB](../10_MPMB.md) · [Official Scripts](Official.md) · [Community Scripts](Community.md) · [README](../README.md)

---

## What Is a Homebrew MPMB Script?

A homebrew MPMB script is a `.js` file that adds custom content — subclasses, races, feats, spells, magic items, or anything else — to the MPMB PDF sheet using MPMB's JavaScript API.

With a script you can:
- Add a custom subclass that appears in the class dropdown
- Create a homebrew race with custom traits
- Define new spells that auto-populate the spells page
- Add magic items to the magic items section
- Create completely custom classes

---

## Before You Write Your Own

Check these sources first — your homebrew content may already exist:

1. **Google Sheets Index:** https://docs.google.com/spreadsheets/d/15xq5gP3MujE7nc7POGngFWKLhabkun9BoUW7vvrhkTY
2. **r/mpmb search:** `site:reddit.com/r/mpmb "[subclass name]"`
3. **Unearthed Arcana content:** Check [Community Scripts](Community.md) for UA scripts

---

## Writing Your Own Script

### Step 1: Read the Documentation

The official MPMB script syntax is documented in the repository:  
**https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet/tree/master/additional%20content%20syntax**

Key documentation files in that folder:

| File | Documents |
|------|-----------|
| `readme.md` | Overview and getting started |
| `SourceList syntax (sources).js` | How to register a source |
| `ClassList syntax (class).js` | Creating a new class or adding to existing |
| `SubclassList syntax (subclass).js` | Creating a subclass |
| `RaceList syntax (race).js` | Creating a race/species |
| `SpellsList syntax (spells).js` | Adding spells |
| `FeatsList syntax (feats).js` | Adding feats |
| `MagicItemsList syntax (magic items).js` | Adding magic items |
| `BackgroundList syntax (backgrounds).js` | Adding backgrounds |

### Step 2: Script File Template

Every MPMB script starts with a source declaration:

```javascript
/*	-WHAT IS THIS FILE-
	This file adds optional material to "MPMB's Character Record Sheet" found at https://flapkan.com/mpmb/charsheets
	Import this file using the "Add Extra Materials" option in the "Settings" menu.
*/

/*	-INFORMATION-
	Subject:	Subclass
	Effect:		This script adds a subclass for the [CLASS], called "[SUBCLASS NAME]"
	Content:	[Brief description of content]
	Code by:	[Your name or handle]
	Date:		[Date of creation]
*/

var iFileName = "Homebrew Subclass - [Name] [v1.0].js";
RequiredSheetVersion("13.1.14");

// Define the source
SourceList["HB:SC"] = {
    name : "Homebrew: [Subclass Name]",
    abbreviation : "HB:SC",
    group : "Homebrew Content",
};

// Add the subclass
AddSubClass("fighter", "homebrew-subclass-name", {
    regExpSearch : /homebrew subclass name/i,
    subname : "My Homebrew Subclass",
    source : [["HB:SC", 0]],
    // ... features
});
```

### Step 3: Common Object Types

#### Adding a Subclass Feature

```javascript
AddSubClass("wizard", "custom-tradition", {
    regExpSearch : /custom tradition/i,
    subname : "Custom Arcane Tradition",
    source : [["HB:CT", 0]],
    features : {
        "subclassfeature2" : {
            name : "Custom Feature",
            source : [["HB:CT", 0]],
            minlevel : 2,
            description : desc([
                "Description of what this feature does",
                "Second line of description"
            ]),
            // action: ['action', ''], // If it takes an action
            // recovery: "long rest",  // If it recovers on long rest
            usages : 1,
            recovery : "long rest",
        },
    },
});
```

#### Adding a Spell

```javascript
SpellsList["my homebrew spell"] = {
    name : "My Homebrew Spell",
    source : [["HB:SC", 0]],
    classes : ["wizard", "sorcerer"],
    level : 3,
    school : "Evoc",
    time : "1 a",
    range : "60 ft",
    components : "V,S,M\x01a handful of stardust",
    duration : "Instantaneous",
    save : "Dex",
    description : "3d10 radiant dmg in 20-ft radius; Save halves; +1d10/SL",
    descriptionFull : "Full description of the spell here...",
};
```

#### Adding a Race

```javascript
RaceList["my homebrew race"] = {
    regExpSearch : /my homebrew race/i,
    name : "My Homebrew Race",
    source : [["HB:R", 0]],
    plural : "My Homebrew Races",
    size : 3, // 3=Medium, 4=Small
    speed : { walk : { spd : 30, enc : 20 } },
    languageProfs : ["Common", 1], // 1 = language of choice
    vision : [["Darkvision", 60]],
    savetxt : { adv_vs : ["charmed", "frightened"] },
    scores : [0, 0, 0, 0, 0, 2], // ASI: [STR, DEX, CON, INT, WIS, CHA]
    trait : "My Homebrew Race\n" +
        "• Custom Trait: Description of the trait.",
};
```

#### Adding a Feat

```javascript
FeatsList["my custom feat"] = {
    name : "My Custom Feat",
    source : [["HB:F", 0]],
    prerequisite : "The ability to cast at least one spell",
    prereqeval : function(v) { return v.isSpellcastingClass; },
    description : "Gain +1 to INT, WIS, or CHA. Once per turn when you deal spell damage, add 1d4.",
    descriptionFull : "Full description...",
    scorestxt : "+1 Intelligence, Wisdom, or Charisma",
    scores : [0, 0, 0, 1, 0, 0], // Example: +1 INT
};
```

---

## Testing Your Script

1. **Make a backup** of your current MPMB sheet before testing
2. **Use a fresh sheet** (blank character) for initial import tests
3. **Open the JavaScript console** in Acrobat: Ctrl+J (Windows) or Cmd+J (Mac)
4. Check the console for JavaScript errors after importing
5. Verify your content appears in the correct dropdowns
6. Test edge cases: multiclassing, unusual spell interactions, feature interactions

---

## Sharing Homebrew Scripts

### On Reddit (r/mpmb)

Post format:
```
[Homebrew] [Subclass Name] for [Class] — [Short description]

Hi all! I created a MPMB script for [X]. This is based on [homebrew source / original creation].

[GitHub link or Google Drive link to .js file]

Features included:
- [Feature 1]
- [Feature 2]

Tested with MPMB v13.x.x. Please let me know if anything breaks!
```

### On GitHub

1. Create a public repository named something like `MPMB-[ContentName]-Script`
2. Include a `README.md` with:
   - What the script adds
   - MPMB version compatibility
   - Source of the homebrew content
   - Installation instructions (link to MPMB import guide)
3. Name your file descriptively: `Homebrew [SubclassName] [Class] [v1.0].js`
4. Tag the repo with: `mpmb`, `dnd5e`, `homebrew`, `javascript`

### On MPMB Discord

Post in the appropriate channel (homebrew-scripts or scripts-sharing). Include:
- What it adds
- GitHub link or file attachment
- MPMB version tested with

---

## Important Warnings

**Copyright and Licensing**
- Scripting officially published WotC content for personal use is generally tolerated
- Sharing scripts for paid WotC content publicly is a legal grey area — the community's unwritten rule is "share links to buy the book alongside the script"
- Original homebrew you created is yours — share freely
- Homebrew based on existing homebrew (by a creator) — check their licensing/permissions

**Safety**
- Only import scripts from sources you trust — MPMB scripts are JavaScript and run with PDF privileges
- Scripts from well-known community repos (safety-orange, etc.) are safe
- Never run scripts sent in private messages from strangers
- If a script asks you to paste code into the Acrobat JS console — don't do it

**Data Backup**
- Save your character PDF regularly
- Keep a backup copy before importing any new script
- The PDF contains your character data; losing it = losing your character sheet

---

## Useful Development References

| Reference | URL |
|-----------|-----|
| MPMB Script Syntax Documentation | https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet/tree/master/additional%20content%20syntax |
| Example scripts in official repo | https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet/tree/master/additional%20content |
| Community examples to learn from | https://github.com/safety-orange/Imports-for-MPMB-s-Character-Sheet |
| r/mpmb "how to write scripts" wiki | https://www.reddit.com/r/mpmb/wiki/ |
| MPMB GitHub Issues (for API questions) | https://github.com/morepurplemorebetter/MPMBs-Character-Record-Sheet/issues |
| D&D 5e SRD API (for reference data) | https://www.dnd5eapi.co/api/2014/ |
