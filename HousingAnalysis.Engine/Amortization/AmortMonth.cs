namespace HousingAnalysis.Engine.Amortization;

/// <summary>
/// One row of a fixed-rate amortization schedule.
/// </summary>
/// <param name="Month">1-based month index from loan origination.</param>
/// <param name="Payment">Total payment that month (interest + principal). Constant for every month
/// except possibly the final one, which may carry a small adjustment so the balance hits zero exactly.</param>
/// <param name="Interest">Interest portion of <paramref name="Payment"/>.</param>
/// <param name="Principal">Principal portion of <paramref name="Payment"/>.</param>
/// <param name="RemainingBalance">Outstanding principal after this month's payment is applied. Zero for the final month.</param>
public sealed record AmortMonth(
    int Month,
    decimal Payment,
    decimal Interest,
    decimal Principal,
    decimal RemainingBalance);
