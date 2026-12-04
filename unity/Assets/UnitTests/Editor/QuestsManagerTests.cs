using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Assets.Scripts.Content;
using ValkyrieTools;

namespace Valkyrie.UnitTests
{
    [TestFixture]
    public class QuestsManagerTests
    {
        [SetUp]
        public void Setup()
        {
            ValkyrieDebug.enabled = false;
        }

        [TearDown]
        public void TearDown()
        {
            ValkyrieDebug.enabled = true;
        }

        [Test]
        public void GetSortableQuestName_PrefersCurrentLanguage()
        {
            var quest = new QuestData.Quest("test_quest", new Dictionary<string, string>());
            quest.defaultLanguage = "English";
            quest.languages_name["English"] = "English Name";
            quest.languages_name["French"] = "French Name";

            string result = QuestsManager.GetSortableQuestName(quest, "test_quest", "French");

            Assert.AreEqual("French Name", result);
        }

        [Test]
        public void GetSortableQuestName_FallsBackToDefaultLanguage()
        {
            var quest = new QuestData.Quest("test_quest", new Dictionary<string, string>());
            quest.defaultLanguage = "English";
            quest.languages_name["English"] = "English Name";

            string result = QuestsManager.GetSortableQuestName(quest, "test_quest", "German");

            Assert.AreEqual("English Name", result);
        }

        [Test]
        public void GetSortableQuestName_MissingDefaultLanguage_FallsBackToFirstAvailable()
        {
            var quest = new QuestData.Quest("test_quest", new Dictionary<string, string>());
            quest.defaultLanguage = "English";
            quest.languages_name["Spanish"] = "Spanish Name";

            string result = QuestsManager.GetSortableQuestName(quest, "test_quest", "German");

            Assert.AreEqual("Spanish Name", result);
        }

        [Test]
        public void GetSortableQuestName_EmptyLanguagesName_FallsBackToQuestKey()
        {
            var quest = new QuestData.Quest("test_quest", new Dictionary<string, string>());
            quest.defaultLanguage = "English";

            string result = QuestsManager.GetSortableQuestName(quest, "test_quest", "German");

            Assert.AreEqual("test_quest", result);
        }

        [Test]
        public void GetUnpackedQuests_NestedQuestIni_FindsSubfolderWithoutDuplicates()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "valkyrie_quest_test_" + Guid.NewGuid().ToString("N"));
            string pkgDir = Path.Combine(tempDir, "nested.valkyrie");
            string subDir = Path.Combine(pkgDir, "NestedScenario");
            Directory.CreateDirectory(subDir);
            try
            {
                File.WriteAllText(Path.Combine(subDir, "quest.ini"), "[Quest]\ntype=MoM\n");

                List<string> found = QuestLoader.GetUnpackedQuests(tempDir);

                Assert.AreEqual(1, found.Count);
                Assert.AreEqual(subDir, found[0]);
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
        }
    }
}
