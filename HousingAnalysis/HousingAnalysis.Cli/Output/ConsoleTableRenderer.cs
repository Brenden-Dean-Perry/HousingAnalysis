using HousingAnalysis.Engine.Results;
using HousingAnalysis.Engine.Sensitivity;
using HousingAnalysis.Engine.Simulation;

namespace HousingAnalysis.Cli.Output;

public static class ConsoleTableRenderer
{
    public static void RenderHeader(SimulationResult result)
    {
        Console.WriteLine();
        Console.WriteLine($"Scenario: {result.Inputs.Name}");
        Console.WriteLine($"Horizon : {result.Inputs.Horizon.AnalysisYears} years   SellAtHorizon: {result.Inputs.Horizon.SellAtHorizon}");
        Console.WriteLine($"Home    : {M(result.Inputs.Purchase.HomePrice)}  Down: {M(result.Inputs.DownPaymentAmount)} ({result.Inputs.Purchase.DownPaymentPct:0.##}%)  Loan: {M(result.Inputs.LoanAmount)} @ {result.Inputs.Purchase.MortgageRatePctAnnual:0.###}% / {result.Inputs.Purchase.MortgageTermYears}y");
        Console.WriteLine($"Rent    : {M(result.Inputs.Rent.StartingMonthlyRent)}/mo, +{result.Inputs.Rent.AnnualRentIncreasePct:0.##}%/yr");
        Console.WriteLine($"Invest  : {result.Inputs.Investment.ExpectedNominalReturnPctAnnual:0.##}% nominal, cap gains {result.Inputs.Investment.LongTermCapGainsRatePct:0.##}%");
        Console.WriteLine();
    }

    public static void RenderAnnual(IReadOnlyList<AnnualSummaryRow> annual)
    {
        Console.WriteLine("Annual summary (mark-to-market, sale-cost-adjusted wealth):");
        PrintTable(LedgerColumns.Annual, annual);
    }

    public static void RenderMonthly(IReadOnlyList<MonthlyLedgerRow> monthly)
    {
        Console.WriteLine("Monthly ledger:");
        PrintTable(LedgerColumns.Monthly, monthly);
    }

    public static void RenderFinal(SimulationResult result)
    {
        Console.WriteLine();
        Console.WriteLine("=== Final result (after cap gains tax on side investments, sale costs on home if applicable) ===");
        Console.WriteLine($"  Buyer net wealth     : {M(result.BuyerFinalNetWealth)}");
        Console.WriteLine($"  Renter net wealth    : {M(result.RenterFinalNetWealth)}");
        Console.WriteLine($"  Delta (Buyer - Rent) : {M(result.FinalDelta)}  ({(result.FinalDelta >= 0 ? "BUYER wins" : "RENTER wins")})");
        Console.WriteLine();
        Console.WriteLine($"  Total buyer outflow      : {M(result.TotalBuyerOutflow)}");
        Console.WriteLine($"  Total renter outflow     : {M(result.TotalRenterOutflow)}");
        Console.WriteLine($"  Unrecoverable ownership $: {M(result.TotalUnrecoverableOwnershipCosts)}");
        Console.WriteLine($"  Break-even (mark-to-mkt) : {(result.BreakEvenMonth.HasValue ? $"month {result.BreakEvenMonth.Value} (year {(result.BreakEvenMonth.Value - 1) / 12 + 1})" : "never within horizon")}");
        Console.WriteLine();
        Console.WriteLine("  Home sale tax detail:");
        Console.WriteLine($"    Cost basis             : {M(result.Inputs.HomeCostBasis)}");
        Console.WriteLine($"    Realized gain          : {M(result.HomeRealizedGain)}");
        Console.WriteLine($"    §121 exclusion applied : {M(result.Section121ExclusionApplied)} (max {M(result.Inputs.Section121Exclusion)})");
        Console.WriteLine($"    Taxable gain           : {M(result.HomeTaxableGain)}");
        Console.WriteLine($"    Home cap gains tax     : {M(result.HomeCapGainsTax)}");
        Console.WriteLine();
    }

    public static void RenderSensitivity(SensitivityResult sweep)
    {
        Console.WriteLine();
        Console.WriteLine($"Sensitivity sweep over: {sweep.VariablePath}");
        var columns = new List<Column<SensitivityPoint>>
        {
            new("Value", p => p.VariableValue.ToString("0.###", Column.Inv), p => p.VariableValue.ToString("R", Column.Inv)),
            Column.Money<SensitivityPoint>("BuyerWealth", p => p.BuyerFinalNetWealth),
            Column.Money<SensitivityPoint>("RenterWealth", p => p.RenterFinalNetWealth),
            Column.Money<SensitivityPoint>("Delta", p => p.Delta),
            new("BreakEven", p => p.BreakEvenMonth?.ToString(Column.Inv) ?? "never", p => p.BreakEvenMonth?.ToString(Column.Inv) ?? ""),
        };
        PrintTable(columns, sweep.Points);
    }

    private static string M(decimal v) => v.ToString("N0", Column.Inv);

    private static void PrintTable<T>(IReadOnlyList<Column<T>> columns, IReadOnlyList<T> rows)
    {
        var widths = new int[columns.Count];
        for (var i = 0; i < columns.Count; i++) widths[i] = columns[i].Header.Length;
        var rendered = new string[rows.Count][];
        for (var r = 0; r < rows.Count; r++)
        {
            rendered[r] = new string[columns.Count];
            for (var i = 0; i < columns.Count; i++)
            {
                var cell = columns[i].Project(rows[r]);
                rendered[r][i] = cell;
                if (cell.Length > widths[i]) widths[i] = cell.Length;
            }
        }

        WriteRow(columns.Select(c => c.Header).ToArray(), widths);
        Console.WriteLine(new string('-', widths.Sum() + 3 * (widths.Length - 1)));
        foreach (var row in rendered) WriteRow(row, widths);
        Console.WriteLine();
    }

    private static void WriteRow(string[] cells, int[] widths)
    {
        for (var i = 0; i < cells.Length; i++)
        {
            if (i > 0) Console.Write(" | ");
            Console.Write(cells[i].PadLeft(widths[i]));
        }
        Console.WriteLine();
    }
}
