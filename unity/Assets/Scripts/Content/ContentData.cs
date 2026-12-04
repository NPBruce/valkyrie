using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets.Scripts;
using Assets.Scripts.Content;
using UnityEngine;
using ValkyrieTools;
//using static UnityEngine.Experimental.UIElements.EventDispatcher;

/// <summary>
/// This class reads and stores all of the content for a base game and expansions.</summary>
public class ContentData
{

    public HashSet<string> loadedPacks;
    public List<ContentPack> allPacks;
    public Dictionary<string, StringKey> packSymbolDict;

    private Dictionary<Type, Dictionary<string, IContent>> Content = new Dictionary<Type, Dictionary<string, IContent>>();

    /// <summary>
    /// Seach the provided path for all content packs and read meta data.</summary>
    /// <param name="path">Path to search for content packs.</param>
    public ContentData(string path)
    {
        // This is pack type for sorting packs
        loadedPacks = new HashSet<string>();

        // This is pack symbol list
        packSymbolDict = new Dictionary<string, StringKey>();

        //This has the game game and all expansions, general info
        allPacks = new List<ContentPack>();


        // Search each directory in the path (one should be base game, others expansion.  Names don't matter
        GetBuildInContentPacks(path);
        GetCustomContentPacks();
    }

    protected Dictionary<string, IContent> ContentOfType<T>() where T : IContent
    {
        Content.TryGetValue(typeof(T), out Dictionary<string, IContent> content);
        if (content == null)
        {
            content = new Dictionary<string, IContent>();
            Content[typeof(T)] = content;
        }
        return content;
    }

    public void AddOrReplace<T>(string name, T content) where T : IContent
    {
        ContentOfType<T>()[name] = content;
    }

    public bool TryGet<T>(string name, out T value) where T : IContent
    {
        var contains = ContentOfType<T>().TryGetValue(name, out IContent obj);
        value = (T)obj;
        return contains;
    }

    public T Get<T>(string name) where T : IContent
    {
        return (T)ContentOfType<T>()[name];
    }
    public IEnumerable<string> Keys<T>() where T : IContent
    {
        return ContentOfType<T>().Keys.AsEnumerable();
    }

    public IEnumerable<T> Values<T>() where T : IContent
    {
        return ContentOfType<T>().Values.Cast<T>().AsEnumerable();
    }

    public bool ContainsKey<T>(string key) where T : IContent
    {
        return ContentOfType<T>().ContainsKey(key);
    }

    public IEnumerable<KeyValuePair<string, T>> GetAll<T>() where T : IContent
    {
        return ContentOfType<T>().AsEnumerable()
            .Select(t => new KeyValuePair<string, T>(t.Key, (T)t.Value));
    }

    public int Count<T>() where T : IContent
    {
        return ContentOfType<T>().Count;
    }

    // textureCache is used to store previously loaded textures so they are faster next time
    // For the editor all defined images are loaded, requires ~1GB RAM
    // For quests only used tiles/tokens will be loaded
    public static Dictionary<string, Texture2D> textureCache;

    /// <summary>
    /// Get the path where game content is defined.</summary>
    /// <returns>
    /// The path as a string with a trailing '/'.</returns>
    public static string ContentPath()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            return Application.persistentDataPath + "/assets/content/";
        }
        return Application.streamingAssetsPath + "/content/";
    }

    // Return a list of id for all enbaled content packs
    public List<string> GetLoadedPackIDs()
    {
        return new List<string>(loadedPacks);
    }


    /// <summary>
    /// Get the path where ffg app content is imported.</summary>
    /// <returns>
    /// The path as a string without a trailing '/'.</returns>
    public static string ImportPath()
    {
        return GameTypePath + Path.DirectorySeparatorChar + "import";
    }

    /// <summary>
    /// Get download directory without trailing '/'
    /// </summary>
    /// <returns>location to save / load packages</returns>
    public static string DownloadPath()
    {
        return Game.AppData() + Path.DirectorySeparatorChar + "Download";
    }

    public static string CustomContentPackPath()
    {
        return DownloadPath() + Path.DirectorySeparatorChar + "ContentPacks";
    }

    public static string TempPath
    {
        get
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                return Path.Combine(Game.AppData(), "temp");
            }
            return Path.GetTempPath();
        }
    }

    public static string TempValkyriePath
    {
        get
        {
            return Path.Combine(TempPath, "Valkyrie");
        }
    }

    public static string GameTypePath
    {
        get
        {
            return Path.Combine(Game.AppData(), Game.Get().gameType.TypeName());
        }
    }

    public static string ValkyrieLoadPath
    {
        get
        {
            return Path.Combine(TempValkyriePath, "Load");
        }
    }

    public static string ValkyriePreloadPath
    {
        get
        {
            return Path.Combine(TempValkyriePath, "Preload");
        }
    }

    public static string ValkyrieLoadQuestPath
    {
        get
        {
            return Path.Combine(ValkyrieLoadPath, "quest");
        }
    }
    private void GetBuildInContentPacks(string path)
    {
        string[] officialContentFiles = Directory.GetFiles(path, ValkyrieConstants.ContentPackIniFile, SearchOption.AllDirectories);
        GetPacks(officialContentFiles, false, false);
    }

    private void GetCustomContentPacks()
    {
        string customContentPackPath = CustomContentPackPath();
        string[] files = GetDownloadedFilesFromManifest(customContentPackPath);
        GetPacks(files, true, true);
    }

    private static string[] GetDownloadedFilesFromManifest(string customContentPackPath)
    {
        //Parse manifest
        ManifestManager manager = new ManifestManager(customContentPackPath);
        var manifestData = manager.GetLocalContentPackManifestIniData();

        // Parse ini

        //Get all keys from manifest and combine them with pack file extension
        var downloadedPackFiles = manifestData.data.Select(s => Path.Combine(customContentPackPath, s.Key + ValkyrieConstants.ContentPackDownloadContainerExtension)).ToArray();
        return downloadedPackFiles;
    }

    private void GetPacks(string[] contentFiles, bool checkGameType, bool packIsContainer)
    {
        foreach (string p in contentFiles)
        {
            try
            {
                AddPackByGameType(checkGameType, packIsContainer, p);
            }
            catch (Exception ex)
            {
                ValkyrieDebug.Log("Warning: Failed to load content pack '" + p + "': " + ex.Message);
            }
        }
    }

    public void AddPackByGameType(bool checkGameType, bool packIsContainer, string path)
    {
        string gameTypeName = string.Empty;
        if (checkGameType)
        {
            gameTypeName = Game.Get().gameType.TypeName();
        }

        string contentPackPath = path;
        if (!packIsContainer)
        {
            contentPackPath = Path.GetDirectoryName(path);
        }

        PopulatePackListByPath(contentPackPath, gameTypeName, checkGameType, packIsContainer);
    }

    // Read a content pack for list of files and meta data
    private void PopulatePackListByPath(string path, string gameTypeName, bool checkGameType, bool packIsContainer)
    {
        if (packIsContainer)
        {
            string extractedPath = ExtractManager.ExtractSinglePackageFull(path);
            path = extractedPath;
        }

        // All packs must have a content_pack.ini, otherwise ignore
        ContentPack pack = null;

        string combinedContentPackLocalPath = path + Path.DirectorySeparatorChar + ValkyrieConstants.ContentPackIniFile;

        if (!File.Exists(combinedContentPackLocalPath) && packIsContainer)
        {
            // The content pack might be nested inside a subdirectory of the ZIP
            string[] subdirs = Directory.GetDirectories(path);
            foreach (string subdir in subdirs)
            {
                if (File.Exists(subdir + Path.DirectorySeparatorChar + ValkyrieConstants.ContentPackIniFile))
                {
                    path = subdir;
                    combinedContentPackLocalPath = path + Path.DirectorySeparatorChar + ValkyrieConstants.ContentPackIniFile;
                    break;
                }
            }
        }

        if (File.Exists(combinedContentPackLocalPath))
        {
            pack = GetPackData(path, gameTypeName, checkGameType);
            if (pack != null)
            {
                AddPackToAllPacksAndPackSymbol(pack, allPacks, packSymbolDict);
                // We finish without actually loading the content, this is done later (content optional)
            }
        }
        else
        {
            ValkyrieDebug.Log("Could not find content pack file in temporary path (please check if container export failed): " + combinedContentPackLocalPath);
        }
    }

    private void AddPackToAllPacksAndPackSymbol(ContentPack pack, List<ContentPack> allPacksList, Dictionary<string, StringKey> packSymbolDict)
    {
        // Remove existing pack if present (update scenario)
        var existingPack = allPacksList.FirstOrDefault(p => p.id.Equals(pack.id));
        if (existingPack != null)
        {
            allPacksList.Remove(existingPack);
        }
        
        if (packSymbolDict.ContainsKey(pack.id))
        {
            packSymbolDict.Remove(pack.id);
        }

        // Add content pack
        allPacksList.Add(pack);

        // Add symbol
        packSymbolDict.Add(pack.id, new StringKey("val", pack.id + "_SYMBOL"));
    }

    private static ContentPack GetPackData(string path, string gameTypeName, bool checkGameType)
    {
        // Get all data from the file
        IniData d = IniRead.ReadFromIni(path + Path.DirectorySeparatorChar + ValkyrieConstants.ContentPackIniFile);
        if (d == null)
        {
            ValkyrieDebug.Log("Warning: Could not read content_pack.ini in " + path + ", skipping pack.");
            return null;
        }

        // Some packs have a type
        string type = d.Get("ContentPack", "type");
        if (
            !checkGameType ||
            (
                !string.IsNullOrWhiteSpace(gameTypeName)
                && type.StartsWith(gameTypeName)
            )
        )
        {
            var pack = GetContentPack(path, d, type);
            if (pack == null)
            {
                ValkyrieDebug.Log("Could not find content pack file: " + path + $"Please check if type=\"{gameTypeName}\" was set correctly in content_pack.ini file.");
            }
            return pack;
        }

        return null;
    }

    private static ContentPack GetContentPack(string path, IniData d, string type)
    {
        ContentPack pack = new ContentPack();
        pack.type = type;
        if (d == null)
        {
            ValkyrieDebug.Log("Warning: Failed to get any data out of " + path + Path.DirectorySeparatorChar + "content_pack.ini, skipping pack.");
            return null;
        }

        pack.name = d.Get("ContentPack", "name");
        if (string.IsNullOrEmpty(pack.name))
        {
            ValkyrieDebug.Log("Warning: Failed to get name data out of " + path + Path.DirectorySeparatorChar + "content_pack.ini, skipping pack.");
            return null;
        }

        // id can be empty/missing
        pack.id = d.Get("ContentPack", "id");

        // If this is invalid we will just handle it later, not fatal
        string imageString = d.Get("ContentPack", "image");
        if (!string.IsNullOrEmpty(imageString))
        {
            if (imageString.IndexOf("{import}") == 0)
            {
                pack.image = ImportPath() + imageString.Substring(8);
            }
            else
            {
                pack.image = path + Path.DirectorySeparatorChar + imageString;
            }
        }

        // Black description isn't fatal
        pack.description = d.Get("ContentPack", "description");

        // Icon can be empty/missing
        string iconString = d.Get("ContentPack", "icon");
        if (!string.IsNullOrWhiteSpace(iconString))
        {
            pack.icon = path + Path.DirectorySeparatorChar + iconString;
        }

        // Get cloned packs
        string cloneString = d.Get("ContentPack", "clone");
        pack.clone = new List<string>();
        foreach (string s in cloneString.Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries))
        {
            pack.clone.Add(s);
        }

        // Get all the other ini files in the pack
        List<string> files = new List<string>();
        // content_pack file is included
        files.Add(path + Path.DirectorySeparatorChar + ValkyrieConstants.ContentPackIniFile);

        // No extra files is valid
        if (d.Get("ContentPackData") != null)
        {
            foreach (string file in d.Get("ContentPackData").Keys)
            {
                files.Add(path + Path.DirectorySeparatorChar + file);
            }
        }
        // Save list of files
        pack.iniFiles = files;

        // Get all the other ini files in the pack
        Dictionary<string, List<string>> dictFiles = new Dictionary<string, List<string>>();
        // No extra files is valid
        if (d.Get("LanguageData") != null)
        {
            foreach (string s in d.Get("LanguageData").Keys)
            {
                int firstSpace = s.IndexOf(' ');
                if (firstSpace <= 0 || firstSpace >= s.Length - 1)
                {
                    ValkyrieDebug.Log("Warning: Invalid LanguageData entry '" + s + "' in " + path + ", skipping.");
                    continue;
                }
                string id = s.Substring(0, firstSpace);
                string file = s.Substring(firstSpace + 1);
                if (!dictFiles.ContainsKey(id))
                {
                    dictFiles.Add(id, new List<string>());
                }
                dictFiles[id].Add(path + Path.DirectorySeparatorChar + file);
            }
        }
        // Save list of files
        pack.localizationFiles = dictFiles;
        return pack;
    }

    // Return a list of names for all found content packs
    public List<string> GetPacks()
    {
        List<string> names = new List<string>();
        allPacks.ForEach(cp => names.Add(cp.name));
        return names;
    }

    public string GetContentName(string id)
    {
        foreach (ContentPack cp in allPacks)
        {
            if (cp.id.Equals(id))
            {
                StringKey sk = new StringKey(cp.name);
                string translatedName = sk.Translate();
                
                // If it wasn't translated and is a plain ID, try prepending "pck" to find a translation.
                if (translatedName == cp.name && !cp.name.Contains("{"))
                {
                    StringKey pckKey = new StringKey("pck", cp.name);
                    if (pckKey.KeyExists()) return pckKey.Translate();
                }
                
                return translatedName;
            }
        }
        return id;
    }

    public string GetContentAcronym(string id)
    {
        foreach (ContentPack cp in allPacks)
        {
            if (cp.id.Equals(id))
            {
                return new StringKey("val", cp.id).Translate();
            }
        }
        return "";
    }

    public string GetContentSymbol(string id)
    {
        foreach (ContentPack cp in allPacks)
        {
            if (cp.id.Equals(id))
            {
                return new StringKey("val", cp.id + "_SYMBOL").Translate();
            }
        }
        return "";
    }

    public ContentPack GetPackById(string id)
    {
        foreach (ContentPack cp in allPacks)
        {
            if (cp.id.Equals(id))
            {
                return cp;
            }
        }
        return null;
    }

    internal bool AddContent<T>(string name, T d) where T : IContent
    {
        // If we don't already have one or it's lower priority then add this
        if (!TryGet(name, out T existingPackData)
            || existingPackData.Priority < d.Priority)
        {
            AddOrReplace(name, d);
            return true;
        }
        // items of the same priority belong to multiple packs
        else if (existingPackData.Priority == d.Priority)
        {
            existingPackData.Sets.AddRange(d.Sets);
            return false;
        }

        return false;
    }

    /// <summary>
    /// This will resove the asset name to a matching file and return the full file path including the file extension or null, if the file can't be resolved.
    /// </summary>
    public static string ResolveTextureFile(string name)
    {
        if (name == null) throw new ArgumentNullException("name");
        if (File.Exists(name))
        {
            return name;
        }

        // Check all possible extensions
        foreach (string extension in new[] { ".dds", ".pvr", ".png", ".jpg", ".jpeg", ".tex" })
        {
            string file = name + extension;
            if (File.Exists(file))
            {
                return file;
            }
        }
        return null;
    }

    // Get a unity texture from a file (dds or other unity supported format)
    public static Texture2D FileToTexture(string file)
    {
        if (file == null) throw new ArgumentNullException("file");
        return FileToTexture(file, Vector2.zero, Vector2.zero);
    }

    // Get a unity texture from a file (dds, svr or other unity supported format)
    // Crop to pos and size in pixels
    public static Texture2D FileToTexture(string file, Vector2 pos, Vector2 size)
    {
        if (file == null) throw new ArgumentNullException("file");
        var resolvedFile = ResolveTextureFile(file);
        // return if file could not be resolved
        if (resolvedFile == null)
        {
            ValkyrieDebug.Log("Could not resolve file: '" + file + "'");
            return null;
        }
        file = resolvedFile;

        Texture2D texture = null;

        if (textureCache == null)
        {
            textureCache = new Dictionary<string, Texture2D>();
        }

        if (textureCache.ContainsKey(file))
        {
            texture = textureCache[file];
        }
        else
        {
            string ext = Path.GetExtension(file);
            if (ext.Equals(".dds", StringComparison.InvariantCultureIgnoreCase))
            {
                texture = DdsToTexture(file);
            }
            else if (ext.Equals(".pvr", StringComparison.InvariantCultureIgnoreCase))
            {
                texture = PvrToTexture(file);
            }
            else // If the image isn't one of the formats above, just use unity file load
            {
                texture = ImageToTexture(file);
            }
            if (!file.Contains(TempPath))
            {
                textureCache.Add(file, texture);
            }
        }
        // Get whole image
        if (size.x == 0) return texture;

        // Get part of the image
        // Array of pixels from image
        Color[] pix = texture.GetPixels(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y), Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.y));
        // Empty texture
        var subTexture = new Texture2D(Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.y));
        // Set pixels
        subTexture.SetPixels(pix);
        subTexture.Apply();
        return subTexture;
    }

    private static Texture2D DdsToTexture(string file)
    {
        if (file == null) throw new ArgumentNullException("file");
        // Unity doesn't support dds directly, have to do hackery
        // Read the data
        byte[] ddsBytes = null;
        try
        {
            ddsBytes = File.ReadAllBytes(file);
        }
        catch (Exception ex)
        {
            if (!File.Exists(file))
                ValkyrieDebug.Log("Warning: DDS Image missing: '" + file + "'");
            else
                ValkyrieDebug.Log("Warning: DDS Image loading of file '" + file + "' failed with " + ex.GetType().Name + " message: " + ex.Message);
            return null;
        }
        // Check for valid header
        byte ddsSizeCheck = ddsBytes[4];
        if (ddsSizeCheck != 124)
        {
            ValkyrieDebug.Log("Warning: Image invalid: '" + file + "'");
            return null;
        }

        // Extract dimensions
        int height = ddsBytes[13] * 256 + ddsBytes[12];
        int width = ddsBytes[17] * 256 + ddsBytes[16];

        /*20-23 pit
         * 24-27 dep
         * 28-31 mm
         * 32-35 al
         * 36-39 res
         * 40-43 sur
         * 44-51 over
         * 52-59 des
         * 60-67 sov
         * 68-75 sblt
         * 76-79 size
         * 80-83 flags
         * 84-87 fourCC
         * 88-91 bpp
         * 92-95 red
         */

        char[] type = new char[4];
        type[0] = (char)ddsBytes[84];
        type[1] = (char)ddsBytes[85];
        type[2] = (char)ddsBytes[86];
        type[3] = (char)ddsBytes[87];

        // Copy image data (skip header)
        const int DDS_HEADER_SIZE = 128;
        byte[] dxtBytes = new byte[ddsBytes.Length - DDS_HEADER_SIZE];
        Buffer.BlockCopy(ddsBytes, DDS_HEADER_SIZE, dxtBytes, 0, ddsBytes.Length - DDS_HEADER_SIZE);

        Texture2D texture = null;

        if (ddsBytes[87] == '5')
        {
            texture = new Texture2D(width, height, TextureFormat.DXT5, false);
        }
        else if (ddsBytes[87] == '1')
        {
            texture = new Texture2D(width, height, TextureFormat.DXT1, false);
        }
        else if (ddsBytes[88] == 32)
        {
            if (ddsBytes[92] == 0)
            {
                texture = new Texture2D(width, height, TextureFormat.BGRA32, false);
            }
            else
            {
                texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            }
        }
        else if (ddsBytes[88] == 24)
        {
            texture = new Texture2D(width, height, TextureFormat.RGB24, false);
        }
        else
        {
            ValkyrieDebug.Log("Warning: Image invalid: '" + file + "'");
        }
        texture.LoadRawTextureData(dxtBytes);
        texture.Apply();
        return texture;
    }

    private static Texture2D PvrToTexture(string file)
    {
        if (file == null) throw new ArgumentNullException("file");

        long pixelformat = -1;
        try
        {
            byte[] data = null;
            if (File.Exists(file))
            {
                data = File.ReadAllBytes(file);
            }
            else
            {
                string imagePath = new Uri(file).AbsoluteUri;
                using (UnityEngine.Networking.UnityWebRequest uwr = UnityEngine.Networking.UnityWebRequest.Get(imagePath))
                {
                    var op = uwr.SendWebRequest();
                    while (!op.isDone) { }

                    if (uwr.isNetworkError || uwr.isHttpError)
                    {
                        throw new Exception(uwr.error);
                    }
                    data = uwr.downloadHandler.data;
                }
            }

            // *** HEADER ****
            // int verison
            // int flags
            pixelformat = BitConverter.ToInt64(data, 8);
            // int color space
            // int channel type
            int height = BitConverter.ToInt32(data, 24);
            int width = BitConverter.ToInt32(data, 28);
            // int depth
            // int num surfaces
            // int num faces
            // int mip map count
            // int meta data size

            // *** IMAGE DATA ****
            const int PVR_HEADER_SIZE = 52;
            var image = new byte[data.Length - PVR_HEADER_SIZE];
            Buffer.BlockCopy(data, PVR_HEADER_SIZE, image, 0, data.Length - PVR_HEADER_SIZE);
            Texture2D texture = null;
            switch (pixelformat)
            {
                case 22: // ETC2_RGB4
                    texture = new Texture2D(width, height, TextureFormat.ETC2_RGB, false, true);
                    texture.LoadRawTextureData(image);
                    texture.Apply();
                    break;
                case 23:  // ETC2_RGB8
                    texture = new Texture2D(width, height, TextureFormat.ETC2_RGBA8, false, true);
                    texture.LoadRawTextureData(image);
                    texture.Apply();
                    break;
                default:
                    ValkyrieDebug.Log("Warning: PVR unknown pixelformat: '" + pixelformat + "' in file: '" + file + "'");
                    break;
            }
            return texture;
        }
        catch (Exception ex)
        {
            if (!File.Exists(file))
                ValkyrieDebug.Log("Warning: PVR Image missing: '" + file + "'");
            else
                ValkyrieDebug.Log("Warning: PVR Image loading of file '" + file + "' failed with " + ex.GetType().Name + " message: " + ex.Message + " pixelformat: '" + pixelformat + "'");
            return null;
        }
    }

    private static Texture2D ImageToTexture(string file)
    {
        if (file == null) throw new ArgumentNullException("file");
        try
        {
            if (File.Exists(file))
            {
                byte[] data = File.ReadAllBytes(file);
                Texture2D tex = new Texture2D(2, 2);
                if (tex.LoadImage(data))
                {
                    return tex;
                }
                else
                {
                    ValkyrieDebug.Log("Warning: ImageToTexture failed to LoadImage for: " + file);
                    return null;
                }
            }
            else
            {
                string imagePath = new Uri(file).AbsoluteUri;
                using (UnityEngine.Networking.UnityWebRequest uwr = UnityEngine.Networking.UnityWebRequestTexture.GetTexture(imagePath))
                {
                    var op = uwr.SendWebRequest();
                    while (!op.isDone) { }

                    if (uwr.isNetworkError || uwr.isHttpError)
                    {
                        throw new Exception(uwr.error);
                    }
                    return UnityEngine.Networking.DownloadHandlerTexture.GetContent(uwr);
                }
            }
        }
        catch (Exception ex)
        {
            if (!File.Exists(file))
                ValkyrieDebug.Log("Warning: Image missing: '" + file + "'");
            else
                ValkyrieDebug.Log("Warning: Image loading of file '" + file + "' failed with " + ex.GetType().Name + " message: " + ex.Message);
            return null;
        }
    }

}