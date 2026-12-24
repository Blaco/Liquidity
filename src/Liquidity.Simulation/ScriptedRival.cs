namespace Liquidity.Simulation
{
    internal static class ScriptedRival
    {
        internal static Allocation Allocate(decimal budget)
        {
            decimal reserve = Match.RoundMoney(budget * 0.10m);
            decimal credit = Match.RoundMoney(budget * 0.30m);
            return new Allocation(reserve, credit, budget - reserve - credit);
        }
    }
}
