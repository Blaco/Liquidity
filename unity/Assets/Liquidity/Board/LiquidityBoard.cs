#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using Liquidity.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace Liquidity.Board
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(UIDocument))]
    public sealed class LiquidityBoard : MonoBehaviour
    {
        private static readonly Asset[] Assets = { Asset.Reserve, Asset.Credit, Asset.Venture };
        private static readonly string[] Descriptions =
        {
            "Stable in the credit squeeze",
            "Moderate payout and squeeze exposure",
            "High payout and squeeze exposure"
        };

        private readonly TextField[] amounts = new TextField[Assets.Length];
        private Match match = new Match();
        private Settlement? latest;
        private IReadOnlyList<Settlement>? replay;
        private int replayStage;
        private VisualElement page = null!;
        private Label feedback = null!;
        private Button commit = null!;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            StyleSheet style = Resources.Load<StyleSheet>("LiquidityBoard");
            if (style != null && !root.styleSheets.Contains(style))
                root.styleSheets.Add(style);
            var scroll = new ScrollView { name = "board-scroll" };
            scroll.AddToClassList("scroll");
            page = new VisualElement();
            page.AddToClassList("page");
            scroll.Add(page);
            root.Add(scroll);
            Render();
        }

        private void Render()
        {
            page.Clear();
            var heading = new VisualElement();
            heading.AddToClassList("heading");
            heading.Add(Label("Liquidity", "title"));
            var actions = new VisualElement();
            actions.AddToClassList("actions");
            actions.Add(new Button(StartMatch) { text = "New match" });
            var replayButton = new Button(StartReplay) { text = "Bundled replay", name = "start-replay" };
            actions.Add(replayButton);
            heading.Add(actions);
            page.Add(heading);

            feedback = Label("", "error");
            feedback.style.display = DisplayStyle.None;

            if (replay != null)
            {
                page.Add(Label($"Replay  /  {replayStage + 1} of {replay.Count}", "subtitle"));
                AddSettlement(replay[replayStage]);
                if (replayStage + 1 < replay.Count)
                    page.Add(new Button(AdvanceReplay) { text = "Next settlement", name = "next-settlement" });
            }
            else
            {
                if (!match.IsComplete)
                    AddAllocation();
                if (latest != null)
                    AddSettlement(latest);
            }
            page.Add(feedback);
        }

        private void AddAllocation()
        {
            page.Add(Label($"Round {match.Stage + 1} of {Match.FinalStage}", "subtitle"));
            var budget = new VisualElement();
            budget.AddToClassList("budget");
            budget.Add(Label($"Your budget  {Money(match.PlayerBudget)}", "budget-value"));
            budget.Add(Label($"Rival budget  {Money(match.RivalBudget)}", "muted"));
            page.Add(budget);
            if (match.Stage < Match.SqueezeStage)
                page.Add(Label(match.Stage == Match.SqueezeStage - 1
                    ? "Credit squeeze at the end of this round."
                    : $"Credit squeeze at the end of round {Match.SqueezeStage}.", "warning"));

            var cards = new VisualElement();
            cards.AddToClassList("cards");
            foreach (Asset asset in Assets)
            {
                int index = (int)asset;
                var card = new VisualElement();
                card.AddToClassList("card");
                card.Add(Label(asset.ToString(), "card-title"));
                card.Add(Label($"{Money(match.Price(asset))} per unit", "price"));
                card.Add(Label(Descriptions[index], "muted"));
                var input = new TextField("Spend") { value = "0.00", name = $"spend-{asset}" };
                input.RegisterValueChangedCallback(_ => UpdateAllocation());
                amounts[index] = input;
                card.Add(input);
                cards.Add(card);
            }
            page.Add(cards);

            var controls = new VisualElement();
            controls.AddToClassList("controls");
            commit = new Button(Commit) { text = "Commit allocation", name = "commit-allocation" };
            commit.AddToClassList("primary");
            controls.Add(commit);
            controls.Add(new Button(FillVenture) { text = "Put remainder in Venture" });
            page.Add(controls);
            UpdateAllocation();
        }

        private void AddSettlement(Settlement result)
        {
            var panel = new VisualElement();
            panel.AddToClassList("settlement");
            string title = result.IsTerminal ? "Final settlement" : $"Settlement {result.Stage}";
            panel.Add(Label(title, "card-title"));
            if (result.Disruption != null)
                panel.Add(Label(result.Disruption, "warning"));

            var recap = new VisualElement();
            recap.AddToClassList("recap");
            AddRecapRow(recap, "Asset", "Price change", "Liquidity", "You", "Rival", true);
            foreach (AssetSettlement asset in result.Assets)
            {
                AddRecapRow(recap, asset.Asset.ToString(),
                    $"{Money(asset.PreviousPrice)} → {Money(asset.NextPrice)}",
                    asset.Liquidity.ToString("0%", CultureInfo.InvariantCulture),
                    Money(asset.PlayerPayout), Money(asset.RivalPayout), false);
            }
            panel.Add(recap);
            panel.Add(Label($"Base income  +{Money(result.BaseIncome)} each", "muted"));
            panel.Add(Label($"You  {Money(result.PlayerBudget)}     Rival  {Money(result.RivalBudget)}", "budget-value"));
            if (result.IsTerminal)
            {
                panel.Add(Label(result.Winner switch
                {
                    Seat.Player => "You win",
                    Seat.Rival => "Rival wins",
                    _ => "Tie"
                }, "result"));
            }
            page.Add(panel);
        }

        private void UpdateAllocation()
        {
            const NumberStyles format = NumberStyles.AllowDecimalPoint;
            if (!decimal.TryParse(amounts[0].value, format, CultureInfo.InvariantCulture, out decimal reserve) ||
                !decimal.TryParse(amounts[1].value, format, CultureInfo.InvariantCulture, out decimal credit) ||
                !decimal.TryParse(amounts[2].value, format, CultureInfo.InvariantCulture, out decimal venture) ||
                reserve > match.PlayerBudget || credit > match.PlayerBudget || venture > match.PlayerBudget ||
                reserve != Math.Round(reserve, 2) || credit != Math.Round(credit, 2) || venture != Math.Round(venture, 2))
            {
                commit.text = "Enter valid amounts in cents";
                commit.SetEnabled(false);
                return;
            }

            decimal remaining = match.PlayerBudget - reserve - credit - venture;
            commit.text = remaining == 0m ? "Commit allocation"
                : remaining > 0m ? $"Unallocated  {Money(remaining)}"
                : $"Over budget  {Money(-remaining)}";
            commit.SetEnabled(remaining == 0m);
        }

        private void FillVenture()
        {
            const NumberStyles format = NumberStyles.AllowDecimalPoint;
            if (decimal.TryParse(amounts[0].value, format, CultureInfo.InvariantCulture, out decimal reserve) &&
                decimal.TryParse(amounts[1].value, format, CultureInfo.InvariantCulture, out decimal credit) &&
                reserve <= match.PlayerBudget && credit <= match.PlayerBudget - reserve)
                amounts[2].value = Money(match.PlayerBudget - reserve - credit);
        }

        private void Commit()
        {
            var allocation = new Allocation(
                decimal.Parse(amounts[0].value, CultureInfo.InvariantCulture),
                decimal.Parse(amounts[1].value, CultureInfo.InvariantCulture),
                decimal.Parse(amounts[2].value, CultureInfo.InvariantCulture));
            latest = match.ResolveStage(match.Stage, allocation);
            Render();
        }

        private void StartMatch()
        {
            match = new Match();
            latest = null;
            replay = null;
            Render();
        }

        private void StartReplay()
        {
            try
            {
                replay = BundledReplay.Run();
                replayStage = 0;
                Render();
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                feedback.text = "The bundled replay could not be loaded.";
                feedback.style.display = DisplayStyle.Flex;
            }
        }

        private void AdvanceReplay()
        {
            replayStage++;
            Render();
        }

        private static void AddRecapRow(VisualElement recap, string asset, string price,
            string liquidity, string player, string rival, bool heading)
        {
            var row = new VisualElement();
            row.AddToClassList("recap-row");
            foreach (string value in new[] { asset, price, liquidity, player, rival })
            {
                Label cell = Label(value, heading ? "muted" : "recap-value");
                cell.AddToClassList("recap-cell");
                row.Add(cell);
            }
            recap.Add(row);
        }

        private static Label Label(string text, string style)
        {
            var label = new Label(text);
            label.AddToClassList(style);
            return label;
        }

        private static string Money(decimal amount) => amount.ToString("F2", CultureInfo.InvariantCulture);
    }
}
