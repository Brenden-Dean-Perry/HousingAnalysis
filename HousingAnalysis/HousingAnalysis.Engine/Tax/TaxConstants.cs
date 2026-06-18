namespace HousingAnalysis.Engine.Tax;

/// <summary>
/// Hard-coded federal tax constants. Update when tax year changes.
/// Standard deductions live on <see cref="Inputs.TaxInputs"/> because they're
/// filing-status specific and the user may want to override them per scenario.
/// </summary>
public static class TaxConstants
{
    public const decimal SaltCapDefault = 10_000m;

    public const decimal Section121ExclusionSingle = 250_000m;
    public const decimal Section121ExclusionMfj = 500_000m;

    public const int Section121MinYearsOwned = 2;
}
