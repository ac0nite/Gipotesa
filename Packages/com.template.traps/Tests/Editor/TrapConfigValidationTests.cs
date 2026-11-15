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
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("TrapProfile")));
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
                Assert.That(prefab, Is.Not.Null);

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
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("trapPrefab")));
        }

        [Test]
        public void PrefabPlacerIsFlaggedForSerializedAndInjectedFields()
        {
            var host = new GameObject("prefab placer");
            host.AddComponent<TrapPlacer>();
            var path = "Assets/TrapConfigValidationTests_Placer.prefab";
            try
            {
                var prefab = PrefabUtility.SaveAsPrefabAsset(host, path);
                Assert.That(prefab, Is.Not.Null);

                _d.Collect(prefab);

                Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("trapPrefab")));
                Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("TrapsRoot")));
            }
            finally
            {
                AssetDatabase.DeleteAsset(path);
                UnityEngine.Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void PrefabStageTrapWithoutRootIsNotFlagged()
        {
            var host = new GameObject("stage trap");
            host.AddComponent<NetworkTrap>();
            var path = "Assets/TrapConfigValidationTests_Stage.prefab";
            UnityEditor.SceneManagement.PrefabStage stage = null;
            try
            {
                Assert.That(PrefabUtility.SaveAsPrefabAsset(host, path), Is.Not.Null);
                stage = UnityEditor.SceneManagement.PrefabStageUtility.OpenPrefab(path);
                Assert.That(stage, Is.Not.Null);

                _d.Collect(stage.prefabContentsRoot);

                Assert.That(_d.Issues, Has.None.Matches<TrapIssue>(Error("TrapsRoot")));
            }
            finally
            {
                if (stage != null)
                {
                    stage.ClearDirtiness();
                    UnityEditor.SceneManagement.StageUtility.GoToMainStage();
                }

                AssetDatabase.DeleteAsset(path);
                UnityEngine.Object.DestroyImmediate(host);
            }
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
            Assert.That(_d.Issues, Has.None.Matches<TrapIssue>(Error("trigger")));
            Assert.That(_d.Issues, Has.Some.Matches<TrapIssue>(Error("SensorProfile")));
        }

        [Test]
        public void SensorVolumeAcceptsTriggerSphere()
        {
            var host = new GameObject("sensor");
            var volume = host.AddComponent<SensorVolume>();
            var sphere = host.AddComponent<SphereCollider>();
            sphere.isTrigger = true;
            _d.Track(host);
            var profile = ScriptableObject.CreateInstance<SensorProfile>();
            _d.Track(profile);
            ValidationDoubles.SetRef(volume, "_profile", profile);

            _d.Collect(host);

            Assert.That(_d.Issues, Is.Empty);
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

            var volume = host.AddComponent<SensorVolume>();
            var profile = ScriptableObject.CreateInstance<SensorProfile>();
            _d.Track(profile);
            ValidationDoubles.SetRef(volume, "_profile", profile);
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
    }
}
