namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a code box is for and what its fields mean.
/// </summary>
public sealed class CodeSpecDescriptor : SpecDescriptor<CodeSpec>
{
    /// <summary>Describes the code box and gives an example.</summary>
    public CodeSpecDescriptor()
    {
        Describe("A few lines of code in a box with line numbers, and the file's name or language above them. Default size 380 by 220; about 22 units per line. A state can pick lines out of it by number (the running line), tint lines by number in a colour (ring for a band at the left edge, fill for a background, faint for dimmed text; drawn under a pick, so the picked line still reads first, as for the lines where waiting calls are paused), or type it out.");
        Field(code => code.Code, "The code, with \\n between lines. At most 2000 characters.");
        Field(code => code.Language, "The language, such as python, shown above the code. At most 20 characters.");
        Field(code => code.Title, "The file's name, such as cache.py, shown above the code instead of the language. At most 40 characters.");
        Example(new CodeSpec { Id = "lookup", At = new Point(60, 560), Title = "cache.py", Language = "python", Code = "def get(key):\n    if key in cache:\n        return cache[key]\n    value = db.read(key)\n    cache[key] = value\n    return value" });
    }
}
