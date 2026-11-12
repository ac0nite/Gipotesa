using System;
using System.Collections.Generic;

namespace Template.Traps.Core
{
    public sealed class EffectReceiver : IEffectReceiver
    {
        private struct PendingEvent
        {
            public string EffectId;
            public bool IsTick;
        }

        private readonly ITrapEventBus _events;
        private readonly List<ActiveEffect> _effects = new List<ActiveEffect>();
        private readonly List<PendingEvent> _pending = new List<PendingEvent>();

        public IReadOnlyList<ActiveEffect> ActiveEffects => _effects;

        public EffectReceiver(ITrapEventBus events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        public bool IsActive(string effectId)
        {
            return IndexOf(effectId) >= 0;
        }

        public void ApplyEffect(string effectId, float duration, float tickInterval)
        {
            if (effectId == null)
            {
                throw new ArgumentNullException(nameof(effectId));
            }

            if (!(duration > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(duration));
            }

            if (!(tickInterval >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(tickInterval));
            }

            var index = IndexOf(effectId);
            var effect = new ActiveEffect(effectId, duration, tickInterval);
            if (index >= 0)
            {
                _effects[index] = effect;
                return;
            }

            _effects.Add(effect);
        }

        public bool RemoveEffect(string effectId)
        {
            var index = IndexOf(effectId);
            if (index < 0)
            {
                return false;
            }

            _effects.RemoveAt(index);
            _events.Publish(new EffectRemovedEvent(this, effectId));
            return true;
        }

        public void Tick(float deltaTime)
        {
            for (var i = _effects.Count - 1; i >= 0; i--)
            {
                Advance(i, deltaTime);
            }

            DrainPending();
        }

        private void Advance(int index, float deltaTime)
        {
            var effect = _effects[index];
            effect.Remaining -= deltaTime;

            if (effect.TickInterval > 0f)
            {
                effect.NextTick -= deltaTime;
                while (effect.NextTick <= 0f && effect.NextTick <= effect.Remaining)
                {
                    effect.NextTick += effect.TickInterval;
                    _pending.Add(new PendingEvent { EffectId = effect.EffectId, IsTick = true });
                }
            }

            if (effect.Remaining <= 0f)
            {
                _effects.RemoveAt(index);
                _pending.Add(new PendingEvent { EffectId = effect.EffectId, IsTick = false });
            }
            else
            {
                _effects[index] = effect;
            }
        }

        private void DrainPending()
        {
            while (_pending.Count > 0)
            {
                var pending = _pending[0];
                _pending.RemoveAt(0);
                if (pending.IsTick)
                {
                    _events.Publish(new EffectTickedEvent(this, pending.EffectId));
                }
                else
                {
                    _events.Publish(new EffectRemovedEvent(this, pending.EffectId));
                }
            }
        }

        private int IndexOf(string effectId)
        {
            for (var i = 0; i < _effects.Count; i++)
            {
                if (_effects[i].EffectId == effectId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
