/* ============================================================
   Dice engine — parses & rolls expressions like:
   2d6+3   1d20+5   4d6k3 (keep highest 3)   2d20kl1 (keep lowest)
   ============================================================ */
window.Dice = (function () {

  function rollOne(sides){ return Math.floor(Math.random() * sides) + 1; }

  // Roll a single dice term like "4d6k3" or "d20" or "2d8"
  function rollTerm(term){
    const m = term.match(/^(\d*)d(\d+)(k[hl]?\d+|kl\d+)?$/i);
    if (!m) return null;
    const count = parseInt(m[1] || "1", 10);
    const sides = parseInt(m[2], 10);
    let rolls = [];
    for (let i = 0; i < count; i++) rolls.push(rollOne(sides));
    let kept = rolls.slice();
    if (m[3]) {
      const km = m[3].match(/^k(l)?(\d+)$/i) || m[3].match(/^k(h)?(\d+)$/i);
      const low = /kl/i.test(m[3]);
      const keep = parseInt(m[3].replace(/[^\d]/g, ""), 10);
      const sorted = rolls.slice().sort((a, b) => low ? a - b : b - a);
      kept = sorted.slice(0, keep);
    }
    return { count, sides, rolls, kept, sum: kept.reduce((a, b) => a + b, 0) };
  }

  // Full expression parser: sum of terms and integer modifiers
  function roll(expr){
    expr = String(expr).replace(/\s+/g, "").toLowerCase();
    if (!expr) return null;
    // split into signed tokens
    const tokens = expr.match(/[+-]?[^+-]+/g);
    if (!tokens) return null;
    let total = 0;
    const parts = [];
    let d20natural = null; // track for crit/fumble on single d20
    for (let tok of tokens) {
      const sign = tok[0] === "-" ? -1 : 1;
      const body = tok.replace(/^[+-]/, "");
      if (/^\d+$/.test(body)) {
        total += sign * parseInt(body, 10);
        parts.push({ type:"mod", value: sign * parseInt(body, 10) });
      } else if (/d/.test(body)) {
        const t = rollTerm(body);
        if (!t) return { error: "Bad term: " + body };
        total += sign * t.sum;
        parts.push({ type:"dice", term: body, ...t, sign });
        if (t.sides === 20 && t.count === 1) d20natural = t.rolls[0];
      } else {
        return { error: "Bad token: " + tok };
      }
    }
    return { expr, total, parts, d20natural };
  }

  // Advantage / disadvantage roll of a d20 + modifier
  function d20(mod = 0, mode = "normal"){
    const a = rollOne(20), b = rollOne(20);
    let nat;
    if (mode === "adv") nat = Math.max(a, b);
    else if (mode === "dis") nat = Math.min(a, b);
    else nat = a;
    return { rolls: mode === "normal" ? [a] : [a, b], nat, mod, total: nat + mod, mode };
  }

  // Pretty format an expression result
  function describe(r){
    if (!r || r.error) return { text: r ? r.error : "—", total: 0 };
    const bits = r.parts.map(p => {
      if (p.type === "mod") return (p.value >= 0 ? "+" : "") + p.value;
      const dice = "[" + p.rolls.join(",") + "]";
      const kept = p.kept.length !== p.rolls.length ? " keep " + p.kept.join(",") : "";
      return (p.sign < 0 ? "− " : "") + p.term + " " + dice + kept;
    });
    return { text: bits.join(" "), total: r.total, natural: r.d20natural };
  }

  return { roll, d20, describe, rollOne };
})();
