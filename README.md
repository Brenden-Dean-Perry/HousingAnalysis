# HousingAnalysis — Rent vs Buy Comparison Engine

Decide whether renting + investing the difference beats buying, on **net wealth at the horizon** rather than monthly payment.

The framing comes from [ResearchRentVerseBuyAnalysis.md](ResearchRentVerseBuyAnalysis.md):

> Rent + invested savings versus unrecoverable ownership costs + home equity + opportunity cost of tied-up capital.

## Run

```
dotnet run --project HousingAnalysis.Cli -- --scenario HousingAnalysis.Cli/examples/baseline.json
dotnet run --project HousingAnalysis.Cli -- --scenario HousingAnalysis.Cli/examples/low-down.json --csv ./out
dotnet run --project HousingAnalysis.Cli -- --scenario HousingAnalysis.Cli/examples/baseline.json \
    --sweep Investment.ExpectedNominalReturnPctAnnual --from 0 --to 12 --step 2
```

Flags:
- `--scenario <path>` — JSON scenario file. See `HousingAnalysis.Cli/examples/`.
- `--monthly` — dump full month-by-month ledger to console (defaults to annual summary only).
- `--csv <outdir>` — write `ledger-monthly.csv` + `summary-annual.csv` (+ `sensitivity.csv` if sweeping).
- `--sweep <dottedPath> --from X --to Y --step Z` — sensitivity sweep over one numeric input.

## Projects

- **`HousingAnalysis.Engine`** — pure library. Inputs, amortization, tax, simulation, results, sensitivity. No I/O.
- **`HousingAnalysis.Cli`** — console runner that loads a scenario, prints tables, exports CSV.
- **`HousingAnalysis.Tests`** — xunit.v3 tests including golden-output tests that pin baseline + low-down results.

## What's modeled

- Fixed-rate amortization (`MortgageSchedule`)
- Buyer monthly costs: principal, interest, property tax, insurance, HOA, maintenance, **PMI** (auto-cancels at 78% LTV based on original price), one-time improvements
- Renter monthly costs: rent (annual escalator), renter's insurance
- **Federal tax**: itemized-vs-standard with SALT cap; only the marginal benefit above the standard deduction is credited
- **§121 primary-residence cap gains exclusion** ($250K single / $500K MFJ) when selling after ≥ 2 years
- **Dividend tax drag** on both side-investment funds each December (combined federal + state marginal applied to dividend income)
- Side investment compounding for both renter and (when buyer pays less than renter in a given month) buyer
- Long-term cap gains tax on side investments at liquidation
- Sell-at-horizon vs hold-and-mark-to-market option
- 1-D sensitivity sweep on any numeric input via dotted path

## Tax simplifications (deliberate)

- **State itemization out of scope** — varies by jurisdiction. `MarginalStateRatePct` stacks only on dividend drag.
- **Dividend drag uses flat combined marginal** — no qualified-vs-ordinary distinction or LTCG-rate dividend treatment.
- **All closing costs treated as basis-eligible** — IRS rules carve out some deductibles, but this is conservative for buyer wealth and simpler to reason about.

Update constants for new tax years in [`HousingAnalysis.Engine/Tax/TaxConstants.cs`](HousingAnalysis.Engine/Tax/TaxConstants.cs).

## Writing a scenario

Copy [`HousingAnalysis.Cli/examples/baseline.json`](HousingAnalysis.Cli/examples/baseline.json) and adjust. Validation throws with a list of errors on `ScenarioRunner.LoadScenario` if anything is invalid.
