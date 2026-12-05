// Lightweight vector whiteboard for showing working. No dependencies.
// Strokes are kept in a fixed logical space (1000 units wide) so drawings rescale with the screen.
// Nothing is saved: the drawing lasts only while the page is open.
(() => {
    "use strict";
    const W = 1000;                 // logical width
    const DEFAULT_H = 380, ADD_H = 260, MAX_H = 3000;
    const COLOURS = ["--text", "--accent"]; // pen colours resolved from the page theme
    const ERASE_R = 14;

    const icon = d => `<svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${d}</svg>`;
    const ICONS = {
        pen: icon('<path d="M4 20l4-1 11-11-3-3L5 16l-1 4z"/><path d="M14 6l3 3"/>'),
        eraser: icon('<path d="M7 20h12"/><path d="M5 14l8-8 6 6-6 6H9z"/>'),
        undo: icon('<path d="M9 14L4 9l5-5"/><path d="M4 9h11a5 5 0 010 10h-3"/>'),
        redo: icon('<path d="M15 14l5-5-5-5"/><path d="M20 9H9a5 5 0 000 10h3"/>'),
        clear: icon('<path d="M4 7h16M9 7V4h6v3M6 7l1 13h10l1-13"/>'),
        more: icon('<path d="M12 5v14M5 12h14"/>'),
    };

    class Whiteboard {
        /** @param {HTMLElement} host  @param {{h:number}|null} data  @param {()=>void} onChange */
        constructor(host, data, onChange) {
            this.host = host;
            this.onChange = onChange;
            this.h = Math.min(Math.max(data?.h || DEFAULT_H, 200), MAX_H);
            this.strokes = [];
            this.undoStack = []; this.redoStack = [];
            this.tool = "pen"; this.colour = 0;
            this.render();
        }

        render() {
            this.host.innerHTML = `
                <div class="wb-tools" role="toolbar" aria-label="Whiteboard tools">
                    <button type="button" class="wb-btn on" data-tool="pen" data-colour="0" title="Pen">${ICONS.pen}<span class="wb-swatch" style="background:var(--text)"></span></button>
                    <button type="button" class="wb-btn" data-tool="pen" data-colour="1" title="Blue pen">${ICONS.pen}<span class="wb-swatch" style="background:var(--accent)"></span></button>
                    <button type="button" class="wb-btn" data-tool="eraser" title="Eraser (removes whole strokes)">${ICONS.eraser}</button>
                    <span class="wb-sep"></span>
                    <button type="button" class="wb-btn" data-act="undo" title="Undo">${ICONS.undo}</button>
                    <button type="button" class="wb-btn" data-act="redo" title="Redo">${ICONS.redo}</button>
                    <button type="button" class="wb-btn" data-act="clear" title="Clear the board">${ICONS.clear}</button>
                    <button type="button" class="wb-btn wb-more" data-act="more" title="Add more space">${ICONS.more}<span>More space</span></button>
                </div>
                <canvas class="wb-canvas" aria-label="Whiteboard for your working. Draw with a mouse, finger or stylus."></canvas>`;
            this.canvas = this.host.querySelector("canvas");
            this.ctx = this.canvas.getContext("2d");

            this.host.querySelectorAll("[data-tool]").forEach(b => b.addEventListener("click", () => {
                this.tool = b.dataset.tool;
                if (b.dataset.colour) this.colour = +b.dataset.colour;
                this.host.querySelectorAll("[data-tool]").forEach(x => x.classList.toggle("on", x === b));
                this.canvas.classList.toggle("erasing", this.tool === "eraser");
            }));
            this.host.querySelectorAll("[data-act]").forEach(b => b.addEventListener("click", () => this[b.dataset.act]()));

            this.bindPointer();
            this.resizeObserver = new ResizeObserver(() => this.resize());
            this.resizeObserver.observe(this.canvas);
            matchMedia("(prefers-color-scheme: dark)").addEventListener("change", () => this.redraw());
            this.resize();
            this.updateButtons();
        }

        // ---- geometry ----
        get scale() { return this.canvas.clientWidth / W; }
        resize() {
            const cssW = this.canvas.clientWidth;
            if (!cssW) return;
            const cssH = this.h * cssW / W;
            this.canvas.style.height = cssH + "px";
            const dpr = window.devicePixelRatio || 1;
            this.canvas.width = Math.round(cssW * dpr);
            this.canvas.height = Math.round(cssH * dpr);
            this.ctx.setTransform(cssW * dpr / W, 0, 0, cssW * dpr / W, 0, 0);
            this.redraw();
        }
        toLogical(e) {
            const r = this.canvas.getBoundingClientRect();
            return [(e.clientX - r.left) / this.scale, (e.clientY - r.top) / this.scale];
        }

        // ---- drawing ----
        colourOf(i) { return getComputedStyle(document.documentElement).getPropertyValue(COLOURS[i] || COLOURS[0]).trim() || "#000"; }
        drawStroke(s) {
            const { c, w, pts } = s, ctx = this.ctx;
            ctx.strokeStyle = this.colourOf(c); ctx.fillStyle = ctx.strokeStyle;
            ctx.lineWidth = w; ctx.lineCap = "round"; ctx.lineJoin = "round";
            if (pts.length === 2) { ctx.beginPath(); ctx.arc(pts[0], pts[1], w / 2, 0, Math.PI * 2); ctx.fill(); return; }
            ctx.beginPath(); ctx.moveTo(pts[0], pts[1]);
            // Smooth with quadratic curves through midpoints.
            for (let i = 2; i < pts.length - 2; i += 2) {
                const mx = (pts[i] + pts[i + 2]) / 2, my = (pts[i + 1] + pts[i + 3]) / 2;
                ctx.quadraticCurveTo(pts[i], pts[i + 1], mx, my);
            }
            ctx.lineTo(pts[pts.length - 2], pts[pts.length - 1]);
            ctx.stroke();
        }
        redraw() {
            this.ctx.save(); this.ctx.setTransform(1, 0, 0, 1, 0, 0);
            this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
            this.ctx.restore();
            for (const s of this.strokes) this.drawStroke(s);
            if (this.current) this.drawStroke(this.current);
        }

        bindPointer() {
            const c = this.canvas;
            c.addEventListener("pointerdown", e => {
                if (e.button !== 0) return;
                e.preventDefault();
                c.setPointerCapture(e.pointerId);
                const [x, y] = this.toLogical(e);
                if (this.tool === "eraser") {
                    this.erasing = { before: this.strokes.slice(), removed: false };
                    this.eraseAt(x, y);
                } else {
                    const w = e.pointerType === "pen" && e.pressure > 0 ? 1.6 + 3.2 * e.pressure : 3;
                    this.current = { c: this.colour, w: Math.round(w * 10) / 10, pts: [Math.round(x), Math.round(y)] };
                    this.redraw();
                }
            });
            c.addEventListener("pointermove", e => {
                if (!this.current && !this.erasing) return;
                const events = e.getCoalescedEvents ? e.getCoalescedEvents() : [e];
                for (const ev of events.length ? events : [e]) {
                    const [x, y] = this.toLogical(ev);
                    if (this.erasing) { this.eraseAt(x, y); continue; }
                    const p = this.current.pts, lx = p[p.length - 2], ly = p[p.length - 1];
                    if (Math.hypot(x - lx, y - ly) >= 1.5) p.push(Math.round(x), Math.round(y));
                }
                if (this.current) this.redraw();
            });
            const end = () => {
                if (this.current) {
                    this.commit(this.strokes.concat([this.current]));
                    this.current = null;
                } else if (this.erasing) {
                    if (this.erasing.removed) { this.undoStack.push(this.erasing.before); this.redoStack = []; this.changed(); }
                    this.erasing = null;
                }
            };
            c.addEventListener("pointerup", end);
            c.addEventListener("pointercancel", end);
        }

        eraseAt(x, y) {
            const keep = this.strokes.filter(s => !hits(s, x, y, ERASE_R + s.w / 2));
            if (keep.length !== this.strokes.length) { this.strokes = keep; this.erasing.removed = true; this.redraw(); }
        }

        // ---- history ----
        commit(next) {
            this.undoStack.push(this.strokes);
            this.redoStack = [];
            this.strokes = next;
            this.redraw(); this.changed();
        }
        undo() { if (!this.undoStack.length) return; this.redoStack.push(this.strokes); this.strokes = this.undoStack.pop(); this.redraw(); this.changed(); }
        redo() { if (!this.redoStack.length) return; this.undoStack.push(this.strokes); this.strokes = this.redoStack.pop(); this.redraw(); this.changed(); }
        clear() {
            if (!this.strokes.length || !confirm("Clear the whiteboard?")) return;
            this.commit([]);
        }
        more() { this.h = Math.min(this.h + ADD_H, MAX_H); this.resize(); this.changed(); }

        updateButtons() {
            const q = s => this.host.querySelector(`[data-act="${s}"]`);
            q("undo").disabled = !this.undoStack.length;
            q("redo").disabled = !this.redoStack.length;
            q("clear").disabled = !this.strokes.length;
            q("more").disabled = this.h >= MAX_H;
        }
        changed() { this.updateButtons(); this.onChange?.(); }
        get isEmpty() { return !this.strokes.length; }
    }

    // ---- helpers ----
    function hits(s, x, y, r) {
        const p = s.pts;
        if (p.length === 2) return Math.hypot(p[0] - x, p[1] - y) <= r;
        for (let i = 0; i < p.length - 2; i += 2) if (segDist(x, y, p[i], p[i + 1], p[i + 2], p[i + 3]) <= r) return true;
        return false;
    }
    function segDist(px, py, ax, ay, bx, by) {
        const dx = bx - ax, dy = by - ay, len = dx * dx + dy * dy;
        const t = len ? Math.max(0, Math.min(1, ((px - ax) * dx + (py - ay) * dy) / len)) : 0;
        return Math.hypot(px - (ax + t * dx), py - (ay + t * dy));
    }
    window.Whiteboard = Whiteboard;
})();
