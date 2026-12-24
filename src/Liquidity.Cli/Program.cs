using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Liquidity.Simulation;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
try
{
    return args switch
    {
        ["demo"] => Replay(Path.Combine(AppContext.BaseDirectory, "credit-squeeze.json")),
        ["replay", var path] => Replay(path),
        ["play"] => Play(null),
        ["play", var path] => Play(path),
        _ => Usage()
    };
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException
    or JsonException or ArgumentException or InvalidOperationException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

static int Replay(string path)
{
    var replay = JsonSerializer.Deserialize<ReplayFile>(File.ReadAllText(path), ReplayFile.JsonOptions);
    if (replay is null || replay.Scenario != Match.ScenarioId || replay.Orders is null ||
        replay.Orders.Length != Match.FinalStage)
        throw new ArgumentException($"Expected a {Match.ScenarioId} replay with {Match.FinalStage} orders.");

    var match = new Match();
    var results = new List<Settlement>();
    foreach (ReplayOrder order in replay.Orders)
    {
        if (order is null)
            throw new ArgumentException("Replay orders must be objects.");

        results.Add(match.ResolveStage(order.Stage, new Allocation(order.Reserve, order.Credit, order.Venture)));
    }

    foreach (Settlement result in results)
        PrintSettlement(result);
    return 0;
}

static int Play(string? path)
{
    if (path is not null && File.Exists(path))
        throw new IOException($"Replay already exists at '{path}'.");

    var match = new Match();
    var orders = new List<ReplayOrder>();
    Console.WriteLine("Allocate the full budget each stage. A credit squeeze is scheduled for settlement 2.");
    while (!match.IsComplete)
    {
        Console.WriteLine($"Stage {match.Stage} | Your budget {match.PlayerBudget:F2} | Rival {match.RivalBudget:F2}");
        Console.WriteLine(string.Join(" | ", Enum.GetValues<Asset>().Select(asset => $"{asset} {match.Price(asset):F2}")));
        Console.Write("Spend on Reserve, Credit, Venture (e.g. 40 40 20): ");
        string? input = Console.ReadLine();
        if (input is null)
            return 1;
        string[] parts = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        const NumberStyles AmountStyle = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
        if (parts.Length != 3 || !decimal.TryParse(parts[0], AmountStyle, null, out decimal reserve)
            || !decimal.TryParse(parts[1], AmountStyle, null, out decimal credit)
            || !decimal.TryParse(parts[2], AmountStyle, null, out decimal venture))
        {
            Console.WriteLine("Enter three amounts in cents using a decimal point.");
            continue;
        }

        var allocation = new Allocation(reserve, credit, venture);
        if (!allocation.IsValidFor(match.PlayerBudget))
        {
            Console.WriteLine($"The three amounts must be nonnegative and add to {match.PlayerBudget:F2}.");
            continue;
        }

        int stage = match.Stage;
        Settlement result = match.ResolveStage(stage, allocation);
        orders.Add(new ReplayOrder { Stage = stage, Reserve = reserve, Credit = credit, Venture = venture });
        PrintSettlement(result);
    }

    if (path is not null)
    {
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
        JsonSerializer.Serialize(stream, new ReplayFile { Scenario = Match.ScenarioId, Orders = orders.ToArray() },
            ReplayFile.JsonOptions);
        Console.WriteLine($"Replay saved to {path}.");
    }
    return 0;
}

static void PrintSettlement(Settlement result)
{
    Console.WriteLine($"Settlement {result.Stage}{(result.IsTerminal ? " (final)" : "")}");
    if (result.Disruption is not null)
        Console.WriteLine($"  Disruption: {result.Disruption}");
    foreach (AssetSettlement asset in result.Assets)
    {
        Console.WriteLine($"  {asset.Asset,-7} {asset.PreviousPrice,6:F2} -> {asset.NextPrice,6:F2}" +
            $" | liquidity {asset.Liquidity:P0} | player {asset.PlayerPayout:F2} | rival {asset.RivalPayout:F2}");
    }
    Console.WriteLine($"  Includes base income {result.BaseIncome:F2} each.");
    Console.WriteLine($"  Player {result.PlayerBudget:F2} | Rival {result.RivalBudget:F2}");
    if (result.IsTerminal)
        Console.WriteLine(result.Winner is Seat winner ? $"Winner: {winner}" : "Tie");
    Console.WriteLine();
}

static int Usage()
{
    Console.Error.WriteLine("Usage: Liquidity.Cli demo | replay <file.json> | play [output.json]");
    return 2;
}

internal sealed class ReplayFile
{
    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true
    };

    public required string Scenario { get; init; }
    public required ReplayOrder[] Orders { get; init; }
}

internal sealed class ReplayOrder
{
    public required int Stage { get; init; }
    public required decimal Reserve { get; init; }
    public required decimal Credit { get; init; }
    public required decimal Venture { get; init; }
}
