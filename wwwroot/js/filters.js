// Difficulty / paper filters driven by the URL hash (#level=1-4&paper=1|2).
// Hash-based so the site works as static files (GitHub Pages ignores query strings).
(() => {
    "use strict";
    const levelNames = { 1: "easy", 2: "medium", 3: "hard", 4: "very hard" };

    function read() {
        const h = new URLSearchParams(location.hash.slice(1));
        const level = /^[1-4]$/.test(h.get("level") || "") ? +h.get("level") : null;
        const paper = /^[12]$/.test(h.get("paper") || "") ? +h.get("paper") : null;
        return { level, paper };
    }
    function hashOf(f) {
        const h = new URLSearchParams();
        if (f.level) h.set("level", f.level);
        if (f.paper) h.set("paper", f.paper);
        const s = h.toString();
        return s ? "#" + s : "";
    }
    const matches = (f, level, paper) => (!f.level || f.level === level) && (!f.paper || f.paper === paper);

    function apply() {
        const f = read();
        const hash = hashOf(f);

        // Filter buttons: highlight current, and point each at its own combination.
        document.querySelectorAll("[data-set-level]").forEach(a => {
            const v = a.dataset.setLevel ? +a.dataset.setLevel : null;
            a.classList.toggle("on", v === f.level);
            a.href = hashOf({ ...f, level: v }) || "#";
        });
        document.querySelectorAll("[data-set-paper]").forEach(a => {
            const v = a.dataset.setPaper ? +a.dataset.setPaper : null;
            a.classList.toggle("on", v === f.paper);
            a.href = hashOf({ ...f, paper: v }) || "#";
        });

        // Links to other question pages carry the filter along.
        document.querySelectorAll("[data-filter-target]").forEach(a => {
            if (!a.getAttribute("href")) return;
            a.href = a.href.split("#")[0] + hash;
        });

        const levelCounts = { "": 0, 1: 0, 2: 0, 3: 0, 4: 0 };

        // Questions index: topic cards with "id,paper,level,marks;…"
        document.querySelectorAll("[data-qs]").forEach(card => {
            const qs = card.dataset.qs.split(";").filter(Boolean).map(s => s.split(",").map(Number));
            const paperOk = qs.filter(([, p]) => !f.paper || f.paper === p);
            paperOk.forEach(([, , l]) => { levelCounts[l]++; levelCounts[""]++; });
            const m = paperOk.filter(([, , l]) => !f.level || f.level === l);
            card.querySelector("[data-q-count]").textContent = m.length;
            card.querySelector("[data-q-marks]").textContent = m.reduce((s, q) => s + q[3], 0);
            card.querySelectorAll("[data-mix]").forEach(el => {
                const n = m.filter(q => q[2] === +el.dataset.mix).length;
                el.querySelector("[data-mix-count]").textContent = n;
                el.hidden = n === 0;
            });
            card.style.opacity = m.length ? "" : ".5";
        });

        // Topic page: question rows
        const rows = [...document.querySelectorAll(".q-item[data-level]")];
        if (rows.length) {
            let n = 0;
            rows.forEach(r => {
                const level = +r.dataset.level, paper = +r.dataset.paper;
                if (!f.paper || f.paper === paper) { levelCounts[level]++; levelCounts[""]++; }
                const show = matches(f, level, paper);
                r.hidden = !show;
                if (show) r.querySelector("[data-q-num]").textContent = ++n;
            });
            const none = document.querySelector("[data-no-match]");
            if (none) none.hidden = n > 0;
        }

        document.querySelectorAll("[data-count-level]").forEach(el => { el.textContent = levelCounts[el.dataset.countLevel] ?? ""; });
        if (!document.querySelector("[data-qs], .q-item[data-level]"))
            document.querySelectorAll("[data-count-level]").forEach(el => el.textContent = "");

        // Question page: Previous / Next within the filter.
        const art = document.querySelector("[data-siblings]");
        if (art) {
            const all = art.dataset.siblings.split(";").filter(Boolean).map(s => s.split(",").map(Number));
            const id = +art.dataset.qid;
            let list = all.filter(([, l, p]) => matches(f, l, p));
            let ff = f;
            if (!list.some(([i]) => i === id)) { list = all; ff = { level: null, paper: null }; } // opened outside the filter
            const ids = list.map(x => x[0]);
            const i = ids.indexOf(id);
            const h = hashOf(ff);
            const base = art.dataset.qBase;
            const prev = document.querySelector("[data-prev]"), next = document.querySelector("[data-next]");
            if (prev) { prev.hidden = i <= 0; if (i > 0) prev.href = base + ids[i - 1] + h; }
            if (next) { next.hidden = i >= ids.length - 1; if (i < ids.length - 1) next.href = base + ids[i + 1] + h; }
            const pos = document.querySelector("[data-q-position]");
            if (pos) pos.textContent = `Question ${i + 1} of ${ids.length}` + (ff.level ? ` (${levelNames[ff.level]})` : "") + (ff.paper ? ` · Paper ${ff.paper}` : "");
            document.querySelectorAll("[data-filter-target]").forEach(a => { if (a.getAttribute("href")) a.href = a.href.split("#")[0] + h; });
        }
    }

    window.addEventListener("hashchange", apply);
    apply();
})();
