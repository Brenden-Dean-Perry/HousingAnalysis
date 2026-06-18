using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Sensitivity;
using Xunit;

namespace HousingAnalysis.Tests;

public class SensitivitySweepTests
{
    [Fact]
    public void Sweep_StockReturn_ProducesExpectedPointCount()
    {
        var baseline = TestScenarios.Baseline();
        var result = SensitivitySweep.Sweep(baseline,
            s => s.Investment.ExpectedNominalReturnPctAnnual,
            from: 0, to: 10, step: 2);
        Assert.Equal(6, result.Points.Count);
    }

    [Fact]
    public void Sweep_StockReturn_DeltaMonotonicallyDecreases()
    {
        var baseline = TestScenarios.Baseline();
        var result = SensitivitySweep.Sweep(baseline,
            s => s.Investment.ExpectedNominalReturnPctAnnual,
            from: 0, to: 12, step: 2);

        for (var i = 1; i < result.Points.Count; i++)
            Assert.True(result.Points[i].Delta < result.Points[i - 1].Delta,
                $"Delta should decrease as stock returns rise. step {i}: {result.Points[i - 1].Delta} -> {result.Points[i].Delta}");
    }

    [Fact]
    public void Sweep_HomeAppreciation_DeltaMonotonicallyIncreases()
    {
        var baseline = TestScenarios.Baseline();
        var result = SensitivitySweep.Sweep(baseline,
            s => s.Purchase.HomeAppreciationPctAnnual,
            from: 0, to: 8, step: 2);

        for (var i = 1; i < result.Points.Count; i++)
            Assert.True(result.Points[i].Delta > result.Points[i - 1].Delta,
                $"Delta should increase as home appreciation rises. step {i}: {result.Points[i - 1].Delta} -> {result.Points[i].Delta}");
    }

    [Fact]
    public void Sweep_DoesNotMutateBaseline()
    {
        var baseline = TestScenarios.Baseline();
        var snapshot = baseline.Investment.ExpectedNominalReturnPctAnnual;
        _ = SensitivitySweep.Sweep(baseline,
            s => s.Investment.ExpectedNominalReturnPctAnnual,
            from: 0, to: 10, step: 5);
        Assert.Equal(snapshot, baseline.Investment.ExpectedNominalReturnPctAnnual);
    }

    [Fact]
    public void SweepByPath_EquivalentToExpressionSweep()
    {
        var baseline = TestScenarios.Baseline();
        var byExpr = SensitivitySweep.Sweep(baseline,
            s => s.Investment.ExpectedNominalReturnPctAnnual,
            from: 0, to: 6, step: 3);
        var byPath = SensitivitySweep.SweepByPath(baseline,
            "Investment.ExpectedNominalReturnPctAnnual",
            from: 0, to: 6, step: 3);

        Assert.Equal(byExpr.Points.Count, byPath.Points.Count);
        for (var i = 0; i < byExpr.Points.Count; i++)
            Assert.Equal(byExpr.Points[i].Delta, byPath.Points[i].Delta);
    }
}
