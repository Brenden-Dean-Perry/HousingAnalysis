using System.Text.Json;
using System.Text.Json.Serialization;
using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Results;
using HousingAnalysis.Engine.Simulation;

namespace HousingAnalysis.Engine.Scenarios;

/// <summary>
/// Top-level entry point for executing a scenario. Loads JSON, runs the simulator,
/// and assembles the <see cref="SimulationResult"/>.
/// </summary>
public static class ScenarioRunner
{
    /// <summary>
    /// JSON serialization options used by <see cref="LoadScenario"/>.
    /// camelCase property names match the example JSON files; comments and trailing
    /// commas are tolerated so scenario authors can leave notes inline.
    /// </summary>
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    /// <summary>
    /// Reads a scenario JSON file from disk and validates it. Throws
    /// <see cref="InvalidDataException"/> if deserialization fails and
    /// <see cref="ArgumentException"/> (via <see cref="ScenarioInputs.Validate"/>) if any
    /// field is out of range.
    /// </summary>
    public static ScenarioInputs LoadScenario(string path)
    {
        using var stream = File.OpenRead(path);
        var inputs = JsonSerializer.Deserialize<ScenarioInputs>(stream, JsonOptions)
            ?? throw new InvalidDataException($"Failed to deserialize scenario at {path}");
        inputs.Validate();
        return inputs;
    }

    /// <summary>Runs the simulator on an already-loaded scenario and builds the result.</summary>
    public static SimulationResult Run(ScenarioInputs inputs)
    {
        var monthly = MonthlySimulator.Run(inputs);
        return SimulationResult.Build(inputs, monthly);
    }

    /// <summary>Convenience: <see cref="LoadScenario"/> + <see cref="Run"/>.</summary>
    public static SimulationResult RunFromFile(string path) => Run(LoadScenario(path));
}
