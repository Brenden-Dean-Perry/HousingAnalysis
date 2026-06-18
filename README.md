# HousingAnalysis — A Rent-vs-Buy Comparison Engine

A C# engine that answers the question *"should I rent or buy?"* honestly — by simulating
both paths month by month and comparing **net wealth at the end of your time horizon**,
not just the monthly payment.

> **The short version:** the popular wisdom that *"buying always beats renting"* and that
> *"rent is throwing money away"* is too simple, and once you account for the opportunity
> cost of the capital a buyer ties up, renting-and-investing-the-difference frequently comes
> out **ahead**. This tool lets you test that for your own numbers instead of trusting a slogan.

---

## Table of contents

- [Why this project exists](#why-this-project-exists)
- [The core idea](#the-core-idea)
- [Quick start](#quick-start)
- [Demo](#demo)
- [How it works](#how-it-works)
- [Writing your own scenario](#writing-your-own-scenario)
- [CLI reference](#cli-reference)
- [What's modeled (and what isn't)](#whats-modeled-and-what-isnt)
- [Project layout](#project-layout)
- [Building and testing](#building-and-testing)
- [Roadmap](#roadmap)
- [License](#license)

---

## Why this project exists

Buying a home is culturally treated as the obviously-correct financial move, and renting as
money down the drain. But that framing hides what you're actually comparing. A more honest
way to put it (see [`ResearchRentVerseBuyAnalysis.md`](ResearchRentVerseBuyAnalysis.md) for
the full write-up that motivated this project):

> **Buying** is a leveraged, illiquid, tax-advantaged, consumption-heavy investment in a
> single local housing asset.
> **Renting** is paying for flexibility while freeing up capital to invest elsewhere.

Both can be rational. The mistake is comparing **rent** against **mortgage principal + interest**
and concluding the buyer "builds wealth" while the renter "wastes" money. The correct comparison is:

> **Rent + the investment return on the money you didn't sink into a house**
> versus
> **The unrecoverable costs of owning + your home equity + the opportunity cost of your down payment.**

The *unrecoverable* costs of owning are the parts that build **no** equity: mortgage interest,
property tax, insurance, maintenance, HOA, PMI, and transaction costs. A renter who invests the
difference with discipline is often better off — especially in expensive markets where the monthly
cost of owning sits far above rent. Buying tends to win when you stay put for a long time, when
ownership isn't dramatically more expensive than renting, when leverage and appreciation work in
your favor, or when you simply *wouldn't* invest the savings and value the forced-savings discipline
a mortgage imposes.

This engine makes every one of those assumptions explicit and shows you, month by month, where the
money actually goes — so you can find out which side of that line *your* situation falls on.

## The core idea

Both a hypothetical **buyer** and a hypothetical **renter** start with the *same* pile of liquid
capital. The buyer immediately spends the down payment + closing costs; whatever is left stays
invested. Each month:

1. The engine computes the **total cost** of each path (the buyer's mortgage + taxes + upkeep, the
   renter's rent + insurance).
2. Whichever side is **cheaper that month** invests the difference into a stock portfolio earning a
   configurable return.
3. The home appreciates, the mortgage amortizes, rent escalates, taxes are settled annually.

At the end of the horizon, both sides are **liquidated**: the buyer sells the house (paying selling
costs and any capital-gains tax above the §121 exclusion) and cashes out their side portfolio; the
renter cashes out their portfolio. Whoever has more **net wealth** wins — and the engine reports the
gap, the month the buyer breaks even (if ever), and a full audit trail.

## Quick start

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download) (the project targets `net10.0`).

```bash
git clone <your-fork-url> HousingAnalysis
cd HousingAnalysis

# Run the built-in baseline scenario
dotnet run --project HousingAnalysis.Cli -- --scenario HousingAnalysis.Cli/examples/baseline.json
```

That's it — no external dependencies beyond the .NET SDK and xUnit (restored automatically).

## Demo

Running the baseline scenario (a `$900K` home, 20% down, 10-year horizon, 7% expected stock
return) prints a scenario header, a year-by-year table, and a final verdict:

```
Scenario: Baseline: $900K home, 20% down, 10-year horizon
Horizon : 10 years   SellAtHorizon: True
Home    : 900,000  Down: 180,000 (20%)  Loan: 720,000 @ 6.75% / 30y
Rent    : 3,800/mo, +3.5%/yr
Invest  : 7% nominal, cap gains 15%

Annual summary (mark-to-market, sale-cost-adjusted wealth):
Yr | HomeStart |   HomeEnd |  Princ | Interest | PropTax | ... | BuyerWlth | RenterWlth |    Delta
 1 |   900,000 |   931,500 |  7,673 |   48,365 |  10,058 | ... |   296,334 |    296,334 |  -78,141
 ...
10 | 1,226,608 | 1,269,539 | 14,063 |   41,976 |  13,708 | ... |   824,892 |    723,085 | -101,808

=== Final result (after cap gains tax on side investments, sale costs on home if applicable) ===
  Buyer net wealth     : 714,631
  Renter net wealth    : 776,054
  Delta (Buyer - Rent) : -61,424  (RENTER wins)

  Total buyer outflow      : 769,134
  Total renter outflow     : 537,352
  Unrecoverable ownership $: 739,473
  Break-even (mark-to-mkt) : never within horizon

  Home sale tax detail:
    Cost basis             : 922,500
    Realized gain          : 270,867
    §121 exclusion applied : 270,867 (max 500,000)
    Taxable gain           : 0
    Home cap gains tax     : 0
```

In this scenario the renter ends ~`$61K` ahead — a concrete instance of the headline point. The
buyer *does* build `$655K` of home equity, but the renter's freed-up capital compounding at 7%
more than makes up for it after you subtract the `$739K` of unrecoverable ownership costs.

### Finding where the answer flips

The interesting question is *under what assumptions does buying win?* Add a sensitivity sweep:

```bash
dotnet run --project HousingAnalysis.Cli -- \
    --scenario HousingAnalysis.Cli/examples/baseline.json \
    --sweep Investment.ExpectedNominalReturnPctAnnual --from 0 --to 12 --step 2
```

```
Sensitivity sweep over: Investment.ExpectedNominalReturnPctAnnual
Value | BuyerWealth | RenterWealth |    Delta | BreakEven
    0 |     663,724 |      482,412 |  181,312 |        54
    2 |     675,887 |      552,664 |  123,224 |        71
    4 |     689,602 |      631,838 |   57,765 |        96
    6 |     705,635 |      724,255 |  -18,620 |     never
    8 |     724,343 |      831,947 | -107,604 |     never
   10 |     746,135 |      957,221 | -211,086 |     never
   12 |     771,470 |    1,102,685 | -331,215 |     never
```

The crossover sits between **4% and 6%** expected stock return: below it, buying wins; above it,
renting-and-investing wins, and the renter's lead widens fast. That single number — *can you
reliably earn more than ~5% on the capital you'd otherwise lock in a house?* — is often the whole
decision. Sweep `Purchase.HomeAppreciationPctAnnual`, `Horizon.AnalysisYears`, or any other input
the same way to map the boundary for your situation.

## How it works

The simulation walks `AnalysisYears × 12` months. Each month produces one fully-itemized
**ledger row** so nothing is hidden:

| Stage | What happens |
|-------|--------------|
| **Buyer costs** | Mortgage principal + interest (from a fixed-rate amortization schedule), property tax and maintenance (as a fraction of *current* home value), insurance, HOA, PMI, and any one-time improvements due that month. |
| **Renter costs** | Current rent (escalated each lease anniversary) + renter's insurance. |
| **Annual tax true-up** (December) | Itemized deductions (mortgage interest + SALT-capped property/state tax) are compared to the standard deduction; only the *marginal benefit above* the standard deduction is credited back to the buyer. |
| **Routing the difference** | The cheaper side that month invests the difference into its side portfolio. |
| **Investment growth** | Both portfolios compound at the monthly-equivalent of the expected annual return. Dividend tax drag is applied each December. |
| **Appreciation & amortization** | The home value grows; the mortgage balance shrinks. |
| **Snapshot** | Equity, both portfolio balances, and "if I sold today" net wealth are recorded. |

At the horizon end, [`SimulationResult.Build`](HousingAnalysis.Engine/Results/SimulationResult.cs)
liquidates both sides — applying capital-gains tax to the portfolios and §121-adjusted capital-gains
tax to the home sale — and computes the headline metrics: final net wealth on each side, the delta,
the **break-even month**, total outflows, and total unrecoverable ownership cost.

The math lives in small, individually-testable pieces:
[`MortgageSchedule`](HousingAnalysis.Engine/Amortization/MortgageSchedule.cs) (amortization),
[`TaxCalculator`](HousingAnalysis.Engine/Tax/TaxCalculator.cs) (deduction benefit + dividend drag),
[`MonthlyStep`](HousingAnalysis.Engine/Simulation/MonthlyStep.cs) (per-month transforms), and
[`MonthlySimulator`](HousingAnalysis.Engine/Simulation/MonthlySimulator.cs) (the orchestrator).

## Writing your own scenario

Scenarios are plain JSON. Copy [`baseline.json`](HousingAnalysis.Cli/examples/baseline.json) and edit.
The file maps directly onto the engine's grouped input records — every field is documented inline in
[`HousingAnalysis.Engine/Inputs/`](HousingAnalysis.Engine/Inputs/). The shape:

```jsonc
{
  "name": "My scenario",
  "purchase": {
    "homePrice": 900000,
    "downPaymentPct": 20,             // % of home price
    "mortgageRatePctAnnual": 6.75,
    "mortgageTermYears": 30,
    "closingCostsPctOfPrice": 2.5,
    "propertyTaxRatePctAnnual": 1.1,  // % of *current* home value, per year
    "homeInsuranceAnnual": 2400,
    "hoaMonthly": 0,
    "maintenancePctOfValueAnnual": 1.0,
    "homeAppreciationPctAnnual": 3.5,
    "sellingCostsPctOfPrice": 6.0,
    "pmiAnnualRatePct": 0.0,          // > 0 only if < 20% down; auto-cancels at 78% LTV
    "pmiCancelLtvPct": 78.0,
    "oneTimeImprovements": []         // e.g. [{ "month": 36, "amount": 25000 }]
  },
  "rent": {
    "startingMonthlyRent": 3800,
    "annualRentIncreasePct": 3.5,
    "rentersInsuranceMonthly": 20
  },
  "investment": {
    "expectedNominalReturnPctAnnual": 7.0,
    "dividendYieldPctAnnual": 1.5,    // drives the annual dividend tax drag
    "longTermCapGainsRatePct": 15.0
  },
  "tax": {
    "filingStatus": "marriedFilingJointly",  // or "single"
    "marginalFederalRatePct": 24.0,
    "marginalStateRatePct": 5.0,
    "standardDeduction": 29200,
    "saltCap": 10000,
    "stateIncomeTaxAnnual": 8000
  },
  "horizon": {
    "analysisYears": 10,
    "sellAtHorizon": true             // false = "stay forever", marks equity to market, no sale costs/tax
  },
  "general": {
    "startingLiquidCapital": 250000,  // must cover down payment + closing
    "inflationPctAnnual": 2.5
  }
}
```

Invalid inputs (negative rates, a down payment larger than your starting capital, etc.) are caught up
front: `ScenarioRunner.LoadScenario` throws with a complete list of what's wrong.

Two examples ship in [`HousingAnalysis.Cli/examples/`](HousingAnalysis.Cli/examples/):
- **`baseline.json`** — 20% down, no PMI.
- **`low-down.json`** — 10% down with PMI, which the engine charges until the loan amortizes below 78% LTV.

## CLI reference

```
HousingAnalysis.Cli --scenario <path.json> [--monthly] [--csv <outdir>]
    [--sweep <dottedPath> --from <X> --to <Y> --step <Z>]
```

| Flag | Description |
|------|-------------|
| `--scenario <path>` | **Required.** Path to a scenario JSON file. |
| `--monthly` | Also print the full month-by-month ledger (default shows the annual summary only). |
| `--csv <outdir>` | Write `ledger-monthly.csv` + `summary-annual.csv` (+ `sensitivity.csv` if sweeping) to `<outdir>`. Excel-friendly. |
| `--sweep <dottedPath>` | Sweep one numeric input across a range. Path is dotted, e.g. `Investment.ExpectedNominalReturnPctAnnual` or `Purchase.HomeAppreciationPctAnnual`. |
| `--from` / `--to` / `--step` | Sweep range bounds and increment (required with `--sweep`). |

```bash
# Annual summary only
dotnet run --project HousingAnalysis.Cli -- --scenario HousingAnalysis.Cli/examples/baseline.json

# Full monthly ledger + CSV export
dotnet run --project HousingAnalysis.Cli -- \
    --scenario HousingAnalysis.Cli/examples/low-down.json --monthly --csv ./out

# Sweep the holding period to see how time changes the verdict
dotnet run --project HousingAnalysis.Cli -- \
    --scenario HousingAnalysis.Cli/examples/baseline.json \
    --sweep Horizon.AnalysisYears --from 3 --to 15 --step 1
```

## What's modeled (and what isn't)

**Modeled:**
- Fixed-rate mortgage amortization
- Buyer carrying costs: principal, interest, property tax, insurance, HOA, maintenance, **PMI**
  (auto-cancels at 78% LTV on the original price), one-time improvements
- Renter costs: rent with an annual escalator + renter's insurance
- **Federal income tax**: itemized-vs-standard with the SALT cap; only the marginal benefit *above*
  the standard deduction is credited (this avoids the common overstatement of the mortgage-interest
  deduction)
- **§121 primary-residence capital-gains exclusion** ($250K single / $500K MFJ) on the home sale
- **Dividend tax drag** on both portfolios each year
- Symmetric "invest the difference" for whichever side is cheaper each month
- Long-term capital-gains tax on the portfolios at liquidation
- Sell-at-horizon **or** hold-and-mark-to-market
- 1-D sensitivity sweeps over any numeric input

**Deliberate simplifications** (documented in [`TaxCalculator`](HousingAnalysis.Engine/Tax/TaxCalculator.cs)
and the tax constants):
- **State-tax itemization is out of scope** — too jurisdiction-specific. The state marginal rate is
  used only for the dividend drag.
- **Dividend drag uses a flat combined federal+state marginal rate** — no qualified-vs-ordinary
  distinction.
- **All closing costs are treated as cost basis** — conservative for the buyer and simpler to reason about.
- **Nominal dollars throughout** — inflation is captured as an input but the engine doesn't deflate
  results to real dollars (yet).

Year-dependent constants (SALT cap, §121 amounts) live in one place:
[`HousingAnalysis.Engine/Tax/TaxConstants.cs`](HousingAnalysis.Engine/Tax/TaxConstants.cs).

> ⚠️ This is a modeling tool for exploring trade-offs, **not** tax or investment advice. The
> simplifications above mean it will not match a CPA's return to the dollar. Use it to understand
> *direction and sensitivity*, then consult a professional for decisions.

## Project layout

```
HousingAnalysis.slnx                 Solution
├── HousingAnalysis.Engine/          Pure computation library (no I/O)
│   ├── Inputs/                       Scenario input records + validation
│   ├── Amortization/                 Fixed-rate mortgage schedule
│   ├── Tax/                          Deduction benefit, dividend drag, constants
│   ├── Simulation/                   Monthly simulator + per-month step helpers + ledger row
│   ├── Results/                      Annual roll-up + final SimulationResult
│   ├── Scenarios/                    JSON loading + run orchestration
│   ├── Sensitivity/                  1-D parameter sweep
│   └── Common/                       Money rounding + rate-conversion helpers
├── HousingAnalysis.Cli/             Console runner
│   ├── Output/                       Console table renderer + CSV exporter (shared columns)
│   └── examples/                     baseline.json, low-down.json
├── HousingAnalysis.Tests/           xUnit v3 tests (incl. golden-output tests)
└── ResearchRentVerseBuyAnalysis.md  The essay that motivated the project
```

The **Engine** has no I/O and no third-party dependencies — it's a clean library you could wrap in a
web API, a Blazor UI, or a notebook later. The **CLI** is a thin shell over it.

## Building and testing

```bash
dotnet build          # compile all three projects
dotnet test           # run the full test suite
```

The test suite includes **golden-output tests** that pin the baseline and low-down scenarios to exact
dollar figures, so any change that alters the numbers fails loudly — useful when refactoring. Unit
tests cover amortization, the tax calculator, PMI cancellation, the §121 exclusion, dividend drag,
and sensitivity-sweep monotonicity.

## Roadmap

Natural next steps, roughly in order of value:

- **Analytical depth** — 2-D sensitivity grids (heatmaps), multi-scenario side-by-side comparison,
  and a real-dollar (inflation-adjusted) view using the existing inflation input.
- **Monte Carlo** — stochastic stock returns and home appreciation with P10/P50/P90 outcomes and a
  probability-of-buyer-wins, instead of single point estimates.
- **Visualization** — HTML/SVG reports with wealth-over-time curves and sweep heatmaps.

## License

[MIT](LICENSE).
