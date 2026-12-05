using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;

namespace PhysicsRevision.Pages;

public class IndexModel(AppDbContext db) : PageModel
{
    public record TopicSummary(int Number, string Name, string Slug, string Summary, int Equations, int Definitions, int Questions, int Marks);

    public List<TopicSummary> Topics { get; private set; } = [];
    public int EquationCount => Topics.Sum(t => t.Equations);
    public int DefinitionCount => Topics.Sum(t => t.Definitions);
    public int QuestionCount => Topics.Sum(t => t.Questions);
    public int MarkCount => Topics.Sum(t => t.Marks);
    public Dictionary<Difficulty, int> LevelCounts { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Topics = await db.Topics
            .OrderBy(t => t.Number)
            .Select(t => new TopicSummary(t.Number, t.Name, t.Slug, t.Summary,
                t.Equations.Count, t.Definitions.Count, t.Questions.Count,
                t.Questions.SelectMany(q => q.Parts).Sum(p => p.Marks)))
            .ToListAsync();
        LevelCounts = await db.Questions.GroupBy(q => q.Difficulty)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);
    }
}
