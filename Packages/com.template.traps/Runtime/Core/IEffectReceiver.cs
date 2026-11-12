namespace Template.Traps.Core
{
    public interface IEffectReceiver
    {
        void ApplyEffect(string effectId, float duration, float tickInterval);
    }
}
