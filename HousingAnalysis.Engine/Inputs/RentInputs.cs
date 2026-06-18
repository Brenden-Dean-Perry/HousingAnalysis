namespace HousingAnalysis.Engine.Inputs;

public sealed record RentInputs
{
    public required decimal StartingMonthlyRent { get; init; }
    public required double AnnualRentIncreasePct { get; init; }
    public required decimal RentersInsuranceMonthly { get; init; }

    public void Validate(List<string> errors)
    {
        if (StartingMonthlyRent < 0) errors.Add("StartingMonthlyRent must be non-negative.");
        if (RentersInsuranceMonthly < 0) errors.Add("RentersInsuranceMonthly must be non-negative.");
    }
}
