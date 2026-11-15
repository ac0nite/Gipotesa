using System.Text.RegularExpressions;
using NUnit.Framework;
using Template.Traps.Net;
using UnityEngine;
using UnityEngine.TestTools;

namespace Template.Traps.Tests
{
    public sealed class RequiredReferencesTests
    {
        private readonly ValidationDoubles _d = new ValidationDoubles();

        [TearDown]
        public void TearDown()
        {
            _d.Dispose();
        }

        [Test]
        public void CheckDisablesComponentAndLogsWhenReferenceMissing()
        {
            var placer = _d.Create<TrapPlacer>("placer");

            LogAssert.Expect(LogType.Error, new Regex("required reference"));

            Assert.That(RequiredReferences.Check(placer), Is.False);
            Assert.That(placer.enabled, Is.False);
        }

        [Test]
        public void CheckPassesWhenAllReferencesSet()
        {
            var root = _d.Create<TrapsRoot>("root");
            var placer = _d.Create<TrapPlacer>("placer");
            var prefab = new GameObject("trap prefab");
            _d.Track(prefab);
            ValidationDoubles.SetRef(placer, "_root", root);
            ValidationDoubles.SetRef(placer, "_trapPrefab", prefab);

            Assert.That(RequiredReferences.Check(placer), Is.True);
            Assert.That(placer.enabled, Is.True);
        }
    }
}
