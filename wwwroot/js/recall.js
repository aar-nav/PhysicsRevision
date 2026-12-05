// Flashcards and quiz for equations & definitions. No dependencies.
(() => {
    "use strict";
    const app = document.getElementById("app");
    const allItems = JSON.parse(document.getElementById("items").textContent);
    let items = allItems;

    const esc = s => String(s).replace(/[&<>"]/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c]));
    const shuffle = a => { a = a.slice(); for (let i = a.length - 1; i > 0; i--) { const j = Math.random() * (i + 1) | 0;[a[i], a[j]] = [a[j], a[i]]; } return a; };
    const pick = (arr, n) => shuffle(arr).slice(0, n);
    const uniq = a => [...new Set(a)];
    const known = id => +(localStorage.getItem("gpp-r-" + id) || 0);
    const setKnown = (id, v) => localStorage.setItem("gpp-r-" + id, Math.max(0, v));

    const tags = it => `${it.p ? '<span class="tag tag-p">Physics only</span>' : ""} <span class="tag">${esc(it.spec)}</span>`;
    const units = it => it.vars.map(v => `<span><b>${esc(v.s)}</b> ${esc(v.q)} (${esc(v.u)})</span>`).join("");

    // ---------------- Flashcards ----------------
    function flashcards() {
        // Least-known first, then shuffled within that.
        let queue = shuffle(items).sort((a, b) => known(a.id) - known(b.id));
        const total = queue.length;
        let done = 0, again = 0;

        function render() {
            if (!queue.length) {
                app.innerHTML = `<div class="card summary"><h2>Set complete</h2>
                    <div class="score">${total}/${total}</div>
                    <p class="muted">${again ? `You marked ${again} card${again > 1 ? "s" : ""} as “not yet” along the way.` : "You knew every card first time. Nice!"}</p>
                    <div class="btn-row" style="justify-content:center"><button class="btn btn-primary" data-restart>Go again</button></div></div>`;
                app.querySelector("[data-restart]").onclick = flashcards;
                return;
            }
            const it = queue[0];
            const front = it.kind === "eq"
                ? `<div class="kind">Equation</div><div class="front">${esc(it.name)}</div><div class="hint">Say or write the word equation, the symbol equation and the units.</div>`
                : `<div class="kind">Definition</div><div class="front">${esc(it.term)}</div><div class="hint">Give the definition, using the key words.</div>`;
            const back = it.kind === "eq"
                ? `<div>${esc(it.word)}<span class="sym">${esc(it.sym)}</span></div><div class="vars" style="justify-content:center;margin-top:10px">${units(it)}</div>`
                : `<div>${it.html}</div>`;
            app.innerHTML = `
                <div class="muted small" style="margin-bottom:8px">Card ${done + 1} of ${total}${queue.length > total - done ? ` · ${queue.length - (total - done)} repeat${queue.length - (total - done) > 1 ? "s" : ""} queued` : ""}</div>
                <div class="progress" style="margin-bottom:14px"><span style="width:${100 * done / total}%"></span></div>
                <div class="card flashcard" data-flipped="false" tabindex="0" role="button" aria-label="Flip card">
                    ${front}
                    <div class="back">${back}<div style="margin-top:12px">${tags(it)}</div></div>
                    <div class="hint" data-flip-hint>Click or press Space to reveal</div>
                </div>
                <div class="rate" hidden>
                    <button class="btn btn-bad" data-rate="0">Not yet <span class="muted small">(1)</span></button>
                    <button class="btn btn-good" data-rate="1">Got it <span class="muted small">(2)</span></button>
                </div>`;
            const card = app.querySelector(".flashcard"), rate = app.querySelector(".rate");
            const flip = () => { card.dataset.flipped = "true"; rate.hidden = false; card.querySelector("[data-flip-hint]").hidden = true; };
            card.onclick = flip;
            app.querySelectorAll("[data-rate]").forEach(b => b.onclick = () => answer(b.dataset.rate === "1"));
            card.focus();
        }

        function answer(got) {
            const it = queue.shift();
            if (got) { done++; setKnown(it.id, known(it.id) + 1); }
            else { again++; setKnown(it.id, known(it.id) - 1); queue.splice(Math.min(3, queue.length), 0, it); }
            render();
        }

        document.onkeydown = e => {
            const card = app.querySelector(".flashcard");
            if (!card) return;
            if (e.key === " " || e.key === "Enter") { e.preventDefault(); card.click(); }
            else if (card.dataset.flipped === "true" && (e.key === "1" || e.key === "2")) answer(e.key === "2");
        };
        render();
    }

    // ---------------- Quiz ----------------
    const swapOp = s => s.includes("×") ? s.replace("×", "÷") : s.includes("÷") ? s.replace("÷", "×") : null;

    function makeQuestions() {
        const eqs = items.filter(i => i.kind === "eq");
        const defs = items.filter(i => i.kind === "def");
        // Distractor pools use the whole set; supplement small pools with generic values.
        const allUnits = uniq(eqs.flatMap(e => e.vars.map(v => v.u)).concat(["N", "J", "W", "m/s", "kg", "Pa", "Hz", "A", "V", "Ω", "C", "s", "m/s²", "N/kg"]));
        const qs = [];

        for (const e of eqs) {
            const wrongWords = eqs.filter(x => x !== e).map(x => x.word);
            const mangled = swapOp(e.word);
            const distract = uniq([mangled, ...shuffle(wrongWords)].filter(Boolean)).filter(x => x !== e.word).slice(0, 3);
            if (distract.length >= 2)
                qs.push({ q: `Which is the correct equation for <strong>${esc(e.name.toLowerCase())}</strong>?`, answer: e.word, options: shuffle([e.word, ...distract]), explain: `${esc(e.word)}<br><code>${esc(e.sym)}</code>` });

            const v = pick(e.vars.filter(v => v.u && v.u !== "—" && !/no unit|%/.test(v.u)), 1)[0];
            if (v) {
                const wrong = pick(allUnits.filter(u => u !== v.u && !/no unit|%/.test(u)), 3);
                qs.push({ q: `What is the unit of <strong>${esc(v.q)}</strong> (${esc(v.s)})?`, answer: v.u, options: shuffle([v.u, ...wrong]), explain: `${esc(v.q)} is measured in ${esc(v.u)}.` });
            }
        }

        for (const d of defs) {
            const others = defs.filter(x => x !== d);
            if (others.length < 2) continue;
            const sameTopic = others.filter(x => x.topic === d.topic);
            const pool = (sameTopic.length >= 3 ? sameTopic : others);
            // Hide the term in its own definition text.
            const hidden = d.plain.replace(new RegExp(d.term.replace(/[.*+?^${}()|[\]\\]/g, "\\$&"), "ig"), "_____");
            qs.push({ q: `Which term matches this definition?<br><em>“${esc(hidden)}”</em>`, answer: d.term, options: shuffle([d.term, ...pick(pool, 3).map(x => x.term)]), explain: `<strong>${esc(d.term)}</strong>: ${d.html}` });
            qs.push({ q: `Which is the best definition of <strong>${esc(d.term.toLowerCase())}</strong>?`, answer: d.plain, options: shuffle([d.plain, ...pick(pool, 3).map(x => x.plain)]), explain: d.html });
        }
        return shuffle(qs).slice(0, 12);
    }

    function quiz() {
        const qs = makeQuestions();
        let i = 0, score = 0;
        const wrong = [];

        function render() {
            if (i >= qs.length) {
                const pct = Math.round(100 * score / qs.length);
                app.innerHTML = `<div class="card summary"><h2>Quiz complete</h2><div class="score">${score}/${qs.length}</div>
                    <p class="muted">${pct >= 80 ? "Excellent: you know this well." : pct >= 50 ? "Good progress. Try the flashcards for the ones you missed." : "Keep going: flashcards first, then quiz again."}</p>
                    ${wrong.length ? `<div style="text-align:left;margin-top:18px"><h3>Review</h3>${wrong.map(w => `<div class="card" style="margin-top:8px"><div class="small muted">${w.q}</div><div style="margin-top:6px">${w.explain}</div></div>`).join("")}</div>` : ""}
                    <div class="btn-row" style="justify-content:center;margin-top:18px"><button class="btn btn-primary" data-restart>New quiz</button></div></div>`;
                app.querySelector("[data-restart]").onclick = quiz;
                return;
            }
            const q = qs[i];
            app.innerHTML = `
                <div class="muted small" style="margin-bottom:8px">Question ${i + 1} of ${qs.length} · Score ${score}</div>
                <div class="progress" style="margin-bottom:14px"><span style="width:${100 * i / qs.length}%"></span></div>
                <div class="card">
                    <div class="quiz-q">${q.q}</div>
                    <div class="options">${q.options.map((o, k) => `<button class="option" data-k="${k}"><span class="letter">${"ABCD"[k]}</span><span>${esc(o)}</span></button>`).join("")}</div>
                    <div class="feedback" hidden></div>
                    <div class="btn-row" style="justify-content:flex-end;margin-top:14px"><button class="btn btn-primary" data-next hidden>Next →</button></div>
                </div>`;
            const buttons = [...app.querySelectorAll(".option")];
            buttons.forEach(b => b.onclick = () => {
                const chosen = q.options[+b.dataset.k], ok = chosen === q.answer;
                buttons.forEach(x => { x.disabled = true; if (q.options[+x.dataset.k] === q.answer) x.classList.add("correct"); });
                if (!ok) { b.classList.add("wrong"); wrong.push(q); } else score++;
                const fb = app.querySelector(".feedback");
                fb.innerHTML = `<strong style="color:var(--${ok ? "good" : "bad"})">${ok ? "Correct!" : "Not quite."}</strong> ${q.explain}`;
                fb.hidden = false;
                const next = app.querySelector("[data-next]");
                next.hidden = false; next.focus();
                next.onclick = () => { i++; render(); };
            });
        }
        document.onkeydown = e => {
            const k = "1234".indexOf(e.key);
            const b = app.querySelectorAll(".option")[k];
            if (k >= 0 && b && !b.disabled) b.click();
        };
        render();
    }

    // Options live in the URL hash (works on static hosting): #mode=cards|quiz&set=both|equations|definitions&p2=0
    const setNames = { both: "Equations & definitions", equations: "Equations", definitions: "Definitions" };
    function start() {
        const h = new URLSearchParams(location.hash.slice(1));
        const mode = h.get("mode") === "quiz" ? "quiz" : "cards";
        const set = setNames[h.get("set")] ? h.get("set") : "both";
        const noP2 = h.get("p2") === "0";
        items = allItems.filter(i =>
            (set === "both" || (set === "equations") === (i.kind === "eq")) && !(noP2 && i.p));

        document.querySelector("[data-mode-title]").textContent = mode === "quiz" ? "Quiz" : "Flashcards";
        document.querySelector("[data-set-name]").textContent = setNames[set] + (noP2 ? " (no Physics-only)" : "");
        document.title = document.title.replace(/^[^–]*–/, (mode === "quiz" ? "Quiz" : "Flashcards") + " –");
        document.querySelectorAll("[data-mode-link]").forEach(a => {
            const hh = new URLSearchParams(h); hh.set("mode", a.dataset.modeLink);
            a.href = "#" + hh;
            a.classList.toggle("on", a.dataset.modeLink === mode);
        });

        if (!items.length) {
            document.onkeydown = null;
            app.innerHTML = `<div class="card summary"><h2>Nothing to practise</h2><p class="muted">No items match this selection.</p></div>`;
            return;
        }
        mode === "quiz" ? quiz() : flashcards();
    }
    window.addEventListener("hashchange", start);
    start();
})();
