using System.Text.Json;
using System.Text.Json.Serialization;
using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Results;
using HousingAnalysis.Engine.Simulation;

namespace HousingAnalysis.Engine.Scenarios;

public static class ScenarioRunner
{
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static ScenarioInputs LoadScenario(string path)
    {
        using var stream = File.OpenRead(path);
        var inputs = JsonSerializer.Deserialize<ScenarioInputs>(stream, JsonOptions)
            ?? throw new InvalidDataException($"Failed to deserialize scenario at {path}");
        inputs.Validate();
        return inputs;
    }

    public static SimulationResult Run(ScenarioInputs inputs)
    {
        var monthly = MonthlySimulator.Run(inputs);
        return SimulationResult.Build(inputs, monthly);
    }

    public static SimulationResult RunFromFile(string path) => Run(LoadScenario(path));
}
