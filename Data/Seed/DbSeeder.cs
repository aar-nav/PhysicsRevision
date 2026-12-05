using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PhysicsRevision.Data.Seed.Questions;

namespace PhysicsRevision.Data.Seed;

/// <summary>Populates the SQLite database with the topics, equations, definitions, questions and images.</summary>
public static partial class DbSeeder
{
    /// <summary>Bump this whenever seed content changes: the content tables are wiped and reseeded on next start.</summary>
    public const string SeedVersion = "2026-12-04.2";

    /// <summary>
    /// Every static class in the Questions namespace named "Topic{n}..." with a static All() method supplies questions
    /// for topic n (e.g. Topic1Questions, Topic1QuestionsMore1). Classes are read in name order.
    /// </summary>
    private static Dictionary<int, List<Func<IEnumerable<Question>>>> DiscoverQuestionBank()
        => typeof(DbSeeder).Assembly.GetTypes()
            .Where(t => t.IsClass && t.IsAbstract && t.IsSealed && t.Namespace == typeof(Topic1Questions).Namespace)
            .Select(t => (Type: t, Match: TopicClassRegex().Match(t.Name)))
            .Where(x => x.Match.Success)
            .OrderBy(x => x.Type.Name, StringComparer.Ordinal)
            .GroupBy(x => int.Parse(x.Match.Groups[1].Value))
            .ToDictionary(g => g.Key, g => g
                .Select(x => x.Type.GetMethod("All", BindingFlags.Public | BindingFlags.Static)
                    ?? throw new InvalidOperationException($"{x.Type.Name} has no static All() method"))
                .Select(m => (Func<IEnumerable<Question>>)(() => (IEnumerable<Question>)m.Invoke(null, null)!))
                .ToList());

    [GeneratedRegex(@"^Topic(\d+)Questions")]
    private static partial Regex TopicClassRegex();

    public static async Task SeedAsync(AppDbContext db, ILogger logger)
    {
        var meta = await db.Meta.FindAsync("SeedVersion");
        if (meta?.Value == SeedVersion) return;

        logger.LogInformation("Seeding database (content version {Version})", SeedVersion);
        await using var tx = await db.Database.BeginTransactionAsync();

        // Wipe content (children cascade from topics/questions).
        await db.MarkPoints.ExecuteDeleteAsync();
        await db.QuestionParts.ExecuteDeleteAsync();
        await db.Questions.ExecuteDeleteAsync();
        await db.Equations.ExecuteDeleteAsync();
        await db.Definitions.ExecuteDeleteAsync();
        await db.Topics.ExecuteDeleteAsync();
        await db.Images.ExecuteDeleteAsync();

        var images = LoadImages().ToDictionary(i => i.Key);
        var bank = DiscoverQuestionBank();
        db.Images.AddRange(images.Values);

        foreach (var topic in TopicData.All())
        {
            var questions = bank.TryGetValue(topic.Number, out var sources)
                ? sources.SelectMany(f => f()).ToList()
                : [];
            var dupes = questions.GroupBy(q => q.Title).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            if (dupes.Count > 0)
                logger.LogWarning("Topic {Topic} has duplicate question titles: {Titles}", topic.Number, string.Join("; ", dupes));

            var order = 0;
            // Easiest first; within a level keep the order the questions were written in (OrderBy is stable).
            foreach (var q in questions.OrderBy(q => q.Difficulty))
            {
                if (!Enum.IsDefined(q.Difficulty))
                    throw new InvalidOperationException($"Question '{q.Title}' (topic {topic.Number}) has no difficulty – add .Lv(...).");
                q.SortOrder = order++;
                q.Image = Resolve(images, q.ImageKey, $"{topic.Name} / {q.Title}");
                foreach (var p in q.Parts)
                    p.Image = Resolve(images, p.ImageKey, $"{topic.Name} / {q.Title} {p.Label}");
                topic.Questions.Add(q);
            }
            db.Topics.Add(topic);
        }

        if (meta is null) db.Meta.Add(new AppMeta { Key = "SeedVersion", Value = SeedVersion });
        else meta.Value = SeedVersion;

        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    private static QuestionImage? Resolve(Dictionary<string, QuestionImage> images, string? key, string where)
    {
        if (key is null) return null;
        return images.TryGetValue(key, out var img)
            ? img
            : throw new InvalidOperationException($"Seed image '{key}' not found (used by {where}).");
    }

    /// <summary>SVG diagrams are embedded resources named "img:&lt;file name without extension&gt;". Alt text comes from the SVG &lt;title&gt;.</summary>
    private static IEnumerable<QuestionImage> LoadImages()
    {
        var asm = Assembly.GetExecutingAssembly();
        foreach (var name in asm.GetManifestResourceNames().Where(n => n.StartsWith("img:")))
        {
            using var s = asm.GetManifestResourceStream(name)!;
            using var ms = new MemoryStream();
            s.CopyTo(ms);
            var bytes = ms.ToArray();
            var title = TitleRegex().Match(Encoding.UTF8.GetString(bytes));
            yield return new QuestionImage
            {
                Key = name[4..],
                ContentType = "image/svg+xml",
                Data = bytes,
                AltText = title.Success ? title.Groups[1].Value.Trim() : "Diagram",
            };
        }
    }

    [GeneratedRegex("<title>(.*?)</title>", RegexOptions.Singleline)]
    private static partial Regex TitleRegex();
}
