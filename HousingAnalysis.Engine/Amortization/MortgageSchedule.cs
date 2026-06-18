using HousingAnalysis.Engine.Common;

namespace HousingAnalysis.Engine.Amortization;

/// <summary>
/// Builds a standard fixed-rate fully-amortizing mortgage schedule. Pure functions —
/// no inputs from the rest of the engine, easy to unit-test against known values.
/// </summary>
public static class MortgageSchedule
{
    /// <summary>
    /// Produces the per-month amortization schedule for a fixed-rate loan.
    /// </summary>
    /// <param name="principal">Loan amount at origination, in dollars.</param>
    /// <param name="annualRatePct">Annual interest rate as a percentage (e.g. <c>6.75</c> = 6.75%). Zero is allowed.</param>
    /// <param name="termMonths">Number of monthly payments. Must be positive.</param>
    /// <returns>Schedule of length <paramref name="termMonths"/>, with the final month's
    /// remaining balance always exactly zero (any rounding drift is folded into the last payment).</returns>
    public static IReadOnlyList<AmortMonth> Build(decimal principal, double annualRatePct, int termMonths)
    {
        if (principal < 0) throw new ArgumentOutOfRangeException(nameof(principal));
        if (annualRatePct < 0) throw new ArgumentOutOfRangeException(nameof(annualRatePct));
        if (termMonths <= 0) throw new ArgumentOutOfRangeException(nameof(termMonths));

        var monthlyRate = (decimal)(annualRatePct / 100.0 / 12.0);
        var payment = MonthlyPayment(principal, annualRatePct, termMonths);

        var schedule = new List<AmortMonth>(termMonths);
        var balance = principal;

        for (var month = 1; month <= termMonths; month++)
        {
            var interest = Money.Round(balance * monthlyRate);
            var principalPaid = payment - interest;

            // Final month or rounding overshoot: trim principal to exactly clear the balance.
            if (month == termMonths || principalPaid > balance)
            {
                principalPaid = balance;
                var finalPayment = principalPaid + interest;
                balance = 0m;
                schedule.Add(new AmortMonth(month, finalPayment, interest, principalPaid, balance));
                continue;
            }

            balance -= principalPaid;
            schedule.Add(new AmortMonth(month, payment, interest, principalPaid, balance));
        }

        return schedule;
    }

    /// <summary>
    /// Computes the fixed monthly payment for a level-payment fully-amortizing loan
    /// using the standard formula <c>P · r / (1 − (1+r)^−n)</c>. Falls back to
    /// <c>principal / termMonths</c> when the rate is zero.
    /// </summary>
    /// <param name="principal">Loan amount.</param>
    /// <param name="annualRatePct">Annual rate as a percentage. Zero allowed.</param>
    /// <param name="termMonths">Number of months.</param>
    public static decimal MonthlyPayment(decimal principal, double annualRatePct, int termMonths)
    {
        if (annualRatePct == 0)
            return Money.Round(principal / termMonths);

        var r = annualRatePct / 100.0 / 12.0;
        var factor = r / (1.0 - Math.Pow(1.0 + r, -termMonths));
        var payment = (double)principal * factor;
        return Money.Round((decimal)payment);
    }
}
