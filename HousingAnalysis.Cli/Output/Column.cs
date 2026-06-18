using System.Globalization;

namespace HousingAnalysis.Cli.Output;

/// <summary>
/// Description of one column in a tabular view: a header string and two projectors —
/// one for display ("$714,631") and one for raw export ("714630.56").
/// </summary>
/// <typeparam name="T">Row type the projectors read from.</typeparam>
/// <param name="Header">Short label shown at the top of the column.</param>
/// <param name="Project">Display projector — N0 for currency, etc. Used by <see cref="ConsoleTableRenderer"/>.</param>
/// <param name="ProjectRaw">Raw projector — F2 for currency. Used by <see cref="CsvExporter"/> so Excel can parse the number.</param>
public sealed record Column<T>(string Header, Func<T, string> Project, Func<T, string> ProjectRaw);

/// <summary>
/// Factory helpers for common column shapes (money, int) plus the invariant culture
/// instance used by both the console renderer and the CSV exporter.
/// </summary>
public static class Column
{
    /// <summary>Invariant culture, used for every numeric format so CSVs are locale-stable.</summary>
    public static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <summary>Builds a money column: display in <c>N0</c>, raw in <c>F2</c>.</summary>
    public static Column<T> Money<T>(string header, Func<T, decimal> get) =>
        new(header, t => get(t).ToString("N0", Inv), t => get(t).ToString("F2", Inv));

    /// <summary>Builds an integer column: same string in both display and raw views.</summary>
    public static Column<T> Int<T>(string header, Func<T, int> get) =>
        new(header, t => get(t).ToString(Inv), t => get(t).ToString(Inv));
}
