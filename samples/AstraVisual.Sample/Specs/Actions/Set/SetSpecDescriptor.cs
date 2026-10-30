using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a set is for and what its fields mean.
/// </summary>
public sealed class SetSpecDescriptor : SpecDescriptor<SetSpec>
{
    /// <summary>Describes the set and gives an example.</summary>
    public SetSpecDescriptor()
    {
        Describe("Gives variables, cells or nodes new values while the state plays, for an assignment, a swap, a shift or an overwrite: the value swaps at once and its cell flashes. Give every value the state wants shown, since a state that gives none shows the spec's values again; a name the component doesn't have is ignored without a warning. Only a vars, an array, a chain or a tree.");
        Field(set => set.Component, "The id of the vars, array, chain or tree whose values change.");
        Field(set => set.Values, "The new values, each { \"name\": ..., \"value\": ... }: for a vars the name is the variable's name; for an array or a chain it is the index shown under the cell, counting from 0, such as \"4\"; for a tree it is the node's position in level order counting from 1. A value of \"\" shows the piece's empty look. At most 16, each value at most 24 characters.");
        Example(new SetSpec { Component = "state", Values = [new NamedValue { Name = "lo", Value = "5" }, new NamedValue { Name = "hi", Value = "9" }, new NamedValue { Name = "mid", Value = "4" }] });
    }
}
