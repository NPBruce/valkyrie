using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Ionic.Zip;
using ValkyrieTools;
using System.Threading;
using Assets.Scripts;

public class ZipManager : MonoBehaviour
{
    static private readonly object _jobLock = new object();
    static private Thread _jobHandle;
    static private bool _job_started = false;

    static private string local_tempPath;
    static private string local_quest_path;
    static private string local_archive_path;
    static private bool local_update;

    static private void _Execute()
    {
        try
        {
            if (!local_update)
            {
                // New savefile with quest
                using (ZipFile zip = new ZipFile())
                {
                    zip.AddFile(Path.Combine(local_tempPath, "save.ini"), "");
                    zip.AddFile(Path.Combine(local_tempPath, "image.png"), "");
                    zip.AddDirectory(local_quest_path, "quest");
                    zip.Save(local_archive_path);
                }
            }
            else
            {
                // Update savefile without quest
                using (ZipFile zip = ZipFile.Read(local_archive_path))
                {
                    zip.UpdateFile(Path.Combine(local_tempPath, "save.ini"), "");
                    zip.UpdateFile(Path.Combine(local_tempPath, "image.png"), "");
                    zip.Save();
                }
            }
        }
        catch (System.Exception e)
        {
            ValkyrieDebug.Log("Warning: Unable to create/update container file: " + local_archive_path + "\nException: " + e.ToString());
        }
        finally
        {
            lock (_jobLock)
            {
                _job_started = false;
            }
        }
    }

    static public void WriteZipAsync(string tempPath, string quest_path, string archive_path, bool update)
    {
        Wait4PreviousSave();

        lock (_jobLock)
        {
            local_tempPath = tempPath;
            local_quest_path = quest_path;
            local_archive_path = archive_path;
            local_update = update;

            _jobHandle = new Thread(_Execute);
            _job_started = true;
            _jobHandle.Start();
        }
    }

    static public void Wait4PreviousSave()
    {
        Thread handleToJoin = null;
        lock (_jobLock)
        {
            if (_job_started && _jobHandle != null && Thread.CurrentThread != _jobHandle)
            {
                handleToJoin = _jobHandle;
            }
        }

        if (handleToJoin != null)
        {
            handleToJoin.Join();
            lock (_jobLock)
            {
                _job_started = false;
            }
        }
    }

    public enum Extract_mode
    {
        ZIPMANAGER_EXTRACT_FULL=0,
        ZIPMANAGER_EXTRACT_INI_TXT,
        ZIPMANAGER_EXTRACT_INI_TXT_PIC,
        ZIPMANAGER_EXTRACT_SAVE_INI_PIC
    };


    static private string local_target_path;
    static private string local_archive_name;
    static private Extract_mode local_extract_mode;

    static private void _ExecuteExtract()
    {
        try
        {
            Extract(local_target_path, local_archive_name, local_extract_mode);
        }
        finally
        {
            lock (_jobLock)
            {
                _job_started = false;
            }
        }
    }

    static public void ExtractZipAsync(string target_path, string archive_name, Extract_mode mode)
    {
        Wait4PreviousSave();

        lock (_jobLock)
        {
            local_target_path = target_path;
            local_archive_name = archive_name;
            local_extract_mode = mode;

            _jobHandle = new Thread(_ExecuteExtract);
            _job_started = true;
            _jobHandle.Start();
        }
    }

    static private string NormalizeBasePath(string target_path)
    {
        string basePath = Path.GetFullPath(target_path);
        if (!basePath.EndsWith(Path.DirectorySeparatorChar.ToString()) && !basePath.EndsWith(Path.AltDirectorySeparatorChar.ToString()))
        {
            basePath += Path.DirectorySeparatorChar;
        }
        return basePath;
    }

    static private bool ExtractEntrySafe(ZipEntry entry, string basePath, string target_path)
    {
        string destinationPath = Path.GetFullPath(Path.Combine(basePath, entry.FileName));
        if (!destinationPath.StartsWith(basePath, System.StringComparison.Ordinal))
        {
            ValkyrieDebug.Log($"Warning: Path traversal attempt blocked for entry: {entry.FileName}");
            return false;
        }

        entry.Extract(target_path, ExtractExistingFileAction.OverwriteSilently);
        return true;
    }

    static private bool IsLocalizationFile(string fileName)
    {
        return fileName.StartsWith("Localization.", System.StringComparison.Ordinal)
            && fileName.EndsWith(".txt", System.StringComparison.Ordinal);
    }

    static public void Extract(string target_path, string archive_name, Extract_mode mode)
    {
        // make sure save is done, to not manipulate file being currently written
        Wait4PreviousSave();

        try
        {
            if (!Directory.Exists(target_path))
            {
                Directory.CreateDirectory(target_path);
            }

            string basePath = NormalizeBasePath(target_path);

            using (ZipFile zip = ZipFile.Read(archive_name))
            {
                if (mode == Extract_mode.ZIPMANAGER_EXTRACT_FULL)
                {
                    int i = 0;
                    foreach (ZipEntry e in zip.Entries)
                    {
                        if (!ExtractEntrySafe(e, basePath, target_path))
                        {
                            continue;
                        }

                        float percentage = (((i + 1) * 100f) / zip.Entries.Count);
                        ValkyrieDebug.Log($"Extracting zip ({percentage.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}%): {e.FileName}");
                        i++;
                    }
                }
                else if (mode == Extract_mode.ZIPMANAGER_EXTRACT_INI_TXT || mode == Extract_mode.ZIPMANAGER_EXTRACT_INI_TXT_PIC)
                {
                    foreach (ZipEntry e in zip.Entries)
                    {
                        if (e.FileName.Equals("quest.ini", System.StringComparison.Ordinal) || IsLocalizationFile(e.FileName))
                        {
                            ExtractEntrySafe(e, basePath, target_path);
                        }
                    }

                    if (mode == Extract_mode.ZIPMANAGER_EXTRACT_INI_TXT_PIC)
                    {
                        Dictionary<string, string> iniData = IniRead.ReadFromIni(target_path + ValkyrieConstants.QuestIniFilePath, "Quest");
                        if (iniData != null && iniData.ContainsKey("image"))
                        {
                            string imageName = iniData["image"];
                            foreach (ZipEntry e in zip.Entries)
                            {
                                if (e.FileName.Equals(imageName, System.StringComparison.Ordinal))
                                {
                                    ExtractEntrySafe(e, basePath, target_path);
                                }
                            }
                        }
                    }
                }
                else if (mode == Extract_mode.ZIPMANAGER_EXTRACT_SAVE_INI_PIC)
                {
                    foreach (ZipEntry e in zip.Entries)
                    {
                        string fileName = Path.GetFileName(e.FileName);
                        bool isSaveEntry = e.FileName.Equals("save.ini", System.StringComparison.Ordinal)
                            || e.FileName.Equals("image.png", System.StringComparison.Ordinal)
                            || fileName.Equals("quest.ini", System.StringComparison.Ordinal)
                            || IsLocalizationFile(fileName);
                        if (isSaveEntry)
                        {
                            ExtractEntrySafe(e, basePath, target_path);
                        }
                    }
                }
            }
        }
        catch (System.Exception e)
        {
            ValkyrieDebug.Log("Warning: Error while extracting container file: " + archive_name + "\nException" + e.ToString());
        }
    }

    public static void CopyDirectory(string sourceDir, string destinationDir)
    {
        DirectoryInfo dir = new DirectoryInfo(sourceDir);

        if (!dir.Exists)
        {
            throw new DirectoryNotFoundException("Source directory does not exist or could not be found: " + sourceDir);
        }

        DirectoryInfo[] dirs = dir.GetDirectories();
        Directory.CreateDirectory(destinationDir);

        FileInfo[] files = dir.GetFiles();
        foreach (FileInfo file in files)
        {
            string tempPath = Path.Combine(destinationDir, file.Name);
            file.CopyTo(tempPath, true);
        }

        foreach (DirectoryInfo subdir in dirs)
        {
            string tempPath = Path.Combine(destinationDir, subdir.Name);
            CopyDirectory(subdir.FullName, tempPath);
        }
    }

}