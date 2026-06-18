using HousingAnalysis.Engine.Inputs;

namespace HousingAnalysis.Tests;

internal static class TestScenarios
{
    public static ScenarioInputs Baseline() => new()
    {
        Name = "Test baseline",
        Purchase = new PurchaseInputs
        {
            HomePrice = 900_000m,
            DownPaymentPct = 20,
            MortgageRatePctAnnual = 6.75,
            MortgageTermYears = 30,
            ClosingCostsPctOfPrice = 2.5,
            PropertyTaxRatePctAnnual = 1.1,
            HomeInsuranceAnnual = 2400m,
            HoaMonthly = 0m,
            MaintenancePctOfValueAnnual = 1.0,
            HomeAppreciationPctAnnual = 3.5,
            SellingCostsPctOfPrice = 6.0,
        },
        Rent = new RentInputs
        {
            StartingMonthlyRent = 3800m,
            AnnualRentIncreasePct = 3.5,
            RentersInsuranceMonthly = 20m,
        },
        Investment = new InvestmentInputs
        {
            ExpectedNominalReturnPctAnnual = 7.0,
            DividendYieldPctAnnual = 1.5,
            LongTermCapGainsRatePct = 15.0,
        },
        Tax = new TaxInputs
        {
            FilingStatus = FilingStatus.MarriedFilingJointly,
            MarginalFederalRatePct = 24.0,
            MarginalStateRatePct = 5.0,
            StandardDeduction = 29_200m,
            SaltCap = 10_000m,
            StateIncomeTaxAnnual = 8_000m,
        },
        Horizon = new HorizonInputs { AnalysisYears = 10, SellAtHorizon = true },
        General = new GeneralInputs { StartingLiquidCapital = 250_000m, InflationPctAnnual = 2.5 },
    };

    public static ScenarioInputs LowDown() => Baseline() with
    {
        Name = "Test low-down",
        Purchase = Baseline().Purchase with
        {
            DownPaymentPct = 10,
            PmiAnnualRatePct = 0.6,
            PmiCancelLtvPct = 78.0,
        },
    };
}
