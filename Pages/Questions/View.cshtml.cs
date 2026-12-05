using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;

namespace PhysicsRevision.Pages.Questions;

public class ViewModel(AppDbContext db) : PageModel
{
    public record ImageRef(string Key, string Alt);

    [BindProperty(SupportsGet = true)] public int Id { get; set; }

    public Question Question { get; private set; } = null!;
    public int Number { get; private set; }
    public int Count { get; private set; }
    public int? PrevId { get; private set; }
    public int? NextId { get; private set; }
    public Dictionary<int, ImageRef> Images { get; private set; } = [];
    /// <summary>"id,level,paper;…" for every question in the topic, in order – filters.js uses it to keep Previous/Next within the filter.</summary>
    public string Siblings { get; private set; } = "";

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

        var all = await db.Questions.Where(x => x.TopicId == q.TopicId).OrderBy(x => x.SortOrder)
            .Select(x => new { x.Id, x.Difficulty, x.Paper }).ToListAsync();
        Siblings = string.Join(";", all.Select(x => $"{x.Id},{(int)x.Difficulty},{x.Paper}"));
        var siblings = all.Select(x => x.Id).ToList();
        var idx = siblings.IndexOf(q.Id);
        Number = idx + 1;
        Count = siblings.Count;
        PrevId = idx > 0 ? siblings[idx - 1] : null;
        NextId = idx < siblings.Count - 1 ? siblings[idx + 1] : null;
        return Page();
    }
}
