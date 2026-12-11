// Tests de l'application d'une sauvegarde : une version plus ancienne que la dernière reçue est abandonnée.
using System.Reflection;
using NUnit.Framework;
using Project.Save;

namespace Project.Tests.Save
{
    public class SaveSyncTests
    {
        int notifications;

        [SetUp]
        public void SetUp()
        {
            typeof(SaveSync)
                .GetMethod("Reset", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, null);
            notifications = 0;
            SaveSync.Changed += Count;
        }

        [TearDown]
        public void TearDown()
        {
            SaveSync.Changed -= Count;
        }

        void Count(SaveState state)
        {
            notifications++;
        }

        [Test]
        public void Apply_OlderVersion_IsDropped()
        {
            var recent = new SaveState { version = 5 };
            SaveSync.Apply(recent);
            SaveSync.Apply(new SaveState { version = 3 });
            Assert.AreSame(recent, SaveSync.Current);
            Assert.AreEqual(1, notifications);
        }

        [Test]
        public void Apply_SameOrNewerVersion_Replaces()
        {
            SaveSync.Apply(new SaveState { version = 5 });
            var newer = new SaveState { version = 6 };
            SaveSync.Apply(newer);
            Assert.AreSame(newer, SaveSync.Current);
            Assert.AreEqual(2, notifications);
        }
    }
}
