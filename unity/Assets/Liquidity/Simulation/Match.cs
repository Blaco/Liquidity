#nullable enable
using System;

namespace Liquidity.Simulation
{
    public sealed class Match
    {
        public const string ScenarioId = "credit-squeeze-v1";
        public const int FinalStage = 4;
        public const int SqueezeStage = 2;
        private const decimal BaseIncome = 20m;

        private static readonly Asset[] Assets = { Asset.Reserve, Asset.Credit, Asset.Venture };
        private static readonly decimal[] InitialPrices = { 1m, 5m, 10m };
        private static readonly decimal[] CashPerUnit = { 0.15m, 1.80m, 4.40m };
        private static readonly decimal[] Sensitivity = { 0m, 0.30m, 0.60m };
        private static readonly decimal[] SqueezePrice = { 1m, 0.80m, 0.65m };
        private static readonly decimal[] SqueezeLiquidity = { 1m, 0.55m, 0.25m };

        private decimal[] prices = (decimal[])InitialPrices.Clone();
        private decimal[] playerHoldings = new decimal[Assets.Length];
        private decimal[] rivalHoldings = new decimal[Assets.Length];

        public int Stage { get; private set; }
        public decimal PlayerBudget { get; private set; } = 100m;
        public decimal RivalBudget { get; private set; } = 100m;
        public bool IsComplete => Stage == FinalStage;

        public decimal Price(Asset asset) => prices[(int)asset];

        public Settlement ResolveStage(int expectedStage, Allocation playerOrder)
        {
            if (IsComplete)
                throw new InvalidOperationException("The match has settled.");
            if (expectedStage != Stage)
                throw new InvalidOperationException($"Expected an order for stage {Stage}.");
            if (!playerOrder.IsValidFor(PlayerBudget))
                throw new ArgumentException($"Allocate the entire {PlayerBudget:F2} budget in cents.", nameof(playerOrder));

            // Both seats buy at the opening prices. The rival only reads its own budget.
            var rivalOrder = ScriptedRival.Allocate(RivalBudget);
            int nextStage = Stage + 1;
            bool squeeze = nextStage == SqueezeStage;
            decimal totalSpend = PlayerBudget + RivalBudget;
            var nextPrices = new decimal[Assets.Length];
            var nextPlayerHoldings = new decimal[Assets.Length];
            var nextRivalHoldings = new decimal[Assets.Length];
            var assetSettlements = new AssetSettlement[Assets.Length];

            foreach (Asset asset in Assets)
            {
                int index = (int)asset;
                decimal playerSpend = playerOrder.For(asset);
                decimal rivalSpend = rivalOrder.For(asset);
                nextPlayerHoldings[index] = playerHoldings[index] + playerSpend / prices[index];
                nextRivalHoldings[index] = rivalHoldings[index] + rivalSpend / prices[index];

                decimal flow = (playerSpend + rivalSpend) / totalSpend - 1m / Assets.Length;
                decimal repriced = prices[index] * (1m + Sensitivity[index] * flow);
                nextPrices[index] = Math.Max(0.01m, RoundMoney(repriced * (squeeze ? SqueezePrice[index] : 1m)));

                decimal liquidity = squeeze ? SqueezeLiquidity[index] : 1m;
                assetSettlements[index] = new AssetSettlement(asset, prices[index], nextPrices[index], liquidity,
                    RoundMoney(nextPlayerHoldings[index] * CashPerUnit[index] * liquidity),
                    RoundMoney(nextRivalHoldings[index] * CashPerUnit[index] * liquidity));
            }

            var result = new Settlement(nextStage, nextStage == FinalStage,
                squeeze ? "Credit squeeze" : null, assetSettlements, BaseIncome);

            prices = nextPrices;
            playerHoldings = nextPlayerHoldings;
            rivalHoldings = nextRivalHoldings;
            PlayerBudget = result.PlayerBudget;
            RivalBudget = result.RivalBudget;
            Stage = nextStage;
            return result;
        }

        // Each asset's contribution is rounded before summing the settlement.
        internal static decimal RoundMoney(decimal amount) =>
            Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }
}
