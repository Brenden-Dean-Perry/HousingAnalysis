using HousingAnalysis.Engine.Common;

namespace HousingAnalysis.Engine.Amortization;

public static class MortgageSchedule
{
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
