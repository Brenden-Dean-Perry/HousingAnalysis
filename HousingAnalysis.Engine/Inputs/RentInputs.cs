namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// Assumptions for the renter path.
/// </summary>
public sealed record RentInputs
{
    /// <summary>Monthly rent at month 1.</summary>
    public required decimal StartingMonthlyRent { get; init; }

    /// <summary>
    /// Year-over-year rent increase as a percentage (e.g. <c>3.5</c> = 3.5%).
    /// Applied at each lease anniversary (months 13, 25, …), not month-by-month.
    /// </summary>
    public required double AnnualRentIncreasePct { get; init; }

    /// <summary>Monthly renter's insurance premium.</summary>
    public required decimal RentersInsuranceMonthly { get; init; }

    /// <summary>Appends any validation errors for this record into <paramref name="errors"/>.</summary>
    public void Validate(List<string> errors)
    {
        if (StartingMonthlyRent < 0) errors.Add("StartingMonthlyRent must be non-negative.");
        if (RentersInsuranceMonthly < 0) errors.Add("RentersInsuranceMonthly must be non-negative.");
    }
}
