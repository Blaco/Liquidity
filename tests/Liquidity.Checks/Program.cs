using Liquidity.Simulation;

var match = new Match();
ExpectThrows<ArgumentException>(() => match.ResolveStage(0, new Allocation(40m, 40m, 19m)));
ExpectThrows<ArgumentException>(() => match.ResolveStage(0, new Allocation(40.005m, 39.995m, 20m)));
ExpectThrows<ArgumentException>(() => match.ResolveStage(0, new Allocation(decimal.MaxValue, 1m, 1m)));
ExpectThrows<InvalidOperationException>(() => match.ResolveStage(1, new Allocation(40m, 40m, 20m)));
Require(match.Stage == 0 && match.PlayerBudget == 100m && match.Price(Asset.Credit) == 5m,
    "Rejected orders must preserve the opening state.");

Settlement first = match.ResolveStage(0, new Allocation(40m, 40m, 20m));
Require(first.PlayerBudget == 49.20m && first.RivalBudget == 58.70m, "Unexpected opening budgets.");
Require(first.Assets[(int)Asset.Credit].NextPrice == 5.03m, "Unexpected Credit repricing.");
Require(first.Winner is null && !first.IsTerminal, "Only the final settlement names a winner.");

Settlement second = match.ResolveStage(1, new Allocation(30m, 10m, 9.20m));
Require(second.Disruption == "Credit squeeze" && second.PlayerBudget == 43.56m && second.RivalBudget == 42.12m,
    "Unexpected squeeze settlement.");
Settlement third = match.ResolveStage(2, new Allocation(10m, 15m, 18.56m));
Require(third.Disruption is null && third.Assets.All(asset => asset.Liquidity == 1m),
    "The payout haircut must expire after the squeeze.");
Require(third.PlayerBudget == 81.08m && third.RivalBudget == 102.91m, "Unexpected recovery budgets.");

Settlement final = match.ResolveStage(3, new Allocation(10m, 30m, 41.08m));
Require(final.IsTerminal && final.Stage == Match.FinalStage && final.Winner == Seat.Rival,
    "Unexpected terminal result.");
ExpectThrows<InvalidOperationException>(() => match.ResolveStage(4, default));
Console.WriteLine("Simulation checks passed.");

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}

static void ExpectThrows<TException>(Action operation) where TException : Exception
{
    try
    {
        operation();
    }
    catch (TException)
    {
        return;
    }
    throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
}
