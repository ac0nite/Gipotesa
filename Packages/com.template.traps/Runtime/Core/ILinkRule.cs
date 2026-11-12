namespace Template.Traps.Core
{
    public interface ILinkRule
    {
        int MaxLinks { get; }

        bool ShouldFire(int activeSignals, int totalSignals);
    }
}
