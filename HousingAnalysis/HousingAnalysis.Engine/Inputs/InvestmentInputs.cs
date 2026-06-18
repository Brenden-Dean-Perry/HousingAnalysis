namespace HousingAnalysis.Engine.Inputs;

public sealed record InvestmentInputs
{
    public required double ExpectedNominalReturnPctAnnual { get; init; }
    public required double DividendYieldPctAnnual { get; init; }
    public required double LongTermCapGainsRatePct { get; init; }

    public void Validate(List<string> errors)
    {
        if (LongTermCapGainsRatePct < 0 || LongTermCapGainsRatePct > 100)
            errors.Add("LongTermCapGainsRatePct must be in [0,100].");
        if (DividendYieldPctAnnual < 0) errors.Add("DividendYieldPctAnnual must be non-negative.");
    }
}
