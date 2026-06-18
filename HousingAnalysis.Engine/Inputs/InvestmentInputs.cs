namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// Assumptions about the side-investment fund where the renter parks their savings
/// (and the buyer parks any liquidity left over after the down payment). The same
/// fund parameters apply to both sides so the comparison stays apples-to-apples.
/// </summary>
public sealed record InvestmentInputs
{
    /// <summary>
    /// Expected nominal total return as an annual percentage (e.g. <c>7.0</c> = 7%).
    /// Applied each month as a compounded slice via <see cref="Common.Rates.MonthlyCompound"/>.
    /// </summary>
    public required double ExpectedNominalReturnPctAnnual { get; init; }

    /// <summary>
    /// Annual dividend yield as a percentage (e.g. <c>1.5</c> = 1.5%). Used to compute
    /// dividend tax drag each December (combined federal + state marginal rate × yield × balance).
    /// Set to <c>0</c> to disable dividend drag entirely.
    /// </summary>
    public required double DividendYieldPctAnnual { get; init; }

    /// <summary>
    /// Long-term capital-gains tax rate (federal) as a percentage applied at liquidation
    /// to the gain portion of each side-investment fund and (above the §121 exclusion) to
    /// the home sale.
    /// </summary>
    public required double LongTermCapGainsRatePct { get; init; }

    /// <summary>Appends any validation errors for this record into <paramref name="errors"/>.</summary>
    public void Validate(List<string> errors)
    {
        if (LongTermCapGainsRatePct < 0 || LongTermCapGainsRatePct > 100)
            errors.Add("LongTermCapGainsRatePct must be in [0,100].");
        if (DividendYieldPctAnnual < 0) errors.Add("DividendYieldPctAnnual must be non-negative.");
    }
}
