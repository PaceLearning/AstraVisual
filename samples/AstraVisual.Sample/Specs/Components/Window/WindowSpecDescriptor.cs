namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a window is for and what its fields mean.
/// </summary>
public sealed class WindowSpecDescriptor : SpecDescriptor<WindowSpec>
{
    /// <summary>Describes the window and gives an example.</summary>
    public WindowSpecDescriptor()
    {
        Describe("A browser window, a phone or a terminal with some words on its screen, to show what a person sees. Default size 320 by 220; a phone looks best taller than wide, such as 200 by 360. A state can type the words out.");
        Field(window => window.Kind, "browser, phone or terminal; without one, a browser.");
        Field(window => window.Title, "What is in the title bar: a browser's address, a phone's app name, a terminal's name. At most 60 characters.");
        Field(window => window.Body, "The words on the screen, with \\n between lines; a terminal puts a prompt before each. At most 600 characters.");
        Example(new WindowSpec { Id = "shell", At = new Point(60, 800), Kind = WindowKind.Terminal, Title = "bash", Body = "redis-cli get user:42\n(nil)\nredis-cli set user:42 Ana\nOK" });
    }
}
