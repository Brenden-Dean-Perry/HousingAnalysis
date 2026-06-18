namespace HousingAnalysis.Engine.Amortization;

public sealed record AmortMonth(
    int Month,
    decimal Payment,
    decimal Interest,
    decimal Principal,
    decimal RemainingBalance);
