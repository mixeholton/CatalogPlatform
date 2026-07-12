/* ============================================================
   Store — localStorage-backed persistent state
   ============================================================ */
window.Store = (function () {
  const KEY = "dnd5e_playroom_v1";

  const defaultState = () => ({
    characters: [],   // player characters
    npcs: [],         // non-player characters
    enemies: [],      // custom monster stat blocks (SRD monsters live in DND.MONSTERS)
    items: [],        // homebrew items (SRD items live in DND.ITEMS)
    maps: [],         // saved battle maps { id, name, cols, rows, terrain, cells }
    campaigns: [],    // { id, name, setting, notes, sessions:[], partyIds:[] }
    combat: {         // active encounter
      round: 0, active: false, turnIndex: 0, combatants: []
    },
    settings: { activeCampaign: null }
  });

  let state = load();

  function load(){
    try {
      const raw = localStorage.getItem(KEY);
      if (!raw) return defaultState();
      const parsed = JSON.parse(raw);
      return Object.assign(defaultState(), parsed);
    } catch (e) {
      console.warn("Load failed, resetting", e);
      return defaultState();
    }
  }

  function save(){
    try { localStorage.setItem(KEY, JSON.stringify(state)); }
    catch (e) { console.error("Save failed", e); }
  }

  function get(){ return state; }

  function uid(){ return Date.now().toString(36) + Math.random().toString(36).slice(2, 7); }

  // Collection helpers
  function add(coll, item){
    item.id = item.id || uid();
    state[coll].push(item);
    save();
    return item;
  }
  function update(coll, id, patch){
    const i = state[coll].findIndex(x => x.id === id);
    if (i >= 0) { Object.assign(state[coll][i], patch); save(); return state[coll][i]; }
    return null;
  }
  function remove(coll, id){
    state[coll] = state[coll].filter(x => x.id !== id);
    save();
  }
  function find(coll, id){ return state[coll].find(x => x.id === id); }

  function setCombat(c){ state.combat = c; save(); }

  function exportData(){ return JSON.stringify(state, null, 2); }
  function importData(json){
    const parsed = JSON.parse(json);
    state = Object.assign(defaultState(), parsed);
    save();
  }
  function wipe(){ state = defaultState(); save(); }

  return { get, save, uid, add, update, remove, find, setCombat, exportData, importData, wipe };
})();
