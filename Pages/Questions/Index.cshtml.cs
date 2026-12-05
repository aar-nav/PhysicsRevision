using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;
using PhysicsRevision.Services;

namespace PhysicsRevision.Pages.Questions;

public class IndexModel(AppDbContext db) : PageModel
{
    public record QInfo(int Id, int Paper, Difficulty Difficulty, int Marks);
    public record TopicRow(int Number, string Name, string Slug, string Summary, List<QInfo> Questions);

    [BindProperty(SupportsGet = true)] public int? Level { get; set; }
    [BindProperty(SupportsGet = true)] public int? Paper { get; set; }

    public List<TopicRow> Topics { get; private set; } = [];
    public Dictionary<Difficulty, int> LevelCounts { get; private set; } = [];
    public int AllCount { get; private set; }

    /// <summary>Questions in a topic that match the current filters.</summary>
    public IEnumerable<QInfo> Matching(TopicRow t)
        => t.Questions.Where(q => (Level == null || (int)q.Difficulty == Level) && (Paper == null || q.Paper == Paper));

    public async Task OnGetAsync()
    {
        if (Levels.Parse(Level) is null) Level = null;
        if (Paper is not (1 or 2)) Paper = null;

        Topics = await db.Topics.OrderBy(t => t.Number)
            .Select(t => new TopicRow(t.Number, t.Name, t.Slug, t.Summary,
                t.Questions.Select(q => new QInfo(q.Id, q.Paper, q.Difficulty, q.Parts.Sum(p => p.Marks))).ToList()))
            .ToListAsync();

        var paperFiltered = Topics.SelectMany(t => t.Questions).Where(q => Paper == null || q.Paper == Paper).ToList();
        LevelCounts = paperFiltered.GroupBy(q => q.Difficulty).ToDictionary(g => g.Key, g => g.Count());
        AllCount = paperFiltered.Count;
    }
}
