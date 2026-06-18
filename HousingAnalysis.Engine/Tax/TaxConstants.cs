namespace HousingAnalysis.Engine.Tax;

/// <summary>
/// Hard-coded federal tax constants. Update when the tax year or applicable rules change.
/// Standard deductions live on <see cref="Inputs.TaxInputs"/> because they are
/// filing-status specific and the user may want to override them per scenario.
/// </summary>
public static class TaxConstants
{
    /// <summary>
    /// Default SALT (State And Local Tax) deduction cap in dollars. Applies to
    /// the sum of property tax + state income tax inside the itemization.
    /// </summary>
    public const decimal SaltCapDefault = 10_000m;

    /// <summary>§121 primary-residence capital-gains exclusion for single filers.</summary>
    public const decimal Section121ExclusionSingle = 250_000m;

    /// <summary>§121 primary-residence capital-gains exclusion for married-filing-jointly filers.</summary>
    public const decimal Section121ExclusionMfj = 500_000m;

    /// <summary>
    /// Minimum holding period in years for §121 to apply. Engine simplification:
    /// the IRS rule is "owned and used 2 of the last 5 years"; here we just gate on
    /// <see cref="Inputs.HorizonInputs.AnalysisYears"/> being at least this value.
    /// </summary>
    public const int Section121MinYearsOwned = 2;
}
