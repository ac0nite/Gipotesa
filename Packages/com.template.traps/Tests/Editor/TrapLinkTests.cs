using NUnit.Framework;
using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TrapLinkTests
    {
        [Test]
        public void LinkedTrapInSignalOnlyModeIgnoresOwnSensor()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            var condition = new TestCondition();
            trap.Sensor = condition;
            trap.Connect(new DirectLink(activator, trap));

            condition.Stimulate();
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));

            activator.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void LinkedTrapWithKeepSensorFiresFromSensorToo()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), true);
            var condition = new TestCondition();
            trap.Sensor = condition;
            trap.Connect(new DirectLink(activator, trap));

            condition.Stimulate();
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void AllRuleWaitsForEverySource()
        {
            var bus = new TrapEventBus();
            var first = new TrapActivator(bus);
            var second = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AllLinkRule(), false);
            trap.Connect(new DirectLink(first, trap));
            trap.Connect(new DirectLink(second, trap));

            first.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));

            second.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void AnyRuleFiresOnFirstActiveSource()
        {
            var bus = new TrapEventBus();
            var first = new TrapActivator(bus);
            var second = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            trap.Connect(new DirectLink(first, trap));
            trap.Connect(new DirectLink(second, trap));

            second.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void SignalTurningOffDoesNotRetriggerUntilNewEdge()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            trap.Connect(new DirectLink(activator, trap));

            activator.SetSignal(true);
            trap.Tick(1.0f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));

            activator.SetSignal(false);
            trap.Tick(0.1f);
            activator.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void SingleLinkRuleRejectsSecondLink()
        {
            var bus = new TrapEventBus();
            var trap = LinkedTrap(bus, new SingleLinkRule(), false);
            var first = new TrapActivator(bus);
            var second = new TrapActivator(bus);

            Assert.That(trap.Connect(new DirectLink(first, trap)), Is.True);
            Assert.That(trap.Connect(new DirectLink(second, trap)), Is.False);
        }

        [Test]
        public void ConnectRejectsLinkForAnotherReceiver()
        {
            var bus = new TrapEventBus();
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            var other = LinkedTrap(bus, new AnyLinkRule(), false);
            var activator = new TrapActivator(bus);

            Assert.That(trap.Connect(new DirectLink(activator, other)), Is.False);
        }

        [Test]
        public void TrapWithoutRuleRejectsLinks()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(new TrapConfig(0.5f, 0.5f, true, null), bus);
            var activator = new TrapActivator(bus);

            Assert.That(trap.Connect(new DirectLink(activator, trap)), Is.False);
        }

        [Test]
        public void DisconnectStopsSignalsAndDropsSourceState()
        {
            var bus = new TrapEventBus();
            var first = new TrapActivator(bus);
            var second = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AllLinkRule(), false);
            var firstLink = new DirectLink(first, trap);
            var secondLink = new DirectLink(second, trap);
            trap.Connect(firstLink);
            trap.Connect(secondLink);

            first.SetSignal(true);
            second.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
            trap.Tick(1.0f);

            trap.Disconnect(secondLink);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));

            second.SetSignal(false);
            second.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));
        }

        [Test]
        public void DisconnectUnsubscribesFromSource()
        {
            var bus = new TrapEventBus();
            var source = new TestSignalSource();
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            var link = new DirectLink(source, trap);
            trap.Connect(link);
            Assert.That(source.SubscriberCount, Is.EqualTo(1));

            trap.Disconnect(link);
            Assert.That(source.SubscriberCount, Is.EqualTo(0));

            trap.Connect(link);
            Assert.That(source.SubscriberCount, Is.EqualTo(1));

            source.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void EnableWithActiveSignalFiresImmediately()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false, HeldSignalPolicy.FireOnEnable);
            trap.Connect(new DirectLink(activator, trap));
            activator.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
            trap.Tick(1.0f);

            trap.Disable();
            trap.Enable();

            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void EnableWithHeldSignalDoesNotFireWithoutPolicy()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            trap.Connect(new DirectLink(activator, trap));
            activator.SetSignal(true);
            trap.Tick(1.0f);

            trap.Disable();
            trap.Enable();

            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));
        }

        [Test]
        public void HeldSignalDoesNotRetriggerAfterCooldown()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);
            var damageable = new TestDamageable();
            var selector = new TestSelector();
            selector.Add(damageable);
            trap.Selector = selector;
            trap.Damage = new TestDamageModule(10f);
            trap.Connect(new DirectLink(activator, trap));

            activator.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));

            trap.Tick(1.0f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));

            trap.Tick(1.0f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Armed));
            Assert.That(damageable.Hits, Is.EqualTo(1));
        }

        [Test]
        public void HeldSignalRetriggersAfterCooldownWhenPolicyAllows()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false, HeldSignalPolicy.RetriggerWhileHeld);
            var damageable = new TestDamageable();
            var selector = new TestSelector();
            selector.Add(damageable);
            trap.Selector = selector;
            trap.Damage = new TestDamageModule(10f);
            trap.Connect(new DirectLink(activator, trap));

            activator.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));

            trap.Tick(1.0f);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
            Assert.That(damageable.Hits, Is.EqualTo(2));

            trap.Tick(1.0f);
            Assert.That(damageable.Hits, Is.EqualTo(3));
        }

        [Test]
        public void NewlyConnectedTrapSeesCurrentSignalState()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            activator.SetSignal(true);
            var trap = LinkedTrap(bus, new AnyLinkRule(), false);

            trap.Connect(new DirectLink(activator, trap));

            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        private static Trap LinkedTrap(ITrapEventBus bus, ILinkRule rule, bool keepOwnSensor,
            HeldSignalPolicy heldSignalPolicy = HeldSignalPolicy.None)
        {
            return new Trap(new TrapConfig(0.5f, 0.5f, keepOwnSensor, rule, heldSignalPolicy), bus);
        }
    }
}
