using HousingAnalysis.Engine.Results;
using HousingAnalysis.Engine.Scenarios;
using HousingAnalysis.Engine.Simulation;
using Xunit;

namespace HousingAnalysis.Tests;

public class MonthlySimulatorTests
{
    [Fact]
    public void RowCount_EqualsHorizonMonths()
    {
        var s = TestScenarios.Baseline();
        var rows = MonthlySimulator.Run(s);
        Assert.Equal(s.Horizon.AnalysisYears * 12, rows.Count);
    }

    [Fact]
    public void TaxBenefit_OnlyAppliedInDecember()
    {
        var s = TestScenarios.Baseline();
        var rows = MonthlySimulator.Run(s);
        for (var i = 0; i < rows.Count; i++)
        {
            var isDecember = rows[i].Month % 12 == 0;
            if (!isDecember)
                Assert.Equal(0m, rows[i].TaxBenefitCredited);
        }
    }

    [Fact]
    public void Run_DeterministicAcrossInvocations()
    {
        var s = TestScenarios.Baseline();
        var a = MonthlySimulator.Run(s);
        var b = MonthlySimulator.Run(s);
        Assert.Equal(a.Count, b.Count);
        for (var i = 0; i < a.Count; i++)
        {
            Assert.Equal(a[i].BuyerSideInvestment, b[i].BuyerSideInvestment);
            Assert.Equal(a[i].RenterSideInvestment, b[i].RenterSideInvestment);
            Assert.Equal(a[i].MortgageBalanceEnd, b[i].MortgageBalanceEnd);
        }
    }

    [Fact]
    public void RentBumpsAnnually_NotMidYear()
    {
        var s = TestScenarios.Baseline();
        var rows = MonthlySimulator.Run(s);
        Assert.All(rows.Take(12), r => Assert.Equal(s.Rent.StartingMonthlyRent, r.Rent));
        Assert.NotEqual(rows[11].Rent, rows[12].Rent);
        Assert.All(rows.Skip(12).Take(12), r => Assert.Equal(rows[12].Rent, r.Rent));
    }

    [Fact]
    public void SimulationResult_HasAnnualRowPerYear()
    {
        var s = TestScenarios.Baseline();
        var result = ScenarioRunner.Run(s);
        Assert.Equal(s.Horizon.AnalysisYears, result.Annual.Count);
    }

    [Fact]
    public void HighStockReturn_FavorsRenter_LowStockReturn_FavorsBuyer()
    {
        var lowReturn = TestScenarios.Baseline() with
        {
            Investment = TestScenarios.Baseline().Investment with { ExpectedNominalReturnPctAnnual = 0.0 },
        };
        var highReturn = TestScenarios.Baseline() with
        {
            Investment = TestScenarios.Baseline().Investment with { ExpectedNominalReturnPctAnnual = 12.0 },
        };

        var low = ScenarioRunner.Run(lowReturn);
        var high = ScenarioRunner.Run(highReturn);

        Assert.True(low.FinalDelta > high.FinalDelta,
            $"Expected buyer to do relatively better at low stock returns. low.Delta={low.FinalDelta} high.Delta={high.FinalDelta}");
    }

    [Fact]
    public void CumulativeOutflow_MatchesSumOfMonthlyNetOutflows_PlusClosing()
    {
        var s = TestScenarios.Baseline();
        var rows = MonthlySimulator.Run(s);
        var sumBuyer = rows.Sum(r => r.BuyerNetOutflow) + s.ClosingCostsAmount;
        Assert.Equal(sumBuyer, rows[^1].CumulativeBuyerOutflow);
        var sumRenter = rows.Sum(r => r.RenterOutflow);
        Assert.Equal(sumRenter, rows[^1].CumulativeRenterOutflow);
    }

    [Fact]
    public void DividendDrag_OnlyAppliedInDecember_NonZeroWhenYieldSet()
    {
        var s = TestScenarios.Baseline();
        var rows = MonthlySimulator.Run(s);
        foreach (var r in rows)
        {
            var isDecember = r.Month % 12 == 0;
            if (!isDecember)
            {
                Assert.Equal(0m, r.BuyerDividendTaxDrag);
                Assert.Equal(0m, r.RenterDividendTaxDrag);
            }
        }
        var decemberRows = rows.Where(r => r.Month % 12 == 0).ToList();
        Assert.Contains(decemberRows, r => r.RenterDividendTaxDrag > 0m);
    }

    [Fact]
    public void DividendDrag_ZeroEverywhere_WhenYieldIsZero()
    {
        var s = TestScenarios.Baseline();
        s = s with { Investment = s.Investment with { DividendYieldPctAnnual = 0.0 } };
        var rows = MonthlySimulator.Run(s);
        Assert.All(rows, r =>
        {
            Assert.Equal(0m, r.BuyerDividendTaxDrag);
            Assert.Equal(0m, r.RenterDividendTaxDrag);
        });
    }
}
