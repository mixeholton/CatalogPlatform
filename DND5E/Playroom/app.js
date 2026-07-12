/* ============================================================
   D&D 5E Playroom — main application
   ============================================================ */
(function () {
  const D = window.DND, S = window.Store;
  const view = document.getElementById("view");

  // ---------- helpers ----------
  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  function h(str){ return String(str == null ? "" : str).replace(/[&<>"']/g, c =>
    ({ "&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;" }[c])); }

  let toastTimer;
  function toast(msg){
    const t = document.getElementById("toast");
    t.textContent = msg; t.classList.remove("hidden");
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => t.classList.add("hidden"), 2200);
  }

  const host = document.getElementById("modalHost");
  function openModal({ title, body, footer, wide }){
    host.innerHTML = `<div class="modal"><div class="modal-card" ${wide?'style="width:min(980px,96vw)"':''}>
      <div class="modal-head"><strong>${h(title)}</strong><button class="x" data-close>&times;</button></div>
      <div class="modal-body">${body}</div>
      ${footer ? `<div class="modal-foot">${footer}</div>` : ""}
    </div></div>`;
    host.querySelector("[data-close]").onclick = closeModal;
    host.querySelector(".modal").addEventListener("mousedown", e => { if (e.target.classList.contains("modal")) closeModal(); });
    return host.querySelector(".modal-card");
  }
  function closeModal(){ host.innerHTML = ""; }

  function opt(list, sel){ return list.map(o => `<option value="${h(o)}"${o===sel?" selected":""}>${h(o)}</option>`).join(""); }
  function crValue(cr){ return cr.includes("/") ? eval(cr) : parseFloat(cr); }

  // =====================================================================
  //  DICE PANEL
  // =====================================================================
  const dicePanel = document.getElementById("dicePanel");
  const diceLog = document.getElementById("diceLog");
  document.getElementById("diceToggle").onclick = () => dicePanel.classList.toggle("hidden");
  document.getElementById("diceClose").onclick = () => dicePanel.classList.add("hidden");

  function logRoll(label, result){
    const d = Dice.describe(result);
    let cls = "";
    if (d.natural === 20) cls = "crit";
    else if (d.natural === 1) cls = "fumble";
    const entry = document.createElement("div");
    entry.className = "entry";
    entry.innerHTML = `<div class="spread"><span>${h(label)}</span><span class="total ${cls}">${d.total}${
      d.natural === 20 ? " ✦" : d.natural === 1 ? " ✗" : ""}</span></div>
      <div class="detail">${h(d.text)}</div>`;
    diceLog.prepend(entry);
    while (diceLog.children.length > 40) diceLog.lastChild.remove();
    dicePanel.classList.remove("hidden");
  }

  $$(".dice-quick button").forEach(b => b.onclick = () => {
    const die = b.dataset.die;
    logRoll("d" + die, Dice.roll("1d" + die));
  });
  document.getElementById("rollAdv").onclick = () => {
    const r = Dice.d20(0, "adv");
    logRoll("d20 Advantage", { total: r.total, parts:[{type:"dice",term:"2d20kh1",rolls:r.rolls,kept:[r.nat],sign:1}], d20natural:r.nat });
  };
  document.getElementById("rollDis").onclick = () => {
    const r = Dice.d20(0, "dis");
    logRoll("d20 Disadvantage", { total: r.total, parts:[{type:"dice",term:"2d20kl1",rolls:r.rolls,kept:[r.nat],sign:1}], d20natural:r.nat });
  };
  function doCustomRoll(){
    const expr = document.getElementById("diceExpr").value.trim();
    if (!expr) return;
    const r = Dice.roll(expr);
    if (r && r.error) { toast(r.error); return; }
    logRoll(expr, r);
  }
  document.getElementById("diceRoll").onclick = doCustomRoll;
  document.getElementById("diceExpr").addEventListener("keydown", e => { if (e.key === "Enter") doCustomRoll(); });

  // expose for other views
  window.rollExpr = (expr, label) => { const r = Dice.roll(expr); logRoll(label || expr, r); return r; };

  // =====================================================================
  //  DATA MENU
  // =====================================================================
  const dataModal = document.getElementById("dataModal");
  document.getElementById("dataMenuBtn").onclick = () => dataModal.classList.remove("hidden");
  document.getElementById("dataClose").onclick = () => dataModal.classList.add("hidden");
  dataModal.addEventListener("mousedown", e => { if (e.target === dataModal) dataModal.classList.add("hidden"); });
  document.getElementById("exportBtn").onclick = () => {
    const blob = new Blob([S.exportData()], { type: "application/json" });
    const a = document.createElement("a");
    a.href = URL.createObjectURL(blob);
    a.download = "dnd-playroom-" + new Date().toISOString().slice(0,10) + ".json";
    a.click();
    toast("Exported.");
  };
  document.getElementById("importFile").onchange = e => {
    const file = e.target.files[0]; if (!file) return;
    const r = new FileReader();
    r.onload = () => { try { S.importData(r.result); toast("Imported."); dataModal.classList.add("hidden"); render(); }
      catch (err){ toast("Import failed: " + err.message); } };
    r.readAsText(file);
  };
  document.getElementById("wipeBtn").onclick = () => {
    if (confirm("Wipe ALL data? This cannot be undone (export first!).")) { S.wipe(); dataModal.classList.add("hidden"); render(); toast("All data wiped."); }
  };

  // =====================================================================
  //  ROUTER
  // =====================================================================
  let current = "dashboard";
  const tabs = document.getElementById("tabs");
  tabs.addEventListener("click", e => {
    const b = e.target.closest(".tab"); if (!b) return;
    current = b.dataset.view;
    $$(".tab").forEach(t => t.classList.toggle("active", t === b));
    render();
  });
  function render(){ views[current](); window.scrollTo(0,0); }

  // =====================================================================
  //  ABILITY / DERIVED HELPERS
  // =====================================================================
  function baseScoresWithRace(c){
    const race = D.RACES[c.race];
    const out = {};
    D.ABILITIES.forEach(a => {
      let v = c.scores[a] || 10;
      if (race && race.asi[a]) v += race.asi[a];
      out[a] = v;
    });
    return out;
  }
  function derived(c){
    const scores = baseScoresWithRace(c);
    const pb = D.profBonus(c.level);
    const cls = D.CLASSES[c.className] || {};
    const dexMod = D.mod(scores.dex);
    // AC: base 10+dex, or provided armor
    let ac = 10 + dexMod;
    if (c.acOverride) ac = parseInt(c.acOverride, 10);
    // HP: max at 1 + average after
    const hd = cls.hd || 8;
    const conMod = D.mod(scores.con);
    let hp = c.hpOverride ? parseInt(c.hpOverride,10) :
      (hd + conMod) + (c.level - 1) * (Math.floor(hd/2) + 1 + conMod);
    const spellMod = cls.spellAbility ? D.mod(scores[cls.spellAbility]) : null;
    return {
      scores, pb, dexMod, conMod, ac, hp,
      init: dexMod,
      saveDC: spellMod != null ? 8 + pb + spellMod : null,
      spellAtk: spellMod != null ? pb + spellMod : null,
      passivePerception: 10 + D.mod(scores.wis) + (c.skills && c.skills.includes("perception") ? pb : 0),
      saves: cls.saves || []
    };
  }

  // =====================================================================
  //  DASHBOARD
  // =====================================================================
  function vDashboard(){
    const st = S.get();
    const camp = st.campaigns.find(c => c.id === st.settings.activeCampaign);
    view.innerHTML = `
      <div class="spread wrap"><div><h1>Welcome, Dungeon Master</h1>
      <p class="muted">Your table, ready to play. Everything saves automatically in this browser.</p></div></div>

      <div class="grid cols-4" style="margin-top:1rem">
        ${kpiCard("Characters", st.characters.length, "characters")}
        ${kpiCard("NPCs", st.npcs.length, "npcs")}
        ${kpiCard("Enemies", st.enemies.length + D.MONSTERS.length, "enemies")}
        ${kpiCard("Items", st.items.length + D.ITEMS.length, "items")}
        ${kpiCard("Battle Maps", st.maps.length, "map")}
        ${kpiCard("Campaigns", st.campaigns.length, "campaigns")}
      </div>

      <div class="grid cols-2" style="margin-top:1.4rem">
        <div class="card">
          <div class="card-title"><h2 style="margin:0">Quick Actions</h2></div>
          <div class="grid cols-2" style="margin-top:.6rem">
            <button class="btn" data-go="characters" data-new="1">＋ New Character</button>
            <button class="btn" data-go="npcs" data-gen="1">🎲 Generate NPC</button>
            <button class="btn" data-go="combat">⚔ Combat Tracker</button>
            <button class="btn" data-go="tools">🎯 Encounter Builder</button>
          </div>
        </div>
        <div class="card">
          <div class="card-title"><h2 style="margin:0">Active Campaign</h2>
            <button class="btn-sm" data-go="campaigns">Manage</button></div>
          ${camp ? `<h3 class="gold">${h(camp.name)}</h3>
            <p class="small">${h(camp.setting || "No setting described.")}</p>
            <p class="muted">${(camp.sessions||[]).length} session(s) logged · ${(camp.partyIds||[]).length} party members</p>`
            : `<p class="muted">No active campaign. <a href="#" data-go="campaigns">Create one →</a></p>`}
        </div>
      </div>

      ${st.combat.active ? `<div class="card" style="margin-top:1.4rem;border-color:var(--gold)">
        <div class="spread"><div><h2 style="margin:0">⚔ Combat in progress</h2>
        <p class="muted">Round ${st.combat.round} · ${st.combat.combatants.length} combatants</p></div>
        <button class="btn-primary" data-go="combat">Resume →</button></div></div>` : ""}
    `;
    view.querySelectorAll("[data-go]").forEach(b => b.onclick = () => {
      current = b.dataset.go;
      $$(".tab").forEach(t => t.classList.toggle("active", t.dataset.view === current));
      render();
      if (b.dataset.new) setTimeout(() => editCharacter(null), 60);
      if (b.dataset.gen) setTimeout(() => { const n = D.generateNPC(); S.add("npcs", n); render(); toast("Generated " + n.name); }, 60);
    });
  }
  function kpiCard(label, num, go){
    return `<div class="card clickable" data-go="${go}"><div class="muted">${label}</div>
      <div class="kpi"><span class="num">${num}</span></div></div>`;
  }

  // =====================================================================
  //  CHARACTERS
  // =====================================================================
  function vCharacters(){
    const list = S.get().characters;
    view.innerHTML = `
      <div class="spread wrap"><div><h1>Player Characters</h1>
        <p class="muted">Build and manage heroes — full derived-stat calculation.</p></div>
        <button class="btn-primary" id="newChar">＋ New Character</button></div>
      ${list.length ? `<div class="grid cols-2" style="margin-top:1rem" id="charList"></div>`
        : `<div class="empty"><div class="big">⚔</div><p>No characters yet. Create your first hero!</p></div>`}`;
    $("#newChar").onclick = () => editCharacter(null);
    if (list.length){
      const wrap = $("#charList");
      list.forEach(c => {
        const d = derived(c);
        const el = document.createElement("div");
        el.className = "card clickable";
        el.innerHTML = `<div class="card-title"><h3 style="margin:0">${h(c.name || "Unnamed")}</h3>
          <span class="tag">Lv ${c.level}</span></div>
          <p class="small muted">${h(c.race)} · ${h(c.className)} · ${h(c.background||"—")}</p>
          <div class="statline" style="margin-top:.4rem">
            <span><b>AC</b> ${d.ac}</span><span><b>HP</b> ${d.hp}</span>
            <span><b>Init</b> ${D.fmtMod(d.init)}</span><span><b>PP</b> ${d.passivePerception}</span>
            ${d.saveDC ? `<span><b>DC</b> ${d.saveDC}</span>` : ""}
          </div>
          <div class="pill-row" style="margin-top:.5rem">
            ${D.ABILITIES.map(a => `<span class="tag grey">${a.toUpperCase()} ${d.scores[a]} (${D.fmtMod(D.mod(d.scores[a]))})</span>`).join("")}
          </div>
          <div class="row" style="margin-top:.7rem">
            <button class="btn-sm" data-edit>Edit</button>
            <button class="btn-sm" data-sheet>Sheet</button>
            <button class="btn-sm" data-tocombat>→ Combat</button>
            <button class="btn-sm btn-danger" data-del>Delete</button>
          </div>`;
        el.querySelector("[data-edit]").onclick = e => { e.stopPropagation(); editCharacter(c); };
        el.querySelector("[data-sheet]").onclick = e => { e.stopPropagation(); showSheet(c); };
        el.onclick = () => showSheet(c);
        el.querySelector("[data-tocombat]").onclick = e => { e.stopPropagation(); addToCombat("pc", c); toast(c.name + " added to combat"); };
        el.querySelector("[data-del]").onclick = e => { e.stopPropagation();
          if (confirm("Delete " + (c.name||"this character") + "?")) { S.remove("characters", c.id); render(); } };
        wrap.appendChild(el);
      });
    }
  }

  function editCharacter(c){
    const isNew = !c;
    c = c || { name:"", race:"Human", className:"Fighter", level:1, background:"Acolyte", alignment:"N",
      scores:{str:15,dex:14,con:13,int:12,wis:10,cha:8}, skills:[], acOverride:"", hpOverride:"", notes:"" };
    const clone = JSON.parse(JSON.stringify(c));

    function body(){
      const d = derived(clone);
      return `
      <div class="inline">
        <label class="field"><span>Name</span><input id="f-name" value="${h(clone.name)}" placeholder="Character name"></label>
        <label class="field" style="max-width:90px"><span>Level</span><input id="f-level" type="number" min="1" max="20" value="${clone.level}"></label>
      </div>
      <div class="inline">
        <label class="field"><span>Race</span><select id="f-race">${opt(Object.keys(D.RACES), clone.race)}</select></label>
        <label class="field"><span>Class</span><select id="f-class">${opt(Object.keys(D.CLASSES), clone.className)}</select></label>
      </div>
      <div class="inline">
        <label class="field"><span>Background</span><select id="f-bg">${opt(Object.keys(D.BACKGROUNDS), clone.background)}</select></label>
        <label class="field"><span>Alignment</span><select id="f-align">${opt(D.ALIGNMENTS, clone.alignment)}</select></label>
      </div>

      <div class="spread" style="margin-top:.6rem"><h3 style="margin:0">Ability Scores</h3>
        <div class="pill-row">
          <button class="btn-sm" id="arr">Standard Array</button>
          <button class="btn-sm" id="roll4d6">Roll 4d6</button>
        </div></div>
      <p class="muted small">Base scores below. Racial bonuses (${h(clone.race)}) apply automatically in the totals.</p>
      <div class="abilities">
        ${D.ABILITIES.map(a => `<div class="ability">
          <div class="ab-name">${a}</div>
          <input class="f-score" data-a="${a}" type="number" min="1" max="20" value="${clone.scores[a]}">
          <div class="ab-mod" id="mod-${a}">${D.fmtMod(D.mod((clone.scores[a]||10)+((D.RACES[clone.race].asi[a])||0)))}</div>
        </div>`).join("")}
      </div>

      <div class="inline" style="margin-top:.8rem">
        <label class="field"><span>AC (blank = 10 + DEX)</span><input id="f-ac" value="${h(clone.acOverride)}" placeholder="${d.ac}"></label>
        <label class="field"><span>Max HP (blank = auto)</span><input id="f-hp" value="${h(clone.hpOverride)}" placeholder="${d.hp}"></label>
      </div>

      <h3>Skill Proficiencies</h3>
      <div class="grid cols-3" id="skillGrid">
        ${Object.keys(D.SKILLS).map(s => `<label class="checkline"><input type="checkbox" class="f-skill" value="${s}"${clone.skills.includes(s)?" checked":""}> ${s} <span class="muted small">(${D.SKILLS[s]})</span></label>`).join("")}
      </div>

      <label class="field" style="margin-top:.8rem"><span>Notes / Backstory</span><textarea id="f-notes">${h(clone.notes)}</textarea></label>

      <div class="card" style="margin-top:.6rem;background:var(--panel2)">
        <div class="statline">
          <span><b>AC</b> ${d.ac}</span><span><b>HP</b> ${d.hp}</span><span><b>Init</b> ${D.fmtMod(d.init)}</span>
          <span><b>Prof</b> +${d.pb}</span><span><b>Passive Perc</b> ${d.passivePerception}</span>
          ${d.saveDC ? `<span><b>Spell DC</b> ${d.saveDC}</span><span><b>Spell Atk</b> ${D.fmtMod(d.spellAtk)}</span>`:""}
        </div>
      </div>`;
    }

    const card = openModal({
      title: isNew ? "New Character" : "Edit Character",
      body: body(),
      footer: `<button class="btn" data-close2>Cancel</button><button class="btn-primary" id="saveChar">Save Character</button>`
    });

    function readForm(){
      clone.name = $("#f-name").value; clone.level = Math.max(1, Math.min(20, +$("#f-level").value||1));
      clone.race = $("#f-race").value; clone.className = $("#f-class").value;
      clone.background = $("#f-bg").value; clone.alignment = $("#f-align").value;
      clone.acOverride = $("#f-ac").value.trim(); clone.hpOverride = $("#f-hp").value.trim();
      clone.notes = $("#f-notes").value;
      $$(".f-score").forEach(inp => clone.scores[inp.dataset.a] = Math.max(1, Math.min(30, +inp.value||10)));
      clone.skills = $$(".f-skill").filter(cb => cb.checked).map(cb => cb.value);
    }
    function rebuild(){ readForm(); card.querySelector(".modal-body").innerHTML = body(); wire(); }
    function wire(){
      ["f-race","f-class","f-level"].forEach(id => $("#"+id).onchange = rebuild);
      $$(".f-score").forEach(inp => inp.oninput = () => {
        const a = inp.dataset.a;
        $("#mod-"+a).textContent = D.fmtMod(D.mod((+inp.value||10)+((D.RACES[$("#f-race").value].asi[a])||0)));
      });
      $("#arr").onclick = () => { const arr=[15,14,13,12,10,8]; D.ABILITIES.forEach((a,i)=>clone.scores[a]=arr[i]); rebuild(); };
      $("#roll4d6").onclick = () => { D.ABILITIES.forEach(a => {
        const r=[D.rollDie(6),D.rollDie(6),D.rollDie(6),D.rollDie(6)].sort((x,y)=>y-x);
        clone.scores[a]=r[0]+r[1]+r[2]; }); rebuild(); };
    }
    wire();
    card.querySelector("[data-close2]").onclick = closeModal;
    $("#saveChar").onclick = () => {
      readForm();
      if (!clone.name.trim()) { toast("Give your character a name."); return; }
      if (isNew) S.add("characters", clone); else S.update("characters", c.id, clone);
      closeModal(); render(); toast("Saved " + clone.name);
    };
  }

  function showSheet(c){
    const d = derived(c);
    const cls = D.CLASSES[c.className] || {};
    const skillRows = Object.keys(D.SKILLS).map(s => {
      const abil = D.SKILLS[s];
      const prof = c.skills.includes(s);
      const val = D.mod(d.scores[abil]) + (prof ? d.pb : 0);
      return `<tr><td>${prof?"●":"○"}</td><td>${s}</td><td class="muted">${abil}</td><td class="right">${D.fmtMod(val)}</td></tr>`;
    }).join("");
    const saveRows = D.ABILITIES.map(a => {
      const prof = d.saves.includes(a);
      const val = D.mod(d.scores[a]) + (prof ? d.pb : 0);
      return `<span class="tag ${prof?'':'grey'}">${a.toUpperCase()} ${D.fmtMod(val)}${prof?" ●":""}</span>`;
    }).join("");
    openModal({ wide:true, title: c.name + " — Character Sheet", body: `
      <div class="spread wrap">
        <div><h2 style="margin:0" class="gold">${h(c.name)}</h2>
          <p class="muted">Level ${c.level} ${h(c.race)} ${h(c.className)} · ${h(c.background)} · ${h(c.alignment)}</p></div>
        <div class="statline">
          <span><b>AC</b> ${d.ac}</span><span><b>HP</b> ${d.hp}</span><span><b>Init</b> ${D.fmtMod(d.init)}</span>
          <span><b>Speed</b> ${D.RACES[c.race].speed}ft</span><span><b>Prof</b> +${d.pb}</span>
        </div>
      </div>
      <div class="abilities" style="margin:.8rem 0">
        ${D.ABILITIES.map(a => `<div class="ability"><div class="ab-name">${a}</div>
          <div style="font-size:1.3rem;font-weight:700">${d.scores[a]}</div>
          <div class="ab-mod">${D.fmtMod(D.mod(d.scores[a]))}</div></div>`).join("")}
      </div>
      <div class="grid cols-2">
        <div class="card" style="background:var(--panel2)">
          <h3 style="margin-top:0">Saving Throws</h3><div class="pill-row">${saveRows}</div>
          <div class="divider"></div>
          <h3>Combat</h3>
          <div class="statline"><span><b>Passive Perception</b> ${d.passivePerception}</span>
          ${d.saveDC?`<span><b>Spell Save DC</b> ${d.saveDC}</span><span><b>Spell Attack</b> ${D.fmtMod(d.spellAtk)}</span>`:""}</div>
          <div class="divider"></div>
          <h3>Racial Traits — ${h(c.race)}</h3>
          <div class="pill-row">${(D.RACES[c.race].traits||[]).map(t=>`<span class="tag grey">${h(t)}</span>`).join("")}</div>
          ${c.notes?`<div class="divider"></div><h3>Notes</h3><p class="small">${h(c.notes).replace(/\n/g,"<br>")}</p>`:""}
        </div>
        <div class="card" style="background:var(--panel2)">
          <h3 style="margin-top:0">Skills</h3>
          <table><tbody>${skillRows}</tbody></table>
        </div>
      </div>`,
      footer: `<button class="btn" data-close2>Close</button>
        <button class="btn" id="sheetRoll">🎲 Roll Initiative</button>
        <button class="btn-primary" id="sheetEdit">Edit</button>`
    });
    host.querySelector("[data-close2]").onclick = closeModal;
    $("#sheetEdit").onclick = () => { closeModal(); editCharacter(c); };
    $("#sheetRoll").onclick = () => { window.rollExpr("1d20"+(d.init>=0?"+":"")+d.init, c.name+" Initiative"); };
  }

  // =====================================================================
  //  NPCs
  // =====================================================================
  function vNpcs(){
    const list = S.get().npcs;
    view.innerHTML = `
      <div class="spread wrap"><div><h1>NPCs</h1>
        <p class="muted">Generate living, memorable townsfolk — or write your own.</p></div>
        <div class="pill-row">
          <button class="btn" id="genNpc">🎲 Generate</button>
          <button class="btn-primary" id="newNpc">＋ New NPC</button>
        </div></div>
      ${list.length ? `<div class="grid cols-2" style="margin-top:1rem" id="npcList"></div>`
        : `<div class="empty"><div class="big">🎭</div><p>No NPCs yet. Generate one instantly!</p></div>`}`;
    $("#genNpc").onclick = () => { const n = D.generateNPC(); S.add("npcs", n); render(); toast("Generated " + n.name); };
    $("#newNpc").onclick = () => editNpc(null);
    if (list.length){
      const wrap = $("#npcList");
      list.forEach(n => {
        const el = document.createElement("div");
        el.className = "card";
        el.innerHTML = `<div class="card-title"><h3 style="margin:0">${h(n.name)}</h3>
          <span class="tag grey">${h(n.alignment||"N")}</span></div>
          <p class="small muted">${h(n.race)} · ${h(n.role)}${n.location?" · "+h(n.location):""}</p>
          <p class="small"><b class="gold">Personality:</b> ${h(n.trait)}; ${h(n.quirk)}</p>
          ${n.bond?`<p class="small"><b class="gold">Bond:</b> ${h(n.bond)}</p>`:""}
          <p class="small"><b class="danger-text">Secret:</b> ${h(n.secret)}</p>
          ${n.appearance?`<p class="small">${h(n.appearance)}</p>`:""}
          <div class="row" style="margin-top:.6rem">
            <button class="btn-sm" data-edit>Edit</button>
            <button class="btn-sm" data-reroll>🎲 Reroll</button>
            <button class="btn-sm btn-danger" data-del>Delete</button>
          </div>`;
        el.querySelector("[data-edit]").onclick = () => editNpc(n);
        el.querySelector("[data-reroll]").onclick = () => { const g = D.generateNPC(); g.id=n.id; g.name=n.name; S.update("npcs", n.id, g); render(); };
        el.querySelector("[data-del]").onclick = () => { if(confirm("Delete "+n.name+"?")){ S.remove("npcs", n.id); render(); } };
        wrap.appendChild(el);
      });
    }
  }

  function editNpc(n){
    const isNew = !n;
    n = n || Object.assign(D.generateNPC(), { name:"" });
    const c = JSON.parse(JSON.stringify(n));
    openModal({ title: isNew?"New NPC":"Edit NPC", body: `
      <div class="inline">
        <label class="field"><span>Name</span><input id="n-name" value="${h(c.name)}"></label>
        <label class="field" style="max-width:120px"><span>Alignment</span><select id="n-align">${opt(D.ALIGNMENTS,c.alignment)}</select></label>
      </div>
      <div class="inline">
        <label class="field"><span>Race</span><input id="n-race" value="${h(c.race)}"></label>
        <label class="field"><span>Role / Occupation</span><input id="n-role" value="${h(c.role)}"></label>
      </div>
      <label class="field"><span>Location</span><input id="n-loc" value="${h(c.location||"")}" placeholder="Where they're found"></label>
      <label class="field"><span>Personality trait</span><input id="n-trait" value="${h(c.trait)}"></label>
      <label class="field"><span>Quirk / mannerism</span><input id="n-quirk" value="${h(c.quirk)}"></label>
      <label class="field"><span>Bond / motivation</span><input id="n-bond" value="${h(c.bond||"")}"></label>
      <label class="field"><span>Secret</span><input id="n-secret" value="${h(c.secret)}"></label>
      <label class="field"><span>Appearance / notes</span><textarea id="n-appear">${h(c.appearance||"")}</textarea></label>
    `, footer:`<button class="btn" data-close2>Cancel</button><button class="btn" id="nReroll">🎲 Randomize</button><button class="btn-primary" id="nSave">Save</button>` });
    host.querySelector("[data-close2]").onclick = closeModal;
    $("#nReroll").onclick = () => { const g=D.generateNPC();
      $("#n-race").value=g.race; $("#n-role").value=g.role; $("#n-trait").value=g.trait;
      $("#n-quirk").value=g.quirk; $("#n-bond").value=g.bond; $("#n-secret").value=g.secret; $("#n-align").value=g.alignment;
      if(!$("#n-name").value) $("#n-name").value=g.name; };
    $("#nSave").onclick = () => {
      const data = { name:$("#n-name").value||"Unnamed NPC", alignment:$("#n-align").value, race:$("#n-race").value,
        role:$("#n-role").value, location:$("#n-loc").value, trait:$("#n-trait").value, quirk:$("#n-quirk").value,
        bond:$("#n-bond").value, secret:$("#n-secret").value, appearance:$("#n-appear").value };
      if (isNew) S.add("npcs", data); else S.update("npcs", n.id, data);
      closeModal(); render(); toast("Saved.");
    };
  }

  // =====================================================================
  //  ENEMIES (SRD monsters + custom)
  // =====================================================================
  function vEnemies(){
    const custom = S.get().enemies;
    view.innerHTML = `
      <div class="spread wrap"><div><h1>Enemies &amp; Monsters</h1>
        <p class="muted">${D.MONSTERS.length} SRD stat blocks + your homebrew. Add any to combat.</p></div>
        <button class="btn-primary" id="newEnemy">＋ Homebrew Monster</button></div>
      <div class="inline" style="margin-top:.8rem">
        <label class="field"><span>Search</span><input id="mSearch" placeholder="name or type..."></label>
        <label class="field" style="max-width:160px"><span>Max CR</span>
          <select id="mCR"><option value="99">Any</option>${["1/8","1/4","1/2","1","2","3","5","10","20","30"].map(c=>`<option value="${crValue(c)}">${c}</option>`).join("")}</select></label>
      </div>
      <div id="monGrid" class="grid cols-2" style="margin-top:1rem"></div>`;
    $("#newEnemy").onclick = () => editEnemy(null);

    function draw(){
      const q = $("#mSearch").value.toLowerCase();
      const maxcr = parseFloat($("#mCR").value);
      const all = [...custom.map(m=>({...m,_custom:true})), ...D.MONSTERS];
      const filtered = all.filter(m => (m.name.toLowerCase().includes(q) || (m.type||"").toLowerCase().includes(q))
        && crValue(m.cr) <= maxcr);
      const grid = $("#monGrid");
      grid.innerHTML = filtered.length ? "" : `<p class="muted">No monsters match.</p>`;
      filtered.forEach(m => grid.appendChild(monsterCard(m)));
    }
    $("#mSearch").oninput = draw; $("#mCR").onchange = draw;
    draw();
  }

  function monsterCard(m){
    const el = document.createElement("div");
    el.className = "card statblock";
    el.innerHTML = `<div class="card-title"><h3 style="margin:0">${h(m.name)}</h3>
      <span>${m._custom?'<span class="tag blue">homebrew</span> ':''}<span class="tag red">CR ${h(m.cr)}</span></span></div>
      <p class="small muted">${h(m.size)} ${h(m.type)} · ${(D.CR_XP[m.cr]||0)} XP</p>
      <div class="statline"><span><b>AC</b> ${m.ac}</span><span><b>HP</b> ${m.hp} (${h(m.hd||"")})</span><span><b>Speed</b> ${m.speed}ft</span></div>
      <div class="pill-row" style="margin:.4rem 0">
        ${D.ABILITIES.map(a=>`<span class="tag grey">${a.toUpperCase()} ${m[a]} (${D.fmtMod(D.mod(m[a]))})</span>`).join("")}
      </div>
      ${m.traits?`<p class="small"><b class="gold">Traits.</b> ${h(m.traits)}</p>`:""}
      ${m.actions?`<p class="small"><b class="gold">Actions.</b> ${h(m.actions)}</p>`:""}
      <div class="row" style="margin-top:.5rem">
        <button class="btn-sm" data-add>→ Add to Combat</button>
        <button class="btn-sm" data-addn>Add ×N</button>
        ${m._custom?`<button class="btn-sm" data-edit>Edit</button><button class="btn-sm btn-danger" data-del>Delete</button>`:""}
      </div>`;
    el.querySelector("[data-add]").onclick = () => { addToCombat("enemy", m); toast(m.name + " added"); };
    el.querySelector("[data-addn]").onclick = () => {
      const n = parseInt(prompt("How many "+m.name+"s?", "3"), 10);
      if (n>0) { for(let i=0;i<n;i++) addToCombat("enemy", m, n>1?`${m.name} ${i+1}`:m.name); toast(n+"× "+m.name+" added"); }
    };
    if (m._custom){
      el.querySelector("[data-edit]").onclick = () => editEnemy(m);
      el.querySelector("[data-del]").onclick = () => { if(confirm("Delete "+m.name+"?")){ S.remove("enemies", m.id); render(); } };
    }
    return el;
  }

  function editEnemy(m){
    const isNew = !m;
    m = m || { name:"", cr:"1", type:"humanoid", size:"Medium", ac:12, hp:10, hd:"", speed:30,
      str:10,dex:10,con:10,int:10,wis:10,cha:10, actions:"", traits:"" };
    const c = JSON.parse(JSON.stringify(m));
    openModal({ title:isNew?"Homebrew Monster":"Edit Monster", body:`
      <div class="inline">
        <label class="field"><span>Name</span><input id="e-name" value="${h(c.name)}"></label>
        <label class="field" style="max-width:110px"><span>CR</span><select id="e-cr">${opt(Object.keys(D.CR_XP), c.cr)}</select></label>
      </div>
      <div class="inline">
        <label class="field"><span>Size</span><select id="e-size">${opt(["Tiny","Small","Medium","Large","Huge","Gargantuan"],c.size)}</select></label>
        <label class="field"><span>Type</span><input id="e-type" value="${h(c.type)}"></label>
      </div>
      <div class="inline">
        <label class="field"><span>AC</span><input id="e-ac" type="number" value="${c.ac}"></label>
        <label class="field"><span>HP</span><input id="e-hp" type="number" value="${c.hp}"></label>
        <label class="field"><span>Hit Dice</span><input id="e-hd" value="${h(c.hd)}" placeholder="2d8+2"></label>
        <label class="field"><span>Speed</span><input id="e-speed" type="number" value="${c.speed}"></label>
      </div>
      <div class="abilities" style="margin:.6rem 0">
        ${D.ABILITIES.map(a=>`<div class="ability"><div class="ab-name">${a}</div>
          <input class="e-score" data-a="${a}" type="number" value="${c[a]}"></div>`).join("")}
      </div>
      <label class="field"><span>Traits</span><textarea id="e-traits">${h(c.traits)}</textarea></label>
      <label class="field"><span>Actions</span><textarea id="e-actions">${h(c.actions)}</textarea></label>
    `, footer:`<button class="btn" data-close2>Cancel</button><button class="btn-primary" id="eSave">Save Monster</button>` });
    host.querySelector("[data-close2]").onclick = closeModal;
    $("#eSave").onclick = () => {
      const data = { name:$("#e-name").value||"Unnamed", cr:$("#e-cr").value, size:$("#e-size").value, type:$("#e-type").value,
        ac:+$("#e-ac").value, hp:+$("#e-hp").value, hd:$("#e-hd").value, speed:+$("#e-speed").value,
        actions:$("#e-actions").value, traits:$("#e-traits").value };
      $$(".e-score").forEach(i => data[i.dataset.a] = +i.value);
      if (isNew) S.add("enemies", data); else S.update("enemies", m.id, data);
      closeModal(); render(); toast("Saved.");
    };
  }

  // =====================================================================
  //  COMBAT TRACKER
  // =====================================================================
  function addToCombat(kind, src, nameOverride){
    const st = S.get();
    let combatant;
    if (kind === "pc"){
      const d = derived(src);
      combatant = { id:S.uid(), kind:"pc", refId:src.id, name:src.name, ac:d.ac, maxHp:d.hp, hp:d.hp,
        initMod:d.init, init:null, conditions:[], deathSaves:{s:0,f:0}, notes:"" };
    } else {
      const d = D.mod(src.dex);
      combatant = { id:S.uid(), kind:"enemy", name:nameOverride||src.name, ac:src.ac, maxHp:src.hp, hp:src.hp,
        initMod:d, init:null, conditions:[], cr:src.cr, actions:src.actions, deathSaves:{s:0,f:0}, notes:"" };
    }
    st.combat.combatants.push(combatant);
    st.combat.active = true;
    S.setCombat(st.combat);
  }

  function vCombat(){
    const cb = S.get().combat;
    view.innerHTML = `
      <div class="spread wrap"><div><h1>Combat Tracker</h1>
        <p class="muted">${cb.active ? `Round ${cb.round||0} · ${cb.combatants.length} combatants` : "No active encounter"}</p></div>
        <div class="pill-row">
          <button class="btn" id="addPc">＋ PC</button>
          <button class="btn" id="addMon">＋ Monster</button>
          <button class="btn" id="rollInit">🎲 Roll All Init</button>
          <button class="btn-danger" id="endCombat">End</button>
        </div></div>

      ${cb.combatants.length ? `
        <div class="spread" style="margin:.8rem 0">
          <div class="pill-row">
            <button class="btn-primary" id="nextTurn">▶ Next Turn</button>
            <button class="btn" id="sortInit">Sort by Initiative</button>
          </div>
          <div class="muted small" id="turnInfo"></div>
        </div>
        <div id="combatList"></div>`
      : `<div class="empty"><div class="big">⚔</div><p>Add player characters and monsters, roll initiative, and fight!</p></div>`}
    `;
    $("#addPc").onclick = pickPcForCombat;
    $("#addMon").onclick = () => { current="enemies"; $$(".tab").forEach(t=>t.classList.toggle("active",t.dataset.view==="enemies")); render(); toast("Pick a monster to add"); };
    $("#rollInit").onclick = () => { rollAllInit(); };
    $("#endCombat").onclick = () => { if(confirm("End combat and clear all combatants?")){ S.setCombat({round:0,active:false,turnIndex:0,combatants:[]}); render(); } };
    if (cb.combatants.length){
      $("#nextTurn").onclick = nextTurn;
      $("#sortInit").onclick = () => { sortInit(); };
      drawCombatList();
    }
  }

  function drawCombatList(){
    const cb = S.get().combat;
    const list = $("#combatList"); if (!list) return;
    list.innerHTML = "";
    $("#turnInfo").textContent = cb.round ? `Now: ${cb.combatants[cb.turnIndex]?.name || "—"}` : "Roll initiative to begin";
    cb.combatants.forEach((m, i) => {
      const pct = Math.max(0, Math.min(100, Math.round(m.hp/m.maxHp*100)));
      const el = document.createElement("div");
      el.className = "combatant" + (i===cb.turnIndex && cb.round?" active":"") + (m.hp<=0?" dead":"");
      el.innerHTML = `
        <div class="init-badge ${m.kind}">${m.init==null?"–":m.init}</div>
        <div>
          <div class="spread"><strong>${h(m.name)}</strong>
            <span class="muted small">AC ${m.ac}${m.cr?" · CR "+h(m.cr):""}</span></div>
          <div class="hp-bar"><div class="hp-fill" style="width:${pct}%"></div></div>
          <div class="cond-chips">${m.conditions.map(c=>`<span class="chip" data-cond="${h(c)}">${h(c)} ✕</span>`).join("")}
            ${m.hp<=0 && m.kind==="pc" ? deathSaveHtml(m) : ""}</div>
        </div>
        <div class="hpctrl">
          <input type="number" class="dmg" placeholder="±" title="Enter amount">
          <button class="btn-sm" data-dmg>Dmg</button>
          <button class="btn-sm" data-heal>Heal</button>
        </div>
        <div class="pill-row">
          <span class="mono small">${m.hp}/${m.maxHp}</span>
          <button class="btn-sm" data-init title="Set initiative">Init</button>
          <button class="btn-sm" data-cond2 title="Add condition">＋Cond</button>
          <button class="btn-sm btn-danger" data-rm>✕</button>
        </div>`;
      const amt = () => Math.abs(parseInt(el.querySelector(".dmg").value,10)||0);
      el.querySelector("[data-dmg]").onclick = () => applyHp(m.id, -amt());
      el.querySelector("[data-heal]").onclick = () => applyHp(m.id, amt());
      el.querySelector(".dmg").addEventListener("keydown", e => { if(e.key==="Enter") applyHp(m.id, -amt()); });
      el.querySelector("[data-init]").onclick = () => { const v=prompt("Initiative for "+m.name+" (blank to roll):", "");
        m.init = v===""||v==null ? Dice.rollOne(20)+m.initMod : parseInt(v,10); S.save(); drawCombatList(); };
      el.querySelector("[data-cond2]").onclick = () => addCondition(m.id);
      el.querySelector("[data-rm]").onclick = () => { S.get().combat.combatants = S.get().combat.combatants.filter(x=>x.id!==m.id); S.save(); render(); };
      el.querySelectorAll("[data-cond]").forEach(chip => chip.onclick = () => {
        m.conditions = m.conditions.filter(c => c !== chip.dataset.cond); S.save(); drawCombatList(); });
      if (m.hp<=0 && m.kind==="pc"){
        el.querySelectorAll(".db").forEach(db => db.onclick = () => {
          const type = db.dataset.type, idx = +db.dataset.i;
          if (type==="s") m.deathSaves.s = m.deathSaves.s===idx+1?idx:idx+1;
          else m.deathSaves.f = m.deathSaves.f===idx+1?idx:idx+1;
          S.save(); drawCombatList();
        });
      }
      list.appendChild(el);
    });
  }
  function deathSaveHtml(m){
    const box = (type,filled) => Array.from({length:3},(_,i)=>
      `<div class="db ${i<filled?(type==='s'?'success':'fail'):''}" data-type="${type}" data-i="${i}"></div>`).join("");
    return `<span class="small muted" style="margin-left:.4rem">Death:</span>
      <span class="deathboxes">${box("s",m.deathSaves.s)}</span>
      <span class="deathboxes">${box("f",m.deathSaves.f)}</span>`;
  }
  function applyHp(id, delta){
    const cb = S.get().combat;
    const m = cb.combatants.find(x=>x.id===id); if(!m) return;
    m.hp = Math.max(0, Math.min(m.maxHp, m.hp + delta));
    if (m.hp>0) m.deathSaves = {s:0,f:0};
    S.save(); drawCombatList();
  }
  function addCondition(id){
    const cb = S.get().combat;
    const m = cb.combatants.find(x=>x.id===id); if(!m) return;
    openModal({ title:"Conditions — "+m.name, body:`<div class="grid cols-3">
      ${D.CONDITIONS.map(c=>`<label class="checkline"><input type="checkbox" class="cc" value="${h(c)}"${m.conditions.includes(c)?" checked":""}> ${h(c)}</label>`).join("")}
    </div>`, footer:`<button class="btn-primary" id="ccSave">Done</button>` });
    $("#ccSave").onclick = () => { m.conditions = $$(".cc").filter(x=>x.checked).map(x=>x.value); S.save(); closeModal(); drawCombatList(); };
  }
  function rollAllInit(){
    const cb = S.get().combat;
    cb.combatants.forEach(m => m.init = Dice.rollOne(20) + m.initMod);
    sortInit(); toast("Initiative rolled.");
  }
  function sortInit(){
    const cb = S.get().combat;
    cb.combatants.sort((a,b) => (b.init??-99) - (a.init??-99) || b.initMod - a.initMod);
    if (!cb.round) { cb.round = 1; cb.turnIndex = 0; }
    S.save(); render();
  }
  function nextTurn(){
    const cb = S.get().combat;
    if (!cb.round){ sortInit(); return; }
    cb.turnIndex++;
    if (cb.turnIndex >= cb.combatants.length){ cb.turnIndex = 0; cb.round++; toast("Round "+cb.round); }
    S.save(); drawCombatList();
  }
  function pickPcForCombat(){
    const pcs = S.get().characters;
    if (!pcs.length){ toast("No characters yet — create some first."); return; }
    openModal({ title:"Add Player Character", body:`<div class="stack">
      ${pcs.map(p=>`<button class="btn" data-pc="${p.id}">${h(p.name)} <span class="muted">(Lv ${p.level} ${h(p.className)})</span></button>`).join("")}
    </div>`});
    $$("[data-pc]").forEach(b => b.onclick = () => { addToCombat("pc", S.find("characters", b.dataset.pc)); closeModal(); render(); toast("Added."); });
  }

  // =====================================================================
  //  CAMPAIGNS
  // =====================================================================
  function vCampaigns(){
    const st = S.get();
    view.innerHTML = `
      <div class="spread wrap"><div><h1>Campaigns</h1>
        <p class="muted">Organize your world, party, and session logs.</p></div>
        <button class="btn-primary" id="newCamp">＋ New Campaign</button></div>
      ${st.campaigns.length ? `<div class="grid cols-2" style="margin-top:1rem" id="campList"></div>`
        : `<div class="empty"><div class="big">📖</div><p>No campaigns yet. Start your saga!</p></div>`}`;
    $("#newCamp").onclick = () => editCampaign(null);
    if (st.campaigns.length){
      const wrap = $("#campList");
      st.campaigns.forEach(c => {
        const active = st.settings.activeCampaign === c.id;
        const el = document.createElement("div");
        el.className = "card" + (active?" clickable":"");
        if (active) el.style.borderColor = "var(--gold)";
        el.innerHTML = `<div class="card-title"><h3 style="margin:0">${h(c.name)}</h3>
          ${active?'<span class="tag">active</span>':''}</div>
          <p class="small muted">${h(c.setting||"No setting")}</p>
          <p class="muted small">${(c.sessions||[]).length} sessions · ${(c.partyIds||[]).length} party members</p>
          <div class="row" style="margin-top:.6rem">
            <button class="btn-sm btn-primary" data-open>Open</button>
            ${active?"":'<button class="btn-sm" data-activate>Set Active</button>'}
            <button class="btn-sm btn-danger" data-del>Delete</button>
          </div>`;
        el.querySelector("[data-open]").onclick = () => openCampaign(c);
        if (!active) el.querySelector("[data-activate]").onclick = () => { st.settings.activeCampaign=c.id; S.save(); render(); toast(c.name+" is now active"); };
        el.querySelector("[data-del]").onclick = () => { if(confirm("Delete campaign "+c.name+"?")){ S.remove("campaigns", c.id); if(st.settings.activeCampaign===c.id) st.settings.activeCampaign=null; S.save(); render(); } };
        wrap.appendChild(el);
      });
    }
  }

  function editCampaign(c){
    const isNew = !c;
    c = c || { name:"", setting:"", notes:"", sessions:[], partyIds:[] };
    openModal({ title:isNew?"New Campaign":"Edit Campaign", body:`
      <label class="field"><span>Name</span><input id="c-name" value="${h(c.name)}" placeholder="The Lost Mines"></label>
      <label class="field"><span>Setting / Premise</span><textarea id="c-setting">${h(c.setting)}</textarea></label>
      <label class="field"><span>DM Notes (world, factions, secrets)</span><textarea id="c-notes" style="min-height:120px">${h(c.notes)}</textarea></label>
    `, footer:`<button class="btn" data-close2>Cancel</button><button class="btn-primary" id="cSave">Save</button>` });
    host.querySelector("[data-close2]").onclick = closeModal;
    $("#cSave").onclick = () => {
      const data = { name:$("#c-name").value||"Untitled Campaign", setting:$("#c-setting").value, notes:$("#c-notes").value };
      if (isNew){ const nc = S.add("campaigns", Object.assign(c,data)); if(!S.get().settings.activeCampaign){ S.get().settings.activeCampaign=nc.id; S.save(); } }
      else S.update("campaigns", c.id, data);
      closeModal(); render(); toast("Saved.");
    };
  }

  function openCampaign(c){
    const st = S.get();
    const party = (c.partyIds||[]).map(id => S.find("characters", id)).filter(Boolean);
    openModal({ wide:true, title:c.name, body:`
      <p class="muted">${h(c.setting||"")}</p>
      <div class="grid cols-2">
        <div class="card" style="background:var(--panel2)">
          <div class="spread"><h3 style="margin:0">Party</h3><button class="btn-sm" id="mgPar">Manage</button></div>
          ${party.length ? party.map(p=>`<div class="spread small" style="padding:.2rem 0"><span>${h(p.name)}</span>
            <span class="muted">Lv ${p.level} ${h(p.className)}</span></div>`).join("") : '<p class="muted small">No party members assigned.</p>'}
        </div>
        <div class="card" style="background:var(--panel2)">
          <h3 style="margin-top:0">DM Notes</h3>
          <p class="small">${c.notes?h(c.notes).replace(/\n/g,"<br>"):'<span class="muted">No notes yet.</span>'}</p>
        </div>
      </div>
      <div class="spread" style="margin-top:1rem"><h3 style="margin:0">Session Log</h3>
        <button class="btn-sm btn-primary" id="addSess">＋ New Session</button></div>
      <div id="sessList" style="margin-top:.6rem"></div>
    `, footer:`<button class="btn" data-close2>Close</button><button class="btn" id="editCamp">Edit Campaign</button>` });
    host.querySelector("[data-close2]").onclick = closeModal;
    $("#editCamp").onclick = () => { closeModal(); editCampaign(c); };
    $("#mgPar").onclick = () => manageParty(c);
    $("#addSess").onclick = () => editSession(c, null);
    drawSessions(c);
  }
  function drawSessions(c){
    const wrap = $("#sessList"); if(!wrap) return;
    const sess = c.sessions || [];
    wrap.innerHTML = sess.length ? "" : '<p class="muted small">No sessions logged yet.</p>';
    sess.slice().reverse().forEach(s => {
      const el = document.createElement("div");
      el.className = "card"; el.style.marginBottom = ".6rem"; el.style.background = "var(--bg2)";
      el.innerHTML = `<div class="spread"><strong>#${s.num} ${h(s.title||"Session")}</strong>
        <span class="muted small">${h(s.date||"")}</span></div>
        ${s.summary?`<p class="small" style="margin:.4rem 0">${h(s.summary).replace(/\n/g,"<br>")}</p>`:""}
        <div class="row"><button class="btn-sm" data-e>Edit</button><button class="btn-sm btn-danger" data-d>Delete</button></div>`;
      el.querySelector("[data-e]").onclick = () => editSession(c, s);
      el.querySelector("[data-d]").onclick = () => { if(confirm("Delete this session?")){ c.sessions = c.sessions.filter(x=>x.id!==s.id); S.update("campaigns", c.id, {sessions:c.sessions}); drawSessions(c); } };
      wrap.appendChild(el);
    });
  }
  function editSession(c, s){
    const isNew = !s;
    const num = isNew ? ((c.sessions||[]).reduce((m,x)=>Math.max(m,x.num),0)+1) : s.num;
    s = s || { id:S.uid(), num, title:"", date:new Date().toISOString().slice(0,10), summary:"", loot:"", xp:"" };
    openModal({ title:(isNew?"New":"Edit")+" Session #"+num, body:`
      <div class="inline">
        <label class="field"><span>Title</span><input id="s-title" value="${h(s.title)}" placeholder="Into the Cragmaw Cave"></label>
        <label class="field" style="max-width:150px"><span>Date</span><input id="s-date" type="date" value="${h(s.date)}"></label>
      </div>
      <label class="field"><span>Recap / What happened</span><textarea id="s-sum" style="min-height:140px">${h(s.summary)}</textarea></label>
      <div class="inline">
        <label class="field"><span>Loot / rewards</span><input id="s-loot" value="${h(s.loot||"")}"></label>
        <label class="field" style="max-width:120px"><span>XP awarded</span><input id="s-xp" value="${h(s.xp||"")}"></label>
      </div>
    `, footer:`<button class="btn" data-close2>Cancel</button><button class="btn-primary" id="sSave">Save Session</button>` });
    host.querySelector("[data-close2]").onclick = () => openCampaign(c);
    $("#sSave").onclick = () => {
      const data = { id:s.id, num, title:$("#s-title").value, date:$("#s-date").value,
        summary:$("#s-sum").value, loot:$("#s-loot").value, xp:$("#s-xp").value };
      c.sessions = c.sessions || [];
      if (isNew) c.sessions.push(data);
      else c.sessions = c.sessions.map(x => x.id===s.id ? data : x);
      S.update("campaigns", c.id, { sessions:c.sessions });
      openCampaign(c); toast("Session saved.");
    };
  }
  function manageParty(c){
    const pcs = S.get().characters;
    openModal({ title:"Manage Party — "+c.name, body: pcs.length ? `<div class="grid cols-2">
      ${pcs.map(p=>`<label class="checkline"><input type="checkbox" class="pp" value="${p.id}"${(c.partyIds||[]).includes(p.id)?" checked":""}>
        ${h(p.name)} <span class="muted small">Lv ${p.level} ${h(p.className)}</span></label>`).join("")}
    </div>` : '<p class="muted">No characters exist yet. Create some in the Characters tab.</p>',
      footer:`<button class="btn" data-close2>Cancel</button><button class="btn-primary" id="ppSave">Save</button>` });
    host.querySelector("[data-close2]").onclick = () => openCampaign(c);
    if ($("#ppSave")) $("#ppSave").onclick = () => {
      c.partyIds = $$(".pp").filter(x=>x.checked).map(x=>x.value);
      S.update("campaigns", c.id, { partyIds:c.partyIds }); openCampaign(c); toast("Party updated.");
    };
  }

  // =====================================================================
  //  TOOLS  (encounter calc + generators)
  // =====================================================================
  function vTools(){
    view.innerHTML = `
      <h1>DM Tools</h1>
      <p class="muted">Combat math and instant inspiration.</p>
      <div class="grid cols-2" style="margin-top:1rem">
        <div class="card" id="encCard">
          <h2 style="margin-top:0">⚔ Encounter Difficulty Calculator</h2>
          <div class="inline">
            <label class="field" style="max-width:120px"><span>Party size</span><input id="enPc" type="number" value="4" min="1"></label>
            <label class="field" style="max-width:120px"><span>Party level</span><input id="enLvl" type="number" value="3" min="1" max="20"></label>
          </div>
          <h3>Monsters</h3>
          <div id="enMons"></div>
          <button class="btn-sm" id="enAdd" style="margin:.4rem 0">＋ Add monster group</button>
          <div class="divider"></div>
          <div id="enResult"></div>
        </div>

        <div class="card">
          <h2 style="margin-top:0">🎲 Generators</h2>
          <div class="stack">
            <button class="btn" data-gen="hook">Quest Hook</button>
            <button class="btn" data-gen="tavern">Tavern Name</button>
            <button class="btn" data-gen="weather">Weather</button>
            <button class="btn" data-gen="treasure">Minor Treasure</button>
            <button class="btn" data-gen="npc">Quick NPC (save to NPCs)</button>
          </div>
          <div id="genOut" class="card" style="margin-top:.8rem;background:var(--panel2);min-height:60px">
            <p class="muted small">Click a generator to roll on its table.</p>
          </div>
        </div>
      </div>

      <div class="card" style="margin-top:1rem">
        <h2 style="margin-top:0">🎯 Attack &amp; Damage Roller</h2>
        <div class="inline">
          <label class="field"><span>Attack bonus</span><input id="atkBonus" type="number" value="5"></label>
          <label class="field"><span>Target AC</span><input id="atkAc" type="number" value="15"></label>
          <label class="field"><span>Damage dice</span><input id="atkDmg" value="1d8+3"></label>
          <label class="field" style="max-width:150px"><span>Mode</span><select id="atkMode"><option value="normal">Normal</option><option value="adv">Advantage</option><option value="dis">Disadvantage</option></select></label>
        </div>
        <button class="btn-primary" id="atkRoll" style="margin-top:.4rem">Roll Attack</button>
        <div id="atkOut" style="margin-top:.6rem"></div>
      </div>
    `;
    // encounter calc
    const groups = [{ cr:"1/4", n:4 }];
    function drawMons(){
      const wrap = $("#enMons"); wrap.innerHTML = "";
      groups.forEach((g, i) => {
        const row = document.createElement("div");
        row.className = "inline"; row.style.marginBottom = ".4rem";
        row.innerHTML = `<label class="field"><span>Count</span><input type="number" class="gN" value="${g.n}" min="1" style="max-width:90px"></label>
          <label class="field"><span>CR</span><select class="gCR">${opt(Object.keys(D.CR_XP), g.cr)}</select></label>
          <button class="btn-sm btn-danger gRm">✕</button>`;
        row.querySelector(".gN").oninput = e => { g.n = +e.target.value||1; calc(); };
        row.querySelector(".gCR").onchange = e => { g.cr = e.target.value; calc(); };
        row.querySelector(".gRm").onclick = () => { groups.splice(i,1); drawMons(); calc(); };
        wrap.appendChild(row);
      });
    }
    function calc(){
      const pcs = +$("#enPc").value||1, lvl = Math.max(1,Math.min(20,+$("#enLvl").value||1));
      const totalMon = groups.reduce((s,g)=>s+g.n,0);
      const rawXp = groups.reduce((s,g)=>s + g.n*(D.CR_XP[g.cr]||0), 0);
      const mult = D.encounterMultiplier(totalMon);
      const adjXp = Math.round(rawXp * mult);
      const th = D.XP_THRESHOLDS[lvl].map(x => x*pcs);
      let diff = "Trivial", cls = "grey";
      if (adjXp >= th[3]) { diff = "Deadly"; cls = "red"; }
      else if (adjXp >= th[2]) { diff = "Hard"; cls = "red"; }
      else if (adjXp >= th[1]) { diff = "Medium"; cls = "blue"; }
      else if (adjXp >= th[0]) { diff = "Easy"; cls = "green"; }
      $("#enResult").innerHTML = `
        <div class="spread"><h3 style="margin:0">Difficulty</h3><span class="tag ${cls}" style="font-size:1rem">${diff}</span></div>
        <table style="margin-top:.4rem"><tbody>
          <tr><td>Raw monster XP</td><td class="right">${rawXp.toLocaleString()}</td></tr>
          <tr><td>Count multiplier (×${mult})</td><td class="right">${adjXp.toLocaleString()} adj XP</td></tr>
          <tr><td>Party thresholds</td><td class="right small">E ${th[0]} · M ${th[1]} · H ${th[2]} · D ${th[3]}</td></tr>
        </tbody></table>
        <p class="muted small">Adjusted XP compared against party of ${pcs} at level ${lvl}.</p>`;
    }
    $("#enAdd").onclick = () => { groups.push({cr:"1/2",n:1}); drawMons(); calc(); };
    $("#enPc").oninput = calc; $("#enLvl").oninput = calc;
    drawMons(); calc();

    // generators
    const genOut = $("#genOut");
    view.querySelectorAll("[data-gen]").forEach(b => b.onclick = () => {
      const t = b.dataset.gen; let html = "";
      if (t==="hook") html = `<b class="gold">Quest Hook</b><p class="small">${h(D.rand(D.QUEST_HOOKS))}</p>`;
      else if (t==="tavern") html = `<b class="gold">Tavern</b><p class="small">${h(D.rand(D.TAVERNS))}</p>`;
      else if (t==="weather") html = `<b class="gold">Weather</b><p class="small">${h(D.rand(D.WEATHER))}</p>`;
      else if (t==="treasure") html = `<b class="gold">Treasure</b><p class="small">You find ${h(D.rand(D.TREASURE_MINOR))}.</p>`;
      else if (t==="npc"){ const n=D.generateNPC(); S.add("npcs", n);
        html = `<b class="gold">NPC (saved)</b><p class="small"><strong>${h(n.name)}</strong> — ${h(n.race)} ${h(n.role)}. ${h(n.trait)}, ${h(n.quirk)}. <span class="danger-text">Secret:</span> ${h(n.secret)}</p>`; }
      genOut.innerHTML = html;
    });

    // attack roller
    $("#atkRoll").onclick = () => {
      const bonus = +$("#atkBonus").value||0, ac = +$("#atkAc").value||10;
      const mode = $("#atkMode").value, dmgExpr = $("#atkDmg").value||"1d4";
      const atk = Dice.d20(bonus, mode);
      const crit = atk.nat === 20, fumble = atk.nat === 1;
      const hit = crit || (!fumble && atk.total >= ac);
      let dmgHtml = "";
      if (hit){
        const dmg = Dice.roll(dmgExpr);
        let total = dmg.total;
        if (crit){ // double dice: reroll dice portion and add
          const extra = Dice.roll(dmgExpr.replace(/[+-]\d+$/,"")); // only dice, no flat mod
          total += extra.parts.filter(p=>p.type==="dice").reduce((s,p)=>s+p.sum,0);
        }
        dmgHtml = `<p class="small">Damage: <b class="gold">${total}</b> ${crit?'<span class="crit">(CRIT ×2 dice!)</span>':''} <span class="muted">[${h(dmgExpr)}]</span></p>`;
      }
      $("#atkOut").innerHTML = `
        <div class="card" style="background:var(--panel2)">
          <div class="spread"><span>Attack roll (${mode})</span>
            <span class="${crit?'crit':fumble?'fumble':''}" style="font-size:1.2rem;font-weight:700">${atk.total} ${crit?'✦':fumble?'✗':''}</span></div>
          <p class="small muted">d20 [${atk.rolls.join(", ")}] ${D.fmtMod(bonus)} vs AC ${ac}</p>
          <p class="small"><b class="${hit?'gold':'danger-text'}">${crit?'CRITICAL HIT':fumble?'CRITICAL MISS':hit?'HIT':'MISS'}</b></p>
          ${dmgHtml}
        </div>`;
      // also log to dice panel
      logRoll("Attack ("+mode+")", { total:atk.total, parts:[{type:"dice",term:mode==="normal"?"1d20":"2d20",rolls:atk.rolls,kept:[atk.nat],sign:1},{type:"mod",value:bonus}], d20natural:atk.nat });
    };
  }

  // =====================================================================
  //  ITEMS
  // =====================================================================
  const itemFilter = { cat: "All", rarity: "All", q: "" };
  function rarClass(r){ return r ? "rar-" + r.toLowerCase().replace(/\s+/g,"") : ""; }
  function vItems(){
    const custom = S.get().items;
    view.innerHTML = `
      <div class="spread wrap"><div><h1>Items &amp; Equipment</h1>
        <p class="muted">${D.ITEMS.length} SRD items + your homebrew — weapons, armor, gear, potions, magic.</p></div>
        <button class="btn-primary" id="newItem">＋ Homebrew Item</button></div>
      <div class="filter-bar" id="catBar">
        ${["All",...D.ITEM_CATEGORIES].map(c=>`<span class="fchip${itemFilter.cat===c?' on':''}" data-cat="${c}">${c}</span>`).join("")}
      </div>
      <div class="inline">
        <label class="field"><span>Search</span><input id="iSearch" value="${h(itemFilter.q)}" placeholder="name, property, effect..."></label>
        <label class="field" style="max-width:170px"><span>Rarity</span>
          <select id="iRar"><option>All</option>${D.RARITIES.map(r=>`<option${itemFilter.rarity===r?' selected':''}>${r}</option>`).join("")}</select></label>
      </div>
      <div class="card" style="margin-top:1rem;padding:.2rem .4rem" id="itemList"></div>`;
    $("#newItem").onclick = () => editItem(null);
    $$("#catBar .fchip").forEach(c => c.onclick = () => { itemFilter.cat = c.dataset.cat; vItems(); });
    $("#iSearch").oninput = e => { itemFilter.q = e.target.value; drawItems(); };
    $("#iRar").onchange = e => { itemFilter.rarity = e.target.value; drawItems(); };
    function drawItems(){
      const q = itemFilter.q.toLowerCase();
      const all = [...custom.map(i=>({...i,_custom:true})), ...D.ITEMS];
      const rows = all.filter(i =>
        (itemFilter.cat==="All" || i.cat===itemFilter.cat) &&
        (itemFilter.rarity==="All" || i.rarity===itemFilter.rarity) &&
        (i.name.toLowerCase().includes(q) || (i.sub||"").toLowerCase().includes(q) ||
         (i.props||"").toLowerCase().includes(q) || (i.desc||"").toLowerCase().includes(q)));
      const wrap = $("#itemList");
      wrap.innerHTML = rows.length ? "" : `<p class="muted" style="padding:1rem">No items match.</p>`;
      rows.forEach(i => {
        const meta = [i.sub, i.dmg, i.ac?("AC "+i.ac):"", i.props, i.cost, i.weight].filter(Boolean).join(" · ");
        const el = document.createElement("div");
        el.className = "item-row";
        el.innerHTML = `<div>
            <strong>${h(i.name)}</strong> ${i._custom?'<span class="tag blue">homebrew</span>':''}
            ${i.rarity?`<span class="tag grey ${rarClass(i.rarity)}">${h(i.rarity)}${i.attune?' (attune)':''}</span>`:''}
            <div class="item-meta">${h(meta)}</div>
            ${i.desc?`<div class="item-meta">${h(i.desc)}</div>`:''}
          </div>
          <div class="pill-row">
            ${i.dmg&&/d\d/.test(i.dmg)?`<button class="btn-sm" data-roll="${h(i.dmg.match(/\d*d\d+(\+\d+)?/)[0])}">🎲</button>`:''}
            ${i._custom?`<button class="btn-sm" data-edit>Edit</button><button class="btn-sm btn-danger" data-del>✕</button>`:''}
          </div>`;
        const rb = el.querySelector("[data-roll]");
        if (rb) rb.onclick = () => window.rollExpr(rb.dataset.roll, i.name + " damage");
        if (i._custom){
          el.querySelector("[data-edit]").onclick = () => editItem(i);
          el.querySelector("[data-del]").onclick = () => { if(confirm("Delete "+i.name+"?")){ S.remove("items", i.id); vItems(); } };
        }
        wrap.appendChild(el);
      });
    }
    drawItems();
  }

  function editItem(it){
    const isNew = !it;
    it = it || { name:"", cat:"Gear", sub:"", cost:"", weight:"", dmg:"", props:"", ac:"", rarity:"", attune:false, desc:"" };
    const c = JSON.parse(JSON.stringify(it));
    openModal({ title:isNew?"Homebrew Item":"Edit Item", body:`
      <div class="inline">
        <label class="field"><span>Name</span><input id="i-name" value="${h(c.name)}"></label>
        <label class="field" style="max-width:140px"><span>Category</span><select id="i-cat">${opt(D.ITEM_CATEGORIES,c.cat)}</select></label>
      </div>
      <div class="inline">
        <label class="field"><span>Subtype</span><input id="i-sub" value="${h(c.sub)}" placeholder="e.g. Martial Melee, Wondrous"></label>
        <label class="field" style="max-width:160px"><span>Rarity (magic)</span><select id="i-rar"><option value="">—</option>${opt(D.RARITIES,c.rarity)}</select></label>
      </div>
      <div class="inline">
        <label class="field"><span>Damage</span><input id="i-dmg" value="${h(c.dmg)}" placeholder="1d8 slashing"></label>
        <label class="field"><span>AC</span><input id="i-ac" value="${h(c.ac)}" placeholder="14 + DEX"></label>
      </div>
      <div class="inline">
        <label class="field"><span>Cost</span><input id="i-cost" value="${h(c.cost)}" placeholder="15 gp"></label>
        <label class="field"><span>Weight</span><input id="i-weight" value="${h(c.weight)}" placeholder="3 lb"></label>
      </div>
      <label class="field"><span>Properties</span><input id="i-props" value="${h(c.props)}" placeholder="Finesse, light, thrown (20/60)"></label>
      <label class="checkline"><input type="checkbox" id="i-attune"${c.attune?' checked':''}> Requires attunement</label>
      <label class="field"><span>Description / effect</span><textarea id="i-desc">${h(c.desc)}</textarea></label>
    `, footer:`<button class="btn" data-close2>Cancel</button><button class="btn-primary" id="iSave">Save Item</button>` });
    host.querySelector("[data-close2]").onclick = closeModal;
    $("#iSave").onclick = () => {
      const data = { name:$("#i-name").value||"Unnamed Item", cat:$("#i-cat").value, sub:$("#i-sub").value,
        rarity:$("#i-rar").value, dmg:$("#i-dmg").value, ac:$("#i-ac").value, cost:$("#i-cost").value,
        weight:$("#i-weight").value, props:$("#i-props").value, attune:$("#i-attune").checked, desc:$("#i-desc").value };
      if (isNew) S.add("items", data); else S.update("items", it.id, data);
      closeModal(); vItems(); toast("Saved.");
    };
  }

  // =====================================================================
  //  BATTLE MAP
  // =====================================================================
  let workingMap = null;
  let mapPainting = false, mapMouseupBound = false, mapDragFrom = null;
  let mapTool = { mode:"paint", key:"grass" }; // mode: paint | erase | move
  function shortLabel(name){
    const words = String(name||"").trim().split(/\s+/);
    if (words.length > 1) return words.map(w => w[0]).join("").slice(0,3).toUpperCase();
    return (words[0]||"").slice(0,3).toUpperCase();
  }
  function isToken(key){ const o = D.MAP_INDEX[key]; return o && o.token; }
  const TERRAIN_COLOR = { grass:"#2f5a2f", water:"#24506e", stone:"#413d36", sand:"#7a6a3a",
    dirt:"#463626", lava:"#7a2a1a", snow:"#556069", forestfloor:"#1f3a1a" };

  function newMap(cols, rows){
    return { name:"Untitled Map", cols, rows, terrain:null, cells:{} };
  }
  function vMap(){
    if (!workingMap) workingMap = newMap(24, 16);
    const saved = S.get().maps;
    const cbCount = S.get().combat.combatants.length;
    view.innerHTML = `
      <div class="spread wrap"><div><h1>Battle Map</h1>
        <p class="muted">Paint terrain, drop props &amp; hazards, place tokens. ${Object.keys(D.MAP_INDEX).length} map objects.</p></div>
        <div class="pill-row">
          <button class="btn" id="mImport">⚔ Import Combat${cbCount?` (${cbCount})`:""}</button>
          <button class="btn" id="mNew">＋ New</button>
          <button class="btn" id="mSave">💾 Save</button>
          <button class="btn" id="mLoad">📂 Load (${saved.length})</button>
        </div></div>

      <div class="map-toolbar">
        <input id="mName" value="${h(workingMap.name)}" style="max-width:200px">
        <span class="sep">|</span>
        <button class="btn-sm" id="mPaint">🖌 Paint</button>
        <button class="btn-sm" id="mMove">✋ Move token</button>
        <button class="btn-sm" id="mErase">🧽 Erase</button>
        <span class="selname" id="selName"></span>
        <span class="sep">|</span>
        <button class="btn-sm" id="mFill">Fill terrain</button>
        <button class="btn-sm btn-danger" id="mClear">Clear objects</button>
        <span class="sep">|</span>
        <span class="muted small">Grid ${workingMap.cols}×${workingMap.rows}</span>
      </div>

      <div class="map-layout">
        <div class="palette" id="palette"></div>
        <div class="map-stage"><div class="map-grid" id="grid"></div></div>
      </div>`;

    // palette
    const pal = $("#palette");
    pal.innerHTML = Object.entries(D.MAP_OBJECTS).map(([cat, arr]) => `
      <h4>${cat}</h4><div class="pal-grid">
        ${arr.map(o => `<div class="pal-item" data-key="${o.key}" title="${h(o.name)}">${o.icon}</div>`).join("")}
      </div>`).join("");
    pal.querySelectorAll(".pal-item").forEach(p => p.onclick = () => {
      mapTool = { mode:"paint", key:p.dataset.key };
      updateToolUi();
    });

    $("#mName").oninput = e => workingMap.name = e.target.value;
    $("#mPaint").onclick = () => { mapTool.mode = "paint"; updateToolUi(); };
    $("#mMove").onclick = () => { mapTool.mode = "move"; updateToolUi(); };
    $("#mErase").onclick = () => { mapTool.mode = "erase"; updateToolUi(); };
    $("#mImport").onclick = () => {
      const cb = S.get().combat;
      if (!cb.combatants.length){ toast("No combatants in the tracker — add some in Combat first."); return; }
      const m = workingMap;
      let pcX = 0, pcY = m.rows - 1, enX = 0, enY = 0;
      cb.combatants.forEach(cm => {
        const isPc = cm.kind === "pc";
        let x, y;
        if (isPc){ x = pcX++; y = pcY; if (pcX >= m.cols){ pcX = 0; pcY = Math.max(0, pcY - 1); } }
        else { x = enX++; y = enY; if (enX >= m.cols){ enX = 0; enY = Math.min(m.rows - 1, enY + 1); } }
        const cell = m.cells[x+","+y] || {};
        cell.key = isPc ? "pc" : "enemy";
        cell.label = shortLabel(cm.name);
        m.cells[x+","+y] = cell;
      });
      mapTool.mode = "move"; drawGrid(); updateToolUi();
      toast("Imported " + cb.combatants.length + " tokens — switch to Move to reposition.");
    };
    $("#mFill").onclick = () => {
      const o = D.MAP_INDEX[mapTool.key];
      if (!o || o.cat !== "Terrain"){ toast("Select a terrain tile first."); return; }
      workingMap.terrain = mapTool.key;
      // clear per-cell bg so uniform fill shows
      Object.values(workingMap.cells).forEach(c => delete c.bg);
      drawGrid(); toast("Filled with " + o.name);
    };
    $("#mClear").onclick = () => { if(confirm("Clear all placed objects & tokens? (keeps terrain)")){
      Object.keys(workingMap.cells).forEach(k => { const c = workingMap.cells[k]; delete c.key; delete c.label; if(!c.bg) delete workingMap.cells[k]; });
      drawGrid(); } };
    $("#mNew").onclick = () => {
      const dims = prompt("New map size — columns x rows:", workingMap.cols+"x"+workingMap.rows);
      if (!dims) return;
      const m = dims.toLowerCase().split("x").map(n => parseInt(n,10));
      const cols = Math.max(4, Math.min(50, m[0]||24)), rows = Math.max(4, Math.min(40, m[1]||16));
      workingMap = newMap(cols, rows); vMap();
    };
    $("#mSave").onclick = () => {
      workingMap.name = $("#mName").value || "Untitled Map";
      if (workingMap.id){ S.update("maps", workingMap.id, workingMap); toast("Map updated."); }
      else { const saved = S.add("maps", JSON.parse(JSON.stringify(workingMap))); workingMap.id = saved.id; toast("Map saved."); }
      vMap();
    };
    $("#mLoad").onclick = () => loadMapDialog();

    updateToolUi();
    drawGrid();

    function updateToolUi(){
      $("#mPaint").classList.toggle("tool-active", mapTool.mode==="paint");
      $("#mMove").classList.toggle("tool-active", mapTool.mode==="move");
      $("#mErase").classList.toggle("tool-active", mapTool.mode==="erase");
      pal.querySelectorAll(".pal-item").forEach(p => p.classList.toggle("sel", mapTool.mode==="paint" && p.dataset.key===mapTool.key));
      const o = D.MAP_INDEX[mapTool.key];
      $("#selName").textContent = mapTool.mode==="erase" ? "Eraser"
        : mapTool.mode==="move" ? "Drag tokens to move them"
        : (o ? o.icon+" "+o.name : "");
    }
  }

  function drawGrid(){
    const grid = $("#grid"); if (!grid) return;
    const m = workingMap;
    grid.style.gridTemplateColumns = `repeat(${m.cols}, 34px)`;
    const baseColor = m.terrain ? TERRAIN_COLOR[m.terrain] : "#17130f";
    let html = "";
    for (let y = 0; y < m.rows; y++){
      for (let x = 0; x < m.cols; x++){
        const cell = m.cells[x+","+y];
        let bg = baseColor;
        let icon = "", label = "";
        if (cell){
          if (cell.bg) bg = TERRAIN_COLOR[cell.bg] || baseColor;
          if (cell.key){ const o = D.MAP_INDEX[cell.key]; if (o && o.cat !== "Terrain") icon = o.icon; }
          if (cell.label) label = cell.label;
        }
        html += `<div class="map-cell" data-x="${x}" data-y="${y}" style="background:${bg}">${icon}${label?`<span class="lbl">${h(label)}</span>`:""}</div>`;
      }
    }
    grid.innerHTML = html;

    const paintCell = (x, y) => {
      const id = x+","+y;
      if (mapTool.mode === "erase"){ delete m.cells[id]; return; }
      const o = D.MAP_INDEX[mapTool.key]; if (!o) return;
      const cell = m.cells[id] || {};
      if (o.cat === "Terrain"){ cell.bg = o.key; }
      else if (o.token){
        // keep last label default; only prompt on single click handled below
        cell.key = o.key;
      } else { cell.key = o.key; delete cell.label; }
      m.cells[id] = cell;
    };
    const redrawCell = (x,y) => {
      const el = grid.querySelector(`[data-x="${x}"][data-y="${y}"]`); if (!el) return;
      const cell = m.cells[x+","+y];
      let bg = baseColor, icon = "", label = "";
      if (cell){ if(cell.bg) bg = TERRAIN_COLOR[cell.bg]||baseColor;
        if(cell.key){ const o=D.MAP_INDEX[cell.key]; if(o&&o.cat!=="Terrain") icon=o.icon; } if(cell.label) label=cell.label; }
      el.style.background = bg;
      el.innerHTML = icon + (label?`<span class="lbl">${h(label)}</span>`:"");
    };

    grid.onmousedown = e => {
      const c = e.target.closest(".map-cell"); if (!c) return;
      const x = +c.dataset.x, y = +c.dataset.y;
      // MOVE mode: pick up a token to drag it
      if (mapTool.mode === "move"){
        const cell = m.cells[x+","+y];
        if (cell && cell.key && isToken(cell.key)){ mapDragFrom = { x, y }; c.style.opacity = ".4"; }
        return;
      }
      const o = D.MAP_INDEX[mapTool.key];
      // token: prompt for a label on a single placement
      if (mapTool.mode==="paint" && o && o.token){
        const lbl = prompt("Token label (e.g. G1, name — blank for none):", (m.cells[x+","+y]||{}).label || "");
        const cell = m.cells[x+","+y] || {}; cell.key = o.key; if (lbl) cell.label = lbl; else delete cell.label;
        m.cells[x+","+y] = cell; redrawCell(x,y); autosaveMap(); return;
      }
      mapPainting = true; paintCell(x, y); redrawCell(x, y);
    };
    grid.onmouseover = e => {
      if (!mapPainting) return;
      const c = e.target.closest(".map-cell"); if (!c) return;
      paintCell(+c.dataset.x, +c.dataset.y); redrawCell(+c.dataset.x, +c.dataset.y);
    };
    grid.onmouseup = e => {
      if (mapTool.mode !== "move" || !mapDragFrom) return;
      const c = e.target.closest(".map-cell");
      const from = mapDragFrom; mapDragFrom = null;
      const fromEl = grid.querySelector(`[data-x="${from.x}"][data-y="${from.y}"]`);
      if (fromEl) fromEl.style.opacity = "";
      if (!c) return;
      const tx = +c.dataset.x, ty = +c.dataset.y;
      if (tx === from.x && ty === from.y) return;
      const src = m.cells[from.x+","+from.y]; if (!src) return;
      const dst = m.cells[tx+","+ty] || {};
      dst.key = src.key; if (src.label) dst.label = src.label; else delete dst.label;
      m.cells[tx+","+ty] = dst;
      delete src.key; delete src.label;
      if (!src.bg) delete m.cells[from.x+","+from.y];
      redrawCell(from.x, from.y); redrawCell(tx, ty); autosaveMap();
    };
    if (!mapMouseupBound){
      window.addEventListener("mouseup", () => { if(mapPainting){ mapPainting = false; autosaveMap(); }
        if(mapDragFrom){ const el = document.querySelector(`.map-cell[data-x="${mapDragFrom.x}"][data-y="${mapDragFrom.y}"]`); if(el) el.style.opacity=""; mapDragFrom = null; } });
      mapMouseupBound = true;
    }
  }
  function autosaveMap(){ if (workingMap && workingMap.id) S.update("maps", workingMap.id, workingMap); }

  function loadMapDialog(){
    const saved = S.get().maps;
    openModal({ title:"Load Battle Map", body: saved.length ? `<div class="stack">
      ${saved.map(m=>`<div class="spread" style="border:1px solid var(--line);border-radius:8px;padding:.5rem .7rem">
        <span><strong>${h(m.name)}</strong> <span class="muted small">${m.cols}×${m.rows}</span></span>
        <span class="pill-row"><button class="btn-sm" data-load="${m.id}">Open</button>
        <button class="btn-sm btn-danger" data-delmap="${m.id}">✕</button></span></div>`).join("")}
    </div>` : '<p class="muted">No saved maps yet. Build one and hit Save.</p>' });
    $$("[data-load]").forEach(b => b.onclick = () => { workingMap = JSON.parse(JSON.stringify(S.find("maps", b.dataset.load))); closeModal(); vMap(); toast("Loaded."); });
    $$("[data-delmap]").forEach(b => b.onclick = () => { if(confirm("Delete this map?")){ S.remove("maps", b.dataset.delmap); loadMapDialog(); } });
  }

  // =====================================================================
  const views = {
    dashboard: vDashboard, characters: vCharacters, npcs: vNpcs,
    enemies: vEnemies, items: vItems, combat: vCombat, map: vMap,
    campaigns: vCampaigns, tools: vTools
  };

  render();
})();
