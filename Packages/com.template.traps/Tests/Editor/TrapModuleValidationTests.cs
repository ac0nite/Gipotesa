using NUnit.Framework;
using Template.Traps.Content;
using Template.Traps.Editor;
using Template.Traps.Net;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Tests
{
    public sealed class TrapModuleValidationTests
    {
        private readonly ValidationDoubles _d = new ValidationDoubles();

        [TearDown]
        public void TearDown()
        {
            _d.Dispose();
        }

        [Test]
        public void ModuleProfileMismatchingTrapIsFlagged()
        {
            var root = _d.Create<TrapsRoot>("root");
            var trap = _d.Create<NetworkTrap>("trap");
            var damage = trap.gameObject.AddComponent<FlatDamage>();
            var spec = trap.gameObject.AddComponent<EffectSpec>();
            var trapProfile = _d.CreateProfile();
            var otherProfile = _d.CreateProfile();

            ValidationDoubles.SetRef(trap, "_root", root);
            ValidationDoubles.SetRef(trap, "_profile", trapProfile);
            ValidationDoubles.SetRef(damage, "_profile", otherProfile);
            ValidationDoubles.SetRef(spec, "_profile", trapProfile);

            _d.Collect(trap.gameObject);

            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(i =>
                i.Level == MessageType.Error && i.Text.Contains("FlatDamage") && i.Text.Contains("differs")));
            Assert.That(_d.Issues, Has.None.Matches<TrapIssue>(i =>
                i.Text.Contains("EffectSpec") && i.Text.Contains("differs")));
        }

        [Test]
        public void ModuleWithoutProfileIsFlagged()
        {
            var spec = _d.Create<EffectSpec>("gas");

            _d.Collect(spec.gameObject);

            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(i =>
                i.Level == MessageType.Error && i.Text.Contains("TrapProfile")));
        }

        [Test]
        public void EffectSpecWithInvalidEffectConfigIsFlagged()
        {
            var spec = _d.Create<EffectSpec>("gas");
            var profile = _d.CreateProfile();
            ValidationDoubles.SetRef(spec, "_profile", profile);

            _d.Collect(spec.gameObject);
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(i =>
                i.Level == MessageType.Error && i.Text.Contains("effect id")));

            ValidationDoubles.SetValue(profile, "_effectId", "gas");
            ValidationDoubles.SetValue(profile, "_effectDuration", 0f);
            _d.Collect(spec.gameObject);
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(i =>
                i.Level == MessageType.Error && i.Text.Contains("duration")));
        }

        [Test]
        public void FullyWiredTrapHasNoIssues()
        {
            var root = _d.Create<TrapsRoot>("root");
            var trap = _d.Create<NetworkTrap>("trap");
            var sensor = trap.gameObject.AddComponent<SensorVolume>();
            var box = trap.gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            trap.gameObject.AddComponent<ZoneTargets>();
            var damage = trap.gameObject.AddComponent<FlatDamage>();
            var profile = _d.CreateProfile();
            var sensorProfile = ScriptableObject.CreateInstance<SensorProfile>();
            _d.Track(sensorProfile);

            ValidationDoubles.SetRef(trap, "_root", root);
            ValidationDoubles.SetRef(trap, "_profile", profile);
            ValidationDoubles.SetRef(damage, "_profile", profile);
            ValidationDoubles.SetRef(sensor, "_profile", sensorProfile);

            _d.Collect(trap.gameObject);

            Assert.That(_d.Issues, Is.Empty);
        }
    }
}
