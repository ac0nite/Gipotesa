namespace Template.Traps.Core
{
    public sealed class AllLinkRule : ILinkRule
    {
        public AllLinkRule(int maxLinks = int.MaxValue)
        {
            MaxLinks = maxLinks;
        }

        public int MaxLinks { get; }

        public bool ShouldFire(int activeSignals, int totalSignals)
        {
            return totalSignals > 0 && activeSignals == totalSignals;
        }
    }
}
