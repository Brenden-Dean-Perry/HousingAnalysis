namespace HousingAnalysis.Engine.Common;

/// <summary>
/// Money-rounding helper. Every dollar amount produced by the engine is rounded
/// to the cent using away-from-zero (banker's-rounding is deliberately avoided
/// so totals across hundreds of rows do not drift by half-cents).
/// </summary>
public static class Money
{
    /// <summary>
    /// Rounds <paramref name="value"/> to two decimal places, away from zero
    /// at the midpoint. Use this for every dollar amount surfaced on a ledger row
    /// or summary so the engine stays consistent.
    /// </summary>
    public static decimal Round(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
