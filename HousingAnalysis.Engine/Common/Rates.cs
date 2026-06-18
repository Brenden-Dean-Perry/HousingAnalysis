namespace HousingAnalysis.Engine.Common;

/// <summary>
/// Convert annual percentage rates to per-month decimal multipliers.
/// The engine uses two distinct conventions; picking the wrong one is the
/// most common modeling bug, so they are named explicitly here.
/// </summary>
public static class Rates
{
    /// <summary>
    /// Geometric monthly equivalent of an annual percentage: <c>(1 + r)^(1/12) − 1</c>.
    /// Use this for quantities that compound (investment returns, home appreciation,
    /// inflation). Twelve applications of the returned rate reproduce the annual rate.
    /// </summary>
    /// <param name="annualPct">Annual rate as a percentage (e.g. <c>7.0</c> = 7%).</param>
    public static decimal MonthlyCompound(double annualPct)
    {
        if (annualPct == 0) return 0m;
        var monthly = Math.Pow(1.0 + annualPct / 100.0, 1.0 / 12.0) - 1.0;
        return (decimal)monthly;
    }

    /// <summary>
    /// Straight-line monthly slice of an annual percentage: <c>r / 12</c>.
    /// Use this for fees levied as a fraction of a base each month (property tax,
    /// maintenance reserve, PMI) where the "annual rate" is a billing convention
    /// rather than a compounded yield.
    /// </summary>
    /// <param name="annualPct">Annual rate as a percentage (e.g. <c>1.1</c> = 1.1%).</param>
    public static decimal MonthlyStraightLine(double annualPct) =>
        (decimal)(annualPct / 100.0 / 12.0);
}
