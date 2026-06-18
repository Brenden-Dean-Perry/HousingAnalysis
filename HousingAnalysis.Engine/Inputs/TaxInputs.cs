using HousingAnalysis.Engine.Tax;

namespace HousingAnalysis.Engine.Inputs;

/// <summary>
/// Tax assumptions used by the federal itemize-vs-standard calculation,
/// the dividend tax drag on the side-investment funds, and the §121 home
/// cap-gains exclusion. State itemization is deliberately out of scope —
/// see <see cref="TaxCalculator.ComputeAnnualBenefit"/>.
/// </summary>
public sealed record TaxInputs
{
    /// <summary>Filing status; drives the §121 exclusion size and is expected to align with <see cref="StandardDeduction"/>.</summary>
    public required FilingStatus FilingStatus { get; init; }

    /// <summary>
    /// Marginal federal income-tax rate as a percentage (e.g. <c>24.0</c> = 24%). Used for
    /// the deductible-itemized-above-standard benefit and as one half of the dividend drag.
    /// </summary>
    public required double MarginalFederalRatePct { get; init; }

    /// <summary>
    /// Marginal state income-tax rate as a percentage. Only consumed by the dividend
    /// drag calculation today (state itemization is out of scope).
    /// </summary>
    public required double MarginalStateRatePct { get; init; }

    /// <summary>
    /// Federal standard deduction for the chosen filing status. Only the portion of
    /// itemizable deductions that exceeds this gets credited as a tax benefit.
    /// </summary>
    public required decimal StandardDeduction { get; init; }

    /// <summary>
    /// SALT cap in dollars (default <see cref="TaxConstants.SaltCapDefault"/>).
    /// Limits the deductible sum of property tax + state income tax inside the itemization.
    /// </summary>
    public decimal SaltCap { get; init; } = TaxConstants.SaltCapDefault;

    /// <summary>
    /// Annual state income tax paid (informational input to the SALT cap calculation).
    /// The engine does not model state income tax otherwise.
    /// </summary>
    public required decimal StateIncomeTaxAnnual { get; init; }

    /// <summary>Appends any validation errors for this record into <paramref name="errors"/>.</summary>
    public void Validate(List<string> errors)
    {
        if (MarginalFederalRatePct < 0 || MarginalFederalRatePct > 100)
            errors.Add("MarginalFederalRatePct must be in [0,100].");
        if (MarginalStateRatePct < 0 || MarginalStateRatePct > 100)
            errors.Add("MarginalStateRatePct must be in [0,100].");
        if (StandardDeduction < 0) errors.Add("StandardDeduction must be non-negative.");
        if (SaltCap < 0) errors.Add("SaltCap must be non-negative.");
        if (StateIncomeTaxAnnual < 0) errors.Add("StateIncomeTaxAnnual must be non-negative.");
    }
}
