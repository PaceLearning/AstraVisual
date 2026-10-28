namespace AstraVisual.Sample;

/// <summary>
/// Writes a few characters on some parts of a component while its state plays, beside the part's own text, such as the
/// value a call returned on its node of a call tree. A view gathers every badge on it, the later one winning on a part
/// badged twice.
/// </summary>
/// <param name="Badges">The badges, each the part it is on, counting from 1, and its text.</param>
/// <param name="Colour">The colour of every badge here, or null for the accent.</param>
public sealed record Badged(IReadOnlyList<PartBadge> Badges, Palette? Colour) : Effect;
