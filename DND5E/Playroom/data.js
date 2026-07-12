/* ============================================================
   D&D 5E Playroom — SRD reference data & generators
   ============================================================ */
window.DND = (function () {

  const ABILITIES = ["str", "dex", "con", "int", "wis", "cha"];
  const ABILITY_NAMES = { str:"Strength", dex:"Dexterity", con:"Constitution", int:"Intelligence", wis:"Wisdom", cha:"Charisma" };

  const SKILLS = {
    acrobatics:"dex", "animal handling":"wis", arcana:"int", athletics:"str",
    deception:"cha", history:"int", insight:"wis", intimidation:"cha",
    investigation:"int", medicine:"wis", nature:"int", perception:"wis",
    performance:"cha", persuasion:"cha", religion:"int", "sleight of hand":"dex",
    stealth:"dex", survival:"wis"
  };

  // hitDie, primary ability, saves, skills to offer
  const CLASSES = {
    Barbarian:{ hd:12, primary:["str"], saves:["str","con"], skills:4 },
    Bard:{ hd:8, primary:["cha"], saves:["dex","cha"], caster:"full", spellAbility:"cha", skills:3 },
    Cleric:{ hd:8, primary:["wis"], saves:["wis","cha"], caster:"full", spellAbility:"wis", skills:2 },
    Druid:{ hd:8, primary:["wis"], saves:["int","wis"], caster:"full", spellAbility:"wis", skills:2 },
    Fighter:{ hd:10, primary:["str","dex"], saves:["str","con"], skills:2 },
    Monk:{ hd:8, primary:["dex","wis"], saves:["str","dex"], skills:2 },
    Paladin:{ hd:10, primary:["str","cha"], saves:["wis","cha"], caster:"half", spellAbility:"cha", skills:2 },
    Ranger:{ hd:10, primary:["dex","wis"], saves:["str","dex"], caster:"half", spellAbility:"wis", skills:3 },
    Rogue:{ hd:8, primary:["dex"], saves:["dex","int"], skills:4 },
    Sorcerer:{ hd:6, primary:["cha"], saves:["con","cha"], caster:"full", spellAbility:"cha", skills:2 },
    Warlock:{ hd:8, primary:["cha"], saves:["wis","cha"], caster:"pact", spellAbility:"cha", skills:2 },
    Wizard:{ hd:6, primary:["int"], saves:["int","wis"], caster:"full", spellAbility:"int", skills:2 }
  };

  // asi: ability bonuses, speed, darkvision
  const RACES = {
    "Human":{ asi:{str:1,dex:1,con:1,int:1,wis:1,cha:1}, speed:30, size:"Medium", traits:["Versatile"] },
    "Elf (High)":{ asi:{dex:2,int:1}, speed:30, size:"Medium", darkvision:60, traits:["Fey Ancestry","Trance","Perception prof."] },
    "Elf (Wood)":{ asi:{dex:2,wis:1}, speed:35, size:"Medium", darkvision:60, traits:["Fey Ancestry","Mask of the Wild"] },
    "Elf (Drow)":{ asi:{dex:2,cha:1}, speed:30, size:"Medium", darkvision:120, traits:["Sunlight Sensitivity","Drow Magic"] },
    "Dwarf (Hill)":{ asi:{con:2,wis:1}, speed:25, size:"Medium", darkvision:60, traits:["Dwarven Resilience","+1 HP/level"] },
    "Dwarf (Mountain)":{ asi:{con:2,str:2}, speed:25, size:"Medium", darkvision:60, traits:["Armor Training","Dwarven Resilience"] },
    "Halfling (Lightfoot)":{ asi:{dex:2,cha:1}, speed:25, size:"Small", traits:["Lucky","Brave","Naturally Stealthy"] },
    "Halfling (Stout)":{ asi:{dex:2,con:1}, speed:25, size:"Small", traits:["Lucky","Brave","Poison Resilience"] },
    "Dragonborn":{ asi:{str:2,cha:1}, speed:30, size:"Medium", traits:["Breath Weapon","Damage Resistance"] },
    "Gnome (Rock)":{ asi:{int:2,con:1}, speed:25, size:"Small", darkvision:60, traits:["Gnome Cunning","Tinker"] },
    "Gnome (Forest)":{ asi:{int:2,dex:1}, speed:25, size:"Small", darkvision:60, traits:["Gnome Cunning","Minor Illusion"] },
    "Half-Elf":{ asi:{cha:2,_choose2:1}, speed:30, size:"Medium", darkvision:60, traits:["Fey Ancestry","2 skills","+1 to two abilities"] },
    "Half-Orc":{ asi:{str:2,con:1}, speed:30, size:"Medium", darkvision:60, traits:["Relentless Endurance","Savage Attacks"] },
    "Tiefling":{ asi:{cha:2,int:1}, speed:30, size:"Medium", darkvision:60, traits:["Hellish Resistance","Infernal Legacy"] },
    "Aarakocra":{ asi:{dex:2,wis:1}, speed:25, size:"Medium", traits:["Fly 50ft","Talons"] },
    "Aasimar (Protector)":{ asi:{cha:2,wis:1}, speed:30, size:"Medium", darkvision:60, traits:["Celestial Resistance","Healing Hands","Radiant Soul (wings)"] },
    "Aasimar (Scourge)":{ asi:{cha:2,con:1}, speed:30, size:"Medium", darkvision:60, traits:["Celestial Resistance","Radiant Consumption"] },
    "Bugbear":{ asi:{str:2,dex:1}, speed:30, size:"Medium", darkvision:60, traits:["Long-Limbed (+5ft reach)","Powerful Build","Surprise Attack"] },
    "Firbolg":{ asi:{wis:2,str:1}, speed:30, size:"Medium", traits:["Firbolg Magic","Hidden Step","Powerful Build","Speech of Beast and Leaf"] },
    "Genasi (Air)":{ asi:{con:2,dex:1}, speed:30, size:"Medium", traits:["Unending Breath","Mingle with the Wind (levitate)"] },
    "Genasi (Earth)":{ asi:{con:2,str:1}, speed:30, size:"Medium", traits:["Earth Walk","Merge with Stone (pass without trace)"] },
    "Genasi (Fire)":{ asi:{con:2,int:1}, speed:30, size:"Medium", darkvision:60, traits:["Fire Resistance","Reach to the Blaze (produce flame)"] },
    "Genasi (Water)":{ asi:{con:2,wis:1}, speed:30, size:"Medium", traits:["Swim 30ft","Amphibious","Acid Resistance","Call to the Wave"] },
    "Goblin":{ asi:{dex:2,con:1}, speed:30, size:"Small", darkvision:60, traits:["Fury of the Small","Nimble Escape"] },
    "Goliath":{ asi:{str:2,con:1}, speed:30, size:"Medium", traits:["Stone's Endurance","Powerful Build","Mountain Born (cold adapted)"] },
    "Kenku":{ asi:{dex:2,wis:1}, speed:30, size:"Medium", traits:["Expert Forgery","Kenku Training","Mimicry"] },
    "Kobold":{ asi:{dex:2}, speed:30, size:"Small", darkvision:60, traits:["Pack Tactics","Sunlight Sensitivity","Grovel/Cower/Beg"] },
    "Lizardfolk":{ asi:{con:2,wis:1}, speed:30, size:"Medium", traits:["Swim 30ft","Natural Armor (13+DEX)","Hungry Jaws","Hold Breath"] },
    "Orc":{ asi:{str:2,con:1}, speed:30, size:"Medium", darkvision:60, traits:["Aggressive","Powerful Build","Primal Intuition"] },
    "Tabaxi":{ asi:{dex:2,cha:1}, speed:30, size:"Medium", darkvision:60, traits:["Feline Agility","Cat's Claws","Cat's Talent","Climb 20ft"] },
    "Tortle":{ asi:{str:2,wis:1}, speed:30, size:"Medium", traits:["Natural Armor (AC 17)","Shell Defense","Hold Breath","Claws"] },
    "Triton":{ asi:{str:1,con:1,cha:1}, speed:30, size:"Medium", traits:["Swim 30ft","Amphibious","Cold Resistance","Control Air and Water","Guardians of the Depths"] },
    "Yuan-ti Pureblood":{ asi:{cha:2,int:1}, speed:30, size:"Medium", darkvision:60, traits:["Magic Resistance","Poison Immunity","Innate Spellcasting","Serpent's Tongue"] },
    "Warforged":{ asi:{con:2,_choose1:1}, speed:30, size:"Medium", traits:["+1 to one ability","Constructed Resilience","Integrated Protection (+1 AC)","Sentry's Rest"] },
    "Changeling":{ asi:{cha:2,_choose1:1}, speed:30, size:"Medium", darkvision:60, traits:["+1 to one ability","Shapechanger","Unsettling Visage","Divergent Persona"] },
    "Kalashtar":{ asi:{wis:2,cha:1}, speed:30, size:"Medium", traits:["Dual Mind","Mental Discipline","Mind Link","Severed from Dreams"] },
    "Shifter (Beasthide)":{ asi:{con:2,wis:1}, speed:30, size:"Medium", darkvision:60, traits:["Shifting (temp HP)","Natural Athlete"] },
    "Shifter (Swiftstride)":{ asi:{dex:2,cha:1}, speed:30, size:"Medium", darkvision:60, traits:["Shifting (+10ft speed)","Graceful Quickstep"] },
    "Minotaur":{ asi:{str:2,con:1}, speed:30, size:"Medium", traits:["Horns (1d6)","Goring Rush","Hammering Horns","Imposing Presence"] },
    "Centaur":{ asi:{str:2,wis:1}, speed:40, size:"Medium", traits:["Charge (2d6)","Hooves","Equine Build","Survivor"] },
    "Satyr":{ asi:{cha:2,dex:1}, speed:35, size:"Medium", traits:["Magic Resistance","Ram (1d4)","Mirthful Leaps","Reveler"] },
    "Fairy":{ asi:{dex:2,_choose1:1}, speed:30, size:"Small", traits:["+1 to one ability","Fly 30ft","Fairy Magic (druidcraft)"] },
    "Harengon":{ asi:{dex:2,_choose1:1}, speed:30, size:"Medium", traits:["+1 to one ability","Rabbit Hop","Hare-Trigger (init bonus)","Lucky Footwork"] },
    "Owlin":{ asi:{dex:2,_choose1:1}, speed:30, size:"Medium", darkvision:120, traits:["+1 to one ability","Fly 30ft","Silent Flight"] },
    "Loxodon":{ asi:{con:2,wis:1}, speed:30, size:"Medium", traits:["Natural Armor (12+WIS)","Trunk (grab/reach)","Powerful Build","Loxodon Serenity"] },
    "Githyanki":{ asi:{str:2,int:1}, speed:30, size:"Medium", traits:["Decadent Mastery","Githyanki Psionics (mage hand)","Astral Knowledge"] },
    "Deep Gnome (Svirfneblin)":{ asi:{int:2,dex:1}, speed:25, size:"Small", darkvision:120, traits:["Gnome Cunning","Stone Camouflage"] }
  };

  const BACKGROUNDS = {
    "Acolyte":{ skills:["insight","religion"] },
    "Charlatan":{ skills:["deception","sleight of hand"] },
    "Criminal":{ skills:["deception","stealth"] },
    "Entertainer":{ skills:["acrobatics","performance"] },
    "Folk Hero":{ skills:["animal handling","survival"] },
    "Guild Artisan":{ skills:["insight","persuasion"] },
    "Hermit":{ skills:["medicine","religion"] },
    "Noble":{ skills:["history","persuasion"] },
    "Outlander":{ skills:["athletics","survival"] },
    "Sage":{ skills:["arcana","history"] },
    "Sailor":{ skills:["athletics","perception"] },
    "Soldier":{ skills:["athletics","intimidation"] },
    "Urchin":{ skills:["sleight of hand","stealth"] }
  };

  const CONDITIONS = ["Blinded","Charmed","Deafened","Frightened","Grappled","Incapacitated",
    "Invisible","Paralyzed","Petrified","Poisoned","Prone","Restrained","Stunned","Unconscious","Exhaustion 1","Concentrating"];

  const ALIGNMENTS = ["LG","NG","CG","LN","N","CN","LE","NE","CE"];

  // Proficiency bonus by level
  function profBonus(level){ return Math.floor((Math.max(1,level) - 1) / 4) + 2; }
  function mod(score){ return Math.floor((score - 10) / 2); }
  function fmtMod(m){ return (m >= 0 ? "+" : "") + m; }

  // XP thresholds per character level [easy, medium, hard, deadly]
  const XP_THRESHOLDS = {
    1:[25,50,75,100], 2:[50,100,150,200], 3:[75,150,225,400], 4:[125,250,375,500],
    5:[250,500,750,1100], 6:[300,600,900,1400], 7:[350,750,1100,1700], 8:[450,900,1400,2100],
    9:[550,1100,1600,2400], 10:[600,1200,1900,2800], 11:[800,1600,2400,3600], 12:[1000,2000,3000,4500],
    13:[1100,2200,3400,5100], 14:[1250,2500,3800,5700], 15:[1400,2800,4300,6400], 16:[1600,3200,4800,7200],
    17:[2000,3900,5900,8800], 18:[2100,4200,6300,9500], 19:[2400,4900,7300,10900], 20:[2800,5700,8500,12700]
  };

  // Monster XP by CR
  const CR_XP = {
    "0":10,"1/8":25,"1/4":50,"1/2":100,"1":200,"2":450,"3":700,"4":1100,"5":1800,
    "6":2300,"7":2900,"8":3900,"9":5000,"10":5900,"11":7200,"12":8400,"13":10000,
    "14":11500,"15":13000,"16":15000,"17":18000,"18":20000,"19":22000,"20":25000,
    "21":33000,"22":41000,"23":50000,"24":62000,"25":75000,"26":90000,"27":105000,
    "28":120000,"29":135000,"30":155000
  };

  // Encounter multiplier by number of monsters
  function encounterMultiplier(n){
    if (n <= 1) return 1;
    if (n === 2) return 1.5;
    if (n <= 6) return 2;
    if (n <= 10) return 2.5;
    if (n <= 14) return 3;
    return 4;
  }

  // ---- Sample SRD monsters (stat blocks) ----
  const MONSTERS = [
    { name:"Goblin", cr:"1/4", type:"humanoid", size:"Small", ac:15, hp:7, hd:"2d6", speed:30,
      str:8,dex:14,con:10,int:10,wis:8,cha:8, actions:"Scimitar +4 (1d6+2 slashing), Shortbow +4 (1d6+2 piercing)",
      traits:"Nimble Escape: Disengage or Hide as bonus action." },
    { name:"Wolf", cr:"1/4", type:"beast", size:"Medium", ac:13, hp:11, hd:"2d8+2", speed:40,
      str:12,dex:15,con:12,int:3,wis:12,cha:6, actions:"Bite +4 (2d4+2 piercing, DC 11 STR or prone)",
      traits:"Pack Tactics, Keen Hearing and Smell." },
    { name:"Orc", cr:"1/2", type:"humanoid", size:"Medium", ac:13, hp:15, hd:"2d8+6", speed:30,
      str:16,dex:12,con:16,int:7,wis:11,cha:10, actions:"Greataxe +5 (1d12+3 slashing), Javelin +5 (1d6+3)",
      traits:"Aggressive: bonus action move toward enemy." },
    { name:"Skeleton", cr:"1/4", type:"undead", size:"Medium", ac:13, hp:13, hd:"2d8+4", speed:30,
      str:10,dex:14,con:15,int:6,wis:8,cha:5, actions:"Shortsword +4 (1d6+2 piercing), Shortbow +4 (1d6+2)",
      traits:"Vulnerable bludgeoning; immune poison, exhaustion." },
    { name:"Bandit", cr:"1/8", type:"humanoid", size:"Medium", ac:12, hp:11, hd:"2d8+2", speed:30,
      str:11,dex:12,con:12,int:10,wis:10,cha:10, actions:"Scimitar +3 (1d6+1), Light crossbow +3 (1d8+1)", traits:"" },
    { name:"Zombie", cr:"1/4", type:"undead", size:"Medium", ac:8, hp:22, hd:"3d8+9", speed:20,
      str:13,dex:6,con:16,int:3,wis:6,cha:5, actions:"Slam +3 (1d6+1 bludgeoning)",
      traits:"Undead Fortitude: DC 5+dmg CON save to drop to 1 HP instead of 0." },
    { name:"Ogre", cr:"2", type:"giant", size:"Large", ac:11, hp:59, hd:"7d10+21", speed:40,
      str:19,dex:8,con:16,int:5,wis:7,cha:7, actions:"Greatclub +6 (2d8+4 bludgeoning), Javelin +6 (2d6+4)", traits:"" },
    { name:"Dire Wolf", cr:"1", type:"beast", size:"Large", ac:14, hp:37, hd:"5d10+10", speed:50,
      str:17,dex:15,con:15,int:3,wis:12,cha:7, actions:"Bite +5 (2d6+3 piercing, DC 13 STR or prone)",
      traits:"Pack Tactics, Keen Hearing and Smell." },
    { name:"Bugbear", cr:"1", type:"humanoid", size:"Medium", ac:16, hp:27, hd:"5d8+5", speed:30,
      str:15,dex:14,con:13,int:8,wis:11,cha:9, actions:"Morningstar +4 (2d8+2 piercing), Javelin +4 (2d6+2)",
      traits:"Brute, Surprise Attack (+2d6 on surprised targets)." },
    { name:"Hobgoblin", cr:"1/2", type:"humanoid", size:"Medium", ac:18, hp:11, hd:"2d8+2", speed:30,
      str:13,dex:12,con:12,int:10,wis:10,cha:9, actions:"Longsword +3 (1d8+1), Longbow +3 (1d8+1)",
      traits:"Martial Advantage: +2d6 once/turn if ally within 5ft of target." },
    { name:"Owlbear", cr:"3", type:"monstrosity", size:"Large", ac:13, hp:59, hd:"7d10+21", speed:40,
      str:20,dex:12,con:17,int:3,wis:12,cha:7, actions:"Multiattack: Beak +7 (1d10+5) + Claws +7 (2d8+5)",
      traits:"Keen Sight and Smell." },
    { name:"Brown Bear", cr:"1", type:"beast", size:"Large", ac:11, hp:34, hd:"4d10+12", speed:40,
      str:19,dex:10,con:16,int:2,wis:13,cha:7, actions:"Multiattack: Bite +5 (1d8+4) + Claws +5 (2d6+4)", traits:"Keen Smell." },
    { name:"Giant Spider", cr:"1", type:"beast", size:"Large", ac:14, hp:26, hd:"4d10+4", speed:30,
      str:14,dex:16,con:12,int:2,wis:11,cha:4, actions:"Bite +5 (1d8+3 + 2d8 poison, DC 11 CON), Web (Restrain, DC 12 DEX)",
      traits:"Spider Climb, Web Sense, Web Walker." },
    { name:"Cultist", cr:"1/8", type:"humanoid", size:"Medium", ac:12, hp:9, hd:"2d8", speed:30,
      str:11,dex:12,con:10,int:10,wis:11,cha:10, actions:"Scimitar +3 (1d6+1 slashing)", traits:"Dark Devotion." },
    { name:"Acolyte", cr:"1/4", type:"humanoid", size:"Medium", ac:10, hp:9, hd:"2d8", speed:30,
      str:10,dex:10,con:10,int:10,wis:14,cha:11, actions:"Club +2 (1d4). Spellcasting (DC 12): sacred flame, cure wounds, bless.", traits:"" },
    { name:"Veteran", cr:"3", type:"humanoid", size:"Medium", ac:17, hp:58, hd:"9d8+18", speed:30,
      str:16,dex:13,con:14,int:10,wis:11,cha:10, actions:"Multiattack 2x Longsword +5 (1d8+3), Shortsword +5 (1d6+3), Crossbow +3 (1d10+1)", traits:"" },
    { name:"Troll", cr:"5", type:"giant", size:"Large", ac:15, hp:84, hd:"8d10+40", speed:30,
      str:18,dex:13,con:20,int:7,wis:9,cha:7, actions:"Multiattack: Bite +7 (1d6+4) + 2 Claws +7 (2d6+4)",
      traits:"Regeneration 10 HP/turn (not acid/fire), Keen Smell." },
    { name:"Young Red Dragon", cr:"10", type:"dragon", size:"Large", ac:18, hp:178, hd:"17d10+85", speed:40,
      str:23,dex:10,con:21,int:14,wis:11,cha:19, actions:"Multiattack: Bite +10 (2d10+6 + 1d6 fire) + 2 Claws +10 (2d6+6). Fire Breath (DC 17, 16d6 fire).",
      traits:"Fire Immunity, Blindsight 30ft, Darkvision 120ft." },
    { name:"Mage", cr:"6", type:"humanoid", size:"Medium", ac:12, hp:40, hd:"9d8", speed:30,
      str:9,dex:14,con:11,int:17,wis:12,cha:11, actions:"Dagger +5 (1d4+2). Spellcasting (DC 14): fireball, misty step, counterspell, shield.", traits:"" },
    { name:"Giant Rat", cr:"1/8", type:"beast", size:"Small", ac:12, hp:7, hd:"2d6", speed:30,
      str:7,dex:15,con:11,int:2,wis:10,cha:4, actions:"Bite +4 (1d4+2 piercing)", traits:"Pack Tactics, Keen Smell." },
    { name:"Commoner", cr:"0", type:"humanoid", size:"Medium", ac:10, hp:4, hd:"1d8", speed:30,
      str:10,dex:10,con:10,int:10,wis:10,cha:10, actions:"Club +2 (1d4 bludgeoning)", traits:"" },
    { name:"Bat", cr:"0", type:"beast", size:"Tiny", ac:12, hp:1, hd:"1d4-1", speed:5,
      str:2,dex:15,con:8,int:2,wis:12,cha:4, actions:"Bite +0 (1 piercing)", traits:"Echolocation, Keen Hearing, Fly 30ft." },
    { name:"Kobold", cr:"1/8", type:"humanoid", size:"Small", ac:12, hp:5, hd:"2d6-2", speed:30,
      str:7,dex:15,con:9,int:8,wis:7,cha:8, actions:"Dagger +4 (1d4+2), Sling +4 (1d4+2)", traits:"Pack Tactics, Sunlight Sensitivity." },
    { name:"Guard", cr:"1/8", type:"humanoid", size:"Medium", ac:16, hp:11, hd:"2d8+2", speed:30,
      str:13,dex:12,con:12,int:10,wis:11,cha:10, actions:"Spear +3 (1d6+1 piercing)", traits:"" },
    { name:"Boar", cr:"1/4", type:"beast", size:"Medium", ac:11, hp:11, hd:"2d8+2", speed:40,
      str:13,dex:11,con:12,int:2,wis:9,cha:5, actions:"Tusk +3 (1d6+1 slashing)", traits:"Charge, Relentless." },
    { name:"Gnoll", cr:"1/2", type:"humanoid", size:"Medium", ac:15, hp:22, hd:"5d8", speed:30,
      str:14,dex:12,con:11,int:6,wis:10,cha:7, actions:"Bite +4 (1d4+2), Spear +4 (1d6+2), Longbow +3 (1d8+1)", traits:"Rampage: bonus move+bite when reducing a creature to 0 HP." },
    { name:"Scout", cr:"1/2", type:"humanoid", size:"Medium", ac:13, hp:16, hd:"3d8+3", speed:30,
      str:11,dex:14,con:12,int:11,wis:13,cha:11, actions:"Multiattack 2: Shortsword +4 (1d6+2), Longbow +4 (1d8+2)", traits:"Keen Hearing and Sight." },
    { name:"Thug", cr:"1/2", type:"humanoid", size:"Medium", ac:11, hp:32, hd:"5d8+10", speed:30,
      str:15,dex:11,con:14,int:10,wis:10,cha:11, actions:"Multiattack 2: Mace +4 (1d6+2), Heavy crossbow +2 (1d10)", traits:"Pack Tactics." },
    { name:"Ghoul", cr:"1", type:"undead", size:"Medium", ac:12, hp:22, hd:"5d8", speed:30,
      str:13,dex:15,con:10,int:7,wis:10,cha:6, actions:"Bite +2 (2d6+2), Claws +4 (2d4+2 + DC 10 CON or paralyzed)", traits:"Immune poison; paralysis (non-elf)." },
    { name:"Tiger", cr:"1", type:"beast", size:"Large", ac:12, hp:37, hd:"5d10+10", speed:40,
      str:17,dex:15,con:14,int:3,wis:12,cha:8, actions:"Bite +5 (1d10+3), Claw +5 (1d8+3)", traits:"Pounce, Keen Smell." },
    { name:"Specter", cr:"1", type:"undead", size:"Medium", ac:12, hp:22, hd:"5d8", speed:30,
      str:1,dex:14,con:11,int:10,wis:10,cha:11, actions:"Life Drain +4 (3d6 necrotic, DC 10 CON or max HP reduced)", traits:"Incorporeal Movement, Fly 50ft, Sunlight Sensitivity." },
    { name:"Cult Fanatic", cr:"2", type:"humanoid", size:"Medium", ac:13, hp:33, hd:"6d8+6", speed:30,
      str:11,dex:14,con:12,int:10,wis:13,cha:14, actions:"Multiattack 2 Daggers +4 (1d4+2). Spellcasting (DC 11): inflict wounds, spiritual weapon, hold person.", traits:"Dark Devotion." },
    { name:"Gargoyle", cr:"2", type:"elemental", size:"Medium", ac:15, hp:52, hd:"7d8+21", speed:30,
      str:15,dex:11,con:16,int:6,wis:11,cha:7, actions:"Multiattack: Bite +4 (1d6+2), Claws +4 (1d6+2)", traits:"False Appearance, resist nonmagical damage, Fly 60ft." },
    { name:"Werewolf", cr:"3", type:"humanoid", size:"Medium", ac:12, hp:58, hd:"9d8+18", speed:30,
      str:15,dex:13,con:14,int:10,wis:11,cha:10, actions:"Multiattack 2: Bite +4 (1d8+2 + curse), Claws +4 (2d4+2)", traits:"Shapechanger, immune nonmagical non-silver damage." },
    { name:"Wight", cr:"3", type:"undead", size:"Medium", ac:14, hp:45, hd:"6d8+18", speed:30,
      str:15,dex:14,con:16,int:10,wis:13,cha:15, actions:"Multiattack 2: Longsword +4 (1d8+2), Life Drain +4 (1d6+2 necrotic, reduces max HP)", traits:"Sunlight Sensitivity, raises zombies." },
    { name:"Manticore", cr:"3", type:"monstrosity", size:"Large", ac:14, hp:68, hd:"8d10+24", speed:30,
      str:17,dex:16,con:17,int:7,wis:12,cha:8, actions:"Multiattack 3: Bite +5 (1d8+3), Claw +5 (1d6+3), Tail spike +5 (1d8+3, ranged 100ft)", traits:"Tail Spikes (24), Fly 50ft." },
    { name:"Ettin", cr:"4", type:"giant", size:"Large", ac:12, hp:85, hd:"10d10+30", speed:40,
      str:21,dex:8,con:17,int:6,wis:10,cha:8, actions:"Multiattack: Battleaxe +7 (2d8+5), Morningstar +7 (2d8+5)", traits:"Two Heads (adv vs blind/charm/deaf/frighten/stun), Wakeful." },
    { name:"Ghost", cr:"4", type:"undead", size:"Medium", ac:11, hp:45, hd:"10d8", speed:0,
      str:7,dex:13,con:10,int:10,wis:12,cha:17, actions:"Withering Touch +5 (4d6+3 necrotic), Horrifying Visage, Possession (DC 13 CHA)", traits:"Incorporeal, Etherealness, Fly 40ft (hover)." },
    { name:"Banshee", cr:"4", type:"undead", size:"Medium", ac:12, hp:58, hd:"13d8", speed:0,
      str:1,dex:14,con:10,int:12,wis:11,cha:17, actions:"Corrupting Touch +4 (3d6+2 necrotic). Wail (DC 13 CON or drop to 0 HP).", traits:"Detect Life, Incorporeal, Fly 40ft." },
    { name:"Hill Giant", cr:"5", type:"giant", size:"Huge", ac:13, hp:105, hd:"10d12+40", speed:40,
      str:21,dex:8,con:19,int:5,wis:9,cha:6, actions:"Multiattack 2: Greatclub +8 (3d8+5), Rock +8 (3d10+5 ranged)", traits:"" },
    { name:"Air Elemental", cr:"5", type:"elemental", size:"Large", ac:15, hp:90, hd:"12d10+24", speed:0,
      str:14,dex:20,con:14,int:6,wis:10,cha:6, actions:"Multiattack 2 Slam +8 (2d8+5), Whirlwind (DC 13 STR, 3d8+5)", traits:"Air Form, Fly 90ft, resist nonmagical damage." },
    { name:"Wraith", cr:"5", type:"undead", size:"Medium", ac:13, hp:67, hd:"9d8+27", speed:0,
      str:6,dex:16,con:16,int:12,wis:14,cha:15, actions:"Life Drain +6 (4d8+3 necrotic, reduces max HP). Create Specter.", traits:"Incorporeal, Fly 60ft, Sunlight Sensitivity." },
    { name:"Flesh Golem", cr:"5", type:"construct", size:"Medium", ac:9, hp:93, hd:"11d8+44", speed:30,
      str:19,dex:9,con:18,int:6,wis:10,cha:5, actions:"Multiattack 2 Slam +7 (2d8+4)", traits:"Berserk, Aversion of Fire, Immutable Form, Lightning Absorption, Magic Resistance." },
    { name:"Wyvern", cr:"6", type:"dragon", size:"Large", ac:13, hp:110, hd:"13d10+39", speed:20,
      str:19,dex:10,con:16,int:5,wis:12,cha:6, actions:"Multiattack: Bite +7 (2d6+4), Claws +7 (2d8+4), Stinger +7 (2d6+4 + DC 15 CON or 7d6 poison)", traits:"Fly 80ft." },
    { name:"Medusa", cr:"6", type:"monstrosity", size:"Medium", ac:15, hp:127, hd:"17d8+51", speed:30,
      str:10,dex:15,con:16,int:12,wis:13,cha:15, actions:"Multiattack: Snake Hair +5 (1d4+2 + 4d6 poison), Shortbow +5 (1d6+2 + 4d6 poison). Petrifying Gaze (DC 14 CON).", traits:"Petrifying Gaze." },
    { name:"Frost Giant", cr:"8", type:"giant", size:"Huge", ac:15, hp:138, hd:"12d12+60", speed:40,
      str:23,dex:9,con:21,int:9,wis:10,cha:12, actions:"Multiattack 2: Greataxe +9 (3d12+6), Rock +9 (4d10+6 ranged)", traits:"Immune cold." },
    { name:"Hydra", cr:"8", type:"monstrosity", size:"Huge", ac:15, hp:172, hd:"15d12+75", speed:30,
      str:20,dex:12,con:20,int:2,wis:10,cha:7, actions:"Multiattack: one Bite +8 (1d10+5) per head (5 heads)", traits:"Multiple Heads (regrows 2 per head killed unless fire), Hold Breath, Swim 30ft." },
    { name:"Fire Giant", cr:"9", type:"giant", size:"Huge", ac:18, hp:162, hd:"13d12+78", speed:30,
      str:25,dex:9,con:23,int:10,wis:14,cha:13, actions:"Multiattack 2: Greatsword +11 (6d6+7), Rock +11 (4d10+7 ranged)", traits:"Immune fire." },
    { name:"Treant", cr:"9", type:"plant", size:"Huge", ac:16, hp:138, hd:"12d12+60", speed:30,
      str:23,dex:8,con:21,int:12,wis:16,cha:12, actions:"Multiattack 2: Slam +10 (3d6+6), Rock +10 (4d10+6 ranged), Animate Trees", traits:"False Appearance, Siege Monster, vulnerable fire, resist bludgeoning/piercing." },
    { name:"Aboleth", cr:"10", type:"aberration", size:"Large", ac:17, hp:135, hd:"18d10+36", speed:10,
      str:21,dex:9,con:15,int:18,wis:15,cha:18, actions:"Multiattack 3 Tentacles +9 (2d6+5 + disease). Enslave (DC 14 WIS).", traits:"Mucous Cloud, Probing Telepathy, Swim 40ft, Legendary Actions." },
    { name:"Stone Golem", cr:"10", type:"construct", size:"Large", ac:17, hp:178, hd:"17d10+85", speed:30,
      str:22,dex:9,con:20,int:3,wis:11,cha:1, actions:"Multiattack 2 Slam +10 (3d8+6). Slow (DC 17 WIS).", traits:"Immutable Form, Magic Resistance, immune nonmagical damage." },
    { name:"Behir", cr:"11", type:"monstrosity", size:"Huge", ac:17, hp:168, hd:"16d12+64", speed:50,
      str:23,dex:16,con:18,int:7,wis:14,cha:12, actions:"Multiattack: Bite +10 (3d10+6), Constrict +10 (2d10+6 + grapple). Lightning Breath (DC 16, 12d10).", traits:"Swallow, Climb 40ft." },
    { name:"Efreeti", cr:"11", type:"elemental", size:"Large", ac:17, hp:200, hd:"16d10+112", speed:40,
      str:22,dex:12,con:24,int:16,wis:15,cha:16, actions:"Multiattack 2: Scimitar +10 (2d6+6 + 2d6 fire), Hurl Flame +7 (5d6 fire). Spellcasting.", traits:"Elemental Demise, immune fire, Fly 60ft, Innate Spellcasting." },
    { name:"Vampire", cr:"13", type:"undead", size:"Medium", ac:16, hp:144, hd:"17d8+68", speed:30,
      str:18,dex:18,con:18,int:17,wis:15,cha:18, actions:"Multiattack (Unarmed/Bite): Unarmed +9 (1d8+4 + grapple), Bite (3d6+4 + 3d6 necrotic drain). Charm.", traits:"Shapechanger, Regeneration, Spider Climb, Legendary Actions, vampire weaknesses." },
    { name:"Beholder", cr:"13", type:"aberration", size:"Large", ac:18, hp:180, hd:"19d10+76", speed:0,
      str:10,dex:14,con:18,int:17,wis:15,cha:17, actions:"Bite +5 (4d6). Eye Rays (3/turn): charm, paralyze, fear, disintegrate, death, sleep, etc.", traits:"Antimagic Cone, Fly 20ft (hover), Legendary Actions." },
    { name:"Iron Golem", cr:"16", type:"construct", size:"Large", ac:20, hp:210, hd:"20d10+100", speed:30,
      str:24,dex:9,con:20,int:3,wis:11,cha:1, actions:"Multiattack 2: Slam +13 (3d8+7), Sword +13 (3d10+7). Fire Breath (DC 19, 12d8 fire).", traits:"Fire Absorption, Immutable Form, Magic Resistance, immune nonmagical/poison/fire." },
    { name:"Adult Red Dragon", cr:"17", type:"dragon", size:"Huge", ac:19, hp:256, hd:"19d12+133", speed:40,
      str:27,dex:10,con:25,int:16,wis:13,cha:21, actions:"Multiattack: Bite +14 (2d10+8 + 2d6 fire), 2 Claws +14 (2d6+8), Tail +14 (2d8+8). Fire Breath (DC 21, 18d6).", traits:"Fire Immunity, Legendary Resistance (3), Frightful Presence, Fly 80ft, Legendary Actions." },
    { name:"Pit Fiend", cr:"20", type:"fiend", size:"Large", ac:19, hp:300, hd:"24d10+168", speed:30,
      str:26,dex:14,con:24,int:22,wis:18,cha:24, actions:"Multiattack: Bite +14 (4d6+8 + poison), Claw +14 (2d8+8), Mace +14 (2d6+8), Tail +14 (3d10+8). Spellcasting (fireball, wall of fire).", traits:"Fear Aura, Magic Resistance, immune fire/poison, Fly 60ft." },
    { name:"Lich", cr:"21", type:"undead", size:"Medium", ac:17, hp:135, hd:"18d8+54", speed:30,
      str:11,dex:16,con:16,int:20,wis:14,cha:16, actions:"Paralyzing Touch +12 (3d6 cold + DC 18 CON paralyze). Spellcasting (DC 20): power word kill, finger of death, disintegrate.", traits:"Rejuvenation (phylactery), Legendary Resistance (3), Turn Resistance, Legendary Actions." },
    { name:"Kraken", cr:"23", type:"monstrosity", size:"Gargantuan", ac:18, hp:472, hd:"27d20+189", speed:20,
      str:30,dex:11,con:25,int:22,wis:18,cha:20, actions:"Multiattack 3 Tentacles +17 (3d6+10 + grapple), Bite +17 (3d8+10 / swallow). Lightning Storm (DC 23, 4d10).", traits:"Amphibious, Freedom of Movement, Siege Monster, Swim 60ft, Legendary Actions & Lair Actions." },
    { name:"Tarrasque", cr:"30", type:"monstrosity", size:"Gargantuan", ac:25, hp:676, hd:"33d20+330", speed:40,
      str:30,dex:11,con:30,int:3,wis:11,cha:11, actions:"Multiattack: Bite +19 (4d12+10 / swallow), 2 Claws +19 (4d8+10), Horns +19 (4d10+10), Tail +19 (4d6+10 + prone).", traits:"Legendary Resistance (3), Magic Resistance, Reflective Carapace, Frightful Presence, Siege Monster, Legendary Actions." }
  ];

  // ---- Random generators ----
  const NPC_FIRST = ["Aldric","Bram","Cora","Doran","Elowen","Finn","Greta","Halden","Isolde","Joric",
    "Kessa","Lorne","Mira","Nols","Oriana","Perrin","Quill","Rhea","Soren","Talia","Ulric","Vesna","Wren","Yorick","Zara"];
  const NPC_LAST = ["Ashdown","Blackwood","Cobb","Dunmoor","Emberfell","Frostbeard","Greenbottle","Holloway",
    "Ironwood","Kettleblack","Larch","Mossfoot","Nightingale","Oakhart","Proudfoot","Ravenhill","Stormwind","Thorne","Underbough","Vane"];
  const NPC_RACE = ["Human","Elf","Dwarf","Halfling","Half-Elf","Half-Orc","Tiefling","Gnome","Dragonborn"];
  const NPC_ROLE = ["Innkeeper","Blacksmith","Guard captain","Merchant","Priest","Farmer","Noble","Thief","Hunter",
    "Scholar","Bartender","Healer","Sailor","Mercenary","Fortune-teller","Stable hand","Town crier","Alchemist"];
  const NPC_TRAIT = ["gruff but fair","nervous and twitchy","overly cheerful","secretly ambitious","world-weary",
    "endlessly curious","suspicious of strangers","fiercely loyal","greedy","kind-hearted","boastful","soft-spoken","hot-tempered","calculating"];
  const NPC_QUIRK = ["taps fingers constantly","never makes eye contact","speaks in the third person","collects small trinkets",
    "always hungry","hums old sea shanties","quotes scripture","has a nervous laugh","chews on a toothpick","misuses big words",
    "flinches at loud noises","refers to a pet no one has seen"];
  const NPC_SECRET = ["is secretly a spy","owes a dangerous debt","witnessed a murder","is not who they claim to be",
    "hides a magical item","is cursed","works for the villain","has a hidden fortune","is being blackmailed","lost a loved one to the party's enemy"];
  const NPC_BOND = ["would die for their family","seeks revenge for a past wrong","is devoted to their deity",
    "protects a hidden community","dreams of leaving this town","is searching for a lost sibling"];

  const QUEST_HOOKS = [
    "A caravan has gone missing on the old forest road.",
    "The local lord offers gold for the head of a beast raiding livestock.",
    "Strange lights appear over the ruined tower each new moon.",
    "A child has vanished; the parents beg for help.",
    "A rival adventuring party stole a map the party needs.",
    "Undead have been seen rising from the old cemetery.",
    "A merchant needs guards for a dangerous mountain pass.",
    "The town well has been poisoned — but by whom?",
    "An ancient seal in the crypt below is weakening.",
    "A noble's prized heirloom was stolen during the festival.",
    "Villagers whisper of a cult meeting in the abandoned mill.",
    "A dragon has demanded tribute from three nearby villages.",
    "The harvest is failing and druids blame a blighted grove.",
    "A prisoner offers treasure in exchange for a jailbreak.",
    "Ghostly music lures travelers off the road at night.",
    "The mayor is not the mayor — something wears his face.",
    "A wizard's tower appeared overnight where a field used to be.",
    "Bounty posters name a fugitive hiding in the party's inn.",
    "A sacred relic must be returned before the eclipse.",
    "Miners broke into a sealed vault and awoke something."
  ];

  const TAVERNS = ["The Prancing Pony","The Drunken Dragon","The Silver Flagon","The Rusty Anchor","The Gilded Griffin",
    "The Sleeping Giant","The Weary Wanderer","The Black Boar","The Laughing Lich","The Copper Kettle","The Salty Siren","The Broken Wheel"];

  const WEATHER = ["Clear skies","Light rain","Heavy downpour","Thick fog","Overcast and cold","Blistering heat",
    "Snow flurries","Howling wind","Distant thunder","Unnatural stillness","Drizzle and grey","First frost"];

  const TREASURE_MINOR = ["a pouch of 2d6 gp","a silver locket (25 gp)","a gemstone (50 gp)","a fine dagger",
    "an old map fragment","a bottle of good wine","a potion of healing","a jeweled ring (100 gp)","3d6 sp","a small pearl (100 gp)"];

  // ---- Item catalog (weapons, armor, gear, tools, potions, magic items) ----
  const ITEMS = [
    // Simple melee weapons
    { name:"Club", cat:"Weapon", sub:"Simple Melee", cost:"1 sp", weight:"2 lb", dmg:"1d4 bludgeoning", props:"Light", desc:"" },
    { name:"Dagger", cat:"Weapon", sub:"Simple Melee", cost:"2 gp", weight:"1 lb", dmg:"1d4 piercing", props:"Finesse, light, thrown (20/60)", desc:"" },
    { name:"Greatclub", cat:"Weapon", sub:"Simple Melee", cost:"2 sp", weight:"10 lb", dmg:"1d8 bludgeoning", props:"Two-handed", desc:"" },
    { name:"Handaxe", cat:"Weapon", sub:"Simple Melee", cost:"5 gp", weight:"2 lb", dmg:"1d6 slashing", props:"Light, thrown (20/60)", desc:"" },
    { name:"Javelin", cat:"Weapon", sub:"Simple Melee", cost:"5 sp", weight:"2 lb", dmg:"1d6 piercing", props:"Thrown (30/120)", desc:"" },
    { name:"Light Hammer", cat:"Weapon", sub:"Simple Melee", cost:"2 gp", weight:"2 lb", dmg:"1d4 bludgeoning", props:"Light, thrown (20/60)", desc:"" },
    { name:"Mace", cat:"Weapon", sub:"Simple Melee", cost:"5 gp", weight:"4 lb", dmg:"1d6 bludgeoning", props:"", desc:"" },
    { name:"Quarterstaff", cat:"Weapon", sub:"Simple Melee", cost:"2 sp", weight:"4 lb", dmg:"1d6 bludgeoning", props:"Versatile (1d8)", desc:"" },
    { name:"Sickle", cat:"Weapon", sub:"Simple Melee", cost:"1 gp", weight:"2 lb", dmg:"1d4 slashing", props:"Light", desc:"" },
    { name:"Spear", cat:"Weapon", sub:"Simple Melee", cost:"1 gp", weight:"3 lb", dmg:"1d6 piercing", props:"Thrown (20/60), versatile (1d8)", desc:"" },
    // Simple ranged
    { name:"Light Crossbow", cat:"Weapon", sub:"Simple Ranged", cost:"25 gp", weight:"5 lb", dmg:"1d8 piercing", props:"Ammunition (80/320), loading, two-handed", desc:"" },
    { name:"Dart", cat:"Weapon", sub:"Simple Ranged", cost:"5 cp", weight:"1/4 lb", dmg:"1d4 piercing", props:"Finesse, thrown (20/60)", desc:"" },
    { name:"Shortbow", cat:"Weapon", sub:"Simple Ranged", cost:"25 gp", weight:"2 lb", dmg:"1d6 piercing", props:"Ammunition (80/320), two-handed", desc:"" },
    { name:"Sling", cat:"Weapon", sub:"Simple Ranged", cost:"1 sp", weight:"—", dmg:"1d4 bludgeoning", props:"Ammunition (30/120)", desc:"" },
    // Martial melee
    { name:"Battleaxe", cat:"Weapon", sub:"Martial Melee", cost:"10 gp", weight:"4 lb", dmg:"1d8 slashing", props:"Versatile (1d10)", desc:"" },
    { name:"Flail", cat:"Weapon", sub:"Martial Melee", cost:"10 gp", weight:"2 lb", dmg:"1d8 bludgeoning", props:"", desc:"" },
    { name:"Glaive", cat:"Weapon", sub:"Martial Melee", cost:"20 gp", weight:"6 lb", dmg:"1d10 slashing", props:"Heavy, reach, two-handed", desc:"" },
    { name:"Greataxe", cat:"Weapon", sub:"Martial Melee", cost:"30 gp", weight:"7 lb", dmg:"1d12 slashing", props:"Heavy, two-handed", desc:"" },
    { name:"Greatsword", cat:"Weapon", sub:"Martial Melee", cost:"50 gp", weight:"6 lb", dmg:"2d6 slashing", props:"Heavy, two-handed", desc:"" },
    { name:"Halberd", cat:"Weapon", sub:"Martial Melee", cost:"20 gp", weight:"6 lb", dmg:"1d10 slashing", props:"Heavy, reach, two-handed", desc:"" },
    { name:"Longsword", cat:"Weapon", sub:"Martial Melee", cost:"15 gp", weight:"3 lb", dmg:"1d8 slashing", props:"Versatile (1d10)", desc:"" },
    { name:"Maul", cat:"Weapon", sub:"Martial Melee", cost:"10 gp", weight:"10 lb", dmg:"2d6 bludgeoning", props:"Heavy, two-handed", desc:"" },
    { name:"Morningstar", cat:"Weapon", sub:"Martial Melee", cost:"15 gp", weight:"4 lb", dmg:"1d8 piercing", props:"", desc:"" },
    { name:"Rapier", cat:"Weapon", sub:"Martial Melee", cost:"25 gp", weight:"2 lb", dmg:"1d8 piercing", props:"Finesse", desc:"" },
    { name:"Scimitar", cat:"Weapon", sub:"Martial Melee", cost:"25 gp", weight:"3 lb", dmg:"1d6 slashing", props:"Finesse, light", desc:"" },
    { name:"Shortsword", cat:"Weapon", sub:"Martial Melee", cost:"10 gp", weight:"2 lb", dmg:"1d6 piercing", props:"Finesse, light", desc:"" },
    { name:"Trident", cat:"Weapon", sub:"Martial Melee", cost:"5 gp", weight:"4 lb", dmg:"1d6 piercing", props:"Thrown (20/60), versatile (1d8)", desc:"" },
    { name:"War Pick", cat:"Weapon", sub:"Martial Melee", cost:"5 gp", weight:"2 lb", dmg:"1d8 piercing", props:"", desc:"" },
    { name:"Warhammer", cat:"Weapon", sub:"Martial Melee", cost:"15 gp", weight:"2 lb", dmg:"1d8 bludgeoning", props:"Versatile (1d10)", desc:"" },
    { name:"Whip", cat:"Weapon", sub:"Martial Melee", cost:"2 gp", weight:"3 lb", dmg:"1d4 slashing", props:"Finesse, reach", desc:"" },
    // Martial ranged
    { name:"Hand Crossbow", cat:"Weapon", sub:"Martial Ranged", cost:"75 gp", weight:"3 lb", dmg:"1d6 piercing", props:"Ammunition (30/120), light, loading", desc:"" },
    { name:"Heavy Crossbow", cat:"Weapon", sub:"Martial Ranged", cost:"50 gp", weight:"18 lb", dmg:"1d10 piercing", props:"Ammunition (100/400), heavy, loading, two-handed", desc:"" },
    { name:"Longbow", cat:"Weapon", sub:"Martial Ranged", cost:"50 gp", weight:"2 lb", dmg:"1d8 piercing", props:"Ammunition (150/600), heavy, two-handed", desc:"" },
    { name:"Net", cat:"Weapon", sub:"Martial Ranged", cost:"1 gp", weight:"3 lb", dmg:"—", props:"Thrown (5/15), restrains Large or smaller", desc:"" },
    // Armor
    { name:"Padded Armor", cat:"Armor", sub:"Light", cost:"5 gp", weight:"8 lb", ac:"11 + DEX (disadv. Stealth)", desc:"" },
    { name:"Leather Armor", cat:"Armor", sub:"Light", cost:"10 gp", weight:"10 lb", ac:"11 + DEX", desc:"" },
    { name:"Studded Leather", cat:"Armor", sub:"Light", cost:"45 gp", weight:"13 lb", ac:"12 + DEX", desc:"" },
    { name:"Hide Armor", cat:"Armor", sub:"Medium", cost:"10 gp", weight:"12 lb", ac:"12 + DEX (max 2)", desc:"" },
    { name:"Chain Shirt", cat:"Armor", sub:"Medium", cost:"50 gp", weight:"20 lb", ac:"13 + DEX (max 2)", desc:"" },
    { name:"Scale Mail", cat:"Armor", sub:"Medium", cost:"50 gp", weight:"45 lb", ac:"14 + DEX (max 2, disadv. Stealth)", desc:"" },
    { name:"Breastplate", cat:"Armor", sub:"Medium", cost:"400 gp", weight:"20 lb", ac:"14 + DEX (max 2)", desc:"" },
    { name:"Half Plate", cat:"Armor", sub:"Medium", cost:"750 gp", weight:"40 lb", ac:"15 + DEX (max 2, disadv. Stealth)", desc:"" },
    { name:"Ring Mail", cat:"Armor", sub:"Heavy", cost:"30 gp", weight:"40 lb", ac:"14 (disadv. Stealth)", desc:"" },
    { name:"Chain Mail", cat:"Armor", sub:"Heavy", cost:"75 gp", weight:"55 lb", ac:"16 (STR 13, disadv. Stealth)", desc:"" },
    { name:"Splint Armor", cat:"Armor", sub:"Heavy", cost:"200 gp", weight:"60 lb", ac:"17 (STR 15, disadv. Stealth)", desc:"" },
    { name:"Plate Armor", cat:"Armor", sub:"Heavy", cost:"1500 gp", weight:"65 lb", ac:"18 (STR 15, disadv. Stealth)", desc:"" },
    { name:"Shield", cat:"Armor", sub:"Shield", cost:"10 gp", weight:"6 lb", ac:"+2", desc:"" },
    // Adventuring gear
    { name:"Backpack", cat:"Gear", sub:"Container", cost:"2 gp", weight:"5 lb", desc:"Holds 1 cubic foot / 30 lb of gear." },
    { name:"Bedroll", cat:"Gear", sub:"Camp", cost:"1 gp", weight:"7 lb", desc:"" },
    { name:"Rope, Hempen (50 ft)", cat:"Gear", sub:"Utility", cost:"1 gp", weight:"10 lb", desc:"2 HP, DC 17 to burst." },
    { name:"Torch", cat:"Gear", sub:"Light", cost:"1 cp", weight:"1 lb", desc:"Bright 20ft, dim +20ft, 1 hr. 1 fire damage." },
    { name:"Lantern, Hooded", cat:"Gear", sub:"Light", cost:"5 gp", weight:"2 lb", desc:"Bright 30ft, dim +30ft, 6 hr per flask of oil." },
    { name:"Tinderbox", cat:"Gear", sub:"Utility", cost:"5 sp", weight:"1 lb", desc:"Light a torch/fire as an action." },
    { name:"Rations (1 day)", cat:"Gear", sub:"Food", cost:"5 sp", weight:"2 lb", desc:"" },
    { name:"Waterskin", cat:"Gear", sub:"Food", cost:"2 sp", weight:"5 lb (full)", desc:"Holds 4 pints." },
    { name:"Grappling Hook", cat:"Gear", sub:"Utility", cost:"2 gp", weight:"4 lb", desc:"" },
    { name:"Crowbar", cat:"Gear", sub:"Utility", cost:"2 gp", weight:"5 lb", desc:"Advantage on Strength checks where leverage helps." },
    { name:"Grappling Iron & Chain", cat:"Gear", sub:"Utility", cost:"10 gp", weight:"20 lb", desc:"" },
    { name:"Healer's Kit", cat:"Gear", sub:"Utility", cost:"5 gp", weight:"3 lb", desc:"10 uses; stabilize a dying creature without a check." },
    { name:"Holy Symbol", cat:"Gear", sub:"Focus", cost:"5 gp", weight:"1 lb", desc:"Spellcasting focus for clerics/paladins." },
    { name:"Component Pouch", cat:"Gear", sub:"Focus", cost:"25 gp", weight:"2 lb", desc:"Holds material components." },
    { name:"Arcane Focus (Orb/Wand/Staff)", cat:"Gear", sub:"Focus", cost:"10 gp", weight:"1-4 lb", desc:"Spellcasting focus for arcane casters." },
    { name:"Manacles", cat:"Gear", sub:"Utility", cost:"2 gp", weight:"6 lb", desc:"DC 20 to escape/break; DC 15 lock." },
    { name:"Caltrops (bag of 20)", cat:"Gear", sub:"Utility", cost:"1 gp", weight:"2 lb", desc:"DC 15 DEX or stop & take 1 piercing, speed halved." },
    { name:"Ball Bearings (bag of 1000)", cat:"Gear", sub:"Utility", cost:"1 gp", weight:"2 lb", desc:"DC 10 DEX or fall prone in a 10ft square." },
    { name:"Oil (flask)", cat:"Gear", sub:"Utility", cost:"1 sp", weight:"1 lb", desc:"Thrown: 5 fire damage, or fuel a lantern 6 hrs." },
    { name:"Spellbook", cat:"Gear", sub:"Focus", cost:"50 gp", weight:"3 lb", desc:"100 pages for a wizard's spells." },
    // Tools
    { name:"Thieves' Tools", cat:"Tool", sub:"Kit", cost:"25 gp", weight:"1 lb", desc:"Pick locks and disarm traps." },
    { name:"Herbalism Kit", cat:"Tool", sub:"Kit", cost:"5 gp", weight:"3 lb", desc:"Identify plants; craft potions of healing." },
    { name:"Smith's Tools", cat:"Tool", sub:"Artisan", cost:"20 gp", weight:"8 lb", desc:"" },
    { name:"Alchemist's Supplies", cat:"Tool", sub:"Artisan", cost:"50 gp", weight:"8 lb", desc:"" },
    { name:"Disguise Kit", cat:"Tool", sub:"Kit", cost:"25 gp", weight:"3 lb", desc:"Create physical disguises." },
    { name:"Poisoner's Kit", cat:"Tool", sub:"Kit", cost:"50 gp", weight:"2 lb", desc:"Craft and apply poisons." },
    { name:"Navigator's Tools", cat:"Tool", sub:"Kit", cost:"25 gp", weight:"2 lb", desc:"Chart courses; avoid getting lost." },
    { name:"Playing Card Set", cat:"Tool", sub:"Gaming", cost:"5 sp", weight:"—", desc:"" },
    // Potions
    { name:"Potion of Healing", cat:"Potion", sub:"Common", cost:"50 gp", rarity:"Common", desc:"Regain 2d4+2 HP as a bonus action." },
    { name:"Potion of Greater Healing", cat:"Potion", sub:"Uncommon", cost:"150 gp", rarity:"Uncommon", desc:"Regain 4d4+4 HP." },
    { name:"Potion of Superior Healing", cat:"Potion", sub:"Rare", cost:"450 gp", rarity:"Rare", desc:"Regain 8d4+8 HP." },
    { name:"Potion of Climbing", cat:"Potion", sub:"Common", cost:"75 gp", rarity:"Common", desc:"Climbing speed = walking speed, adv. on climb checks, 1 hr." },
    { name:"Potion of Fire Breath", cat:"Potion", sub:"Uncommon", cost:"150 gp", rarity:"Uncommon", desc:"Exhale fire 3 times, DC 13 DEX 4d6 fire (1 hr)." },
    { name:"Potion of Invisibility", cat:"Potion", sub:"Very Rare", cost:"—", rarity:"Very Rare", desc:"Invisible for 1 hour (ends if you attack/cast)." },
    { name:"Antitoxin", cat:"Potion", sub:"Common", cost:"50 gp", rarity:"Common", desc:"Advantage on saves vs poison for 1 hour." },
    { name:"Alchemist's Fire (flask)", cat:"Potion", sub:"Common", cost:"50 gp", rarity:"Common", desc:"Thrown, DC 15 DEX or 1d4 fire each turn until put out." },
    { name:"Acid (vial)", cat:"Potion", sub:"Common", cost:"25 gp", rarity:"Common", desc:"Thrown ranged +hit: 2d6 acid." },
    { name:"Holy Water (flask)", cat:"Potion", sub:"Common", cost:"25 gp", rarity:"Common", desc:"Thrown: 2d6 radiant to fiends/undead." },
    // Magic items
    { name:"+1 Weapon", cat:"Magic", sub:"Weapon", rarity:"Uncommon", attune:false, desc:"+1 bonus to attack and damage rolls." },
    { name:"+1 Armor", cat:"Magic", sub:"Armor", rarity:"Rare", attune:false, desc:"+1 bonus to AC." },
    { name:"+1 Shield", cat:"Magic", sub:"Armor", rarity:"Uncommon", attune:false, desc:"+1 bonus to AC (stacks with shield's +2)." },
    { name:"Bag of Holding", cat:"Magic", sub:"Wondrous", rarity:"Uncommon", attune:false, desc:"Holds 500 lb / 64 cubic ft; always 15 lb." },
    { name:"Cloak of Protection", cat:"Magic", sub:"Wondrous", rarity:"Uncommon", attune:true, desc:"+1 to AC and all saving throws." },
    { name:"Ring of Protection", cat:"Magic", sub:"Ring", rarity:"Rare", attune:true, desc:"+1 to AC and all saving throws." },
    { name:"Boots of Speed", cat:"Magic", sub:"Wondrous", rarity:"Rare", attune:true, desc:"Bonus action: double speed, opportunity attacks vs you have disadvantage (10 min)." },
    { name:"Boots of Elvenkind", cat:"Magic", sub:"Wondrous", rarity:"Uncommon", attune:false, desc:"Advantage on Stealth checks made to move silently." },
    { name:"Gauntlets of Ogre Power", cat:"Magic", sub:"Wondrous", rarity:"Uncommon", attune:true, desc:"Your Strength score is 19." },
    { name:"Belt of Giant Strength (Hill)", cat:"Magic", sub:"Wondrous", rarity:"Rare", attune:true, desc:"Your Strength score is 21." },
    { name:"Amulet of Health", cat:"Magic", sub:"Wondrous", rarity:"Rare", attune:true, desc:"Your Constitution score is 19." },
    { name:"Headband of Intellect", cat:"Magic", sub:"Wondrous", rarity:"Uncommon", attune:true, desc:"Your Intelligence score is 19." },
    { name:"Bracers of Defense", cat:"Magic", sub:"Wondrous", rarity:"Rare", attune:true, desc:"+2 AC when wearing no armor and no shield." },
    { name:"Wand of Magic Missiles", cat:"Magic", sub:"Wand", rarity:"Uncommon", attune:false, desc:"7 charges; cast Magic Missile (1 charge/level)." },
    { name:"Wand of Fireballs", cat:"Magic", sub:"Wand", rarity:"Rare", attune:true, desc:"7 charges; cast Fireball (1 charge/level, +1 die per extra)." },
    { name:"Staff of Healing", cat:"Magic", sub:"Staff", rarity:"Rare", attune:true, desc:"10 charges; cure wounds, lesser restoration, mass cure wounds." },
    { name:"Flame Tongue", cat:"Magic", sub:"Weapon", rarity:"Rare", attune:true, desc:"Bonus action: ignite for +2d6 fire damage; sheds bright light." },
    { name:"Sword of Sharpness", cat:"Magic", sub:"Weapon", rarity:"Very Rare", attune:true, desc:"On a max damage roll, +4d6 slashing; can sever limbs." },
    { name:"Vorpal Sword", cat:"Magic", sub:"Weapon", rarity:"Legendary", attune:true, desc:"+3; ignores slashing resistance; a natural 20 decapitates the target." },
    { name:"Cloak of Invisibility", cat:"Magic", sub:"Wondrous", rarity:"Legendary", attune:true, desc:"Become invisible while worn (up to 2 hrs total per day)." },
    { name:"Ring of Spell Storing", cat:"Magic", sub:"Ring", rarity:"Rare", attune:true, desc:"Stores up to 5 levels of spells cast into it." },
    { name:"Portable Hole", cat:"Magic", sub:"Wondrous", rarity:"Rare", attune:false, desc:"Opens a 6-ft-deep extradimensional space." },
    { name:"Immovable Rod", cat:"Magic", sub:"Wondrous", rarity:"Uncommon", attune:false, desc:"Fixes in place, holding up to 8,000 lb." },
    { name:"Driftglobe", cat:"Magic", sub:"Wondrous", rarity:"Uncommon", attune:false, desc:"Cast light or daylight; floats and follows you." },
    { name:"Deck of Many Things", cat:"Magic", sub:"Wondrous", rarity:"Legendary", attune:false, desc:"Draw cards of wild, campaign-altering fortune and doom." },
    { name:"Holy Avenger", cat:"Magic", sub:"Weapon", rarity:"Legendary", attune:true, desc:"+3 sword; +2d10 radiant vs fiends/undead; aura of protection for allies." }
  ];
  const ITEM_CATEGORIES = ["Weapon","Armor","Gear","Tool","Potion","Magic"];
  const RARITIES = ["Common","Uncommon","Rare","Very Rare","Legendary","Artifact"];

  // ---- Battle-map object palette ----
  const MAP_OBJECTS = {
    Terrain: [
      { key:"grass", name:"Grass", icon:"🟩" }, { key:"water", name:"Water", icon:"🟦" },
      { key:"stone", name:"Stone Floor", icon:"⬜" }, { key:"sand", name:"Sand", icon:"🟨" },
      { key:"dirt", name:"Dirt/Road", icon:"🟫" }, { key:"lava", name:"Lava", icon:"🟥" },
      { key:"snow", name:"Snow/Ice", icon:"🔲" }, { key:"forestfloor", name:"Forest", icon:"🟢" }
    ],
    Props: [
      { key:"tree", name:"Tree", icon:"🌲" }, { key:"deadtree", name:"Dead Tree", icon:"🎋" },
      { key:"rock", name:"Boulder", icon:"🪨" }, { key:"bush", name:"Bush", icon:"🌿" },
      { key:"chest", name:"Treasure Chest", icon:"🧰" }, { key:"barrel", name:"Barrel", icon:"🛢️" },
      { key:"crate", name:"Crate", icon:"📦" }, { key:"table", name:"Table", icon:"🪑" },
      { key:"bed", name:"Bed", icon:"🛏️" }, { key:"door", name:"Door", icon:"🚪" },
      { key:"stairs", name:"Stairs", icon:"🪜" }, { key:"campfire", name:"Campfire", icon:"🔥" },
      { key:"torch", name:"Torch/Brazier", icon:"🕯️" }, { key:"statue", name:"Statue", icon:"🗿" },
      { key:"bookshelf", name:"Bookshelf", icon:"📚" }, { key:"altar", name:"Altar", icon:"⛩️" },
      { key:"fountain", name:"Fountain", icon:"⛲" }, { key:"grave", name:"Gravestone", icon:"🪦" },
      { key:"portal", name:"Portal", icon:"🌀" }, { key:"anvil", name:"Anvil", icon:"⚒️" },
      { key:"gem", name:"Gem/Loot", icon:"💎" }, { key:"gold", name:"Gold Pile", icon:"🪙" },
      { key:"key", name:"Key", icon:"🗝️" }, { key:"potion", name:"Potion", icon:"🧪" },
      { key:"mushroom", name:"Mushroom", icon:"🍄" }, { key:"crystal", name:"Crystal", icon:"🔮" }
    ],
    Hazards: [
      { key:"trap", name:"Trap", icon:"⚠️" }, { key:"pit", name:"Pit", icon:"🕳️" },
      { key:"fire", name:"Fire", icon:"🔥" }, { key:"poison", name:"Poison Gas", icon:"☠️" },
      { key:"web", name:"Webs", icon:"🕸️" }, { key:"spikes", name:"Spikes", icon:"🔺" },
      { key:"acid", name:"Acid Pool", icon:"🟢" }, { key:"lightning", name:"Lightning", icon:"⚡" }
    ],
    Markers: [
      { key:"x", name:"Mark X", icon:"❌" }, { key:"target", name:"Target", icon:"🎯" },
      { key:"star", name:"Objective", icon:"⭐" }, { key:"flag", name:"Flag", icon:"🚩" },
      { key:"arrowr", name:"Arrow →", icon:"➡️" }, { key:"arrowu", name:"Arrow ↑", icon:"⬆️" },
      { key:"question", name:"Mystery", icon:"❓" }, { key:"exclaim", name:"Alert", icon:"❗" },
      { key:"eye", name:"Watcher", icon:"👁️" }, { key:"skullmark", name:"Danger", icon:"💀" }
    ],
    Tokens: [
      { key:"pc", name:"Player (blue)", icon:"🔵", token:true }, { key:"ally", name:"Ally (green)", icon:"🟢", token:true },
      { key:"npc", name:"NPC (yellow)", icon:"🟡", token:true }, { key:"enemy", name:"Enemy (red)", icon:"🔴", token:true },
      { key:"boss", name:"Boss/Elite", icon:"🟣", token:true }, { key:"beast", name:"Beast", icon:"🐺", token:true },
      { key:"dragon", name:"Dragon", icon:"🐉", token:true }, { key:"undead", name:"Undead", icon:"💀", token:true },
      { key:"knight", name:"Knight", icon:"🛡️", token:true }, { key:"mage", name:"Mage", icon:"🧙", token:true }
    ]
  };
  const MAP_INDEX = (() => {
    const m = {};
    Object.entries(MAP_OBJECTS).forEach(([cat, arr]) => arr.forEach(o => m[o.key] = { ...o, cat }));
    return m;
  })();

  function rand(arr){ return arr[Math.floor(Math.random() * arr.length)]; }
  function rollDie(n){ return Math.floor(Math.random() * n) + 1; }

  function generateNPC(){
    const race = rand(NPC_RACE);
    return {
      name: rand(NPC_FIRST) + " " + rand(NPC_LAST),
      race, role: rand(NPC_ROLE), alignment: rand(ALIGNMENTS),
      trait: rand(NPC_TRAIT), quirk: rand(NPC_QUIRK),
      secret: rand(NPC_SECRET), bond: rand(NPC_BOND),
      appearance: "", location: ""
    };
  }

  return {
    ABILITIES, ABILITY_NAMES, SKILLS, CLASSES, RACES, BACKGROUNDS, CONDITIONS, ALIGNMENTS,
    MONSTERS, XP_THRESHOLDS, CR_XP, QUEST_HOOKS, TAVERNS, WEATHER, TREASURE_MINOR,
    ITEMS, ITEM_CATEGORIES, RARITIES, MAP_OBJECTS, MAP_INDEX,
    profBonus, mod, fmtMod, encounterMultiplier, generateNPC, rand, rollDie
  };
})();
