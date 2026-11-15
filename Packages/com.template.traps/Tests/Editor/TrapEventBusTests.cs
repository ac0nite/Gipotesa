using System;
using System.Collections.Generic;
using NUnit.Framework;
using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TrapEventBusTests
    {
        [Test]
        public void SubscriberReceivesAllTrapEventsWithoutTrapChanges()
        {
            var bus = new TrapEventBus();
            var received = new List<string>();
            bus.Subscribe<SignalChangedEvent>(signal => received.Add($"signal:{signal.IsOn}"));
            bus.Subscribe<DamageAppliedEvent>(damage => received.Add($"damage:{damage.Amount}"));
            bus.Subscribe<EffectAppliedEvent>(effect => received.Add($"effect:{effect.EffectId}"));

            var trap = SensorTrap(bus, out var condition);
            bus.Subscribe<TrapTriggeredEvent>(triggered =>
                received.Add($"triggered:{ReferenceEquals(triggered.Trap, trap)}"));

            var damageable = new TestDamageable();
            var receiver = new TestEffectReceiver();
            var selector = new TestSelector();
            selector.Add(damageable);
            selector.Add(receiver);
            trap.Selector = selector;
            trap.Damage = new TestDamageModule(10f);
            trap.Effect = new EffectModule("slow", 3f, 0.5f);

            condition.Stimulate();

            Assert.That(received, Is.EqualTo(new[]
            {
                "triggered:True",
                "damage:10",
                "effect:slow",
                "signal:True"
            }));
            Assert.That(damageable.TotalDamage, Is.EqualTo(10f));
            Assert.That(receiver.LastEffectId, Is.EqualTo("slow"));
        }

        [Test]
        public void UnsubscribedHandlerStopsReceiving()
        {
            var bus = new TrapEventBus();
            var count = 0;
            Action<TrapTriggeredEvent> handler = _ => count++;
            bus.Subscribe(handler);
            bus.Unsubscribe(handler);

            var trap = SensorTrap(bus, out var condition);
            condition.Stimulate();

            Assert.That(count, Is.EqualTo(0));
            Assert.That(trap.State, Is.EqualTo(TrapState.Triggered));
        }

        [Test]
        public void MultipleSubscribersAllReceive()
        {
            var bus = new TrapEventBus();
            var first = 0;
            var second = 0;
            bus.Subscribe<TrapTriggeredEvent>(_ => first++);
            bus.Subscribe<TrapTriggeredEvent>(_ => second++);

            var trap = SensorTrap(bus, out var condition);
            condition.Stimulate();

            Assert.That(first, Is.EqualTo(1));
            Assert.That(second, Is.EqualTo(1));
        }

        private static Trap SensorTrap(ITrapEventBus bus, out TestCondition condition)
        {
            var trap = new Trap(new TrapConfig(0.5f, 0.5f, true, new AnyLinkRule()), bus);
            condition = new TestCondition();
            trap.Sensor = condition;
            return trap;
        }
    }
}
