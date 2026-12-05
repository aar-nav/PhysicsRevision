// Exam-question page: answers, self-marking against the mark scheme, progress saved in localStorage.
(() => {
    "use strict";
    const root = document.getElementById("question");
    const key = "gpp-q-" + root.dataset.qid;
    const total = +root.dataset.total;
    const parts = [...root.querySelectorAll("[data-part]")];
    const scoreEl = root.querySelector("[data-score]");

    let state;
    try { state = JSON.parse(localStorage.getItem(key)) || {}; } catch { state = {}; }
    state.answers ||= {}; state.finals ||= {}; state.mcq ||= {}; state.ticks ||= {}; state.open ||= {};

    const save = () => {
        state.score = score();
        state.total = total;
        state.marked = Object.values(state.open).some(Boolean) || Object.keys(state.mcq).length > 0;
        localStorage.setItem(key, JSON.stringify(state));
    };

    function partScore(part) {
        let s = 0;
        part.querySelectorAll("[data-mp]").forEach(cb => { if (cb.checked) s += +cb.dataset.mpMarks; });
        return Math.min(s, +part.dataset.marks);
    }
    function score() { return parts.reduce((s, p) => s + partScore(p), 0); }

    function refresh() {
        parts.forEach(p => {
            const out = p.querySelector("[data-part-score]");
            const open = !p.querySelector(".scheme").hidden;
            out.textContent = open ? `${partScore(p)} / ${p.dataset.marks} marks` : "";
        });
        scoreEl.textContent = score();
    }

    function setOpen(part, open) {
        const scheme = part.querySelector(".scheme");
        const btn = part.querySelector("[data-toggle-scheme]");
        scheme.hidden = !open;
        btn.setAttribute("aria-expanded", open);
        const isMcq = part.dataset.kind === "MultipleChoice";
        btn.textContent = open ? "Hide mark scheme" : (isMcq ? "Check answer" : "Mark scheme");
        if (isMcq && open) markMcq(part);
        state.open[part.dataset.part] = open;
    }

    // Multiple choice marks itself: tick the single mark point if the chosen option is correct.
    function markMcq(part) {
        const chosen = state.mcq[part.dataset.part];
        part.querySelectorAll(".mcq label").forEach(l => {
            l.classList.toggle("correct", l.dataset.letter === part.dataset.correct);
            l.classList.toggle("wrong", !!chosen && l.dataset.letter === chosen && chosen !== part.dataset.correct);
        });
        const cb = part.querySelector("[data-mp]");
        cb.checked = chosen === part.dataset.correct;
        cb.disabled = true;
        state.ticks[cb.dataset.mp] = cb.checked;
    }

    parts.forEach(part => {
        const id = part.dataset.part;
        const ta = part.querySelector("[data-answer]");
        if (ta) { ta.value = state.answers[id] || ""; ta.addEventListener("input", () => { state.answers[id] = ta.value; save(); }); }
        const fin = part.querySelector("[data-final]");
        if (fin) { fin.value = state.finals[id] || ""; fin.addEventListener("input", () => { state.finals[id] = fin.value; save(); }); }

        part.querySelectorAll(".mcq input").forEach(r => {
            r.checked = state.mcq[id] === r.value;
            r.addEventListener("change", () => {
                state.mcq[id] = r.value;
                if (!part.querySelector(".scheme").hidden) markMcq(part);
                save(); refresh();
            });
        });

        part.querySelectorAll("[data-mp]").forEach(cb => {
            cb.checked = !!state.ticks[cb.dataset.mp];
            cb.addEventListener("change", () => { state.ticks[cb.dataset.mp] = cb.checked; save(); refresh(); });
        });

        part.querySelector("[data-toggle-scheme]").addEventListener("click", () => {
            setOpen(part, part.querySelector(".scheme").hidden);
            save(); refresh();
        });

        if (state.open[id]) setOpen(part, true);
    });

    root.querySelector("[data-show-all]").addEventListener("click", () => {
        parts.forEach(p => setOpen(p, true)); save(); refresh();
    });
    root.querySelector("[data-reset]").addEventListener("click", () => {
        if (!confirm("Clear your answers and marks for this question?")) return;
        localStorage.removeItem(key);
        location.reload();
    });

    refresh();
})();
