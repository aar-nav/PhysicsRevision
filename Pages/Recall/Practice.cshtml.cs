using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhysicsRevision.Data;
using PhysicsRevision.Services;

namespace PhysicsRevision.Pages.Recall;

public class PracticeModel(AppDbContext db) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Topic { get; set; }
    [BindProperty(SupportsGet = true)] public string? Set { get; set; }
    [BindProperty(SupportsGet = true)] public string? Mode { get; set; }
    /// <summary>"false" leaves out Physics-only content.</summary>
    [BindProperty(SupportsGet = true)] public string? P2 { get; set; }

    public RecallFilter.Result Data { get; private set; } = null!;
    public string ItemsJson { get; private set; } = "[]";
    public bool IsQuiz => Mode == "quiz";
    public string SetName => (Set ?? "both") switch
    {
        "equations" => "Equations",
        "recall" => "Equations to recall",
        "definitions" => "Definitions",
        _ => "Equations & definitions",
    };

    public async Task<IActionResult> OnGetAsync()
    {
        var r = await RecallFilter.LoadAsync(db, Topic, Set, includePhysicsOnly: P2 != "false");
        if (r is null) return NotFound();
        Data = r;

        var items = new List<object>();
        items.AddRange(r.Equations.Select(e => new
        {
            id = $"e{e.Id}", kind = "eq", topic = e.Topic.Number, name = e.Name, word = e.WordEquation, sym = e.SymbolEquation,
            recall = e.MustRecall, p = e.PhysicsOnly, spec = e.SpecRef,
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
