namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// Federal income-tax filing status. Affects the §121 primary-residence
/// capital-gains exclusion (single = $250K, MFJ = $500K) and the standard
/// deduction the user is expected to plug into <see cref="TaxInputs.StandardDeduction"/>.
/// </summary>
public enum FilingStatus
{
    /// <summary>Single filer.</summary>
    Single,

    /// <summary>Married filing jointly.</summary>
    MarriedFilingJointly,
}
