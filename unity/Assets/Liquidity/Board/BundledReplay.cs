#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Liquidity.Simulation;
using UnityEngine;

namespace Liquidity.Board
{
    public static class BundledReplay
    {
        public static IReadOnlyList<Settlement> Run()
        {
            TextAsset asset = Resources.Load<TextAsset>("credit-squeeze");
            if (asset == null)
                throw new InvalidOperationException("The bundled credit squeeze replay is missing.");

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(asset.text));
            var serializer = new DataContractJsonSerializer(typeof(ReplayFile));
            var replay = (ReplayFile?)serializer.ReadObject(stream);
            if (replay?.Scenario != Match.ScenarioId || replay.Orders?.Length != Match.FinalStage)
                throw new InvalidDataException($"Expected the {Match.ScenarioId} replay.");

            var match = new Match();
            var results = new List<Settlement>();
            foreach (Order order in replay.Orders)
            {
                if (order == null)
                    throw new InvalidDataException("Replay contains an empty order.");
                results.Add(match.ResolveStage(order.Stage, new Allocation(order.Reserve, order.Credit, order.Venture)));
            }
            return results.AsReadOnly();
        }

        [DataContract]
        private sealed class ReplayFile
        {
            [DataMember(Name = "scenario", IsRequired = true)] public string? Scenario { get; set; }
            [DataMember(Name = "orders", IsRequired = true)] public Order[]? Orders { get; set; }
        }

        [DataContract]
        private sealed class Order
        {
            [DataMember(Name = "stage", IsRequired = true)] public int Stage { get; set; }
            [DataMember(Name = "reserve", IsRequired = true)] public decimal Reserve { get; set; }
            [DataMember(Name = "credit", IsRequired = true)] public decimal Credit { get; set; }
            [DataMember(Name = "venture", IsRequired = true)] public decimal Venture { get; set; }
        }
    }
}
