using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Tax;
using Xunit;

namespace HousingAnalysis.Tests;

public class TaxCalculatorTests
{
    private static TaxInputs Tax() => new()
    {
        FilingStatus = FilingStatus.MarriedFilingJointly,
        MarginalFederalRatePct = 24.0,
        MarginalStateRatePct = 5.0,
        StandardDeduction = 29_200m,
        SaltCap = 10_000m,
        StateIncomeTaxAnnual = 8_000m,
    };

    [Fact]
    public void StandardDeductionDominates_NoBenefit()
    {
        var tax = Tax();
        var result = TaxCalculator.ComputeAnnualBenefit(tax, mortgageInterestYtd: 8_000m, propertyTaxYtd: 4_000m);
        Assert.Equal(0m, result.MarginalBenefit);
    }

    [Fact]
    public void SaltCapped_OnlyExcessOverStandard_Counts()
    {
        var tax = Tax();
        var result = TaxCalculator.ComputeAnnualBenefit(tax, mortgageInterestYtd: 40_000m, propertyTaxYtd: 12_000m);
        Assert.Equal(10_000m, result.DeductibleSalt);
        Assert.Equal(50_000m, result.ItemizedTotal);
        Assert.Equal((50_000m - 29_200m) * 0.24m, result.MarginalBenefit);
    }

    [Fact]
    public void NoMortgage_NoStateIncome_BelowStandard_NoBenefit()
    {
        var tax = Tax() with { StateIncomeTaxAnnual = 0m };
        var result = TaxCalculator.ComputeAnnualBenefit(tax, mortgageInterestYtd: 0m, propertyTaxYtd: 5_000m);
        Assert.Equal(0m, result.MarginalBenefit);
    }

    [Fact]
    public void DividendDrag_ZeroWhenYieldZero()
    {
        Assert.Equal(0m, TaxCalculator.ComputeDividendDrag(100_000m, dividendYieldPctAnnual: 0.0, 24.0, 5.0));
    }

    [Fact]
    public void DividendDrag_ZeroWhenBalanceZero()
    {
        Assert.Equal(0m, TaxCalculator.ComputeDividendDrag(0m, dividendYieldPctAnnual: 2.0, 24.0, 5.0));
    }

    [Fact]
    public void DividendDrag_AppliesCombinedFederalAndState()
    {
        var drag = TaxCalculator.ComputeDividendDrag(100_000m, dividendYieldPctAnnual: 2.0, 24.0, 5.0);
        Assert.Equal(580m, drag);
    }
}
