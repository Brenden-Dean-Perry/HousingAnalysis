namespace HousingAnalysis.Engine.Sensitivity;

public sealed record SensitivityResult(
    string VariablePath,
    IReadOnlyList<SensitivityPoint> Points);
