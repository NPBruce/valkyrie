using NUnit.Framework;
using Assets.Scripts;
using Assets.Scripts.Content;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ValkyrieTools;

namespace Valkyrie.UnitTests
{
    [TestFixture]
    public class ContentDataTests
    {
        [SetUp]
        public void Setup()
        {
            // Clear existing dictionaries to avoid side effects
            LocalizationRead.dicts.Clear();

            // Set up a dummy pck dictionary
            DictionaryI18n pckDict = new DictionaryI18n();
            pckDict.AddEntry("BOXED", "Boxed Content");
            LocalizationRead.AddDictionary("pck", pckDict);
        }

        [Test]
        public void GetContentName_CustomContentPack_NoTranslation_ReturnsTranslatedOrPlain()
        {
            // Arrange
            ContentData cd = (ContentData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(ContentData)); 
            cd.allPacks = new List<ContentPack>();

            ContentPack cp = new ContentPack();
            cp.id = "SOTP";
            cp.name = "Sands ofthe Past Content Pack";
            cd.allPacks.Add(cp);

            // Act
            string name = cd.GetContentName("SOTP");

            // Assert
            Assert.AreEqual("Sands ofthe Past Content Pack", name);
        }
        
        [Test]
        public void GetContentName_OfficialPack_WithTranslation_ReturnsTranslated()
        {
            // Arrange
            ContentData cd = (ContentData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(ContentData)); 
            cd.allPacks = new List<ContentPack>();

            ContentPack cp = new ContentPack();
            cp.id = "BOX";
            cp.name = "{pck:BOXED}";
            cd.allPacks.Add(cp);

            // Act
            string name = cd.GetContentName("BOX");

            // Assert
            Assert.AreEqual("Boxed Content", name);
        }

        [Test]
        public void GetPackData_MissingName_ReturnsNull()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "valkyrie_test_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            ValkyrieDebug.enabled = false;
            try
            {
                File.WriteAllText(Path.Combine(tempDir, ValkyrieConstants.ContentPackIniFile), "[ContentPack]\nid=TEST\n");
                MethodInfo getPackData = typeof(ContentData).GetMethod("GetPackData", BindingFlags.NonPublic | BindingFlags.Static);

                object result = getPackData.Invoke(null, new object[] { tempDir, "MoM", false });

                Assert.IsNull(result);
            }
            finally
            {
                ValkyrieDebug.enabled = true;
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
        }

        [Test]
        public void GetPackData_LanguageDataMissingSpace_SkipsInvalidEntryAndLoadsPack()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "valkyrie_test_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            ValkyrieDebug.enabled = false;
            try
            {
                string ini = "[ContentPack]\nname=Test Pack\nid=TEST\n\n[LanguageData]\ninvalid_no_space\nval valid.txt\n";
                File.WriteAllText(Path.Combine(tempDir, ValkyrieConstants.ContentPackIniFile), ini);
                MethodInfo getPackData = typeof(ContentData).GetMethod("GetPackData", BindingFlags.NonPublic | BindingFlags.Static);

                ContentPack pack = (ContentPack)getPackData.Invoke(null, new object[] { tempDir, "MoM", false });

                Assert.IsNotNull(pack);
                Assert.AreEqual("Test Pack", pack.name);
                Assert.IsTrue(pack.localizationFiles.ContainsKey("val"));
                Assert.AreEqual(1, pack.localizationFiles["val"].Count);
            }
            finally
            {
                ValkyrieDebug.enabled = true;
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
        }
    }
}
