using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace Template.Traps.Tests
{
    public sealed class LayerDependencyTests
    {
        private const string PackageRoot = "Packages/com.template.traps";

        [Test]
        public void CoreReferencesNeitherNetNorContentNorMirror()
        {
            var core = Load("Runtime/Core/Template.Traps.Core.asmdef");

            CollectionAssert.DoesNotContain(core.references, "Template.Traps.Net");
            CollectionAssert.DoesNotContain(core.references, "Template.Traps.Content");
            CollectionAssert.DoesNotContain(core.references, "Mirror");
        }

        [Test]
        public void ContentDoesNotReferenceMirror()
        {
            var content = Load("Runtime/Content/Template.Traps.Content.asmdef");

            CollectionAssert.DoesNotContain(content.references, "Mirror");
        }

        [Test]
        public void NetReferencesCoreAndMirror()
        {
            var net = Load("Runtime/Net/Template.Traps.Net.asmdef");

            CollectionAssert.Contains(net.references, "Template.Traps.Core");
            CollectionAssert.Contains(net.references, "Mirror");
        }

        private static AssemblyDefinition Load(string relativePath)
        {
            var json = File.ReadAllText(Path.Combine(PackageRoot, relativePath));
            var definition = JsonUtility.FromJson<AssemblyDefinition>(json);
            Assert.That(definition.references, Is.Not.Null, relativePath);
            Assert.That(definition.references, Has.None.StartsWith("GUID:"), relativePath);
            return definition;
        }

        [Serializable]
        private sealed class AssemblyDefinition
        {
            public string name;
            public string[] references;
        }
    }
}
