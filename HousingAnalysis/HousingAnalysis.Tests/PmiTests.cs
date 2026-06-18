using HousingAnalysis.Engine.Simulation;
using Xunit;

namespace HousingAnalysis.Tests;

public class PmiTests
{
    [Fact]
    public void Baseline_20PercentDown_NeverChargesPmi()
    {
        var rows = MonthlySimulator.Run(TestScenarios.Baseline());
        Assert.All(rows, r => Assert.Equal(0m, r.Pmi));
    }

    [Fact]
    public void LowDown_ChargesPmi_InEarlyMonths()
    {
        var rows = MonthlySimulator.Run(TestScenarios.LowDown());
        Assert.True(rows[0].Pmi > 0m, $"Expected PMI in month 1, got {rows[0].Pmi}.");
    }

    [Fact]
    public void LowDown_PmiDropsToZero_OnceLtvCrossesCancellation()
    {
        var rows = MonthlySimulator.Run(TestScenarios.LowDown() with
        {
            Horizon = TestScenarios.LowDown().Horizon with { AnalysisYears = 30 },
        });

        var lastWithPmi = rows.Where(r => r.Pmi > 0m).Max(r => r.Month);
        var firstWithoutPmi = rows.First(r => r.Month > lastWithPmi).Pmi;
        Assert.Equal(0m, firstWithoutPmi);
        Assert.All(rows.Where(r => r.Month > lastWithPmi), r => Assert.Equal(0m, r.Pmi));
    }

    [Fact]
    public void PmiRateZero_DisablesPmi_EvenAtLowDown()
    {
        var s = TestScenarios.LowDown();
        var rows = MonthlySimulator.Run(s with { Purchase = s.Purchase with { PmiAnnualRatePct = 0.0 } });
        Assert.All(rows, r => Assert.Equal(0m, r.Pmi));
    }

    [Fact]
    public void PmiIncluded_InBuyerOutflow()
    {
        var rows = MonthlySimulator.Run(TestScenarios.LowDown());
        var month1 = rows[0];
        var expected = month1.MortgagePrincipal + month1.MortgageInterest + month1.PropertyTax
            + month1.HomeInsurance + month1.Hoa + month1.Maintenance + month1.Pmi + month1.OneTimeImprovement;
        Assert.Equal(expected, month1.BuyerOutflow);
    }
}
