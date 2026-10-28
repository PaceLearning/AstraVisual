namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a balance is for and what its fields mean.
/// </summary>
public sealed class BalanceSpecDescriptor : SpecDescriptor<BalanceSpec>
{
    /// <summary>Describes the balance and gives an example.</summary>
    public BalanceSpecDescriptor()
    {
        Describe("Sets the coefficients of an equation when the state starts: the changed numbers pop in and the tally recounts. The equation keeps them until another balance arrives, even after the state ends. Only an equation.");
        Field(balance => balance.Component, "The id of the equation to balance.");
        Field(balance => balance.Coefficients, "One number per term in order, reactants then products, 1 to 12 of them, each 1 to 20. Extra numbers are ignored and missing ones leave their term as it is.");
        Example(new BalanceSpec { Component = "burn", Coefficients = [1, 2, 1, 2] });
    }
}
