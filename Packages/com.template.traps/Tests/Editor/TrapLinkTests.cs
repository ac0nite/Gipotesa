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
            var activator = new Activator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), keepOwnSensor: false);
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
            var activator = new Activator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), keepOwnSensor: true);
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
            var first = new Activator(bus);
            var second = new Activator(bus);
            var trap = LinkedTrap(bus, new AllLinkRule(), keepOwnSensor: false);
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
            var first = new Activator(bus);
            var second = new Activator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), keepOwnSensor: false);
            trap.Connect(new DirectLink(first, trap));
            trap.Connect(new DirectLink(second, trap));

            second.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void SignalTurningOffDoesNotRetriggerUntilNewEdge()
        {
            var bus = new TrapEventBus();
            var activator = new Activator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), keepOwnSensor: false);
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
            var trap = LinkedTrap(bus, new SingleLinkRule(), keepOwnSensor: false);
            var first = new Activator(bus);
            var second = new Activator(bus);

            Assert.That(trap.Connect(new DirectLink(first, trap)), Is.True);
            Assert.That(trap.Connect(new DirectLink(second, trap)), Is.False);
        }

        [Test]
        public void ConnectRejectsLinkForAnotherReceiver()
        {
            var bus = new TrapEventBus();
            var trap = LinkedTrap(bus, new AnyLinkRule(), keepOwnSensor: false);
            var other = LinkedTrap(bus, new AnyLinkRule(), keepOwnSensor: false);
            var activator = new Activator(bus);

            Assert.That(trap.Connect(new DirectLink(activator, other)), Is.False);
        }

        [Test]
        public void TrapWithoutRuleRejectsLinks()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(new TrapConfig(0.5f, 0.5f, true, null), bus);
            var activator = new Activator(bus);

            Assert.That(trap.Connect(new DirectLink(activator, trap)), Is.False);
        }

        [Test]
        public void DisconnectStopsSignalsAndDropsSourceState()
        {
            var bus = new TrapEventBus();
            var first = new Activator(bus);
            var second = new Activator(bus);
            var trap = LinkedTrap(bus, new AllLinkRule(), keepOwnSensor: false);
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
        public void EnableWithActiveSignalFiresImmediately()
        {
            var bus = new TrapEventBus();
            var activator = new Activator(bus);
            var trap = LinkedTrap(bus, new AnyLinkRule(), keepOwnSensor: false);
            trap.Connect(new DirectLink(activator, trap));
            activator.SetSignal(true);
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
            trap.Tick(1.0f);

            trap.Disable();
            trap.Enable();

            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void NewlyConnectedTrapSeesCurrentSignalState()
        {
            var bus = new TrapEventBus();
            var activator = new Activator(bus);
            activator.SetSignal(true);
            var trap = LinkedTrap(bus, new AnyLinkRule(), keepOwnSensor: false);

            trap.Connect(new DirectLink(activator, trap));

            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        private static Trap LinkedTrap(ITrapEventBus bus, ILinkRule rule, bool keepOwnSensor)
        {
            return new Trap(new TrapConfig(0.5f, 0.5f, keepOwnSensor, rule), bus);
        }
    }
}
