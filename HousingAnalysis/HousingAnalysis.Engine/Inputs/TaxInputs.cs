using HousingAnalysis.Engine.Tax;

namespace HousingAnalysis.Engine.Inputs;

public sealed record TaxInputs
{
    public required FilingStatus FilingStatus { get; init; }
    public required double MarginalFederalRatePct { get; init; }
    public required double MarginalStateRatePct { get; init; }
    public required decimal StandardDeduction { get; init; }
    public decimal SaltCap { get; init; } = TaxConstants.SaltCapDefault;
    public required decimal StateIncomeTaxAnnual { get; init; }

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
