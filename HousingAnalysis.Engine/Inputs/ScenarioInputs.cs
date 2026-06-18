using HousingAnalysis.Engine.Tax;

namespace HousingAnalysis.Engine.Inputs;

public sealed record ScenarioInputs
{
    public required string Name { get; init; }
    public required PurchaseInputs Purchase { get; init; }
    public required RentInputs Rent { get; init; }
    public required InvestmentInputs Investment { get; init; }
    public required TaxInputs Tax { get; init; }
    public required HorizonInputs Horizon { get; init; }
    public required GeneralInputs General { get; init; }

    public decimal DownPaymentAmount => Purchase.HomePrice * (decimal)Purchase.DownPaymentPct / 100m;
    public decimal ClosingCostsAmount => Purchase.HomePrice * (decimal)Purchase.ClosingCostsPctOfPrice / 100m;
    public decimal LoanAmount => Purchase.HomePrice - DownPaymentAmount;

    public decimal HomeCostBasis =>
        Purchase.HomePrice + ClosingCostsAmount + Purchase.OneTimeImprovements.Sum(i => i.Amount);

    public decimal Section121Exclusion => Tax.FilingStatus switch
    {
        FilingStatus.MarriedFilingJointly => TaxConstants.Section121ExclusionMfj,
        FilingStatus.Single => TaxConstants.Section121ExclusionSingle,
        _ => 0m,
    };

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
