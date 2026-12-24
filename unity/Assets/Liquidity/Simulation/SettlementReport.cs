using System.Globalization;
using System.IO;

namespace Liquidity.Simulation
{
    public static class SettlementReport
    {
        public static void Write(TextWriter output, Settlement result)
        {
            output.WriteLine(FormattableStringInvariant(
                $"Settlement {result.Stage}{(result.IsTerminal ? " (final)" : "")}"));
            if (result.Disruption != null)
                output.WriteLine($"  Disruption: {result.Disruption}");

            foreach (AssetSettlement asset in result.Assets)
            {
                output.WriteLine(FormattableStringInvariant(
                    $"  {asset.Asset,-7} {asset.PreviousPrice,6:F2} -> {asset.NextPrice,6:F2} | liquidity {asset.Liquidity:P0} | player {asset.PlayerPayout:F2} | rival {asset.RivalPayout:F2}"));
            }

            output.WriteLine(FormattableStringInvariant($"  Includes base income {result.BaseIncome:F2} each."));
            output.WriteLine(FormattableStringInvariant(
                $"  Player {result.PlayerBudget:F2} | Rival {result.RivalBudget:F2}"));
            if (result.IsTerminal)
                output.WriteLine(result.Winner is Seat winner ? $"Winner: {winner}" : "Tie");
            output.WriteLine();
        }

        private static string FormattableStringInvariant(System.FormattableString line) =>
            line.ToString(CultureInfo.InvariantCulture);
    }
}
