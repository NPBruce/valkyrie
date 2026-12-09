using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;

/// <summary>
/// Cross-platform text-to-speech fallback preferring neural voices (edge-tts) cached as MP3
/// and played through Audio.Play(..., isVoice: true), with OS speech fallback when offline.
/// </summary>
public static class TextToSpeech
{
    public const string DefaultNeuralVoice = "en-US-AndrewMultilingualNeural";

    private static readonly Regex TagRegex = new Regex(@"\[/?[a-zA-Z0-9=#'""\s]+\]|</?[a-zA-Z0-9=#'""\s]+>|\{[^}]+\}", RegexOptions.Compiled);
    private static readonly Regex WhitespaceRegex = new Regex(@"\s+", RegexOptions.Compiled);
    private static Process activeProcess;
    private static readonly object ProcessLock = new object();
    private static readonly ConcurrentQueue<Action> MainThreadActions = new ConcurrentQueue<Action>();
    private static int speechGeneration = 0;

    public static bool IsEnabled()
    {
        Game game = Game.Get();
        if (game == null || game.config == null || game.config.data == null)
        {
            return false;
        }
        return game.config.data.Get("UserConfig", "tts") == "1";
    }

    public static string GetConfiguredVoice()
    {
        Game game = Game.Get();
        if (game != null && game.config != null && game.config.data != null)
        {
            string configured = game.config.data.Get("UserConfig", "ttsVoice");
            if (!string.IsNullOrEmpty(configured)) return configured.Trim();
        }
        return DefaultNeuralVoice;
    }

    public static string StripRichText(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        string cleaned = input.Replace("\\n", " ").Replace("\r", " ").Replace("\n", " ");
        cleaned = TagRegex.Replace(cleaned, "");
        cleaned = WhitespaceRegex.Replace(cleaned, " ").Trim();
        return cleaned;
    }

    public static string GetCachePath(string cacheDir, string voice, string text)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes((voice ?? DefaultNeuralVoice) + "\n" + (text ?? "")));
            var sb = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++) sb.Append(bytes[i].ToString("x2"));
            return Path.Combine(cacheDir, sb.ToString() + ".mp3");
        }
    }

    public static string FindEdgeTtsExecutable()
    {
        string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] candidates =
        {
            Path.Combine(userProfile, ".local", "bin", "edge-tts.exe"),
            Path.Combine(userProfile, ".local", "bin", "edge-tts"),
            "edge-tts.exe",
            "edge-tts"
        };
        foreach (string candidate in candidates)
        {
            if (Path.IsPathRooted(candidate) && File.Exists(candidate))
            {
                return candidate;
            }
        }
        string pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (string dir in pathEnv.Split(Path.PathSeparator))
        {
            if (string.IsNullOrEmpty(dir)) continue;
            foreach (string exe in new[] { "edge-tts.exe", "edge-tts" })
            {
                string full = Path.Combine(dir.Trim(), exe);
                if (File.Exists(full)) return full;
            }
        }
        return null;
    }

    public static void DrainMainThreadActions()
    {
        while (MainThreadActions.TryDequeue(out Action act))
        {
            act?.Invoke();
        }
    }

    public static void Speak(string rawText)
    {
        if (!IsEnabled()) return;
        string text = StripRichText(rawText);
        if (string.IsNullOrEmpty(text)) return;

        Stop();
        int gen = Interlocked.Increment(ref speechGeneration);
        string voice = GetConfiguredVoice();
        string cacheDir = Path.Combine(Application.temporaryCachePath, "tts_cache");
        string cacheFile = GetCachePath(cacheDir, voice, text);

        if (File.Exists(cacheFile) && new FileInfo(cacheFile).Length > 0)
        {
            PlayCachedAudio(cacheFile, gen);
            return;
        }

        string edgeExe = FindEdgeTtsExecutable();
        if (!string.IsNullOrEmpty(edgeExe))
        {
            ThreadPool.QueueUserWorkItem(_ => SynthesizeNeuralAndPlay(edgeExe, voice, text, cacheDir, cacheFile, gen));
            return;
        }

        SpeakOfflineFallback(text);
    }

    private static void SynthesizeNeuralAndPlay(string edgeExe, string voice, string text, string cacheDir, string cacheFile, int gen)
    {
        try
        {
            Directory.CreateDirectory(cacheDir);
            string tempFile = cacheFile + ".tmp";
            string textFile = cacheFile + ".txt";
            File.WriteAllText(textFile, text, Encoding.UTF8);

            var psi = new ProcessStartInfo
            {
                FileName = edgeExe,
                Arguments = string.Format("--voice \"{0}\" --file \"{1}\" --write-media \"{2}\"", voice, textFile, tempFile),
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (Process proc = Process.Start(psi))
            {
                if (proc != null) proc.WaitForExit(15000);
            }
            if (File.Exists(textFile)) File.Delete(textFile);

            if (File.Exists(tempFile) && new FileInfo(tempFile).Length > 0)
            {
                if (File.Exists(cacheFile)) File.Delete(cacheFile);
                File.Move(tempFile, cacheFile);
                MainThreadActions.Enqueue(() => PlayCachedAudio(cacheFile, gen));
                return;
            }
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
        catch (Exception ex)
        {
            ValkyrieTools.ValkyrieDebug.Log("Warning: neural TTS failed, falling back: " + ex.Message);
        }

        if (Volatile.Read(ref speechGeneration) == gen)
        {
            MainThreadActions.Enqueue(() => SpeakOfflineFallback(text));
        }
    }

    private static void PlayCachedAudio(string filePath, int gen)
    {
        if (Volatile.Read(ref speechGeneration) != gen) return;
        Game game = Game.Get();
        if (game != null && game.audioControl != null)
        {
            game.audioControl.Play(filePath, true);
        }
    }

    private static void SpeakOfflineFallback(string text)
    {
        try
        {
            ProcessStartInfo psi = BuildStartInfo();
            if (psi == null) return;

            Process proc = Process.Start(psi);
            if (proc == null) return;

            lock (ProcessLock)
            {
                activeProcess = proc;
            }

            proc.StandardInput.Write(text);
            proc.StandardInput.Close();
        }
        catch (Exception ex)
        {
            ValkyrieTools.ValkyrieDebug.Log("Warning: TTS failed: " + ex.Message);
        }
    }

    public static void Stop()
    {
        Interlocked.Increment(ref speechGeneration);
        Game game = Game.Get();
        if (game != null && game.audioControl != null)
        {
            game.audioControl.StopAudioEffect();
        }
        lock (ProcessLock)
        {
            if (activeProcess != null)
            {
                try
                {
                    if (!activeProcess.HasExited)
                    {
                        activeProcess.Kill();
                    }
                    activeProcess.Dispose();
                }
                catch
                {
                    // Ignore already-exited TTS process
                }
                activeProcess = null;
            }
        }
    }

    private static ProcessStartInfo BuildStartInfo()
    {
        string fileName = null;
        string args = null;

        if (Application.platform == RuntimePlatform.WindowsPlayer ||
            Application.platform == RuntimePlatform.WindowsEditor)
        {
            fileName = "powershell.exe";
            args = "-NoProfile -NonInteractive -WindowStyle Hidden -Command \"Add-Type -AssemblyName System.Speech; $s = New-Object System.Speech.Synthesis.SpeechSynthesizer; $s.Speak([Console]::In.ReadToEnd())\"";
        }
        else if (Application.platform == RuntimePlatform.OSXPlayer ||
                 Application.platform == RuntimePlatform.OSXEditor)
        {
            fileName = "say";
            args = "-f -";
        }
        else if (Application.platform == RuntimePlatform.LinuxPlayer ||
                 Application.platform == RuntimePlatform.LinuxEditor)
        {
            fileName = "spd-say";
            args = "-e";
        }

        if (fileName == null) return null;

        return new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = args,
            UseShellExecute = false,
            RedirectStandardInput = true,
            CreateNoWindow = true
        };
    }
}
