using System.Globalization;

namespace HousingAnalysis.Cli.Output;

public sealed record Column<T>(string Header, Func<T, string> Project, Func<T, string> ProjectRaw);

public static class Column
{
    public static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static Column<T> Money<T>(string header, Func<T, decimal> get) =>
        new(header, t => get(t).ToString("N0", Inv), t => get(t).ToString("F2", Inv));

    public static Column<T> Int<T>(string header, Func<T, int> get) =>
        new(header, t => get(t).ToString(Inv), t => get(t).ToString(Inv));
}
