namespace Template.Traps.Core
{
    public sealed class AllLinkRule : ILinkRule
    {
        public int MaxLinks { get; }

        public AllLinkRule(int maxLinks = int.MaxValue)
        {
            MaxLinks = maxLinks;
        }

        public bool ShouldFire(int activeSignals, int totalSignals)
        {
            return totalSignals > 0 && activeSignals == totalSignals;
        }
    }
}
