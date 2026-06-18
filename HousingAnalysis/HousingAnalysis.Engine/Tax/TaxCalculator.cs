using HousingAnalysis.Engine.Common;
using HousingAnalysis.Engine.Inputs;

namespace HousingAnalysis.Engine.Tax;

public sealed record AnnualTaxResult(
    decimal MortgageInterest,
    decimal PropertyTax,
    decimal DeductibleSalt,
    decimal ItemizedTotal,
    decimal StandardDeduction,
    decimal MarginalBenefit);

public static class TaxCalculator
{
    public static AnnualTaxResult ComputeAnnualBenefit(
        TaxInputs tax,
        decimal mortgageInterestYtd,
        decimal propertyTaxYtd)
    {
        // State itemization deliberately out of scope (varies too much by jurisdiction).
        // MarginalStateRatePct stacks only on dividend drag â€” see ComputeDividendDrag.
        var deductibleSalt = Math.Min(propertyTaxYtd + tax.StateIncomeTaxAnnual, tax.SaltCap);
        var itemizedTotal = mortgageInterestYtd + deductibleSalt;
        var excessOverStandard = Math.Max(0m, itemizedTotal - tax.StandardDeduction);
        var marginalBenefit = excessOverStandard * (decimal)(tax.MarginalFederalRatePct / 100.0);

        return new AnnualTaxResult(
            mortgageInterestYtd,
            propertyTaxYtd,
            deductibleSalt,
            itemizedTotal,
            tax.StandardDeduction,
            Money.Round(marginalBenefit));
    }

    public static decimal ComputeDividendDrag(
        decimal balance,
        double dividendYieldPctAnnual,
        double marginalFederalRatePct,
        double marginalStateRatePct)
    {
        if (balance <= 0m || dividendYieldPctAnnual <= 0) return 0m;
        var combinedRate = (marginalFederalRatePct + marginalStateRatePct) / 100.0;
        var drag = (decimal)(dividendYieldPctAnnual / 100.0) * balance * (decimal)combinedRate;
        return Money.Round(drag);
    }
}
