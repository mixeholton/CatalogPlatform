# 09 — Online Resources

> **Quick nav:** [README](README.md) · [MPMB](10_MPMB.md) · [DM Tools](08_Dungeon_Master.md)

---

## Free D&D 5e APIs

Both APIs require no authentication and are completely free for personal use.

### D&D 5e SRD API — dnd5eapi.co

**Base URL:** `https://www.dnd5eapi.co/api/2014/`

| Endpoint | URL | Returns |
|----------|-----|---------|
| All ability scores | `/api/2014/ability-scores` | List of 6 scores |
| Single ability score | `/api/2014/ability-scores/cha` | Full details |
| All classes | `/api/2014/classes` | 12 SRD classes |
| Class features | `/api/2014/classes/fighter/levels` | Level-by-level features |
| Class spells | `/api/2014/classes/wizard/spells` | All class spells |
| All spells | `/api/2014/spells` | 319 SRD spells |
| Spell by name | `/api/2014/spells/fireball` | Full spell entry |
| All monsters | `/api/2014/monsters` | Full SRD monster list |
| Monster by name | `/api/2014/monsters/goblin` | Full stat block |
| All races | `/api/2014/races` | SRD races |
| Race details | `/api/2014/races/elf` | Full race entry |
| Subraces | `/api/2014/subraces/high-elf` | Subrace details |
| All equipment | `/api/2014/equipment` | Full equipment list |
| Equipment item | `/api/2014/equipment/longsword` | Item details |
| Magic schools | `/api/2014/magic-schools` | 8 schools |
| Skills | `/api/2014/skills` | 18 skills |
| Conditions | `/api/2014/conditions` | 15 conditions |
| Damage types | `/api/2014/damage-types` | 13 damage types |
| Proficiencies | `/api/2014/proficiencies` | All proficiency types |
| Features | `/api/2014/features` | Class/subclass features |
| Traits | `/api/2014/traits` | Racial traits |

**GraphQL endpoint:** `https://www.dnd5eapi.co/graphql`

```graphql
# Example: Get all 3rd-level spells
{
  spells(level: 3) {
    name
    school { name }
    castingTime
    range
    desc
  }
}
```

**Language support:** Append `?lang=fr-FR` (or other locale) to any endpoint.
**Rate limit:** 10,000 requests/second per IP — effectively unlimited for personal use.
**Source:** https://github.com/5e-bits/5e-srd-api · MIT licensed · TypeScript

---

### Open5e API — api.open5e.com

**Base URL (V2):** `https://api.open5e.com/v2/`

| Endpoint | URL | Content |
|----------|-----|---------|
| Creatures / Monsters | `/v2/creatures/` | 3,200+ monsters (SRD + OGL) |
| Spells | `/v2/spells/` | 1,400+ spells |
| Classes | `/v2/classes/` | Classes with features |
| Races | `/v2/races/` | Races |
| Weapons | `/v2/weapons/` | Weapons |
| Armor | `/v2/armor/` | Armour |
| Feats | `/v2/feats/` | Feats |
| Conditions | `/v2/conditions/` | Conditions |
| Magic Items | `/v2/magic-items/` | 1,600+ magic items |
| Rules Sections | `/v2/rules/` | Rules reference |
| Global Search | `/v2/search/?query=goblin` | Search everything |

**Query parameters:**

```
?query=goblin              # Full-text search
?name__icontains=dragon    # Name filter (case-insensitive)
?ordering=challenge_rating_decimal  # Sort by CR
?limit=25&page=2           # Pagination (default 50/page)
?fields=name,key           # Return only these fields
?document__key__in=srd-2024  # Filter by ruleset
```

**Examples:**
```bash
# All goblins
GET https://api.open5e.com/v2/creatures/?name__icontains=goblin

# Spells by level and school
GET https://api.open5e.com/v2/spells/?level=3

# Monsters sorted by CR
GET https://api.open5e.com/v2/creatures/?ordering=challenge_rating_decimal

# Magic items search
GET https://api.open5e.com/v2/magic-items/?query=ring+of

# All legendary monsters (5+) 
GET https://api.open5e.com/v2/creatures/?challenge_rating_decimal__gte=5
```

**Source:** https://github.com/open5e/open5e-api · Django REST Framework

---

## Free Virtual Tabletops (VTTs)

| VTT | Price | Best For | Notes |
|-----|:-----:|----------|-------|
| **Roll20** | Free tier | Beginners, any browser | Most popular; fog of war; free marketplace content |
| **Foundry VTT** | $50 one-time (DM only) | Advanced users | Best features; self-hosted or cloud; huge module library |
| **Owlbear Rodeo** | Free | Simple battlemaps | Dead simple drag-drop; no account needed for players |
| **Alchemy** | Free tier | Stream-quality VTT | Beautiful UI; share links to players |
| **Talespire** | ~$25 | 3D table-top | Fully 3D dice and maps; impressive visuals |
| **Arkenforge** | $30 | Offline DM screen | Offline use for in-person; drag-fog of war on laptop |
| **Avrae** | Free (Discord bot) | Discord games | Full D&D character sheets + dice in Discord |
| **Dungeon Alchemist** | €25 | Map generation | AI-assisted dungeon map generation |

---

## Character Builders

| Tool | Price | Platform | Notes |
|------|:-----:|----------|-------|
| **D&D Beyond** | Free + paid tiers | Web | Official; auto-calculates everything; excellent mobile app |
| **MPMB PDF** | Free | Adobe Reader | Fully offline; import scripts for any sourcebook → [10_MPMB.md](10_MPMB.md) |
| **Aidedd** | Free | Web | Clean, fast French-made 5e builder |
| **Pathbuilder 5e** | Free | Mobile (iOS/Android) | Excellent mobile character builder |
| **Fight Club 5e** | Free | Mobile (iOS) | Compendium + character builder on iOS |
| **Fifth Edition Character Sheet** | Free | Mobile (Android) | Android equivalent of Fight Club |
| **HeroForge** | Paid | Web | Design and 3D-print your miniature |

---

## Map Creation Tools

| Tool | Price | Best For |
|------|:-----:|----------|
| **Dungeon Scrawl** | Free | Hand-drawn dungeon maps; super fast |
| **Dungeon Draft** | $20 one-time | High-quality battlemaps (local app) |
| **Inkarnate** | Free / $5/mo | World maps and regional maps |
| **Azgaar's Fantasy Map** | Free (browser) | Full world + political generation |
| **Dungeon Map Doodler** | Free | Quick sketch-style maps |
| **Watabou City Generator** | Free | Procedural city maps |
| **Watabou Dungeon Generator** | Free | Procedural dungeon maps |
| **2-Minute Tabletop** | Free (tokens+maps) | High-quality free assets and maps |

---

## Encounter & Monster Tools

| Tool | URL | Notes |
|------|-----|-------|
| **Kobold Fight Club (KFC)** | https://koboldplus.club | The best encounter difficulty calculator; filter monsters by CR, type, source |
| **Donjon 5e Encounter** | https://donjon.bin.sh/5e/random/#type=encounter | Random encounter generator by terrain and level |
| **D&D Beyond Encounter Builder** | https://www.dndbeyond.com/encounter-builder | Official tool, requires account |
| **A5e Monster Finder (Level Up)** | https://www.levelup5e.com/ | Advanced 5e monster search |
| **Open5e Monster Search** | https://api.open5e.com/v2/creatures/ | API-based monster lookup |
| **Improved Initiative** | https://improvedinitiative.app | Initiative tracker with monster stat blocks |
| **Fight Club 5e** | iOS app | Offline monster compendium + tracker |

---

## Rules References

| Resource | URL | Notes |
|----------|-----|-------|
| **5e.tools** | https://5e.tools | Best free rules reference; works offline after initial load |
| **D&D Beyond Free Rules** | https://www.dndbeyond.com/sources/dnd/free-rules | 2024 PHB free tier; complete SRD |
| **SRD 5.1 PDF** | https://dnd.wizards.com/resources/systems-reference-document | Official Wizards free PDF |
| **Basic Rules** | https://dnd.wizards.com/what-is-dnd/basic-rules | Starter rules PDF |
| **Roll20 Compendium** | https://roll20.net/compendium/dnd5e | Free SRD reference integrated with Roll20 |
| **DnD Wiki** | https://www.dandwiki.com | Community wiki (WARNING: mixes official + homebrew, always verify source) |

---

## Generators & DM Utilities

| Tool | What It Generates | URL |
|------|------------------|-----|
| **Donjon 5e Tools** | Dungeons, names, towns, calendars, weather, traps | https://donjon.bin.sh/5e/ |
| **Eigengrau's Generator** | Full towns with NPCs, shops, quests | https://eigengrausgenerator.com |
| **Perchance** | Customizable random generators | https://perchance.org/5e-random-generator |
| **Fantasy Name Generators** | Names for every race, culture, place | https://www.fantasynamegenerators.com |
| **Behind the Name** | Real-world name etymology for inspiration | https://www.behindthename.com |
| **Donjon Spell Lists** | Spell lookup by class/level | https://donjon.bin.sh/5e/spells/ |
| **Magic Item Generator (Donjon)** | Random magic items by rarity | https://donjon.bin.sh/5e/magic_items/ |
| **Room Description Generator** | Quick dungeon room flavour text | https://donjon.bin.sh/fantasy/dungeon/ |
| **NPC Trait Generator** | Personality, bonds, flaws | https://donjon.bin.sh/5e/npc/ |
| **Kassoon Plot Hook Generator** | Story hooks for any level | https://www.kassoon.com/dnd/plot-hook-generator/ |

---

## Dice Rollers

| Tool | Notes |
|------|-------|
| **Roll20 Dice Roller** | Built into VTT; visible to all players |
| **RPG Simple Dice** | Free browser roller, mobile-friendly |
| **Dice Maiden** (Discord bot) | `!roll 1d20+5` in any Discord server |
| **Avrae** (Discord bot) | Full attack/spell roll macros from D&D Beyond |
| **Physical dice** | The real experience — buy a nice set! |

---

## Community

| Platform | Link | Best For |
|----------|------|----------|
| Reddit r/DnD | https://www.reddit.com/r/DnD | General D&D discussion |
| Reddit r/DMAcademy | https://www.reddit.com/r/DMAcademy | DM advice and tools |
| Reddit r/UnearthedArcana | https://www.reddit.com/r/UnearthedArcana | Homebrew content (generally high quality) |
| Reddit r/mpmb | https://www.reddit.com/r/mpmb | MPMB scripts and support |
| D&D Beyond Forums | https://www.dndbeyond.com/forums | Official community |
| MPMB Discord | Via r/mpmb sidebar | MPMB script support channel |
| Kobold Fight Club Discord | Via KFC website | Encounter building community |

---

## Podcasts & Actual Play

| Show | Format | Tone |
|------|--------|------|
| **Critical Role** | Video/podcast (Twitch/YouTube) | Long-form, professional voice acting, emotional |
| **Dimension 20** | Video (Dropout.tv) | High production, often comedic, inventive worlds |
| **Not Another D&D Podcast (NADDPOD)** | Podcast | Comedy, College Humor cast |
| **The Adventure Zone** | Podcast | McElroy family; starts comedy, evolves |
| **Glass Cannon Podcast** | Podcast | Pathfinder/D&D, high storytelling |
| **Dungeons & Daddies** | Podcast | Comedy/drama with an unusual premise |

---

## Learning Resources

| Resource | Format | Best For |
|----------|--------|----------|
| **How to Play D&D (D&D Beyond)** | Video series | Absolute beginners |
| **Matt Colville's "Running the Game"** | YouTube | DM craft and philosophy |
| **Treantmonk's Temple** | YouTube | Optimization and class guides |
| **Dungeon Dudes** | YouTube | Strategy, monster tactics, class breakdowns |
| **Bob World Builder** | YouTube | DM tips, homebrew creation |
| **Taking20** | YouTube | Player optimization |
| **Web DM** | YouTube | History, lore, lore-accurate builds |
