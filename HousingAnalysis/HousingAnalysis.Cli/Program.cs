using System.Globalization;
using HousingAnalysis.Cli.Output;
using HousingAnalysis.Engine.Scenarios;
using HousingAnalysis.Engine.Sensitivity;

namespace HousingAnalysis.Cli;

public static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            var opts = Options.Parse(args);
            if (opts is null) { PrintUsage(); return 1; }

            var inputs = ScenarioRunner.LoadScenario(opts.ScenarioPath);
            var result = ScenarioRunner.Run(inputs);

            ConsoleTableRenderer.RenderHeader(result);
            ConsoleTableRenderer.RenderAnnual(result.Annual);
            if (opts.ShowMonthly) ConsoleTableRenderer.RenderMonthly(result.Monthly);
            ConsoleTableRenderer.RenderFinal(result);

            SensitivityResult? sweep = null;
            if (opts.SweepPath is not null)
            {
                sweep = SensitivitySweep.SweepByPath(inputs, opts.SweepPath, opts.SweepFrom, opts.SweepTo, opts.SweepStep);
                ConsoleTableRenderer.RenderSensitivity(sweep);
            }

            if (opts.CsvDir is not null)
            {
                Directory.CreateDirectory(opts.CsvDir);
                var monthlyPath = Path.Combine(opts.CsvDir, "ledger-monthly.csv");
                var annualPath = Path.Combine(opts.CsvDir, "summary-annual.csv");
                CsvExporter.WriteMonthly(monthlyPath, result.Monthly);
                CsvExporter.WriteAnnual(annualPath, result.Annual);
                Console.WriteLine($"Wrote {monthlyPath}");
                Console.WriteLine($"Wrote {annualPath}");
                if (sweep is not null)
                {
                    var sweepPath = Path.Combine(opts.CsvDir, "sensitivity.csv");
                    CsvExporter.WriteSensitivity(sweepPath, sweep);
                    Console.WriteLine($"Wrote {sweepPath}");
                }
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static void PrintUsage()
    {
        Console.Error.WriteLine("Usage:");
        Console.Error.WriteLine("  HousingAnalysis.Cli --scenario <path.json> [--monthly] [--csv <outdir>]");
        Console.Error.WriteLine("    [--sweep <dottedPath> --from <X> --to <Y> --step <Z>]");
        Console.Error.WriteLine();
        Console.Error.WriteLine("Examples:");
        Console.Error.WriteLine("  HousingAnalysis.Cli --scenario examples/baseline.json");
        Console.Error.WriteLine("  HousingAnalysis.Cli --scenario examples/baseline.json --csv ./out");
        Console.Error.WriteLine("  HousingAnalysis.Cli --scenario examples/baseline.json \\");
        Console.Error.WriteLine("      --sweep Investment.ExpectedNominalReturnPctAnnual --from 0 --to 12 --step 1");
    }

    private sealed record Options(
        string ScenarioPath,
        bool ShowMonthly,
        string? CsvDir,
        string? SweepPath,
        double SweepFrom,
        double SweepTo,
        double SweepStep)
    {
        public static Options? Parse(string[] args)
        {
            string? scenario = null, csvDir = null, sweepPath = null;
            var showMonthly = false;
            double from = 0, to = 0, step = 1;
            var hasSweepRange = false;

            for (var i = 0; i < args.Length; i++)
            {
                var a = args[i];
                switch (a)
                {
                    case "--scenario": scenario = args[++i]; break;
                    case "--monthly": showMonthly = true; break;
                    case "--csv": csvDir = args[++i]; break;
                    case "--sweep": sweepPath = args[++i]; break;
                    case "--from": from = double.Parse(args[++i], CultureInfo.InvariantCulture); hasSweepRange = true; break;
                    case "--to": to = double.Parse(args[++i], CultureInfo.InvariantCulture); hasSweepRange = true; break;
                    case "--step": step = double.Parse(args[++i], CultureInfo.InvariantCulture); hasSweepRange = true; break;
                    default:
                        Console.Error.WriteLine($"Unknown arg: {a}");
                        return null;
                }
            }

            if (scenario is null) return null;
            if (sweepPath is not null && !hasSweepRange)
            {
                Console.Error.WriteLine("--sweep requires --from, --to, --step.");
                return null;
            }

            return new Options(scenario, showMonthly, csvDir, sweepPath, from, to, step);
        }
    }
}
