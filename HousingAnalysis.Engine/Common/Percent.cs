namespace HousingAnalysis.Engine.Common;

/// <summary>
/// Converts a whole annual/one-shot percentage into a plain decimal fraction.
/// Centralizes the <c>(decimal)(pct / 100.0)</c> idiom so the cast order and division
/// are written once. For per-<em>month</em> conversions use <see cref="Rates"/> instead.
/// </summary>
public static class Percent
{
    /// <summary>
    /// Returns <paramref name="pct"/> as a decimal fraction: <c>pct / 100</c>
    /// (e.g. <c>6.0</c> → <c>0.06m</c>).
    /// </summary>
    public static decimal ToFraction(double pct) => (decimal)(pct / 100.0);
}
