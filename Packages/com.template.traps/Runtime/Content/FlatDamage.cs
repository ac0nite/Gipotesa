using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Content
{
    public sealed class FlatDamage : MonoBehaviour, IDamageModule
    {
        [Tooltip("Тот же Trap Profile, что и у NetworkTrap на этом объекте: "
            + "валидатор ловит расхождение. Урон читается из поля Damage Amount.")]
        [SerializeField] [RequiredReference] private TrapProfile _profile;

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

        private void Awake()
        {
            RequiredReferences.Check(this);
        }
    }
}
