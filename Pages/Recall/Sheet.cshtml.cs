using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhysicsRevision.Data;

namespace PhysicsRevision.Pages.Recall;

public class SheetModel(AppDbContext db) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Topic { get; set; }

    public RecallFilter.Result Data { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync()
    {
        var r = await RecallFilter.LoadAsync(db, Topic, "both", includePhysicsOnly: true);
        if (r is null) return NotFound();
        Data = r;
        return Page();
    }
}
