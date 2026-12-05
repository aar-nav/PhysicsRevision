using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;

namespace PhysicsRevision.Pages.Recall;

public class IndexModel(AppDbContext db) : PageModel
{
    public record TopicRow(int Number, string Name, string Slug, int Equations, int Recall, int Definitions);

    public List<TopicRow> Topics { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Topics = await db.Topics.OrderBy(t => t.Number)
            .Select(t => new TopicRow(t.Number, t.Name, t.Slug,
                t.Equations.Count, t.Equations.Count(e => e.MustRecall), t.Definitions.Count))
            .ToListAsync();
    }
}
