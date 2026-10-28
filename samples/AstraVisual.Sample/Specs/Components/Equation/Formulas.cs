using System.Text.RegularExpressions;

namespace AstraVisual.Sample;

/// <summary>
/// Reads the formulas an equation is written with, such as CH4, (NH4)2SO4, SO4^2- or H2O(l): checks their shape,
/// splits them into the parts a view draws and counts the atoms of each element in them for the tally.
/// </summary>
public static partial class Formulas
{
    /// <summary>The most characters a formula may have.</summary>
    public const int MaxLength = 20;

    [GeneratedRegex(@"^(?:e|(?:[A-Z][a-z]?\d*|\((?:[A-Z][a-z]?\d*)+\)\d+)+)(?:\^\d?[+-])?(?:\((?:s|l|g|aq)\))?$")]
    private static partial Regex Shape();

    [GeneratedRegex(@"\((s|l|g|aq)\)$")]
    private static partial Regex StateAtEnd();

    /// <summary>
    /// Whether <paramref name="formula"/> is written the way a formula is: element symbols with optional counts,
    /// bracket groups with a count after them, an optional charge after a caret, an optional state at the end, or
    /// e^- for an electron, in at most <see cref="MaxLength"/> characters.
    /// </summary>
    public static bool IsWellFormed(string formula)
    {
        return formula.Length <= MaxLength && Shape().IsMatch(formula);
    }

    /// <summary>The runs of <paramref name="formula"/> in order, each with how it is drawn.</summary>
    public static IReadOnlyList<FormulaPart> Parts(string formula)
    {
        var (body, charge, state) = Split(formula);
        var parts = new List<FormulaPart>();
        var start = 0;

        for (var i = 1; i <= body.Length; i++)
        {
            if (i < body.Length && char.IsAsciiDigit(body[i]) == char.IsAsciiDigit(body[start]))
                continue;

            parts.Add(new FormulaPart(char.IsAsciiDigit(body[start]) ? FormulaPartKind.Subscript : FormulaPartKind.Text, body[start..i]));
            start = i;
        }

        if (charge is not null)
            parts.Add(new FormulaPart(FormulaPartKind.Charge, charge));

        if (state is not null)
            parts.Add(new FormulaPart(FormulaPartKind.State, state));

        return parts;
    }

    /// <summary>
    /// How many atoms of each element one unit of <paramref name="formula"/> holds, in the order the elements first
    /// appear. An electron holds none.
    /// </summary>
    public static IReadOnlyList<(string Symbol, int Count)> Atoms(string formula)
    {
        var (body, _, _) = Split(formula);

        return Counted(body);
    }

    /// <summary>
    /// Adds counts of the same element together, keeping the order in which the elements first appear.
    /// </summary>
    public static IReadOnlyList<(string Symbol, int Count)> Merged(IEnumerable<(string Symbol, int Count)> counts)
    {
        return [.. counts.GroupBy(count => count.Symbol).Select(group => (group.Key, group.Sum(count => count.Count)))];
    }

    // The formula without its charge and state, then the charge and the state when it has them.
    private static (string Body, string? Charge, string? State) Split(string formula)
    {
        var state = StateAtEnd().Match(formula);
        var rest = state.Success ? formula[..state.Index] : formula;
        var caret = rest.IndexOf('^');

        return (caret < 0 ? rest : rest[..caret], caret < 0 ? null : rest[(caret + 1)..], state.Success ? state.Groups[1].Value : null);
    }

    private static IReadOnlyList<(string Symbol, int Count)> Counted(ReadOnlySpan<char> body)
    {
        var found = new List<(string Symbol, int Count)>();
        var i = 0;

        while (i < body.Length)
        {
            if (body[i] == '(')
            {
                var close = Closing(body, i);
                var inner = Counted(body[(i + 1)..close]);

                i = close + 1;

                var times = Number(body, ref i);

                found.AddRange(inner.Select(atom => (atom.Symbol, atom.Count * times)));
                continue;
            }

            if (char.IsAsciiLetterUpper(body[i]))
            {
                var start = i++;

                if (i < body.Length && char.IsAsciiLetterLower(body[i]))
                    i++;

                var symbol = body[start..i].ToString();

                found.Add((symbol, Number(body, ref i)));
                continue;
            }

            i++;
        }

        return Merged(found);
    }

    // Where the bracket opened at open closes, or the end when it never does.
    private static int Closing(ReadOnlySpan<char> body, int open)
    {
        var depth = 0;

        for (var i = open; i < body.Length; i++)
        {
            depth += body[i] == '(' ? 1 : body[i] == ')' ? -1 : 0;

            if (depth == 0)
                return i;
        }

        return body.Length;
    }

    // The number written at i, moving i past it, or 1 when there is none.
    private static int Number(ReadOnlySpan<char> body, ref int i)
    {
        var start = i;

        while (i < body.Length && char.IsAsciiDigit(body[i]))
            i++;

        return i > start && int.TryParse(body[start..i], out var number) ? number : 1;
    }
}
