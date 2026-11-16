using NUnit.Framework;
using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TrapChainTests
    {
        [Test]
        public void TrapFiresAnotherTrapThroughSignal()
        {
            var bus = new TrapEventBus();
            var first = SensorTrap(bus, true);
            var second = LinkedTrap(bus, new AnyLinkRule(), false);
            var condition = new TestCondition();
            first.Sensor = condition;
            var damageable = new TestDamageable();
            second.Selector = SelectorWith(damageable);
            second.Damage = new TestDamageModule(10f);
            second.Connect(new DirectLink(first, second));

            condition.Stimulate();

            Assert.That(first.State, Is.EqualTo(TrapState.Triggered));
            Assert.That(second.State, Is.EqualTo(TrapState.Triggered));
            Assert.That(damageable.Hits, Is.EqualTo(1));
        }

        [Test]
        public void ClosedChainDoesNotLoop()
        {
            var bus = new TrapEventBus();
            var first = SensorTrap(bus, true);
            var second = LinkedTrap(bus, new AnyLinkRule(), true);
            var firstCondition = new TestCondition();
            var secondCondition = new TestCondition();
            first.Sensor = firstCondition;
            second.Sensor = secondCondition;
            var firstDamage = new TestDamageable();
            var secondDamage = new TestDamageable();
            first.Selector = SelectorWith(firstDamage);
            first.Damage = new TestDamageModule(10f);
            second.Selector = SelectorWith(secondDamage);
            second.Damage = new TestDamageModule(10f);
            first.Connect(new DirectLink(second, first));
            second.Connect(new DirectLink(first, second));

            firstCondition.Stimulate();
            secondCondition.Stimulate();

            Assert.That(first.State, Is.EqualTo(TrapState.Triggered));
            Assert.That(second.State, Is.EqualTo(TrapState.Triggered));
            Assert.That(firstDamage.Hits, Is.EqualTo(1));
            Assert.That(secondDamage.Hits, Is.EqualTo(1));

            for (var i = 0; i < 10; i++)
            {
                first.Tick(0.2f);
                second.Tick(0.2f);
            }

            Assert.That(first.State, Is.EqualTo(TrapState.Armed));
            Assert.That(second.State, Is.EqualTo(TrapState.Armed));
            Assert.That(firstDamage.Hits, Is.EqualTo(1));
            Assert.That(secondDamage.Hits, Is.EqualTo(1));
        }

        [Test]
        public void SameTickSignalBurstIsProcessedOncePerReceiver()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            var damageable = new TestDamageable();
            trap.Selector = SelectorWith(damageable);
            trap.Damage = new TestDamageModule(10f);
            trap.Connect(new DirectLink(activator, trap));

            activator.SetSignal(true);
            activator.SetSignal(false);
            activator.SetSignal(true);

            Assert.That(damageable.Hits, Is.EqualTo(1));

            trap.Tick(0.1f);
            activator.SetSignal(false);
            trap.Tick(1.0f);
            activator.SetSignal(true);

            Assert.That(damageable.Hits, Is.EqualTo(2));
        }

        [Test]
        public void SameTickSignalFlipDefersRetriggerToNextTick()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            var damageable = new TestDamageable();
            trap.Selector = SelectorWith(damageable);
            trap.Damage = new TestDamageModule(10f);
            trap.Connect(new DirectLink(activator, trap));

            activator.SetSignal(true);
            trap.Tick(1.0f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));

            activator.SetSignal(false);
            activator.SetSignal(true);
            Assert.That(damageable.Hits, Is.EqualTo(1));

            trap.Tick(0.1f);
            Assert.That(damageable.Hits, Is.EqualTo(2));
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        private static TestSelector SelectorWith(IDamageable damageable)
        {
            var selector = new TestSelector();
            selector.Add(damageable);
            return selector;
        }

        private static Trap SensorTrap(ITrapEventBus bus, bool keepOwnSensor)
        {
            return new Trap(new TrapConfig(0.5f, 0.5f, keepOwnSensor, new AnyLinkRule()), bus);
        }

        private static Trap LinkedTrap(ITrapEventBus bus, ILinkRule rule, bool keepOwnSensor)
        {
            return new Trap(new TrapConfig(0.5f, 0.5f, keepOwnSensor, rule), bus);
        }
    }
}
