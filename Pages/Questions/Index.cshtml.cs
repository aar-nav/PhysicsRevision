using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;

namespace PhysicsRevision.Pages.Questions;

/// <summary>Topic list. Difficulty/paper filtering happens in the browser (filters.js) from the URL hash.</summary>
public class IndexModel(AppDbContext db) : PageModel
{
    public record QInfo(int Id, int Paper, Difficulty Difficulty, int Marks);
    public record TopicRow(int Number, string Name, string Slug, string Summary, List<QInfo> Questions);

    public List<TopicRow> Topics { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Topics = await db.Topics.OrderBy(t => t.Number)
            .Select(t => new TopicRow(t.Number, t.Name, t.Slug, t.Summary,
                t.Questions.Select(q => new QInfo(q.Id, q.Paper, q.Difficulty, q.Parts.Sum(p => p.Marks))).ToList()))
            .ToListAsync();
    }
}
