using HousingAnalysis.Engine.Common;
using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Simulation;
using HousingAnalysis.Engine.Tax;

namespace HousingAnalysis.Engine.Results;

public sealed record SimulationResult
{
    public required ScenarioInputs Inputs { get; init; }
    public required IReadOnlyList<MonthlyLedgerRow> Monthly { get; init; }
    public required IReadOnlyList<AnnualSummaryRow> Annual { get; init; }

    public required decimal BuyerFinalNetWealth { get; init; }
    public required decimal RenterFinalNetWealth { get; init; }
    public required decimal FinalDelta { get; init; }
    public required int? BreakEvenMonth { get; init; }
    public required decimal TotalBuyerOutflow { get; init; }
    public required decimal TotalRenterOutflow { get; init; }
    public required decimal TotalUnrecoverableOwnershipCosts { get; init; }

    public required decimal HomeRealizedGain { get; init; }
    public required decimal Section121ExclusionApplied { get; init; }
    public required decimal HomeTaxableGain { get; init; }
    public required decimal HomeCapGainsTax { get; init; }

    public static SimulationResult Build(ScenarioInputs inputs, IReadOnlyList<MonthlyLedgerRow> monthly)
    {
        var annual = RollUpAnnual(monthly);
        var last = monthly[^1];

        var buyerContrib = monthly.Sum(m => m.BuyerContributionToSide);
        var renterContrib = monthly.Sum(m => m.RenterContributionToSide);

        var initialBuyerSide = inputs.General.StartingLiquidCapital - inputs.DownPaymentAmount - inputs.ClosingCostsAmount;
        var initialRenterSide = inputs.General.StartingLiquidCapital;

        var buyerContribTotal = initialBuyerSide + buyerContrib;
        var renterContribTotal = initialRenterSide + renterContrib;

        var capGainsRate = (decimal)(inputs.Investment.LongTermCapGainsRatePct / 100.0);
        var buyerInvAfterTax = AfterCapGains(last.BuyerSideInvestment, buyerContribTotal, capGainsRate);
        var renterInvAfterTax = AfterCapGains(last.RenterSideInvestment, renterContribTotal, capGainsRate);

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

    private static decimal AfterCapGains(decimal balance, decimal contributions, decimal capGainsRate)
    {
        var gain = balance - contributions;
        if (gain <= 0m) return balance;
        return balance - Money.Round(gain * capGainsRate);
    }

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
