using System;

namespace Template.Traps.Core
{
    public sealed class EffectModule : IEffectModule
    {
        private readonly string _effectId;
        private readonly float _duration;
        private readonly float _tickInterval;

        public EffectModule(string effectId, float duration, float tickInterval = 0f)
        {
            _effectId = effectId ?? throw new ArgumentNullException(nameof(effectId));

            if (!(duration > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(duration));
            }

            if (!(tickInterval >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(tickInterval));
            }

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
