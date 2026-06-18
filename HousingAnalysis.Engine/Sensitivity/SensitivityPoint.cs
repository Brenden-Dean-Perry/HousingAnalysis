namespace HousingAnalysis.Engine.Sensitivity;

/// <summary>
/// One data point in a sensitivity sweep: the variable value tested and the headline
/// metrics from the resulting simulation.
/// </summary>
/// <param name="VariableValue">Value the swept input was set to for this run.</param>
/// <param name="BuyerFinalNetWealth">After-tax buyer wealth at horizon end.</param>
/// <param name="RenterFinalNetWealth">After-tax renter wealth at horizon end.</param>
/// <param name="Delta">Buyer − renter; sign flips identify the crossover point.</param>
/// <param name="BreakEvenMonth">Mark-to-market break-even month, or <c>null</c> if buyer never gets ahead within the horizon.</param>
public sealed record SensitivityPoint(
    double VariableValue,
    decimal BuyerFinalNetWealth,
    decimal RenterFinalNetWealth,
    decimal Delta,
    int? BreakEvenMonth);
