namespace Template.Traps.Core
{
    public sealed class AnyLinkRule : ILinkRule
    {
        public AnyLinkRule(int maxLinks = int.MaxValue)
        {
            MaxLinks = maxLinks;
        }

        public int MaxLinks { get; }

        public bool ShouldFire(int activeSignals, int totalSignals)
        {
            return activeSignals > 0;
        }
    }
}
