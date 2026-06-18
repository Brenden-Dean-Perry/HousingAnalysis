using HousingAnalysis.Engine.Amortization;
using Xunit;

namespace HousingAnalysis.Tests;

public class AmortizationTests
{
    [Fact]
    public void MonthlyPayment_KnownValue_30yr_at_6pct()
    {
        var payment = MortgageSchedule.MonthlyPayment(300_000m, 6.0, 360);
        Assert.InRange(payment, 1798.50m, 1799.50m);
    }

    [Fact]
    public void MonthlyPayment_ZeroRate_IsPrincipalOverMonths()
    {
        var payment = MortgageSchedule.MonthlyPayment(120_000m, 0.0, 120);
        Assert.Equal(1000m, payment);
    }

    [Fact]
    public void Schedule_LengthMatchesTerm_AndBalanceEndsAtZero()
    {
        var schedule = MortgageSchedule.Build(300_000m, 6.0, 360);
        Assert.Equal(360, schedule.Count);
        Assert.Equal(0m, schedule[^1].RemainingBalance);
    }

    [Fact]
    public void Schedule_InterestPlusPrincipal_EqualsPayment_OnNormalMonth()
    {
        var schedule = MortgageSchedule.Build(300_000m, 6.0, 360);
        var month = schedule[10];
        Assert.Equal(month.Payment, month.Interest + month.Principal);
    }

    [Fact]
    public void Schedule_PrincipalPaidSums_ToLoanAmount_WithinPenny()
    {
        var schedule = MortgageSchedule.Build(720_000m, 6.75, 360);
        var totalPrincipal = schedule.Sum(m => m.Principal);
        Assert.InRange(totalPrincipal, 719_999m, 720_001m);
    }
}
