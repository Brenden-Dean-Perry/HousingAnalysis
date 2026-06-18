namespace HousingAnalysis.Engine.Results;

public sealed record AnnualSummaryRow
{
    public required int Year { get; init; }
    public required decimal YearStartHomeValue { get; init; }
    public required decimal YearEndHomeValue { get; init; }

    public required decimal MortgagePrincipal { get; init; }
    public required decimal MortgageInterest { get; init; }
    public required decimal PropertyTax { get; init; }
    public required decimal HomeInsurance { get; init; }
    public required decimal Hoa { get; init; }
    public required decimal Maintenance { get; init; }
    public required decimal Pmi { get; init; }
    public required decimal Improvements { get; init; }
    public required decimal BuyerOutflow { get; init; }
    public required decimal TaxBenefitCredited { get; init; }
    public required decimal BuyerNetOutflow { get; init; }

    public required decimal Rent { get; init; }
    public required decimal RentersInsurance { get; init; }
    public required decimal RenterOutflow { get; init; }

    public required decimal BuyerDividendTaxDrag { get; init; }
    public required decimal RenterDividendTaxDrag { get; init; }

    public required decimal EndingMortgageBalance { get; init; }
    public required decimal EndingBuyerEquity { get; init; }
    public required decimal EndingBuyerSideInvestment { get; init; }
    public required decimal EndingRenterSideInvestment { get; init; }
    public required decimal EndingBuyerMarkToMarketNetWealth { get; init; }
    public required decimal EndingRenterMarkToMarketNetWealth { get; init; }
    public required decimal EndingDelta { get; init; }
}
