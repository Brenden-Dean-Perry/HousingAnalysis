using HousingAnalysis.Engine.Common;
using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Simulation;
using HousingAnalysis.Engine.Tax;

namespace HousingAnalysis.Engine.Results;

/// <summary>
/// End-to-end output of running a scenario: the original inputs, the full monthly
/// ledger, the annual roll-up, and the headline metrics (after-tax final wealth on
/// both sides, break-even month, totals, home-sale tax detail).
/// </summary>
/// <remarks>
/// Construct via <see cref="Build"/>; the constructor takes the simulator's monthly
/// ledger and derives everything else, including the annual roll-up and the §121
/// cap-gains math at the horizon.
/// </remarks>
public sealed record SimulationResult
{
    /// <summary>The scenario that produced this result.</summary>
    public required ScenarioInputs Inputs { get; init; }

    /// <summary>Full month-by-month ledger.</summary>
    public required IReadOnlyList<MonthlyLedgerRow> Monthly { get; init; }

    /// <summary>Calendar-year aggregation of <see cref="Monthly"/>.</summary>
    public required IReadOnlyList<AnnualSummaryRow> Annual { get; init; }

    /// <summary>
    /// Buyer's net wealth at horizon end, AFTER applying cap-gains tax on side investments
    /// and §121-adjusted cap-gains tax on the home (when <see cref="HorizonInputs.SellAtHorizon"/> is true).
    /// </summary>
    public required decimal BuyerFinalNetWealth { get; init; }

    /// <summary>Renter's net wealth at horizon end, after cap-gains tax on the side investment.</summary>
    public required decimal RenterFinalNetWealth { get; init; }

    /// <summary>Buyer minus renter final wealth. Positive ⇒ buying wins; negative ⇒ renting wins.</summary>
    public required decimal FinalDelta { get; init; }

    /// <summary>
    /// First month at which the buyer's mark-to-market net wealth catches up to or surpasses
    /// the renter's, or <c>null</c> if the buyer never gets ahead within the horizon.
    /// Uses the mark-to-market wealth (sale-cost-adjusted, no cap-gains tax) for the
    /// per-month comparison.
    /// </summary>
    public required int? BreakEvenMonth { get; init; }

    /// <summary>Sum of <see cref="MonthlyLedgerRow.BuyerNetOutflow"/> across the horizon plus initial closing costs.</summary>
    public required decimal TotalBuyerOutflow { get; init; }

    /// <summary>Sum of <see cref="MonthlyLedgerRow.RenterOutflow"/> across the horizon.</summary>
    public required decimal TotalRenterOutflow { get; init; }

    /// <summary>
    /// Total dollars spent on ownership that DON'T build equity: interest, property tax,
    /// insurance, HOA, maintenance, PMI, improvements (net of tax credit), plus closing
    /// costs and (if selling) selling costs + home cap-gains tax.
    /// </summary>
    public required decimal TotalUnrecoverableOwnershipCosts { get; init; }

    /// <summary>Sale proceeds minus <see cref="ScenarioInputs.HomeCostBasis"/> at horizon end. Zero when not selling.</summary>
    public required decimal HomeRealizedGain { get; init; }

    /// <summary>Portion of <see cref="HomeRealizedGain"/> sheltered by §121. Caps at <see cref="ScenarioInputs.Section121Exclusion"/>.</summary>
    public required decimal Section121ExclusionApplied { get; init; }

    /// <summary>Realized gain remaining after §121 — the portion subject to cap-gains tax.</summary>
    public required decimal HomeTaxableGain { get; init; }

    /// <summary>Cap-gains tax charged on the home at sale: <see cref="HomeTaxableGain"/> × LTCG rate.</summary>
    public required decimal HomeCapGainsTax { get; init; }

    /// <summary>
    /// Builds the full result from a freshly-simulated monthly ledger. Computes the annual
    /// roll-up, applies cap-gains tax to both side funds and (with §121) to the home sale,
    /// scans the ledger for the break-even month, and totals unrecoverable ownership costs.
    /// </summary>
    /// <param name="inputs">The scenario inputs that produced <paramref name="monthly"/>.</param>
    /// <param name="monthly">The simulator's output. Must be non-empty.</param>
    public static SimulationResult Build(ScenarioInputs inputs, IReadOnlyList<MonthlyLedgerRow> monthly)
    {
        var annual = RollUpAnnual(monthly);
        var last = monthly[^1];

        // Side-fund cap-gains tax needs total contributions (initial deposit + everything
        // routed into the fund over time) to compute the gain portion.
        var buyerContrib = monthly.Sum(m => m.BuyerContributionToSide);
        var renterContrib = monthly.Sum(m => m.RenterContributionToSide);

        var initialBuyerSide = inputs.General.StartingLiquidCapital - inputs.DownPaymentAmount - inputs.ClosingCostsAmount;
        var initialRenterSide = inputs.General.StartingLiquidCapital;

        var buyerContribTotal = initialBuyerSide + buyerContrib;
        var renterContribTotal = initialRenterSide + renterContrib;

        var capGainsRate = (decimal)(inputs.Investment.LongTermCapGainsRatePct / 100.0);
        var buyerInvAfterTax = AfterCapGains(last.BuyerSideInvestment, buyerContribTotal, capGainsRate);
        var renterInvAfterTax = AfterCapGains(last.RenterSideInvestment, renterContribTotal, capGainsRate);

        // Home sale: apply selling cost haircut, then §121 cap-gains math. If the user
        // chose "stay forever" (SellAtHorizon=false), skip the sale entirely (no costs, no tax).
        var sellAtHorizon = inputs.Horizon.SellAtHorizon;
        var sellingFactor = sellAtHorizon
            ? 1m - (decimal)(inputs.Purchase.SellingCostsPctOfPrice / 100.0)
            : 1m;
        var saleProceeds = Money.Round(last.HomeValueEnd * sellingFactor);

        var realizedGain = 0m;
        var exclusionApplied = 0m;
        var taxableGain = 0m;
        var homeCapGainsTax = 0m;
        if (sellAtHorizon && inputs.Horizon.AnalysisYears >= TaxConstants.Section121MinYearsOwned)
        {
            realizedGain = saleProceeds - inputs.HomeCostBasis;
            if (realizedGain > 0m)
            {
                exclusionApplied = Math.Min(realizedGain, inputs.Section121Exclusion);
                taxableGain = realizedGain - exclusionApplied;
                homeCapGainsTax = Money.Round(taxableGain * capGainsRate);
            }
        }

        var homeNetOfSale = saleProceeds - last.MortgageBalanceEnd - homeCapGainsTax;
        var buyerFinal = homeNetOfSale + buyerInvAfterTax;
        var renterFinal = renterInvAfterTax;

        // Break-even uses the per-row mark-to-market value (sale-cost-adjusted but no
        // cap-gains tax) so the comparison is consistent across months without a sale event.
        int? breakEven = null;
        for (var i = 0; i < monthly.Count; i++)
        {
            if (monthly[i].BuyerMarkToMarketNetWealth >= monthly[i].RenterMarkToMarketNetWealth)
            {
                breakEven = monthly[i].Month;
                break;
            }
        }

        var unrecoverable = monthly.Sum(m =>
            m.MortgageInterest + m.PropertyTax + m.HomeInsurance + m.Hoa + m.Maintenance + m.Pmi + m.OneTimeImprovement - m.TaxBenefitCredited);
        unrecoverable += inputs.ClosingCostsAmount;
        if (sellAtHorizon)
            unrecoverable += Money.Round(last.HomeValueEnd * (decimal)(inputs.Purchase.SellingCostsPctOfPrice / 100.0)) + homeCapGainsTax;

        return new SimulationResult
        {
            Inputs = inputs,
            Monthly = monthly,
            Annual = annual,
            BuyerFinalNetWealth = Money.Round(buyerFinal),
            RenterFinalNetWealth = Money.Round(renterFinal),
            FinalDelta = Money.Round(buyerFinal - renterFinal),
            BreakEvenMonth = breakEven,
            TotalBuyerOutflow = monthly[^1].CumulativeBuyerOutflow,
            TotalRenterOutflow = monthly[^1].CumulativeRenterOutflow,
            TotalUnrecoverableOwnershipCosts = Money.Round(unrecoverable),
            HomeRealizedGain = realizedGain,
            Section121ExclusionApplied = exclusionApplied,
            HomeTaxableGain = taxableGain,
            HomeCapGainsTax = homeCapGainsTax,
        };
    }

    /// <summary>
    /// Computes after-tax balance of a side-investment fund: taxes only the portion above
    /// the total contributions. Returns the original balance if there is no gain.
    /// </summary>
    private static decimal AfterCapGains(decimal balance, decimal contributions, decimal capGainsRate)
    {
        var gain = balance - contributions;
        if (gain <= 0m) return balance;
        return balance - Money.Round(gain * capGainsRate);
    }

    /// <summary>Groups monthly rows by year and aggregates cost line items + end-of-year snapshots.</summary>
    private static IReadOnlyList<AnnualSummaryRow> RollUpAnnual(IReadOnlyList<MonthlyLedgerRow> monthly)
    {
        var rows = new List<AnnualSummaryRow>();
        foreach (var group in monthly.GroupBy(m => m.Year).OrderBy(g => g.Key))
        {
            var first = group.First();
            var last = group.Last();
            rows.Add(new AnnualSummaryRow
            {
                Year = group.Key,
                YearStartHomeValue = first.HomeValueStart,
                YearEndHomeValue = last.HomeValueEnd,
                MortgagePrincipal = group.Sum(m => m.MortgagePrincipal),
                MortgageInterest = group.Sum(m => m.MortgageInterest),
                PropertyTax = group.Sum(m => m.PropertyTax),
                HomeInsurance = group.Sum(m => m.HomeInsurance),
                Hoa = group.Sum(m => m.Hoa),
                Maintenance = group.Sum(m => m.Maintenance),
                Pmi = group.Sum(m => m.Pmi),
                Improvements = group.Sum(m => m.OneTimeImprovement),
                BuyerOutflow = group.Sum(m => m.BuyerOutflow),
                TaxBenefitCredited = group.Sum(m => m.TaxBenefitCredited),
                BuyerNetOutflow = group.Sum(m => m.BuyerNetOutflow),
                Rent = group.Sum(m => m.Rent),
                RentersInsurance = group.Sum(m => m.RentersInsurance),
                RenterOutflow = group.Sum(m => m.RenterOutflow),
                BuyerDividendTaxDrag = group.Sum(m => m.BuyerDividendTaxDrag),
                RenterDividendTaxDrag = group.Sum(m => m.RenterDividendTaxDrag),
                EndingMortgageBalance = last.MortgageBalanceEnd,
                EndingBuyerEquity = last.BuyerEquity,
                EndingBuyerSideInvestment = last.BuyerSideInvestment,
                EndingRenterSideInvestment = last.RenterSideInvestment,
                EndingBuyerMarkToMarketNetWealth = last.BuyerMarkToMarketNetWealth,
                EndingRenterMarkToMarketNetWealth = last.RenterMarkToMarketNetWealth,
                EndingDelta = last.BuyerMarkToMarketNetWealth - last.RenterMarkToMarketNetWealth,
            });
        }
        return rows;
    }
}
