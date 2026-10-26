namespace AstraVisual;

/// <summary>
/// Something wrong in what the AI or a person wrote, at the path where it is wrong, such as <c>components[3].type</c>.
/// </summary>
/// <param name="Path">Where the problem is, written the way the JSON is nested.</param>
/// <param name="Message">What is wrong, written so that whoever wrote it knows how to fix it.</param>
public sealed record Problem(string Path, string Message);
