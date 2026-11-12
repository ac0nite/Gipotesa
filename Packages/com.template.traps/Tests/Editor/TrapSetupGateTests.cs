using NUnit.Framework;
using Template.Traps.Net;

namespace Template.Traps.Tests
{
    public sealed class TrapSetupGateTests
    {
        [Test]
        public void PhaseDisabledRejectsCommands()
        {
            var gate = new TrapSetupGate(false, 4);

            Assert.That(gate.TryConsume(1, 0f), Is.False);
        }

        [Test]
        public void PhaseToggleReenablesCommands()
        {
            var gate = new TrapSetupGate(true, 4);
            gate.SetPhase(false);
            gate.SetPhase(true);

            Assert.That(gate.TryConsume(1, 0f), Is.True);
        }

        [Test]
        public void BurstBeyondLimitIsRejected()
        {
            var gate = new TrapSetupGate(true, 2);

            Assert.That(gate.TryConsume(1, 0f), Is.True);
            Assert.That(gate.TryConsume(1, 0.1f), Is.True);
            Assert.That(gate.TryConsume(1, 0.2f), Is.False);
        }

        [Test]
        public void WindowResetAllowsNewBurst()
        {
            var gate = new TrapSetupGate(true, 1);

            Assert.That(gate.TryConsume(1, 0f), Is.True);
            Assert.That(gate.TryConsume(1, 0.5f), Is.False);
            Assert.That(gate.TryConsume(1, 1.1f), Is.True);
        }

        [Test]
        public void ConnectionsHaveIndependentWindows()
        {
            var gate = new TrapSetupGate(true, 1);

            Assert.That(gate.TryConsume(1, 0f), Is.True);
            Assert.That(gate.TryConsume(1, 0.5f), Is.False);
            Assert.That(gate.TryConsume(2, 0.5f), Is.True);
        }

        [Test]
        public void RemoveForgetsConnectionWindow()
        {
            var gate = new TrapSetupGate(true, 1);

            Assert.That(gate.TryConsume(1, 0f), Is.True);
            Assert.That(gate.TryConsume(1, 0.5f), Is.False);
            gate.Remove(1);
            Assert.That(gate.TryConsume(1, 0.5f), Is.True);
        }
    }
}
