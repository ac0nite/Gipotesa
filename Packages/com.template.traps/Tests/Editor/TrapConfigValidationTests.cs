using NUnit.Framework;
using Template.Traps.Editor;
using Template.Traps.Net;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Tests
{
    public sealed class TrapConfigValidationTests
    {
        private readonly ValidationDoubles _d = new ValidationDoubles();

        [TearDown]
        public void TearDown()
        {
            _d.Dispose();
        }

        [Test]
        public void SceneTrapWithoutRootAndProfileIsFlagged()
        {
            var trap = _d.Create<NetworkTrap>("trap");

            _d.Collect(trap.gameObject);

            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("TrapsRoot")));
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Warning("TrapProfile")));
        }

        [Test]
        public void PrefabTrapWithoutRootIsNotFlagged()
        {
            var host = new GameObject("prefab trap");
            host.AddComponent<NetworkTrap>();
            var path = "Assets/TrapConfigValidationTests_Trap.prefab";
            try
            {
                var prefab = PrefabUtility.SaveAsPrefabAsset(host, path);

                _d.Collect(prefab);

                Assert.That(_d.Issues, Has.None.Matches<TrapIssue>(Error("TrapsRoot")));
            }
            finally
            {
                AssetDatabase.DeleteAsset(path);
                UnityEngine.Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void ActivatorTargetAndPlacerWithoutRootAreFlagged()
        {
            var host = new GameObject("activator");
            host.AddComponent<NetworkActivator>();
            host.AddComponent<TrapTarget>();
            host.AddComponent<TrapPlacer>();
            _d.Track(host);

            _d.Collect(host);

            Assert.That(_d.Issues.FindAll(Error("TrapsRoot")), Has.Count.EqualTo(3));
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("prefab")));
        }

        [Test]
        public void SensorVolumeNeedsTriggerBoxOrSphere()
        {
            var host = new GameObject("sensor");
            host.AddComponent<SensorVolume>();
            _d.Track(host);

            _d.Collect(host);
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("trigger")));

            var capsule = host.AddComponent<CapsuleCollider>();
            capsule.isTrigger = true;
            _d.Collect(host);
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("trigger")));

            var box = host.AddComponent<BoxCollider>();
            _d.Collect(host);
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("trigger")));

            box.isTrigger = true;
            _d.Collect(host);
            Assert.That(_d.Issues, Has.None.Matches<TrapIssue>(i => i.Level == MessageType.Error));
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Warning("SensorProfile")));
        }

        [Test]
        public void SelectorsRequireSensorVolume()
        {
            var host = new GameObject("trap");
            host.AddComponent<Template.Traps.Content.ZoneTargets>();
            host.AddComponent<Template.Traps.Content.NearestTarget>();
            _d.Track(host);

            _d.Collect(host);
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("SensorVolume")));

            host.AddComponent<SensorVolume>();
            var box = host.AddComponent<BoxCollider>();
            box.isTrigger = true;
            _d.Collect(host);
            Assert.That(_d.Issues, Has.None.Matches<TrapIssue>(Error("SensorVolume")));
        }

        [Test]
        public void StateReportReflectsComponentState()
        {
            var volume = _d.Create<SensorVolume>("volume");
            var trap = _d.Create<NetworkTrap>("trap");

            Assert.That(TrapStateReport.Build(volume), Does.Contain("occupants=0"));
            Assert.That(TrapStateReport.Build(trap), Does.Contain("net=offline"));
            Assert.That(TrapStateReport.Build(null), Is.EqualTo("no component"));
        }

        private static System.Predicate<TrapIssue> Error(string text)
        {
            return ValidationDoubles.Issue(MessageType.Error, text);
        }

        private static System.Predicate<TrapIssue> Warning(string text)
        {
            return ValidationDoubles.Issue(MessageType.Warning, text);
        }
    }
}
