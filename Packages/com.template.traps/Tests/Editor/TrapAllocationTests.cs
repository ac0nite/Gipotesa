using System;
using NUnit.Framework;
using Template.Traps.Core;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Template.Traps.Tests
{
    public sealed class TrapAllocationTests
    {
        [Test]
        public void TickSignalAndFireCycleDoNotAllocate()
        {
            var bus = new TrapEventBus();
            var activator = new TrapActivator(bus);
            var trap = new Trap(
                new TrapConfig(0.5f, 0.5f, true, new AnyLinkRule(), HeldSignalPolicy.RetriggerWhileHeld), bus);
            var condition = new TestCondition();
            var damageable = new TestDamageable();
            var receiver = new TestEffectReceiver();
            var selector = new TestSelector();
            selector.Add(damageable);
            selector.Add(receiver);
            trap.Sensor = condition;
            trap.Selector = selector;
            trap.Damage = new TestDamageModule(10f);
            trap.Effect = new TestEffectModule("burn", 5f, 1f);
            trap.Connect(new DirectLink(activator, trap));

            Action<SignalChangedEvent> onSignal = _ => { };
            Action<TrapTriggeredEvent> onTriggered = _ => { };
            Action<DamageAppliedEvent> onDamage = _ => { };
            trap.SignalChanged += onSignal;
            bus.Subscribe<TrapTriggeredEvent>(onTriggered);
            bus.Subscribe<DamageAppliedEvent>(onDamage);

            activator.SetSignal(true);
            RunCycle(trap);

            Assert.That(() =>
            {
                activator.SetSignal(false);
                activator.SetSignal(true);
                RunCycle(trap);
                condition.Stimulate();
                RunCycle(trap);
            }, Is.Not.AllocatingGCMemory());
        }

        private static void RunCycle(Trap trap)
        {
            for (var i = 0; i < 200; i++)
            {
                trap.Tick(0.016f);
            }
        }
    }
}
