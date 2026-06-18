using HousingAnalysis.Engine.Amortization;
using HousingAnalysis.Engine.Common;
using HousingAnalysis.Engine.Inputs;

namespace HousingAnalysis.Engine.Simulation;

/// <summary>
/// Bundle of the buyer's cost line items for a single month, plus a convenience
/// <see cref="Total"/>. Used as the return type of <see cref="MonthlyStep.ComputeBuyerCosts"/>
/// to keep the orchestrator readable.
/// </summary>
internal readonly record struct BuyerMonthlyCosts(
    decimal Principal,
    decimal Interest,
    decimal PropertyTax,
    decimal HomeInsurance,
    decimal Hoa,
    decimal Maintenance,
    decimal Pmi,
    decimal Improvement)
{
    /// <summary>Sum of every component — the buyer's pre-tax-credit outflow for the month.</summary>
    public decimal Total => Principal + Interest + PropertyTax + HomeInsurance + Hoa + Maintenance + Pmi + Improvement;
}

/// <summary>
/// Precomputed per-month rates that don't vary across the horizon.
/// Computing these once before the loop avoids 360 redundant <c>Math.Pow</c> calls.
/// </summary>
internal readonly record struct MonthlyRates(
    decimal Appreciation,
    decimal InvestmentReturn,
    decimal PropertyTax,
    decimal Maintenance,
    decimal Pmi);

/// <summary>
/// Pure helpers that implement a single per-month transformation in the simulator.
/// Each method is intentionally small and side-effect-free so it can be unit-tested
/// in isolation; <see cref="MonthlySimulator.Run"/> is a thin orchestrator over them.
/// </summary>
internal static class MonthlyStep
{
    /// <summary>Precomputes the five per-month rate constants from the scenario inputs.</summary>
    public static MonthlyRates PrecomputeRates(ScenarioInputs s) => new(
        Appreciation: Rates.MonthlyCompound(s.Purchase.HomeAppreciationPctAnnual),
        InvestmentReturn: Rates.MonthlyCompound(s.Investment.ExpectedNominalReturnPctAnnual),
        PropertyTax: Rates.MonthlyStraightLine(s.Purchase.PropertyTaxRatePctAnnual),
        Maintenance: Rates.MonthlyStraightLine(s.Purchase.MaintenancePctOfValueAnnual),
        Pmi: Rates.MonthlyStraightLine(s.Purchase.PmiAnnualRatePct));

    /// <summary>
    /// Builds the buyer's cost breakdown for one month. Property tax and maintenance are
    /// based on <paramref name="homeValueStart"/>; PMI is gated by LTV via <see cref="ComputePmi"/>;
    /// principal/interest come from the prebuilt amortization schedule.
    /// </summary>
    public static BuyerMonthlyCosts ComputeBuyerCosts(
        ScenarioInputs s,
        MonthlyRates rates,
        decimal homeValueStart,
        AmortMonth amort,
        decimal monthlyHomeInsurance,
        decimal improvement,
        decimal mortgageBalanceStart,
        int month,
        int termMonths)
    {
        var propertyTax = Money.Round(homeValueStart * rates.PropertyTax);
        var maintenance = Money.Round(homeValueStart * rates.Maintenance);
        var pmi = ComputePmi(s.Purchase, mortgageBalanceStart, rates.Pmi, month, termMonths);

        return new BuyerMonthlyCosts(
            Principal: amort.Principal,
            Interest: amort.Interest,
            PropertyTax: propertyTax,
            HomeInsurance: monthlyHomeInsurance,
            Hoa: s.Purchase.HoaMonthly,
            Maintenance: maintenance,
            Pmi: pmi,
            Improvement: improvement);
    }

    /// <summary>
    /// PMI charge for one month. Returns 0 when the loan has been paid off, when PMI is disabled,
    /// or when LTV (relative to the *original* home price, per federal HPA cancellation rules)
    /// is at or below the cancellation threshold.
    /// </summary>
    public static decimal ComputePmi(
        PurchaseInputs purchase,
        decimal mortgageBalanceStart,
        decimal monthlyPmiRate,
        int month,
        int termMonths)
    {
        if (month > termMonths || monthlyPmiRate <= 0m) return 0m;
        var ltvPct = (double)(mortgageBalanceStart / purchase.HomePrice) * 100.0;
        if (ltvPct <= purchase.PmiCancelLtvPct) return 0m;
        return Money.Round(mortgageBalanceStart * monthlyPmiRate);
    }

    /// <summary>
    /// Routes the buyer-vs-renter monthly cost difference to whichever side paid less.
    /// Result is symmetric: exactly one of the contributions is non-zero unless the
    /// outflows match exactly.
    /// </summary>
    public static (decimal buyerContribution, decimal renterContribution) RouteDifferential(
        decimal buyerNetOutflow, decimal renterOutflow)
    {
        var differential = buyerNetOutflow - renterOutflow;
        if (differential > 0m) return (0m, differential);
        if (differential < 0m) return (-differential, 0m);
        return (0m, 0m);
    }

    /// <summary>
    /// Applies one month of compounded growth to a side-investment balance, then adds
    /// this month's contribution. Growth is applied first so the contribution doesn't
    /// earn returns for a month it wasn't present.
    /// </summary>
    public static decimal ApplyMonthlyInvestmentGrowth(decimal balance, decimal monthlyReturn, decimal contribution) =>
        Money.Round(balance * (1m + monthlyReturn)) + contribution;

    /// <summary>
    /// Applies the annual rent escalator. Called at each lease anniversary (months 13, 25, …).
    /// </summary>
    public static decimal EscalateRent(decimal currentRent, double annualIncreasePct) =>
        Money.Round(currentRent * (1m + Percent.ToFraction(annualIncreasePct)));
}
