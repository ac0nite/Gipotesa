namespace Template.Traps.Core
{
    public sealed class AnyLinkRule : ILinkRule
    {
        public int MaxLinks { get; }

        public AnyLinkRule(int maxLinks = int.MaxValue)
        {
            MaxLinks = maxLinks;
        }

        public bool ShouldFire(int activeSignals, int totalSignals)
        {
            return activeSignals > 0;
        }
    }
}
