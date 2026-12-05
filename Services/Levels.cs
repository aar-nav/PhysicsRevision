using Microsoft.AspNetCore.Html;
using PhysicsRevision.Data;

namespace PhysicsRevision.Services;

/// <summary>Display helpers for question difficulty.</summary>
public static class Levels
{
    public static readonly Difficulty[] All = [Difficulty.Easy, Difficulty.Medium, Difficulty.Hard, Difficulty.VeryHard];

    public static string Name(Difficulty d) => d switch
    {
        Difficulty.Easy => "Easy",
        Difficulty.Medium => "Medium",
        Difficulty.Hard => "Hard",
        Difficulty.VeryHard => "Very hard",
        _ => "—",
    };

    public static string Grades(Difficulty d) => d switch
    {
        Difficulty.Easy => "Grades 3–4",
        Difficulty.Medium => "Grades 5–6",
        Difficulty.Hard => "Grades 7–8",
        Difficulty.VeryHard => "Grade 9",
        _ => "",
    };

    /// <summary>Parses a ?level= query value (1–4); anything else means "all levels".</summary>
    public static Difficulty? Parse(int? level) => level is >= 1 and <= 4 ? (Difficulty)level.Value : null;

    /// <summary>A small badge with a filled-bars indicator, e.g. ▮▮▯▯ Medium.</summary>
    public static IHtmlContent Badge(Difficulty d)
    {
        var n = (int)d;
        var bars = string.Concat(Enumerable.Range(1, 4).Select(i => i <= n ? "<i class=\"on\"></i>" : "<i></i>"));
        return new HtmlString($"<span class=\"lvl lvl-{n}\" title=\"{Grades(d)}\"><span class=\"bars\" aria-hidden=\"true\">{bars}</span>{Name(d)}</span>");
    }
}
