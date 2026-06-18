using HousingAnalysis.Engine.Common;

namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// Everything that describes the buyer path: home price, financing terms,
/// recurring carrying costs, appreciation, and exit costs.
/// </summary>
public sealed record PurchaseInputs
{
    /// <summary>Purchase price of the home in dollars.</summary>
    public required decimal HomePrice { get; init; }

    /// <summary>Down payment as a percentage of <see cref="HomePrice"/> (e.g. <c>20</c> = 20%).</summary>
    public required double DownPaymentPct { get; init; }

    /// <summary>Fixed mortgage interest rate as an annual percentage (e.g. <c>6.75</c> = 6.75%).</summary>
    public required double MortgageRatePctAnnual { get; init; }

    /// <summary>Mortgage amortization term in years (typically 15 or 30).</summary>
    public required int MortgageTermYears { get; init; }

    /// <summary>
    /// Closing costs at purchase as a percentage of <see cref="HomePrice"/>.
    /// Treated as basis-eligible (rolled into <see cref="ScenarioInputs.HomeCostBasis"/>) —
    /// a simplification that's conservative for buyer wealth.
    /// </summary>
    public required double ClosingCostsPctOfPrice { get; init; }

    /// <summary>
    /// Annual property-tax rate as a percentage of *current* home value (e.g. <c>1.1</c> = 1.1%).
    /// Reassessed monthly off <see cref="MonthlyLedgerRow.HomeValueStart"/>;
    /// jurisdictional caps like Prop 13 are not modeled.
    /// </summary>
    public required double PropertyTaxRatePctAnnual { get; init; }

    /// <summary>Annual homeowner's insurance premium in dollars. Charged as <c>amount / 12</c> each month.</summary>
    public required decimal HomeInsuranceAnnual { get; init; }

    /// <summary>Monthly HOA dues in dollars. Use <c>0</c> if the property has no HOA.</summary>
    public required decimal HoaMonthly { get; init; }

    /// <summary>
    /// Annual maintenance reserve as a percentage of *current* home value
    /// (e.g. <c>1.0</c> = the often-cited 1%-of-value-per-year rule of thumb).
    /// </summary>
    public required double MaintenancePctOfValueAnnual { get; init; }

    /// <summary>
    /// Expected annual home appreciation as a percentage (e.g. <c>3.5</c> = 3.5%).
    /// Applied each month as a compounded slice via <see cref="Common.Rates.MonthlyCompound"/>.
    /// </summary>
    public required double HomeAppreciationPctAnnual { get; init; }

    /// <summary>
    /// Selling costs at exit as a percentage of the home's sale price
    /// (realtor fees + transfer taxes + concessions, e.g. <c>6.0</c> = 6%).
    /// Applied only when <see cref="HorizonInputs.SellAtHorizon"/> is <c>true</c>.
    /// </summary>
    public required double SellingCostsPctOfPrice { get; init; }

    /// <summary>One-time home improvements that hit the buyer's outflow and raise the home cost basis.</summary>
    public IReadOnlyList<ImprovementEvent> OneTimeImprovements { get; init; } = [];

    /// <summary>
    /// PMI as an annual percentage of the *current outstanding loan balance*
    /// (e.g. <c>0.6</c> = 60 bps). Default <c>0</c> disables PMI entirely; set this only
    /// for scenarios with less than 20% down.
    /// </summary>
    public double PmiAnnualRatePct { get; init; } = 0.0;

    /// <summary>
    /// LTV threshold at which PMI auto-cancels (e.g. <c>78</c>). The check uses the
    /// *original* home price as denominator (matching the federal HPA cancellation rule),
    /// not the current marked-to-market value.
    /// </summary>
    public double PmiCancelLtvPct { get; init; } = 78.0;

    /// <summary>
    /// Fraction of the sale price the seller keeps after selling costs:
    /// <c>1 − SellingCostsPctOfPrice/100</c>. Multiply a home value by this to get net sale proceeds.
    /// </summary>
    public decimal SellingCostFactor => 1m - Percent.ToFraction(SellingCostsPctOfPrice);

    /// <summary>Appends any validation errors for this record into <paramref name="errors"/>.</summary>
    public void Validate(List<string> errors)
    {
        if (HomePrice <= 0) errors.Add("HomePrice must be positive.");
        if (DownPaymentPct < 0 || DownPaymentPct > 100) errors.Add("DownPaymentPct must be in [0,100].");
        if (MortgageRatePctAnnual < 0) errors.Add("MortgageRatePctAnnual must be non-negative.");
        if (MortgageTermYears <= 0) errors.Add("MortgageTermYears must be positive.");
        if (ClosingCostsPctOfPrice < 0) errors.Add("ClosingCostsPctOfPrice must be non-negative.");
        if (PropertyTaxRatePctAnnual < 0) errors.Add("PropertyTaxRatePctAnnual must be non-negative.");
        if (HomeInsuranceAnnual < 0) errors.Add("HomeInsuranceAnnual must be non-negative.");
        if (HoaMonthly < 0) errors.Add("HoaMonthly must be non-negative.");
        if (MaintenancePctOfValueAnnual < 0) errors.Add("MaintenancePctOfValueAnnual must be non-negative.");
        if (SellingCostsPctOfPrice < 0) errors.Add("SellingCostsPctOfPrice must be non-negative.");
        if (PmiAnnualRatePct < 0) errors.Add("PmiAnnualRatePct must be non-negative.");
        if (PmiCancelLtvPct < 0 || PmiCancelLtvPct > 100) errors.Add("PmiCancelLtvPct must be in [0,100].");

        foreach (var imp in OneTimeImprovements)
        {
            if (imp.Month < 1) errors.Add($"Improvement month {imp.Month} must be >= 1.");
            if (imp.Amount < 0) errors.Add($"Improvement amount {imp.Amount} must be non-negative.");
        }
    }
}
