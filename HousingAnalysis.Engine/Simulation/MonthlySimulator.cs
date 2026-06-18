using HousingAnalysis.Engine.Amortization;
using HousingAnalysis.Engine.Common;
using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Tax;

namespace HousingAnalysis.Engine.Simulation;

/// <summary>
/// The core simulation: walks <c>AnalysisYears × 12</c> months and produces a
/// <see cref="MonthlyLedgerRow"/> per month with every cost line item, balance, and
/// running total exposed for inspection.
/// </summary>
/// <remarks>
/// <para>
/// The simulator is symmetric across the buy and rent paths: in any month where one
/// side pays less than the other, the difference flows to the cheaper side's
/// side-investment fund. Both funds start with the same liquid capital (the buyer's
/// is reduced by down payment + closing costs at month 0) and earn the same return.
/// </para>
/// <para>
/// Most of the per-month math lives in <see cref="MonthlyStep"/>. This method is the
/// orchestrator: maintain the state (home value, mortgage balance, side funds, YTD
/// tax accumulators), call the helpers, and pack the result into a ledger row.
/// </para>
/// </remarks>
public static class MonthlySimulator
{
    /// <summary>
    /// Runs the simulation. Validates inputs first (throws on invalid scenarios) and
    /// returns the full month-by-month ledger.
    /// </summary>
    /// <param name="s">The scenario to simulate.</param>
    /// <returns>One <see cref="MonthlyLedgerRow"/> per month, in chronological order.</returns>
    public static IReadOnlyList<MonthlyLedgerRow> Run(ScenarioInputs s)
    {
        s.Validate();

        var totalMonths = s.Horizon.AnalysisYears * 12;
        var termMonths = s.Purchase.MortgageTermYears * 12;
        var schedule = MortgageSchedule.Build(s.LoanAmount, s.Purchase.MortgageRatePctAnnual, termMonths);
        var rates = MonthlyStep.PrecomputeRates(s);
        var monthlyHomeInsurance = Money.Round(s.Purchase.HomeInsuranceAnnual / 12m);
        var improvementsByMonth = s.Purchase.OneTimeImprovements
            .GroupBy(i => i.Month)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Amount));
        var sellingCostFactor = 1m - (decimal)(s.Purchase.SellingCostsPctOfPrice / 100.0);

        var homeValue = s.Purchase.HomePrice;
        var buyerSide = s.General.StartingLiquidCapital - s.DownPaymentAmount - s.ClosingCostsAmount;
        var renterSide = s.General.StartingLiquidCapital;
        var currentRent = s.Rent.StartingMonthlyRent;
        var rentersInsurance = s.Rent.RentersInsuranceMonthly;

        var mortgageInterestYtd = 0m;
        var propertyTaxYtd = 0m;
        // Closing costs are paid upfront and appear here so they show up in the cumulative
        // outflow even though no ledger row exists for month 0.
        var cumulativeBuyerOutflow = s.ClosingCostsAmount;
        var cumulativeRenterOutflow = 0m;

        var rows = new List<MonthlyLedgerRow>(totalMonths);

        for (var month = 1; month <= totalMonths; month++)
        {
            // Rent bumps at each lease anniversary, not month-by-month.
            if (month > 1 && (month - 1) % 12 == 0)
                currentRent = MonthlyStep.EscalateRent(currentRent, s.Rent.AnnualRentIncreasePct);

            var homeValueStart = homeValue;
            var amort = month <= termMonths ? schedule[month - 1] : new AmortMonth(month, 0m, 0m, 0m, 0m);
            var mortgageBalanceStart = amort.RemainingBalance + amort.Principal;
            improvementsByMonth.TryGetValue(month, out var improvement);

            var costs = MonthlyStep.ComputeBuyerCosts(
                s, rates, homeValueStart, amort, monthlyHomeInsurance, improvement, mortgageBalanceStart, month, termMonths);

            var rent = currentRent;
            var renterOutflow = rent + rentersInsurance;

            mortgageInterestYtd += costs.Interest;
            propertyTaxYtd += costs.PropertyTax;

            // December: settle the federal itemize-vs-standard credit and reset YTD accumulators.
            var taxBenefitCredited = 0m;
            if (month % 12 == 0)
            {
                taxBenefitCredited = TaxCalculator.ComputeAnnualBenefit(s.Tax, mortgageInterestYtd, propertyTaxYtd).MarginalBenefit;
                mortgageInterestYtd = 0m;
                propertyTaxYtd = 0m;
            }

            var buyerNetOutflow = costs.Total - taxBenefitCredited;
            var (buyerContribution, renterContribution) = MonthlyStep.RouteDifferential(buyerNetOutflow, renterOutflow);

            buyerSide = MonthlyStep.ApplyMonthlyInvestmentGrowth(buyerSide, rates.InvestmentReturn, buyerContribution);
            renterSide = MonthlyStep.ApplyMonthlyInvestmentGrowth(renterSide, rates.InvestmentReturn, renterContribution);

            // December: dividend tax drag is applied AFTER this month's contribution so the
            // contribution itself isn't taxed before it's even invested for a full year.
            decimal buyerDividendDrag = 0m, renterDividendDrag = 0m;
            if (month % 12 == 0)
            {
                buyerDividendDrag = TaxCalculator.ComputeDividendDrag(
                    buyerSide, s.Investment.DividendYieldPctAnnual, s.Tax.MarginalFederalRatePct, s.Tax.MarginalStateRatePct);
                renterDividendDrag = TaxCalculator.ComputeDividendDrag(
                    renterSide, s.Investment.DividendYieldPctAnnual, s.Tax.MarginalFederalRatePct, s.Tax.MarginalStateRatePct);
                buyerSide -= buyerDividendDrag;
                renterSide -= renterDividendDrag;
            }

            homeValue = Money.Round(homeValueStart * (1m + rates.Appreciation));
            var mortgageBalanceEnd = month > termMonths ? 0m : amort.RemainingBalance;
            var buyerEquity = homeValue - mortgageBalanceEnd;
            // Mark-to-market exit value: subtract selling costs but DON'T apply §121 / cap-gains
            // tax here (that only happens at horizon end via SimulationResult.Build).
            var buyerNetIfSold = Money.Round(homeValue * sellingCostFactor) - mortgageBalanceEnd + buyerSide;

            cumulativeBuyerOutflow += buyerNetOutflow;
            cumulativeRenterOutflow += renterOutflow;

            rows.Add(new MonthlyLedgerRow
            {
                Month = month,
                Year = (month - 1) / 12 + 1,
                HomeValueStart = homeValueStart,
                HomeValueEnd = homeValue,
                MortgageBalanceEnd = mortgageBalanceEnd,
                MortgagePrincipal = costs.Principal,
                MortgageInterest = costs.Interest,
                PropertyTax = costs.PropertyTax,
                HomeInsurance = costs.HomeInsurance,
                Hoa = costs.Hoa,
                Maintenance = costs.Maintenance,
                Pmi = costs.Pmi,
                OneTimeImprovement = costs.Improvement,
                BuyerOutflow = costs.Total,
                TaxBenefitCredited = taxBenefitCredited,
                BuyerNetOutflow = buyerNetOutflow,
                Rent = rent,
                RentersInsurance = rentersInsurance,
                RenterOutflow = renterOutflow,
                MonthlyDifferential = buyerNetOutflow - renterOutflow,
                BuyerContributionToSide = buyerContribution,
                RenterContributionToSide = renterContribution,
                BuyerDividendTaxDrag = buyerDividendDrag,
                RenterDividendTaxDrag = renterDividendDrag,
                BuyerSideInvestment = buyerSide,
                RenterSideInvestment = renterSide,
                BuyerEquity = buyerEquity,
                BuyerMarkToMarketNetWealth = buyerNetIfSold,
                RenterMarkToMarketNetWealth = renterSide,
                CumulativeBuyerOutflow = cumulativeBuyerOutflow,
                CumulativeRenterOutflow = cumulativeRenterOutflow,
            });
        }

        return rows;
    }
}
