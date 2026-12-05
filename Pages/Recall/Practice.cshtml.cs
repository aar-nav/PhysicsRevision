using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhysicsRevision.Data;
using PhysicsRevision.Services;

namespace PhysicsRevision.Pages.Recall;

/// <summary>
/// One page per topic (or "all") containing every equation and definition for it.
/// Mode (cards/quiz), content set and the Paper 2 option are read from the URL hash by recall.js,
/// so the page works as a static file on GitHub Pages.
/// </summary>
public class PracticeModel(AppDbContext db) : PageModel
{
    [BindProperty(SupportsGet = true)] public string Topic { get; set; } = "all";

    public RecallFilter.Result Data { get; private set; } = null!;
    public string ItemsJson { get; private set; } = "[]";

    public async Task<IActionResult> OnGetAsync()
    {
        var r = await RecallFilter.LoadAsync(db, Topic, "both", includePhysicsOnly: true);
        if (r is null) return NotFound();
        Data = r;

        var items = new List<object>();
        items.AddRange(r.Equations.Select(e => new
        {
            id = $"e{e.Id}", kind = "eq", topic = e.Topic.Number, name = e.Name, word = e.WordEquation, sym = e.SymbolEquation,
            p = e.PhysicsOnly, spec = e.SpecRef,
            vars = e.Variables.Select(v => new { s = v.Symbol, q = v.Quantity, u = v.Unit }),
        }));
        items.AddRange(r.Definitions.Select(d => new
        {
            id = $"d{d.Id}", kind = "def", topic = d.Topic.Number, term = d.Term, html = Rich.Marks(d.Text), plain = Rich.Plain(d.Text),
            p = d.PhysicsOnly, spec = d.SpecRef,
        }));
        // Escape '<' so the JSON is safe inside a <script> block.
        ItemsJson = JsonSerializer.Serialize(items).Replace("<", "\\u003c");
        return Page();
    }
}
