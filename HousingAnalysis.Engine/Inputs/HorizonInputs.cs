namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// How long to simulate and what to do at the end.
/// </summary>
public sealed record HorizonInputs
{
    /// <summary>Number of years to simulate. The simulator produces <c>AnalysisYears × 12</c> monthly ledger rows.</summary>
    public required int AnalysisYears { get; init; }

    /// <summary>
    /// When <c>true</c>, the buyer sells the home at the end of the horizon:
    /// selling costs are deducted, §121 cap-gains exclusion is applied, and the
    /// resulting tax is charged. When <c>false</c>, the home is marked-to-market
    /// at its end value with no realization event (no selling costs, no cap-gains tax).
    /// </summary>
    public bool SellAtHorizon { get; init; } = true;

    /// <summary>Appends any validation errors for this record into <paramref name="errors"/>.</summary>
    public void Validate(List<string> errors)
    {
        if (AnalysisYears <= 0) errors.Add("AnalysisYears must be positive.");
    }
}
