namespace HousingAnalysis.Engine.Inputs;

public sealed record PurchaseInputs
{
    public required decimal HomePrice { get; init; }
    public required double DownPaymentPct { get; init; }
    public required double MortgageRatePctAnnual { get; init; }
    public required int MortgageTermYears { get; init; }
    public required double ClosingCostsPctOfPrice { get; init; }
    public required double PropertyTaxRatePctAnnual { get; init; }
    public required decimal HomeInsuranceAnnual { get; init; }
    public required decimal HoaMonthly { get; init; }
    public required double MaintenancePctOfValueAnnual { get; init; }
    public required double HomeAppreciationPctAnnual { get; init; }
    public required double SellingCostsPctOfPrice { get; init; }
    public IReadOnlyList<ImprovementEvent> OneTimeImprovements { get; init; } = [];

    public double PmiAnnualRatePct { get; init; } = 0.0;
    public double PmiCancelLtvPct { get; init; } = 78.0;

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
