using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Components;

namespace AstraVisual.Common;

/// <summary>
/// Writes an SVG text element as markup, because Razor keeps the text tag for itself and refuses one with attributes.
/// Markup carries no scoped style attribute, so a view styles these through a <c>::deep</c> rule.
/// </summary>
public static class SvgText
{
    /// <summary>
    /// A text element at <paramref name="x"/>, <paramref name="y"/> saying <paramref name="text"/>, with an optional
    /// class, inline style and transform.
    /// </summary>
    public static MarkupString At(double x, double y, string text, string? cls = null, string? style = null, string? transform = null)
    {
        var attributes = string.Create(CultureInfo.InvariantCulture, $"x=\"{x:0.##}\" y=\"{y:0.##}\"")
            + (cls is null ? "" : $" class=\"{WebUtility.HtmlEncode(cls)}\"")
            + (style is null ? "" : $" style=\"{WebUtility.HtmlEncode(style)}\"")
            + (transform is null ? "" : $" transform=\"{WebUtility.HtmlEncode(transform)}\"");

        return new MarkupString($"<text {attributes}>{WebUtility.HtmlEncode(text)}</text>");
    }
}
