# Liquidity

Liquidity is a turn-based strategy game about turning a portfolio into buying power. The first scenario pits you against a scripted rival through four purchasing rounds and a scheduled credit squeeze.

## Run it

Install the .NET 9 SDK. Run these commands from the repository root.

```text
dotnet build
dotnet run --project src/Liquidity.Cli -- demo
dotnet run --project src/Liquidity.Cli -- play my-match.json
dotnet run --project src/Liquidity.Cli -- replay my-match.json
```

The demo plays [the checked-in replay](unity/Assets/Resources/credit-squeeze.json). Use `play` without a filename for a match you do not need to record. A replay file stores the scenario and the player's exact orders. The rival and disruption are deterministic. Settlement prints the asset prices, each asset's pay-out, and both budgets, including the final result.

## Rules for the first scenario

- Both seats start with 100. At stages 0 through 3, each spends its entire budget in cents across Reserve, Credit, and Venture. Both portfolios buy fractional units at the opening prices; the scripted rival allocates approximately 10%, 30%, and 60% independently of the player's order.
- Both portfolios retain their holdings. At the end of each round, spending share reprices Credit and Venture around a one-third neutral share. Reserve stays at 1.00.
- Each holding pays a fixed amount per unit: 0.15 for Reserve, 1.80 for Credit, and 4.40 for Venture. Multiply by the scheduled liquidity factor, round each asset's payout to cents, then add 20 base income. Current purchase prices affect the units bought; the per-unit payouts are independent of those prices.
- On entry to stage 2, the squeeze cuts Credit and Venture prices by 20% and 35% after the demand adjustment. On that settlement their payout factors fall to 55% and 25%, respectively. Those factors return to 100% on the next settlement. The repriced assets keep their new prices as the starting point for subsequent updates.
- Stage 4 is final settlement. The higher spendable budget wins. Equal budgets tie.

The simulation targets .NET Standard 2.1 and has no Unity dependency. The .NET 9 CLI handles the interactive match and replay format. Run `dotnet run --project tests/Liquidity.Checks` to exercise the core rules without extra test packages.

See [CONTRIBUTING.md](CONTRIBUTING.md) for the GitHub branch, review, and agent handoff workflow.

## Unity board

Open the `unity` project with Unity **6000.7.0f1**, open `Assets/Liquidity/Board.unity`, and enter Play Mode. Allocate each round's budget in the three asset cards. The board lists the previous settlement, including payouts and shocks. **Bundled replay** steps through the four recorded settlements. **New match** returns to a fresh game.

The .NET project links the same simulation source Unity compiles. The bundled replay is a single JSON asset used by both clients. Close the project's interactive Editor before running the batch comparison.

```powershell
./tools/Test-UnityReplay.ps1 -UnityEditor 'C:/path/to/Unity.exe'
```

The command compares every settlement, including price changes, liquidity, payouts, budgets, and winner. It writes the Unity report and log to `unity/Logs/`.

See [the Gemini handoff prompt](docs/gemini-handoff.md) for repository onboarding and the current design context.
