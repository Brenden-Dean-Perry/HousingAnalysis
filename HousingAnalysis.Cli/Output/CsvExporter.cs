using System.Text;
using HousingAnalysis.Engine.Results;
using HousingAnalysis.Engine.Sensitivity;
using HousingAnalysis.Engine.Simulation;

namespace HousingAnalysis.Cli.Output;

/// <summary>
/// Writes the ledger and summary tables to CSV using the same column definitions as
/// <see cref="ConsoleTableRenderer"/>. Outputs are pivot-friendly in Excel; numbers
/// use invariant culture and <c>F2</c> precision (raw, not <c>N0</c>) so they parse cleanly.
/// </summary>
public static class CsvExporter
{
    /// <summary>Writes the month-by-month ledger to <paramref name="path"/>.</summary>
    public static void WriteMonthly(string path, IReadOnlyList<MonthlyLedgerRow> monthly) =>
        WriteCsv(path, LedgerColumns.Monthly, monthly);

    /// <summary>Writes the annual summary to <paramref name="path"/>.</summary>
    public static void WriteAnnual(string path, IReadOnlyList<AnnualSummaryRow> annual) =>
        WriteCsv(path, LedgerColumns.Annual, annual);

    /// <summary>
    /// Writes a sensitivity sweep result to <paramref name="path"/>. Custom format
    /// (rather than reusing <see cref="LedgerColumns"/>) because the sweep variable's
    /// type and precision differ per call.
    /// </summary>
    public static void WriteSensitivity(string path, SensitivityResult sweep)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# Sensitivity on: {sweep.VariablePath}");
        sb.AppendLine("VariableValue,BuyerFinalNetWealth,RenterFinalNetWealth,Delta,BreakEvenMonth");
        foreach (var p in sweep.Points)
        {
            sb.AppendLine(string.Join(',',
                p.VariableValue.ToString("R", Column.Inv),
                p.BuyerFinalNetWealth.ToString("F2", Column.Inv),
                p.RenterFinalNetWealth.ToString("F2", Column.Inv),
                p.Delta.ToString("F2", Column.Inv),
                p.BreakEvenMonth?.ToString(Column.Inv) ?? ""));
        }
        File.WriteAllText(path, sb.ToString());
    }

    /// <summary>
    /// Generic CSV writer: header row from <paramref name="columns"/>, then one row per item
    /// using each column's raw projector.
    /// </summary>
    private static void WriteCsv<T>(string path, IReadOnlyList<Column<T>> columns, IReadOnlyList<T> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(',', columns.Select(c => c.Header)));
        foreach (var row in rows)
            sb.AppendLine(string.Join(',', columns.Select(c => c.ProjectRaw(row))));
        File.WriteAllText(path, sb.ToString());
    }
}
