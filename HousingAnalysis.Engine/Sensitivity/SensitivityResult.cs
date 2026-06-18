namespace HousingAnalysis.Engine.Sensitivity;

/// <summary>
/// Output of a 1-D sensitivity sweep: the dotted path of the variable that was swept
/// and the per-step results in the order the sweep visited them.
/// </summary>
/// <param name="VariablePath">Dotted property path, e.g. <c>"Investment.ExpectedNominalReturnPctAnnual"</c>.</param>
/// <param name="Points">Sweep results in iteration order.</param>
public sealed record SensitivityResult(
    string VariablePath,
    IReadOnlyList<SensitivityPoint> Points);
