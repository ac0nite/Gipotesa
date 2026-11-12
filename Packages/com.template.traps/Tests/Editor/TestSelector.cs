using System.Collections.Generic;
using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TestSelector : ITargetSelector
    {
        private readonly List<IDamageable> _damageables = new List<IDamageable>();
        private readonly List<IEffectReceiver> _receivers = new List<IEffectReceiver>();

        public void Add(IDamageable damageable)
        {
            _damageables.Add(damageable);
        }

        public void Add(IEffectReceiver receiver)
        {
            _receivers.Add(receiver);
        }

        public void CollectDamageables(ICollection<IDamageable> results)
        {
            foreach (var damageable in _damageables)
            {
                results.Add(damageable);
            }
        }

        public void CollectEffectReceivers(ICollection<IEffectReceiver> results)
        {
            foreach (var receiver in _receivers)
            {
                results.Add(receiver);
            }
        }
    }
}
