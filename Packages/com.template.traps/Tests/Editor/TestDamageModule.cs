using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TestDamageModule : IDamageModule
    {
        private readonly float _amount;

        public TestDamageModule(float amount)
        {
            _amount = amount;
        }

        public void Apply(IDamageable target, Trap trap, ITrapEventBus events)
        {
            target.ApplyDamage(_amount);
            events.Publish(new DamageAppliedEvent(trap, target, _amount));
        }
    }
}
