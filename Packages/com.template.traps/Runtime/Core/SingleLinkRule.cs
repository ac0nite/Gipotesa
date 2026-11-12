namespace Template.Traps.Core
{
    public sealed class SingleLinkRule : ILinkRule
    {
        public int MaxLinks => 1;

        public bool ShouldFire(int activeSignals, int totalSignals)
        {
            return activeSignals > 0;
        }
    }
}
