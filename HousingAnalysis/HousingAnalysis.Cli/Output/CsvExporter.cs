using System.Text;
using HousingAnalysis.Engine.Results;
using HousingAnalysis.Engine.Sensitivity;
using HousingAnalysis.Engine.Simulation;

namespace HousingAnalysis.Cli.Output;

public static class CsvExporter
{
    public static void WriteMonthly(string path, IReadOnlyList<MonthlyLedgerRow> monthly) =>
        WriteCsv(path, LedgerColumns.Monthly, monthly);

    public static void WriteAnnual(string path, IReadOnlyList<AnnualSummaryRow> annual) =>
        WriteCsv(path, LedgerColumns.Annual, annual);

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

    private static void WriteCsv<T>(string path, IReadOnlyList<Column<T>> columns, IReadOnlyList<T> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(',', columns.Select(c => c.Header)));
        foreach (var row in rows)
            sb.AppendLine(string.Join(',', columns.Select(c => c.ProjectRaw(row))));
        File.WriteAllText(path, sb.ToString());
    }
}
