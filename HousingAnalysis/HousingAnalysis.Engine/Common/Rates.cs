namespace HousingAnalysis.Engine.Common;

public static class Rates
{
    /// <summary>
    /// Geometric monthly equivalent of an annual rate: (1 + r)^(1/12) − 1.
    /// Use for compounding quantities (investment returns, home appreciation).
    /// </summary>
    public static decimal MonthlyCompound(double annualPct)
    {
        if (annualPct == 0) return 0m;
        var monthly = Math.Pow(1.0 + annualPct / 100.0, 1.0 / 12.0) - 1.0;
        return (decimal)monthly;
    }

    /// <summary>
    /// Straight-line monthly slice of an annual rate: r / 12.
    /// Use for fees levied as a fraction of a base (property tax, maintenance, PMI).
    /// </summary>
    public static decimal MonthlyStraightLine(double annualPct) =>
        (decimal)(annualPct / 100.0 / 12.0);
}
