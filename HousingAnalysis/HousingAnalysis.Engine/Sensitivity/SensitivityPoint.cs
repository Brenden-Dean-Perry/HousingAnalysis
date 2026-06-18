namespace HousingAnalysis.Engine.Sensitivity;

public sealed record SensitivityPoint(
    double VariableValue,
    decimal BuyerFinalNetWealth,
    decimal RenterFinalNetWealth,
    decimal Delta,
    int? BreakEvenMonth);
