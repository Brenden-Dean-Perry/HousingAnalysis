using HousingAnalysis.Engine.Tax;

namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// The complete set of assumptions for a single rent-vs-buy comparison.
/// Composed of grouped sub-records (<see cref="Purchase"/>, <see cref="Rent"/>, etc.)
/// that mirror the JSON scenario file structure.
/// </summary>
/// <remarks>
/// This record is the engine's primary public input. It is immutable; use
/// <c>with</c>-expressions to derive variants (sensitivity sweeps depend on this).
/// </remarks>
public sealed record ScenarioInputs
{
    /// <summary>Free-form human label shown in CLI output and reports.</summary>
    public required string Name { get; init; }

    /// <summary>Buyer-side assumptions.</summary>
    public required PurchaseInputs Purchase { get; init; }

    /// <summary>Renter-side assumptions.</summary>
    public required RentInputs Rent { get; init; }

    /// <summary>Side-investment assumptions (apply to both buyer and renter funds).</summary>
    public required InvestmentInputs Investment { get; init; }

    /// <summary>Tax-system assumptions.</summary>
    public required TaxInputs Tax { get; init; }

    /// <summary>Time horizon and exit treatment.</summary>
    public required HorizonInputs Horizon { get; init; }

    /// <summary>Scenario-wide settings (starting capital, inflation).</summary>
    public required GeneralInputs General { get; init; }

    /// <summary>Dollar down payment derived from <c>HomePrice × DownPaymentPct</c>.</summary>
    public decimal DownPaymentAmount => Purchase.HomePrice * (decimal)Purchase.DownPaymentPct / 100m;

    /// <summary>Dollar closing costs derived from <c>HomePrice × ClosingCostsPctOfPrice</c>.</summary>
    public decimal ClosingCostsAmount => Purchase.HomePrice * (decimal)Purchase.ClosingCostsPctOfPrice / 100m;

    /// <summary>Mortgage principal: <c>HomePrice − DownPaymentAmount</c>.</summary>
    public decimal LoanAmount => Purchase.HomePrice - DownPaymentAmount;

    /// <summary>
    /// Cost basis used for §121 cap-gains computation at sale: purchase price + closing
    /// costs + capitalized improvements. (Treating *all* closing costs as basis-eligible is
    /// a deliberate simplification; some closing items are expensed in reality.)
    /// </summary>
    public decimal HomeCostBasis =>
        Purchase.HomePrice + ClosingCostsAmount + Purchase.OneTimeImprovements.Sum(i => i.Amount);

    /// <summary>
    /// §121 primary-residence exclusion the filer qualifies for: $500K MFJ, $250K Single.
    /// Pulls from <see cref="TaxConstants"/> so the next tax year's update lives in one place.
    /// </summary>
    public decimal Section121Exclusion => Tax.FilingStatus switch
    {
        FilingStatus.MarriedFilingJointly => TaxConstants.Section121ExclusionMfj,
        FilingStatus.Single => TaxConstants.Section121ExclusionSingle,
        _ => 0m,
    };

    /// <summary>
    /// Validates the entire scenario by delegating to each sub-record's <c>Validate</c>
    /// then applying cross-cutting checks (e.g. starting capital must cover upfront costs).
    /// Throws <see cref="ArgumentException"/> with all collected errors if anything is invalid.
    /// </summary>
    public void Validate()
    {
        var errors = new List<string>();
        Purchase.Validate(errors);
        Rent.Validate(errors);
        Investment.Validate(errors);
        Tax.Validate(errors);
        Horizon.Validate(errors);
        General.Validate(errors);

        var upfront = DownPaymentAmount + ClosingCostsAmount;
        if (upfront > General.StartingLiquidCapital)
            errors.Add($"StartingLiquidCapital ({General.StartingLiquidCapital:C}) must cover down payment + closing ({upfront:C}).");

        if (errors.Count > 0)
            throw new ArgumentException("Invalid ScenarioInputs:\n - " + string.Join("\n - ", errors));
    }
}
