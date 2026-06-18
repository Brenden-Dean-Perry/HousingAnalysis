namespace HousingAnalysis.Engine.Simulation;

public sealed record MonthlyLedgerRow
{
    public required int Month { get; init; }
    public required int Year { get; init; }

    public required decimal HomeValueStart { get; init; }
    public required decimal HomeValueEnd { get; init; }
    public required decimal MortgageBalanceEnd { get; init; }

    public required decimal MortgagePrincipal { get; init; }
    public required decimal MortgageInterest { get; init; }
    public required decimal PropertyTax { get; init; }
    public required decimal HomeInsurance { get; init; }
    public required decimal Hoa { get; init; }
    public required decimal Maintenance { get; init; }
    public required decimal Pmi { get; init; }
    public required decimal OneTimeImprovement { get; init; }
    public required decimal BuyerOutflow { get; init; }
    public required decimal TaxBenefitCredited { get; init; }
    public required decimal BuyerNetOutflow { get; init; }

    public required decimal Rent { get; init; }
    public required decimal RentersInsurance { get; init; }
    public required decimal RenterOutflow { get; init; }

    public required decimal MonthlyDifferential { get; init; }
    public required decimal BuyerContributionToSide { get; init; }
    public required decimal RenterContributionToSide { get; init; }

    public required decimal BuyerDividendTaxDrag { get; init; }
    public required decimal RenterDividendTaxDrag { get; init; }
    public required decimal BuyerSideInvestment { get; init; }
    public required decimal RenterSideInvestment { get; init; }

    public required decimal BuyerEquity { get; init; }
    public required decimal BuyerMarkToMarketNetWealth { get; init; }
    public required decimal RenterMarkToMarketNetWealth { get; init; }

    public required decimal CumulativeBuyerOutflow { get; init; }
    public required decimal CumulativeRenterOutflow { get; init; }
}
