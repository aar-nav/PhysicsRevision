using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;
using PhysicsRevision.Data.Seed;

namespace PhysicsRevision.Services;

/// <summary>
/// Renders trusted seed-content markup: blank lines become paragraphs and [[key words]] become highlighted marks.
/// Content comes only from the seed files in this project, so light inline HTML is passed through.
/// </summary>
public static partial class Rich
{
    /// <summary>Block content: wraps paragraphs in &lt;p&gt;.</summary>
    public static IHtmlContent Block(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return HtmlString.Empty;
        var sb = new StringBuilder();
        foreach (var para in ParaSplit().Split(text.Trim()))
        {
            var p = para.Trim();
            if (p.Length == 0) continue;
            var isBlock = p.StartsWith("<table", StringComparison.OrdinalIgnoreCase) || p.StartsWith("<ul", StringComparison.OrdinalIgnoreCase) || p.StartsWith("<ol", StringComparison.OrdinalIgnoreCase);
            sb.Append(isBlock ? Marks(p) : $"<p>{Marks(p).Replace("\n", "<br>")}</p>");
        }
        return new HtmlString(sb.ToString());
    }

    /// <summary>Inline content (no paragraph wrapping).</summary>
    public static IHtmlContent Inline(string? text) => new HtmlString(Marks(text ?? ""));

    /// <summary>Plain text with the [[ ]] markers removed – for use in JSON for client-side practice.</summary>
    public static string Plain(string? text) => KeyWord().Replace(text ?? "", "$1");

    /// <summary>Converts [[x]] to a highlighted key-word span.</summary>
    public static string Marks(string text) => KeyWord().Replace(text, "<mark class=\"kw\">$1</mark>");

    public static string ImageUrl(string key) => $"/img/{Uri.EscapeDataString(key)}?v={DbSeeder.SeedVersion}";

    [GeneratedRegex(@"\[\[(.+?)\]\]")]
    private static partial Regex KeyWord();

    [GeneratedRegex(@"\r?\n\s*\r?\n")]
    private static partial Regex ParaSplit();
}
