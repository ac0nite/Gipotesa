using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TestEffectReceiver : IEffectReceiver
    {
        public string LastEffectId { get; private set; }

        public float LastDuration { get; private set; }

        public float LastTickInterval { get; private set; }

        public int Applications { get; private set; }

        public void ApplyEffect(string effectId, float duration, float tickInterval)
        {
            LastEffectId = effectId;
            LastDuration = duration;
            LastTickInterval = tickInterval;
            Applications++;
        }
    }
}
