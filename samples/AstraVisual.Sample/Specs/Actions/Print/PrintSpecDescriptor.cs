namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a print is for and what its fields mean.
/// </summary>
public sealed class PrintSpecDescriptor : SpecDescriptor<PrintSpec>
{
    /// <summary>Describes the print and gives an example.</summary>
    public PrintSpecDescriptor()
    {
        Describe("Shows what a program has printed so far under a window's words while the state plays, without a prompt before the lines, with a blinking cursor after the last. Lines the state before already showed appear at once and the rest are typed out one after another; when they overflow, the earliest scroll out at the top. Give every line printed so far, since a state that gives none shows the window's words alone. Only a window, meant for a terminal.");
        Field(print => print.Component, "The id of the window, usually a terminal.");
        Field(print => print.Lines, "Every line printed so far, in order. At most 12, each at most 80 characters; an empty line is \"\".");
        Example(new PrintSpec { Component = "out", Lines = ["5"] });
    }
}
