using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TestEffectModule : IEffectModule
    {
        private readonly string _effectId;
        private readonly float _duration;
        private readonly float _tickInterval;

        public TestEffectModule(string effectId, float duration, float tickInterval)
        {
            _effectId = effectId;
            _duration = duration;
            _tickInterval = tickInterval;
        }

        public void Apply(IEffectReceiver receiver, Trap trap, ITrapEventBus events)
        {
            receiver.ApplyEffect(_effectId, _duration, _tickInterval);
            events.Publish(new EffectAppliedEvent(trap, receiver, _effectId, _duration));
        }
    }
}
