using HousingAnalysis.Engine.Results;
using HousingAnalysis.Engine.Simulation;

namespace HousingAnalysis.Cli.Output;

/// <summary>
/// Single source of truth for the column layouts used to render the monthly ledger
/// and the annual summary. <see cref="ConsoleTableRenderer"/> and <see cref="CsvExporter"/>
/// both consume these lists, so adding or renaming a column is one edit, not four.
/// </summary>
public static class LedgerColumns
{
    /// <summary>Columns for <see cref="MonthlyLedgerRow"/>.</summary>
    public static readonly IReadOnlyList<Column<MonthlyLedgerRow>> Monthly =
    [
        Column.Int<MonthlyLedgerRow>("Mo", m => m.Month),
        Column.Int<MonthlyLedgerRow>("Yr", m => m.Year),
        Column.Money<MonthlyLedgerRow>("HomeStart", m => m.HomeValueStart),
        Column.Money<MonthlyLedgerRow>("HomeEnd", m => m.HomeValueEnd),
        Column.Money<MonthlyLedgerRow>("MortBal", m => m.MortgageBalanceEnd),
        Column.Money<MonthlyLedgerRow>("Princ", m => m.MortgagePrincipal),
        Column.Money<MonthlyLedgerRow>("Interest", m => m.MortgageInterest),
        Column.Money<MonthlyLedgerRow>("PropTax", m => m.PropertyTax),
        Column.Money<MonthlyLedgerRow>("Ins", m => m.HomeInsurance),
        Column.Money<MonthlyLedgerRow>("HOA", m => m.Hoa),
        Column.Money<MonthlyLedgerRow>("Maint", m => m.Maintenance),
        Column.Money<MonthlyLedgerRow>("PMI", m => m.Pmi),
        Column.Money<MonthlyLedgerRow>("Imp", m => m.OneTimeImprovement),
        Column.Money<MonthlyLedgerRow>("BuyerOut", m => m.BuyerOutflow),
        Column.Money<MonthlyLedgerRow>("TaxCr", m => m.TaxBenefitCredited),
        Column.Money<MonthlyLedgerRow>("BuyerNet", m => m.BuyerNetOutflow),
        Column.Money<MonthlyLedgerRow>("Rent", m => m.Rent),
        Column.Money<MonthlyLedgerRow>("RentIns", m => m.RentersInsurance),
        Column.Money<MonthlyLedgerRow>("RentOut", m => m.RenterOutflow),
        Column.Money<MonthlyLedgerRow>("Diff", m => m.MonthlyDifferential),
        Column.Money<MonthlyLedgerRow>("BContrib", m => m.BuyerContributionToSide),
        Column.Money<MonthlyLedgerRow>("RContrib", m => m.RenterContributionToSide),
        Column.Money<MonthlyLedgerRow>("BDivTax", m => m.BuyerDividendTaxDrag),
        Column.Money<MonthlyLedgerRow>("RDivTax", m => m.RenterDividendTaxDrag),
        Column.Money<MonthlyLedgerRow>("BuyerInv", m => m.BuyerSideInvestment),
        Column.Money<MonthlyLedgerRow>("RenterInv", m => m.RenterSideInvestment),
        Column.Money<MonthlyLedgerRow>("Equity", m => m.BuyerEquity),
        Column.Money<MonthlyLedgerRow>("BuyerWlth", m => m.BuyerMarkToMarketNetWealth),
        Column.Money<MonthlyLedgerRow>("RenterWlth", m => m.RenterMarkToMarketNetWealth),
        Column.Money<MonthlyLedgerRow>("CumBuyer", m => m.CumulativeBuyerOutflow),
        Column.Money<MonthlyLedgerRow>("CumRenter", m => m.CumulativeRenterOutflow),
    ];

    /// <summary>Columns for <see cref="AnnualSummaryRow"/>.</summary>
    public static readonly IReadOnlyList<Column<AnnualSummaryRow>> Annual =
    [
        Column.Int<AnnualSummaryRow>("Yr", a => a.Year),
        Column.Money<AnnualSummaryRow>("HomeStart", a => a.YearStartHomeValue),
        Column.Money<AnnualSummaryRow>("HomeEnd", a => a.YearEndHomeValue),
        Column.Money<AnnualSummaryRow>("Princ", a => a.MortgagePrincipal),
        Column.Money<AnnualSummaryRow>("Interest", a => a.MortgageInterest),
        Column.Money<AnnualSummaryRow>("PropTax", a => a.PropertyTax),
        Column.Money<AnnualSummaryRow>("Insur", a => a.HomeInsurance),
        Column.Money<AnnualSummaryRow>("HOA", a => a.Hoa),
        Column.Money<AnnualSummaryRow>("Maint", a => a.Maintenance),
        Column.Money<AnnualSummaryRow>("PMI", a => a.Pmi),
        Column.Money<AnnualSummaryRow>("Imp", a => a.Improvements),
        Column.Money<AnnualSummaryRow>("BuyerOut", a => a.BuyerOutflow),
        Column.Money<AnnualSummaryRow>("TaxCr", a => a.TaxBenefitCredited),
        Column.Money<AnnualSummaryRow>("BuyerNet", a => a.BuyerNetOutflow),
        Column.Money<AnnualSummaryRow>("Rent", a => a.Rent),
        Column.Money<AnnualSummaryRow>("RentIns", a => a.RentersInsurance),
        Column.Money<AnnualSummaryRow>("RentOut", a => a.RenterOutflow),
        Column.Money<AnnualSummaryRow>("BDivTax", a => a.BuyerDividendTaxDrag),
        Column.Money<AnnualSummaryRow>("RDivTax", a => a.RenterDividendTaxDrag),
        Column.Money<AnnualSummaryRow>("MortBal", a => a.EndingMortgageBalance),
        Column.Money<AnnualSummaryRow>("Equity", a => a.EndingBuyerEquity),
        Column.Money<AnnualSummaryRow>("BuyerInv", a => a.EndingBuyerSideInvestment),
        Column.Money<AnnualSummaryRow>("RenterInv", a => a.EndingRenterSideInvestment),
        Column.Money<AnnualSummaryRow>("BuyerWlth", a => a.EndingBuyerMarkToMarketNetWealth),
        Column.Money<AnnualSummaryRow>("RenterWlth", a => a.EndingRenterMarkToMarketNetWealth),
        Column.Money<AnnualSummaryRow>("Delta", a => a.EndingDelta),
    ];
}
