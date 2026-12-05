using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data;

namespace PhysicsRevision.Pages.Recall;

/// <summary>Shared query for the recall pages: topic + which content + whether to include Physics-only items.</summary>
public static class RecallFilter
{
    public record Result(Topic? Topic, List<Topic> Topics, List<Equation> Equations, List<Definition> Definitions);

    public static async Task<Result?> LoadAsync(AppDbContext db, string? topic, string? set, bool includePhysicsOnly)
    {
        var topics = await db.Topics.OrderBy(t => t.Number).ToListAsync();
        Topic? selected = null;
        if (!string.IsNullOrEmpty(topic) && topic != "all")
        {
            selected = topics.FirstOrDefault(t => t.Slug == topic);
            if (selected is null) return null;
        }

        set = set?.ToLowerInvariant() ?? "both";
        var wantEq = set is "both" or "equations" or "recall";
        var wantDef = set is "both" or "definitions";

        var eqs = new List<Equation>();
        if (wantEq)
        {
            var q = db.Equations.Include(e => e.Topic).AsQueryable();
            if (selected is not null) q = q.Where(e => e.TopicId == selected.Id);
            if (set == "recall") q = q.Where(e => e.MustRecall);
            if (!includePhysicsOnly) q = q.Where(e => !e.PhysicsOnly);
            eqs = await q.OrderBy(e => e.Topic.Number).ThenBy(e => e.SortOrder).ToListAsync();
        }

        var defs = new List<Definition>();
        if (wantDef)
        {
            var q = db.Definitions.Include(d => d.Topic).AsQueryable();
            if (selected is not null) q = q.Where(d => d.TopicId == selected.Id);
            if (!includePhysicsOnly) q = q.Where(d => !d.PhysicsOnly);
            defs = await q.OrderBy(d => d.Topic.Number).ThenBy(d => d.SortOrder).ToListAsync();
        }

        return new Result(selected, topics, eqs, defs);
    }
}
