using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;
using PhysicsRevision.Services;

namespace PhysicsRevision.Pages.Questions;

public class TopicModel(AppDbContext db) : PageModel
{
    public record QuestionRow(int Id, string Title, int Paper, Difficulty Difficulty, int Marks);

    [BindProperty(SupportsGet = true)] public string Slug { get; set; } = "";
    /// <summary>Optional filter: 1 or 2.</summary>
    [BindProperty(SupportsGet = true)] public int? Paper { get; set; }
    /// <summary>Optional filter: 1 (easy) – 4 (very hard).</summary>
    [BindProperty(SupportsGet = true)] public int? Level { get; set; }

    public Topic Topic { get; private set; } = null!;
    public List<QuestionRow> Questions { get; private set; } = [];
    /// <summary>Count of questions per difficulty (for the current paper filter).</summary>
    public Dictionary<Difficulty, int> LevelCounts { get; private set; } = [];
    public int AllCount { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var topic = await db.Topics.FirstOrDefaultAsync(t => t.Slug == Slug);
        if (topic is null) return NotFound();
        Topic = topic;
        if (Paper is not (1 or 2)) Paper = null;
        var level = Levels.Parse(Level);
        if (level is null) Level = null;

        var all = await db.Questions.Where(x => x.TopicId == topic.Id)
            .Where(x => Paper == null || x.Paper == Paper)
            .OrderBy(x => x.SortOrder)
            .Select(x => new QuestionRow(x.Id, x.Title, x.Paper, x.Difficulty, x.Parts.Sum(p => p.Marks)))
            .ToListAsync();

        LevelCounts = all.GroupBy(q => q.Difficulty).ToDictionary(g => g.Key, g => g.Count());
        AllCount = all.Count;
        Questions = level is null ? all : all.Where(q => q.Difficulty == level).ToList();
        return Page();
    }
}
