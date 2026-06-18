namespace HousingAnalysis.Engine.Results;

/// <summary>
/// Calendar-year roll-up of <see cref="Simulation.MonthlyLedgerRow"/>: sums cost line items
/// over each year and snapshots the end-of-year balances. Built once by
/// <see cref="SimulationResult.Build"/> so the CLI can render an at-a-glance annual
/// view without scrolling through 360 monthly rows.
/// </summary>
public sealed record AnnualSummaryRow
{
    /// <summary>1-based year index from the start of the analysis horizon.</summary>
    public required int Year { get; init; }

    /// <summary>Home value at the start of the year (i.e. month-1 of this year).</summary>
    public required decimal YearStartHomeValue { get; init; }

    /// <summary>Home value at the end of the year.</summary>
    public required decimal YearEndHomeValue { get; init; }

    /// <summary>Sum of mortgage principal paid during the year.</summary>
    public required decimal MortgagePrincipal { get; init; }

    /// <summary>Sum of mortgage interest paid during the year.</summary>
    public required decimal MortgageInterest { get; init; }

    /// <summary>Sum of property tax accrued during the year.</summary>
    public required decimal PropertyTax { get; init; }

    /// <summary>Sum of homeowner's insurance premiums during the year.</summary>
    public required decimal HomeInsurance { get; init; }

    /// <summary>Sum of HOA dues during the year.</summary>
    public required decimal Hoa { get; init; }

    /// <summary>Sum of maintenance reserve accrued during the year.</summary>
    public required decimal Maintenance { get; init; }

    /// <summary>Sum of PMI paid during the year. Zero once LTV has crossed the cancellation threshold.</summary>
    public required decimal Pmi { get; init; }

    /// <summary>Sum of one-time improvement spend during the year.</summary>
    public required decimal Improvements { get; init; }

    /// <summary>Gross sum of all buyer cost line items for the year (before tax credit).</summary>
    public required decimal BuyerOutflow { get; init; }

    /// <summary>Federal itemized-deduction benefit credited in December of this year (zero if standard deduction wins).</summary>
    public required decimal TaxBenefitCredited { get; init; }

    /// <summary><see cref="BuyerOutflow"/> − <see cref="TaxBenefitCredited"/>; what the buyer actually paid this year.</summary>
    public required decimal BuyerNetOutflow { get; init; }

    /// <summary>Sum of monthly rent during the year.</summary>
    public required decimal Rent { get; init; }

    /// <summary>Sum of renter's insurance premiums during the year.</summary>
    public required decimal RentersInsurance { get; init; }

    /// <summary>Total renter outflow during the year.</summary>
    public required decimal RenterOutflow { get; init; }

    /// <summary>Dividend tax drag charged to the buyer's side fund in December of this year.</summary>
    public required decimal BuyerDividendTaxDrag { get; init; }

    /// <summary>Dividend tax drag charged to the renter's side fund in December of this year.</summary>
    public required decimal RenterDividendTaxDrag { get; init; }

    /// <summary>Outstanding mortgage balance at year-end.</summary>
    public required decimal EndingMortgageBalance { get; init; }

    /// <summary>Buyer's home equity at year-end (<see cref="YearEndHomeValue"/> − <see cref="EndingMortgageBalance"/>).</summary>
    public required decimal EndingBuyerEquity { get; init; }

    /// <summary>Buyer's side-investment balance at year-end.</summary>
    public required decimal EndingBuyerSideInvestment { get; init; }

    /// <summary>Renter's side-investment balance at year-end.</summary>
    public required decimal EndingRenterSideInvestment { get; init; }

    /// <summary>Buyer's mark-to-market net wealth at year-end (sale-cost-adjusted, before cap-gains tax).</summary>
    public required decimal EndingBuyerMarkToMarketNetWealth { get; init; }

    /// <summary>Renter's net wealth at year-end (= <see cref="EndingRenterSideInvestment"/>).</summary>
    public required decimal EndingRenterMarkToMarketNetWealth { get; init; }

    /// <summary>
    /// Buyer minus renter mark-to-market wealth at year-end. Positive = buyer ahead.
    /// Watch the sign flip across years to find the break-even point.
    /// </summary>
    public required decimal EndingDelta { get; init; }
}
