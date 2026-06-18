namespace HousingAnalysis.Engine.Inputs;

public sealed record GeneralInputs
{
    public required decimal StartingLiquidCapital { get; init; }
    public required double InflationPctAnnual { get; init; }

    public void Validate(List<string> errors)
    {
        if (StartingLiquidCapital < 0) errors.Add("StartingLiquidCapital must be non-negative.");
    }
}
