namespace Template.Traps.Core
{
    public sealed class EffectModule : IEffectModule
    {
        private readonly float _duration;
        private readonly string _effectId;
        private readonly float _tickInterval;

        public EffectModule(string effectId, float duration, float tickInterval = 0f)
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
