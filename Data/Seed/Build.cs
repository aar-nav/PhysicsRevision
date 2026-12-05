namespace PhysicsRevision.Data.Seed;

/// <summary>
/// Compact helpers for authoring seed content.
/// Text conventions (rendered by <c>Rich.Render</c>):
///   [[word]]      – a key word/phrase that MUST appear to earn the mark (highlighted)
///   blank line    – new paragraph
///   &lt;sup&gt;, &lt;sub&gt;, &lt;em&gt;, &lt;strong&gt;, &lt;br&gt; – allowed inline HTML
/// </summary>
public static class Build
{
    /// <summary>A whole question.</summary>
    public static Question Q(int paper, string title, string intro, params QuestionPart[] parts)
    {
        var q = new Question { Paper = paper, Title = title, Intro = intro };
        for (var i = 0; i < parts.Length; i++) parts[i].SortOrder = i;
        q.Parts.AddRange(parts);
        return q;
    }

    /// <summary>A written (describe / explain / state) part.</summary>
    public static QuestionPart Part(string label, string prompt, int marks, params MarkPoint[] points)
        => Make(label, prompt, marks, PartKind.Written, points);

    /// <summary>A calculation part. <paramref name="unit"/> is printed after the answer line; pass null when the student must supply the unit.</summary>
    public static QuestionPart Calc(string label, string prompt, int marks, string? unit, params MarkPoint[] points)
    {
        var p = Make(label, prompt, marks, PartKind.Calculation, points);
        p.AnswerUnit = unit;
        return p;
    }

    /// <summary>A 1-mark multiple-choice part. <paramref name="options"/> are the four answers A–D in order.</summary>
    public static QuestionPart Mcq(string label, string prompt, string[] options, char correct, string reason)
    {
        if (options.Length != 4) throw new ArgumentException("MCQ needs four options", nameof(options));
        var letter = char.ToUpperInvariant(correct).ToString();
        var p = Make(label, prompt, 1, PartKind.MultipleChoice,
            [M($"[[{letter}]] – {options[letter[0] - 'A']}", reason)]);
        p.Options = [.. options];
        p.CorrectOption = letter;
        return p;
    }

    /// <summary>A mark point. Use [[...]] around required words. <paramref name="notes"/> = allow / ignore / reject guidance.</summary>
    public static MarkPoint M(string text, string? notes = null, int marks = 1)
        => new() { Text = text, Notes = notes, Marks = marks };

    // ---- difficulty: Q(...).Lv(Easy) ----
    public const Difficulty Easy = Difficulty.Easy;
    public const Difficulty Medium = Difficulty.Medium;
    public const Difficulty Hard = Difficulty.Hard;
    public const Difficulty VeryHard = Difficulty.VeryHard;
    public static Question Lv(this Question q, Difficulty d) { q.Difficulty = d; return q; }

    // ---- fluent extras ----
    public static QuestionPart Lead(this QuestionPart p, string lead) { p.SchemeLead = lead; return p; }
    public static QuestionPart Tip(this QuestionPart p, string guidance) { p.Guidance = guidance; return p; }
    public static QuestionPart Img(this QuestionPart p, string imageKey) { p.ImageKey = imageKey; return p; }
    public static Question Img(this Question q, string imageKey) { q.ImageKey = imageKey; return q; }

    private static QuestionPart Make(string label, string prompt, int marks, PartKind kind, MarkPoint[] points)
    {
        for (var i = 0; i < points.Length; i++) points[i].SortOrder = i;
        return new QuestionPart { Label = label, Prompt = prompt, Marks = marks, Kind = kind, MarkPoints = [.. points] };
    }
}
