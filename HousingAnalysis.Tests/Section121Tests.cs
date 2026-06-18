using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Scenarios;
using Xunit;

namespace HousingAnalysis.Tests;

public class Section121Tests
{
    [Fact]
    public void ModestGain_FullyExcluded_NoTax()
    {
        var s = TestScenarios.Baseline();
        var result = ScenarioRunner.Run(s);

        Assert.True(result.HomeRealizedGain < s.Section121Exclusion,
            $"Expected baseline gain below MFJ exclusion. Gain={result.HomeRealizedGain}");
        Assert.Equal(0m, result.HomeTaxableGain);
        Assert.Equal(0m, result.HomeCapGainsTax);
    }

    [Fact]
    public void LargeGain_AboveExclusion_TaxesExcessOnly()
    {
        var baseline = TestScenarios.Baseline();
        var s = baseline with
        {
            Purchase = baseline.Purchase with { HomeAppreciationPctAnnual = 8.0 },
            Horizon = baseline.Horizon with { AnalysisYears = 25 },
        };
        var result = ScenarioRunner.Run(s);

        Assert.True(result.HomeRealizedGain > s.Section121Exclusion);
        Assert.Equal(s.Section121Exclusion, result.Section121ExclusionApplied);
        Assert.Equal(result.HomeRealizedGain - s.Section121Exclusion, result.HomeTaxableGain);

        var expectedTax = Math.Round(result.HomeTaxableGain * (decimal)(s.Investment.LongTermCapGainsRatePct / 100.0),
            2, MidpointRounding.AwayFromZero);
        Assert.Equal(expectedTax, result.HomeCapGainsTax);
    }

    [Fact]
    public void SellAtHorizonFalse_NoHomeCapGainsTax_EvenAtLargeGain()
    {
        var baseline = TestScenarios.Baseline();
        var s = baseline with
        {
            Purchase = baseline.Purchase with { HomeAppreciationPctAnnual = 8.0 },
            Horizon = baseline.Horizon with { AnalysisYears = 25, SellAtHorizon = false },
        };
        var result = ScenarioRunner.Run(s);

        Assert.Equal(0m, result.HomeCapGainsTax);
        Assert.Equal(0m, result.HomeRealizedGain);
    }

    [Fact]
    public void SingleFiler_GetsHalfTheExclusion()
    {
        var baseline = TestScenarios.Baseline();
        var s = baseline with
        {
            Tax = baseline.Tax with { FilingStatus = FilingStatus.Single, StandardDeduction = 14_600m },
        };
        Assert.Equal(250_000m, s.Section121Exclusion);
    }
}
