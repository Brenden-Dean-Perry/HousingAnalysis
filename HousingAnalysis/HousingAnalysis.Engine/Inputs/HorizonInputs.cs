namespace HousingAnalysis.Engine.Inputs;

public sealed record HorizonInputs
{
    public required int AnalysisYears { get; init; }
    public bool SellAtHorizon { get; init; } = true;

    public void Validate(List<string> errors)
    {
        if (AnalysisYears <= 0) errors.Add("AnalysisYears must be positive.");
    }
}
