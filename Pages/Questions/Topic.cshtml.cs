using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;

namespace PhysicsRevision.Pages.Questions;

/// <summary>All questions for one topic. Difficulty/paper filtering happens in the browser (filters.js) from the URL hash.</summary>
public class TopicModel(AppDbContext db) : PageModel
{
    public record QuestionRow(int Id, string Title, int Paper, Difficulty Difficulty, int Marks);

    [BindProperty(SupportsGet = true)] public string Slug { get; set; } = "";

    public Topic Topic { get; private set; } = null!;
    public List<QuestionRow> Questions { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        var topic = await db.Topics.FirstOrDefaultAsync(t => t.Slug == Slug);
        if (topic is null) return NotFound();
        Topic = topic;
        Questions = await db.Questions.Where(x => x.TopicId == topic.Id)
            .OrderBy(x => x.SortOrder)
            .Select(x => new QuestionRow(x.Id, x.Title, x.Paper, x.Difficulty, x.Parts.Sum(p => p.Marks)))
            .ToListAsync();
        return Page();
    }
}
