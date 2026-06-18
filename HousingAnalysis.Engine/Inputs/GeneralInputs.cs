namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// Scenario-wide settings that aren't specific to buying, renting, taxes, or investing.
/// Both buyer and renter paths start with the same <see cref="StartingLiquidCapital"/>
/// so the comparison is fair: the buyer immediately spends down payment + closing,
/// the renter keeps it all invested.
/// </summary>
public sealed record GeneralInputs
{
    /// <summary>
    /// Cash on hand at month 0. Must cover the buyer's down payment + closing costs;
    /// the simulator validates this. Anything left over after upfront costs goes into
    /// the buyer's side investment fund.
    /// </summary>
    public required decimal StartingLiquidCapital { get; init; }

    /// <summary>
    /// Annual inflation rate as a percentage (e.g. <c>2.5</c> = 2.5%). Currently
    /// informational only — used for a real-dollar view that consumers can apply
    /// outside the engine; the engine itself runs in nominal dollars.
    /// </summary>
    public required double InflationPctAnnual { get; init; }

    /// <summary>Appends any validation errors for this record into <paramref name="errors"/>.</summary>
    public void Validate(List<string> errors)
    {
        if (StartingLiquidCapital < 0) errors.Add("StartingLiquidCapital must be non-negative.");
    }
}
