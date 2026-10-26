namespace AstraVisual;

/// <summary>
/// Something that happens during a step, such as a highlight or a popup. Each type of action is a record deriving from
/// this one, named in JSON by <c>"do"</c>.
/// </summary>
public abstract record StepActionSpec;
