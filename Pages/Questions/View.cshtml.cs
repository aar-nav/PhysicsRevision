using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;

namespace PhysicsRevision.Pages.Questions;

public class ViewModel(AppDbContext db) : PageModel
{
    public record ImageRef(string Key, string Alt);

    [BindProperty(SupportsGet = true)] public int Id { get; set; }
    /// <summary>Filters carried over from the question list so Previous/Next stay within them.</summary>
    [BindProperty(SupportsGet = true)] public int? Level { get; set; }
    [BindProperty(SupportsGet = true)] public int? Paper { get; set; }

    public Question Question { get; private set; } = null!;
    public int Number { get; private set; }
    public int Count { get; private set; }
    public int? PrevId { get; private set; }
    public int? NextId { get; private set; }
    public Dictionary<int, ImageRef> Images { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        var q = await db.Questions
            .Include(x => x.Topic)
            .Include(x => x.Parts.OrderBy(p => p.SortOrder))
                .ThenInclude(p => p.MarkPoints.OrderBy(m => m.SortOrder))
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == Id);
        if (q is null) return NotFound();
        Question = q;

        // Image metadata only (the bytes are served separately from /img/{key} so the browser can cache them).
        var imageIds = q.Parts.Select(p => p.ImageId).Append(q.ImageId).OfType<int>().Distinct().ToList();
        Images = await db.Images.Where(i => imageIds.Contains(i.Id))
            .ToDictionaryAsync(i => i.Id, i => new ImageRef(i.Key, i.AltText));

        var level = Services.Levels.Parse(Level);
        if (level is null) Level = null;
        if (Paper is not (1 or 2)) Paper = null;
        var siblings = await db.Questions.Where(x => x.TopicId == q.TopicId)
            .Where(x => level == null || x.Difficulty == level)
            .Where(x => Paper == null || x.Paper == Paper)
            .OrderBy(x => x.SortOrder).Select(x => x.Id).ToListAsync();
        if (!siblings.Contains(q.Id))
        {
            // Opened outside the filter (e.g. a shared link): navigate the whole topic instead.
            Level = null; Paper = null;
            siblings = await db.Questions.Where(x => x.TopicId == q.TopicId).OrderBy(x => x.SortOrder).Select(x => x.Id).ToListAsync();
        }
        var idx = siblings.IndexOf(q.Id);
        Number = idx + 1;
        Count = siblings.Count;
        PrevId = idx > 0 ? siblings[idx - 1] : null;
        NextId = idx < siblings.Count - 1 ? siblings[idx + 1] : null;
        return Page();
    }
}
