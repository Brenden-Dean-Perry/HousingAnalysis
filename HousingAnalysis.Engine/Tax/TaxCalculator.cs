using HousingAnalysis.Engine.Common;
using HousingAnalysis.Engine.Inputs;

namespace HousingAnalysis.Engine.Tax;

/// <summary>
/// Decomposition of a single tax year's itemized-deduction calculation, exposed so
/// the CLI / tests can show where the benefit came from rather than just the net number.
/// </summary>
/// <param name="MortgageInterest">Mortgage interest paid during the year.</param>
/// <param name="PropertyTax">Property tax paid during the year.</param>
/// <param name="DeductibleSalt">SALT amount after the cap (<c>min(propertyTax + stateIncomeTax, SaltCap)</c>).</param>
/// <param name="ItemizedTotal">Sum of deductible-mortgage-interest + <paramref name="DeductibleSalt"/>.</param>
/// <param name="StandardDeduction">The standard deduction the itemized total was compared against.</param>
/// <param name="MarginalBenefit">Final benefit credited to the buyer: <c>max(0, itemized − standard) × marginalFederalRate</c>.</param>
public sealed record AnnualTaxResult(
    decimal MortgageInterest,
    decimal PropertyTax,
    decimal DeductibleSalt,
    decimal ItemizedTotal,
    decimal StandardDeduction,
    decimal MarginalBenefit);

/// <summary>
/// Federal income tax helpers used by the simulator. Two operations:
/// (1) the annual itemize-vs-standard benefit credited to the buyer in December, and
/// (2) the dividend tax drag applied each December to both side-investment funds.
/// </summary>
/// <remarks>
/// Deliberate simplifications: state-tax itemization is out of scope (jurisdictions
/// vary too much); dividend drag uses a flat combined federal+state marginal rate
/// (no qualified-vs-ordinary distinction, no LTCG-rate treatment).
/// </remarks>
public static class TaxCalculator
{
    /// <summary>
    /// Computes the marginal benefit of itemizing vs taking the standard deduction
    /// for one tax year. Only the portion of itemized deductions that exceeds the
    /// standard deduction is credited — this matches the realistic post-TCJA picture
    /// and avoids the common overstatement of the mortgage-interest deduction.
    /// </summary>
    /// <param name="tax">Tax assumptions (federal rate, standard deduction, SALT cap, state inputs).</param>
    /// <param name="mortgageInterestYtd">Mortgage interest accumulated this calendar year.</param>
    /// <param name="propertyTaxYtd">Property tax accumulated this calendar year.</param>
    /// <returns>The decomposition; consume <see cref="AnnualTaxResult.MarginalBenefit"/> as the credit dollar amount.</returns>
    public static AnnualTaxResult ComputeAnnualBenefit(
        TaxInputs tax,
        decimal mortgageInterestYtd,
        decimal propertyTaxYtd)
    {
        // State itemization deliberately out of scope (varies too much by jurisdiction).
        // MarginalStateRatePct stacks only on dividend drag — see ComputeDividendDrag.
        var deductibleSalt = Math.Min(propertyTaxYtd + tax.StateIncomeTaxAnnual, tax.SaltCap);
        var itemizedTotal = mortgageInterestYtd + deductibleSalt;
        var excessOverStandard = Math.Max(0m, itemizedTotal - tax.StandardDeduction);
        var marginalBenefit = excessOverStandard * Percent.ToFraction(tax.MarginalFederalRatePct);

        return new AnnualTaxResult(
            mortgageInterestYtd,
            propertyTaxYtd,
            deductibleSalt,
            itemizedTotal,
            tax.StandardDeduction,
            Money.Round(marginalBenefit));
    }

    /// <summary>
    /// Computes the annual dividend tax drag on a side-investment balance:
    /// <c>balance × dividendYield × (federalMarginal + stateMarginal)</c>.
    /// Applied each December to both buyer and renter side funds; returns 0
    /// if the balance is non-positive or the yield is zero.
    /// </summary>
    /// <param name="balance">End-of-year balance prior to drag.</param>
    /// <param name="dividendYieldPctAnnual">Annual dividend yield as a percentage (e.g. <c>1.5</c>).</param>
    /// <param name="marginalFederalRatePct">Marginal federal rate as a percentage.</param>
    /// <param name="marginalStateRatePct">Marginal state rate as a percentage.</param>
    /// <returns>Dollar amount to subtract from the balance.</returns>
    public static decimal ComputeDividendDrag(
        decimal balance,
        double dividendYieldPctAnnual,
        double marginalFederalRatePct,
        double marginalStateRatePct)
    {
        if (balance <= 0m || dividendYieldPctAnnual <= 0) return 0m;
        var combinedRate = Percent.ToFraction(marginalFederalRatePct + marginalStateRatePct);
        var drag = Percent.ToFraction(dividendYieldPctAnnual) * balance * combinedRate;
        return Money.Round(drag);
    }
}
