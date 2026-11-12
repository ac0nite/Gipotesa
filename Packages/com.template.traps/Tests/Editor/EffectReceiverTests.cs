using System;
using System.Collections.Generic;
using NUnit.Framework;
using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class EffectReceiverTests
    {
        [Test]
        public void ApplyActivatesEffect()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);

            receiver.ApplyEffect("poison", 3f, 1f);

            Assert.That(receiver.IsActive("poison"), Is.True);
            Assert.That(receiver.ActiveEffects, Has.Count.EqualTo(1));
            Assert.That(receiver.ActiveEffects[0].Remaining, Is.EqualTo(3f));
        }

        [Test]
        public void TickExpiresEffectAndPublishesRemoved()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            var removed = 0;
            bus.Subscribe<EffectRemovedEvent>(evt =>
            {
                removed++;
                Assert.That(evt.EffectId, Is.EqualTo("slow"));
                Assert.That(evt.Receiver, Is.SameAs(receiver));
            });
            receiver.ApplyEffect("slow", 2f, 0f);

            receiver.Tick(1f);
            Assert.That(receiver.IsActive("slow"), Is.True);
            Assert.That(removed, Is.EqualTo(0));

            receiver.Tick(1f);
            Assert.That(receiver.IsActive("slow"), Is.False);
            Assert.That(receiver.ActiveEffects, Is.Empty);
            Assert.That(removed, Is.EqualTo(1));
        }

        [Test]
        public void TickPublishesTickEventsAtInterval()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            var ticks = 0;
            bus.Subscribe<EffectTickedEvent>(evt =>
            {
                ticks++;
                Assert.That(evt.EffectId, Is.EqualTo("burn"));
                Assert.That(evt.Receiver, Is.SameAs(receiver));
            });
            receiver.ApplyEffect("burn", 3f, 1f);

            receiver.Tick(0.5f);
            Assert.That(ticks, Is.EqualTo(0));

            receiver.Tick(0.5f);
            Assert.That(ticks, Is.EqualTo(1));

            receiver.Tick(1f);
            Assert.That(ticks, Is.EqualTo(2));

            receiver.Tick(1f);
            Assert.That(ticks, Is.EqualTo(3));
            Assert.That(receiver.IsActive("burn"), Is.False);
        }

        [Test]
        public void TickDueAfterExpiryDoesNotFire()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            var ticks = 0;
            var removed = 0;
            bus.Subscribe<EffectTickedEvent>(_ => ticks++);
            bus.Subscribe<EffectRemovedEvent>(_ => removed++);
            receiver.ApplyEffect("burn", 1.5f, 1f);

            receiver.Tick(1.5f);

            Assert.That(ticks, Is.EqualTo(1));
            Assert.That(removed, Is.EqualTo(1));
        }

        [Test]
        public void LargeDeltaFiresOnlyTicksDueBeforeExpiry()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            var ticks = 0;
            bus.Subscribe<EffectTickedEvent>(_ => ticks++);
            receiver.ApplyEffect("burn", 2.5f, 1f);

            receiver.Tick(10f);

            Assert.That(ticks, Is.EqualTo(2));
            Assert.That(receiver.IsActive("burn"), Is.False);
        }

        [Test]
        public void ReapplyRefreshesDurationWithoutStacking()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            receiver.ApplyEffect("poison", 3f, 1f);
            receiver.Tick(2f);

            receiver.ApplyEffect("poison", 3f, 1f);

            Assert.That(receiver.ActiveEffects, Has.Count.EqualTo(1));
            Assert.That(receiver.ActiveEffects[0].Remaining, Is.EqualTo(3f));

            receiver.Tick(2f);
            Assert.That(receiver.IsActive("poison"), Is.True);
        }

        [Test]
        public void RemoveEffectRemovesAndPublishesOnce()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            var removed = 0;
            bus.Subscribe<EffectRemovedEvent>(_ => removed++);
            receiver.ApplyEffect("poison", 3f, 1f);

            Assert.That(receiver.RemoveEffect("poison"), Is.True);
            Assert.That(receiver.IsActive("poison"), Is.False);
            Assert.That(removed, Is.EqualTo(1));

            Assert.That(receiver.RemoveEffect("poison"), Is.False);
            Assert.That(removed, Is.EqualTo(1));
        }

        [Test]
        public void EffectsWithoutTickIntervalDoNotTick()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            var ticks = 0;
            bus.Subscribe<EffectTickedEvent>(_ => ticks++);
            receiver.ApplyEffect("slow", 2f, 0f);

            receiver.Tick(1f);

            Assert.That(ticks, Is.EqualTo(0));
            Assert.That(receiver.IsActive("slow"), Is.True);
        }

        [Test]
        public void MultipleEffectsAreIndependent()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            receiver.ApplyEffect("poison", 1f, 0f);
            receiver.ApplyEffect("slow", 3f, 0f);

            receiver.Tick(1.5f);

            Assert.That(receiver.IsActive("poison"), Is.False);
            Assert.That(receiver.IsActive("slow"), Is.True);
        }

        [Test]
        public void TickOnExpiryBoundaryFiresBeforeRemoval()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            var received = new List<string>();
            bus.Subscribe<EffectTickedEvent>(evt => received.Add("tick"));
            bus.Subscribe<EffectRemovedEvent>(evt => received.Add("removed"));
            receiver.ApplyEffect("burn", 1f, 1f);

            receiver.Tick(1f);

            Assert.That(received, Is.EqualTo(new[] { "tick", "removed" }));
        }

        [Test]
        public void TickHandlerCanRefreshEffect()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            bus.Subscribe<EffectTickedEvent>(evt => receiver.ApplyEffect(evt.EffectId, 20f, 2f));
            receiver.ApplyEffect("burn", 10f, 1f);

            receiver.Tick(1f);

            Assert.That(receiver.ActiveEffects, Has.Count.EqualTo(1));
            Assert.That(receiver.ActiveEffects[0].Remaining, Is.EqualTo(20f));
            Assert.That(receiver.ActiveEffects[0].TickInterval, Is.EqualTo(2f));
        }

        [Test]
        public void TickHandlerCanRemoveAnotherEffect()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);
            bus.Subscribe<EffectTickedEvent>(evt =>
            {
                if (evt.EffectId == "a")
                {
                    receiver.RemoveEffect("b");
                }
            });
            receiver.ApplyEffect("a", 10f, 1f);
            receiver.ApplyEffect("b", 10f, 1f);

            receiver.Tick(1f);

            Assert.That(receiver.IsActive("a"), Is.True);
            Assert.That(receiver.IsActive("b"), Is.False);
        }

        [Test]
        public void ApplyRejectsInvalidParameters()
        {
            var bus = new TrapEventBus();
            var receiver = new EffectReceiver(bus);

            Assert.Throws<ArgumentNullException>(() => receiver.ApplyEffect(null, 1f, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => receiver.ApplyEffect("a", 0f, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => receiver.ApplyEffect("a", -1f, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => receiver.ApplyEffect("a", float.NaN, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => receiver.ApplyEffect("a", 1f, -1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => receiver.ApplyEffect("a", 1f, float.NaN));
        }

        [Test]
        public void EffectModuleRejectsInvalidParameters()
        {
            Assert.Throws<ArgumentNullException>(() => new EffectModule(null, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new EffectModule("a", 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new EffectModule("a", float.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => new EffectModule("a", 1f, -1f));
        }

        [Test]
        public void EffectModuleAppliesThroughTrapAndReceiverTracksIt()
        {
            var bus = new TrapEventBus();
            var trap = new Trap(new TrapConfig(0.5f, 0.5f, true, new AnyLinkRule()), bus);
            var condition = new TestCondition();
            trap.Sensor = condition;
            var receiver = new EffectReceiver(bus);
            var selector = new TestSelector();
            selector.Add(receiver);
            trap.Selector = selector;
            trap.Effect = new EffectModule("gas", 2f, 0.5f);

            condition.Stimulate();

            Assert.That(receiver.IsActive("gas"), Is.True);

            receiver.Tick(2f);
            Assert.That(receiver.IsActive("gas"), Is.False);
        }
    }
}
