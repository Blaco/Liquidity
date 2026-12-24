#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Liquidity.Simulation
{
    public enum Asset
    {
        Reserve,
        Credit,
        Venture
    }

    public enum Seat
    {
        Player,
        Rival
    }

    public readonly struct Allocation
    {
        public Allocation(decimal reserve, decimal credit, decimal venture)
        {
            Reserve = reserve;
            Credit = credit;
            Venture = venture;
        }

        public decimal Reserve { get; }
        public decimal Credit { get; }
        public decimal Venture { get; }

        public decimal For(Asset asset) => asset switch
        {
            Asset.Reserve => Reserve,
            Asset.Credit => Credit,
            Asset.Venture => Venture,
            _ => throw new ArgumentOutOfRangeException(nameof(asset))
        };

        public bool IsValidFor(decimal budget) =>
            IsCurrencyAmount(Reserve, budget) &&
            IsCurrencyAmount(Credit, budget - Reserve) &&
            IsCurrencyAmount(Venture, budget - Reserve - Credit) &&
            Reserve + Credit + Venture == budget;

        private static bool IsCurrencyAmount(decimal amount, decimal available) =>
            amount >= 0m && amount <= available && amount == Math.Round(amount, 2);
    }

    public sealed class AssetSettlement
    {
        internal AssetSettlement(Asset asset, decimal previousPrice, decimal nextPrice,
            decimal liquidity, decimal playerPayout, decimal rivalPayout)
        {
            Asset = asset;
            PreviousPrice = previousPrice;
            NextPrice = nextPrice;
            Liquidity = liquidity;
            PlayerPayout = playerPayout;
            RivalPayout = rivalPayout;
        }

        public Asset Asset { get; }
        public decimal PreviousPrice { get; }
        public decimal NextPrice { get; }
        public decimal Liquidity { get; }
        public decimal PlayerPayout { get; }
        public decimal RivalPayout { get; }
    }

    public sealed class Settlement
    {
        internal Settlement(int stage, bool isTerminal, string? disruption,
            AssetSettlement[] assets, decimal baseIncome)
        {
            Stage = stage;
            IsTerminal = isTerminal;
            Disruption = disruption;
            Assets = Array.AsReadOnly(assets);
            BaseIncome = baseIncome;
            PlayerBudget = baseIncome + assets.Sum(asset => asset.PlayerPayout);
            RivalBudget = baseIncome + assets.Sum(asset => asset.RivalPayout);
        }

        public int Stage { get; }
        public bool IsTerminal { get; }
        public string? Disruption { get; }
        public IReadOnlyList<AssetSettlement> Assets { get; }
        public decimal BaseIncome { get; }
        public decimal PlayerBudget { get; }
        public decimal RivalBudget { get; }
        public Seat? Winner => !IsTerminal || PlayerBudget == RivalBudget
            ? (Seat?)null
            : PlayerBudget > RivalBudget ? Seat.Player : Seat.Rival;
    }
}
