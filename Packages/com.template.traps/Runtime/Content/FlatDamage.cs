using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Content
{
    public sealed class FlatDamage : MonoBehaviour, IDamageModule
    {
        [SerializeField] private TrapProfile _profile;

        private void Awake()
        {
            if (_profile == null)
            {
                Debug.LogError($"{nameof(FlatDamage)} on {name}: {nameof(TrapProfile)} is missing", this);
            }
        }

        public void Apply(IDamageable target, Trap trap, ITrapEventBus events)
        {
            var amount = _profile != null ? _profile.DamageAmount : 0f;
            if (amount <= 0f)
            {
                return;
            }

            target.ApplyDamage(amount);
            events.Publish(new DamageAppliedEvent(trap, target, amount));
        }
    }
}
