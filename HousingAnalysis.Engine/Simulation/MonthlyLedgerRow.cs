namespace HousingAnalysis.Engine.Simulation;

/// <summary>
/// One month's worth of simulation state — every line item that contributed to that
/// month's outflows plus the end-of-month balance snapshot for both buyer and renter.
/// </summary>
/// <remarks>
/// Each field is fully spelled out so the CSV ledger is auditable without re-running
/// the simulator. Construct via the simulator only; this record is intended as a
/// read-only result.
/// </remarks>
public sealed record MonthlyLedgerRow
{
    /// <summary>1-based month index from the start of the analysis horizon.</summary>
    public required int Month { get; init; }

    /// <summary>1-based year index (<c>(Month − 1) / 12 + 1</c>).</summary>
    public required int Year { get; init; }

    /// <summary>Home value at the start of the month (before appreciation is applied).</summary>
    public required decimal HomeValueStart { get; init; }

    /// <summary>Home value at the end of the month (after appreciation).</summary>
    public required decimal HomeValueEnd { get; init; }

    /// <summary>Outstanding mortgage balance after this month's payment.</summary>
    public required decimal MortgageBalanceEnd { get; init; }

    /// <summary>Principal portion of this month's mortgage payment.</summary>
    public required decimal MortgagePrincipal { get; init; }

    /// <summary>Interest portion of this month's mortgage payment.</summary>
    public required decimal MortgageInterest { get; init; }

    /// <summary>Property tax accrued this month (<c>HomeValueStart × monthly rate</c>).</summary>
    public required decimal PropertyTax { get; init; }

    /// <summary>Homeowner's insurance accrued this month (<c>annual / 12</c>).</summary>
    public required decimal HomeInsurance { get; init; }

    /// <summary>HOA dues this month.</summary>
    public required decimal Hoa { get; init; }

    /// <summary>Maintenance reserve accrued this month (<c>HomeValueStart × monthly rate</c>).</summary>
    public required decimal Maintenance { get; init; }

    /// <summary>PMI charged this month. Zero once LTV crosses the cancellation threshold.</summary>
    public required decimal Pmi { get; init; }

    /// <summary>Any one-time improvement spent this month, else 0.</summary>
    public required decimal OneTimeImprovement { get; init; }

    /// <summary>Sum of all buyer cost line items (gross, before tax credit).</summary>
    public required decimal BuyerOutflow { get; init; }

    /// <summary>Federal itemized-deduction marginal benefit credited this month. Non-zero only in December.</summary>
    public required decimal TaxBenefitCredited { get; init; }

    /// <summary><see cref="BuyerOutflow"/> minus <see cref="TaxBenefitCredited"/>; what the buyer actually pays this month.</summary>
    public required decimal BuyerNetOutflow { get; init; }

    /// <summary>Current monthly rent (bumps each lease anniversary).</summary>
    public required decimal Rent { get; init; }

    /// <summary>Renter's insurance premium this month.</summary>
    public required decimal RentersInsurance { get; init; }

    /// <summary>Sum of renter cost line items.</summary>
    public required decimal RenterOutflow { get; init; }

    /// <summary>
    /// <see cref="BuyerNetOutflow"/> minus <see cref="RenterOutflow"/>. Positive means the buyer paid more this month
    /// (renter contributes the difference to their side fund); negative means the buyer paid less.
    /// </summary>
    public required decimal MonthlyDifferential { get; init; }

    /// <summary>Buyer's contribution to their side investment this month (non-zero when buyer paid less than renter).</summary>
    public required decimal BuyerContributionToSide { get; init; }

    /// <summary>Renter's contribution to their side investment this month (non-zero when buyer paid more than renter).</summary>
    public required decimal RenterContributionToSide { get; init; }

    /// <summary>Dollar amount removed from the buyer's side fund this December as dividend tax drag. Zero in non-December months.</summary>
    public required decimal BuyerDividendTaxDrag { get; init; }

    /// <summary>Dollar amount removed from the renter's side fund this December as dividend tax drag. Zero in non-December months.</summary>
    public required decimal RenterDividendTaxDrag { get; init; }

    /// <summary>End-of-month balance of the buyer's side investment (after growth, contribution, and any dividend drag).</summary>
    public required decimal BuyerSideInvestment { get; init; }

    /// <summary>End-of-month balance of the renter's side investment.</summary>
    public required decimal RenterSideInvestment { get; init; }

    /// <summary>Home equity: <see cref="HomeValueEnd"/> − <see cref="MortgageBalanceEnd"/>.</summary>
    public required decimal BuyerEquity { get; init; }

    /// <summary>
    /// "If sold today" buyer net wealth: <c>HomeValueEnd × (1 − sellingCostsPct) − mortgageBalance + BuyerSideInvestment</c>.
    /// Used to surface the break-even month in <see cref="Results.SimulationResult"/>. Does not apply §121 or
    /// cap-gains tax — that only happens at the horizon end.
    /// </summary>
    public required decimal BuyerMarkToMarketNetWealth { get; init; }

    /// <summary>Renter net wealth: simply <see cref="RenterSideInvestment"/> (no real-estate position).</summary>
    public required decimal RenterMarkToMarketNetWealth { get; init; }

    /// <summary>Running total of <see cref="BuyerNetOutflow"/> from month 1 through this row, plus initial closing costs.</summary>
    public required decimal CumulativeBuyerOutflow { get; init; }

    /// <summary>Running total of <see cref="RenterOutflow"/> from month 1 through this row.</summary>
    public required decimal CumulativeRenterOutflow { get; init; }
}
