using NUnit.Framework;
using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TrapFireTests
    {
        [Test]
        public void SensorTriggerDamagesTargetAndCyclesStates()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(SensorOnlyConfig(), bus);
            var condition = new TestCondition();
            trap.Sensor = condition;
            var damageable = new TestDamageable();
            trap.Selector = SelectorWith(damageable);
            trap.Damage = new TestDamageModule(10f);

            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));

            condition.Stimulate();

            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
            Assert.That(damageable.TotalDamage, Is.EqualTo(10f));
            Assert.That(damageable.Hits, Is.EqualTo(1));

            trap.Tick(0.4f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));

            trap.Tick(0.2f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Cooldown));
            Assert.That(trap.IsOn, Is.False);

            trap.Tick(0.5f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));
        }

        [Test]
        public void SensorRetriggersAfterCooldown()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(SensorOnlyConfig(), bus);
            var condition = new TestCondition();
            trap.Sensor = condition;
            var damageable = new TestDamageable();
            trap.Selector = SelectorWith(damageable);
            trap.Damage = new TestDamageModule(10f);

            condition.Stimulate();
            trap.Tick(1.0f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));

            condition.Stimulate();
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
            Assert.That(damageable.Hits, Is.EqualTo(2));
        }

        [Test]
        public void SensorStimulusDuringCooldownIsIgnored()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(SensorOnlyConfig(), bus);
            var condition = new TestCondition();
            trap.Sensor = condition;
            var damageable = new TestDamageable();
            trap.Selector = SelectorWith(damageable);
            trap.Damage = new TestDamageModule(10f);

            condition.Stimulate();
            trap.Tick(0.6f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Cooldown));

            condition.Stimulate();
            Assert.That(trap.State, Is.EqualTo(TrapState.Cooldown));
            Assert.That(damageable.Hits, Is.EqualTo(1));
        }

        [Test]
        public void TrapWithoutLinksFiresFromSensorWithoutKeepSensor()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(new TrapConfig(0.5f, 0.5f, false, new AnyLinkRule()), bus);
            var condition = new TestCondition();
            trap.Sensor = condition;

            condition.Stimulate();

            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void DisabledTrapIgnoresSensorAndStaysQuiet()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(SensorOnlyConfig(), bus);
            var condition = new TestCondition();
            trap.Sensor = condition;
            var damageable = new TestDamageable();
            trap.Selector = SelectorWith(damageable);
            trap.Damage = new TestDamageModule(10f);

            trap.Disable();
            condition.Stimulate();
            Assert.That(trap.State, Is.EqualTo(TrapState.Disabled));
            Assert.That(damageable.Hits, Is.EqualTo(0));

            trap.Enable();
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));
        }

        [Test]
        public void EffectModuleAppliesEffectToReceiver()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(SensorOnlyConfig(), bus);
            var condition = new TestCondition();
            trap.Sensor = condition;
            var receiver = new TestEffectReceiver();
            trap.Selector = SelectorWith(receiver);
            trap.Effect = new EffectModule("poison", 5f, 1f);

            condition.Stimulate();

            Assert.That(receiver.Applications, Is.EqualTo(1));
            Assert.That(receiver.LastEffectId, Is.EqualTo("poison"));
            Assert.That(receiver.LastDuration, Is.EqualTo(5f));
            Assert.That(receiver.LastTickInterval, Is.EqualTo(1f));
        }

        private static TestSelector SelectorWith(IDamageable damageable)
        {
            var selector = new TestSelector();
            selector.Add(damageable);
            return selector;
        }

        private static TestSelector SelectorWith(IEffectReceiver receiver)
        {
            var selector = new TestSelector();
            selector.Add(receiver);
            return selector;
        }

        private static TrapConfig SensorOnlyConfig()
        {
            return new TrapConfig(0.5f, 0.5f, true, new AnyLinkRule());
        }
    }
}
