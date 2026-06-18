using HousingAnalysis.Engine.Scenarios;
using Xunit;

namespace HousingAnalysis.Tests;

public class GoldenTests
{
    private const string ExamplesDir = "../../../../HousingAnalysis.Cli/examples";

    [Fact]
    public void Baseline_FinalWealths_Match()
    {
        var result = ScenarioRunner.RunFromFile(Path.Combine(ExamplesDir, "baseline.json"));

        Assert.Equal(714_630.56m, result.BuyerFinalNetWealth);
        Assert.Equal(776_054.49m, result.RenterFinalNetWealth);
        Assert.Equal(-61_423.93m, result.FinalDelta);
        Assert.Equal(0m, result.HomeCapGainsTax);
        Assert.Equal(270_866.58m, result.HomeRealizedGain);
        Assert.Null(result.BreakEvenMonth);
    }

    [Fact]
    public void Baseline_MidStream_Year6_Interest()
    {
        var result = ScenarioRunner.RunFromFile(Path.Combine(ExamplesDir, "baseline.json"));
        Assert.Equal(45_295.23m, result.Annual[5].MortgageInterest);
    }

    [Fact]
    public void Baseline_Year1_BuyerOutflow_Decomposes()
    {
        var result = ScenarioRunner.RunFromFile(Path.Combine(ExamplesDir, "baseline.json"));
        var y1 = result.Annual[0];
        Assert.Equal(48_365.49m, y1.MortgageInterest);
        Assert.Equal(10_057.81m, y1.PropertyTax);
        Assert.Equal(9_143.47m, y1.Maintenance);
        Assert.Equal(0m, y1.Pmi);
    }

    [Fact]
    public void LowDown_FinalWealths_Match()
    {
        var result = ScenarioRunner.RunFromFile(Path.Combine(ExamplesDir, "low-down.json"));

        Assert.Equal(801_085.95m, result.BuyerFinalNetWealth);
        Assert.Equal(915_190.87m, result.RenterFinalNetWealth);
        Assert.Equal(-114_104.92m, result.FinalDelta);
        Assert.Equal(0m, result.HomeCapGainsTax);
        Assert.Null(result.BreakEvenMonth);
    }

    [Fact]
    public void LowDown_Month1_Pmi_AndOutflow_Match()
    {
        var result = ScenarioRunner.RunFromFile(Path.Combine(ExamplesDir, "low-down.json"));
        var m1 = result.Monthly[0];
        Assert.Equal(405.00m, m1.Pmi);
        Assert.Equal(7_433.64m, m1.BuyerOutflow);
    }

    [Fact]
    public void LowDown_LastMonth_PmiZero_AfterCancellation()
    {
        var result = ScenarioRunner.RunFromFile(Path.Combine(ExamplesDir, "low-down.json"));
        Assert.Equal(0m, result.Monthly[^1].Pmi);
    }
}
