using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Gives variables, cells or nodes new values while the state plays: an assignment, a swap, a shift, an overwrite. It
/// carries every value the state wants shown, and a name it leaves out keeps the spec's value.
/// </summary>
public sealed record SetSpec : StepActionSpec
{
    /// <summary>The id of the vars, array, chain or tree whose values change, such as state.</summary>
    public required string Component { get; init; }

    /// <summary>The new values, each by the name the component shows for it. At most 16, each value at most 24 characters.</summary>
    public required IReadOnlyList<NamedValue> Values { get; init; }

    /// <summary>The values by name, the last of a repeated name winning.</summary>
    public IReadOnlyDictionary<string, string> AsValues()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var value in Values)
            values[value.Name] = value.Value;

        return values;
    }
}
