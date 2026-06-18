namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// A one-time home-improvement expenditure (new roof, kitchen remodel, etc.).
/// The amount hits the buyer's outflow in the specified month and also adds to
/// <see cref="ScenarioInputs.HomeCostBasis"/>, raising the basis used for §121
/// cap-gains tax at sale.
/// </summary>
/// <param name="Month">1-based month index from the start of the analysis horizon.</param>
/// <param name="Amount">Dollar cost of the improvement.</param>
public sealed record ImprovementEvent(int Month, decimal Amount);
