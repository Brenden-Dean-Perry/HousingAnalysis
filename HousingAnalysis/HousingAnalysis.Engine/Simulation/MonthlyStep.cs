using HousingAnalysis.Engine.Amortization;
using HousingAnalysis.Engine.Common;
using HousingAnalysis.Engine.Inputs;

namespace HousingAnalysis.Engine.Simulation;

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
    public decimal Total => Principal + Interest + PropertyTax + HomeInsurance + Hoa + Maintenance + Pmi + Improvement;
}

internal readonly record struct MonthlyRates(
    decimal Appreciation,
    decimal InvestmentReturn,
    decimal PropertyTax,
    decimal Maintenance,
    decimal Pmi);

internal static class MonthlyStep
{
    public static MonthlyRates PrecomputeRates(ScenarioInputs s) => new(
        Appreciation: Rates.MonthlyCompound(s.Purchase.HomeAppreciationPctAnnual),
        InvestmentReturn: Rates.MonthlyCompound(s.Investment.ExpectedNominalReturnPctAnnual),
        PropertyTax: Rates.MonthlyStraightLine(s.Purchase.PropertyTaxRatePctAnnual),
        Maintenance: Rates.MonthlyStraightLine(s.Purchase.MaintenancePctOfValueAnnual),
        Pmi: Rates.MonthlyStraightLine(s.Purchase.PmiAnnualRatePct));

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

    public static (decimal buyerContribution, decimal renterContribution) RouteDifferential(
        decimal buyerNetOutflow, decimal renterOutflow)
    {
        var differential = buyerNetOutflow - renterOutflow;
        if (differential > 0m) return (0m, differential);
        if (differential < 0m) return (-differential, 0m);
        return (0m, 0m);
    }

    public static decimal ApplyMonthlyInvestmentGrowth(decimal balance, decimal monthlyReturn, decimal contribution) =>
        Money.Round(balance * (1m + monthlyReturn)) + contribution;

    public static decimal EscalateRent(decimal currentRent, double annualIncreasePct) =>
        Money.Round(currentRent * (1m + (decimal)(annualIncreasePct / 100.0)));
}
