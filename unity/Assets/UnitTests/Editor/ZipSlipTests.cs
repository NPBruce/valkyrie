using System;
using System.IO;
using Ionic.Zip;
using NUnit.Framework;

namespace Valkyrie.UnitTests
{
    [TestFixture]
    public class ZipSlipTests
    {
        private string tempDir;
        private string zipPath;
        private string targetDir;

        [SetUp]
        public void Setup()
        {
            ValkyrieTools.ValkyrieDebug.enabled = false;
            
            tempDir = Path.Combine(Path.GetTempPath(), "ValkyrieZipSlipTests_" + Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);
            
            zipPath = Path.Combine(tempDir, "test.zip");
            targetDir = Path.Combine(tempDir, "extract");
            Directory.CreateDirectory(targetDir);

            // Create malicious zip using Ionic.Zip
            using (Ionic.Zip.ZipFile archive = new Ionic.Zip.ZipFile())
            {
                archive.AddEntry("good.txt", "good");

                // Malicious entry that tries to write to the parent directory of targetDir
                Ionic.Zip.ZipEntry entry2 = archive.AddEntry("../evil.txt", "evil");
                // In case AddEntry strips the path, force it:
                entry2.FileName = "../evil.txt";
                
                archive.Save(zipPath);
            }
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
            
            ValkyrieTools.ValkyrieDebug.enabled = true;
        }

        [Test]
        public void ZipManager_ExtractFull_MitigatesZipSlip()
        {
            // Act
            ZipManager.Extract(targetDir, zipPath, ZipManager.Extract_mode.ZIPMANAGER_EXTRACT_FULL);

            // Assert
            Assert.IsTrue(File.Exists(Path.Combine(targetDir, "good.txt")), "Good file should be extracted.");
            Assert.IsFalse(File.Exists(Path.Combine(tempDir, "evil.txt")), "Evil file should NOT be extracted outside target directory!");
        }

        [Test]
        public void ZipManager_ExtractIniTxtPic_MitigatesZipSlip()
        {
            string picZipPath = Path.Combine(tempDir, "pic_test.zip");
            using (Ionic.Zip.ZipFile archive = new Ionic.Zip.ZipFile())
            {
                archive.AddEntry("quest.ini", "[Quest]\nimage=../evil_pic.txt\n");
                Ionic.Zip.ZipEntry evilEntry = archive.AddEntry("../evil_pic.txt", "evil");
                evilEntry.FileName = "../evil_pic.txt";
                archive.Save(picZipPath);
            }

            ZipManager.Extract(targetDir, picZipPath, ZipManager.Extract_mode.ZIPMANAGER_EXTRACT_INI_TXT_PIC);

            Assert.IsTrue(File.Exists(Path.Combine(targetDir, "quest.ini")), "quest.ini should be extracted.");
            Assert.IsFalse(File.Exists(Path.Combine(tempDir, "evil_pic.txt")), "Evil image entry should NOT be extracted outside target directory!");
        }

        [Test]
        public void ZipManager_ExtractSaveIniPic_MitigatesZipSlip()
        {
            string saveZipPath = Path.Combine(tempDir, "save_test.zip");
            using (Ionic.Zip.ZipFile archive = new Ionic.Zip.ZipFile())
            {
                archive.AddEntry("save.ini", "[Quest]\n");
                Ionic.Zip.ZipEntry evilEntry = archive.AddEntry("../quest.ini", "evil");
                evilEntry.FileName = "../quest.ini";
                archive.Save(saveZipPath);
            }

            ZipManager.Extract(targetDir, saveZipPath, ZipManager.Extract_mode.ZIPMANAGER_EXTRACT_SAVE_INI_PIC);

            Assert.IsTrue(File.Exists(Path.Combine(targetDir, "save.ini")), "save.ini should be extracted.");
            Assert.IsFalse(File.Exists(Path.Combine(tempDir, "quest.ini")), "Evil quest.ini should NOT be extracted outside target directory!");
        }
    }
}
