using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Cross-platform OS text-to-speech fallback for events without recorded voice-over audio.
/// </summary>
public static class TextToSpeech
{
    private static readonly Regex TagRegex = new Regex(@"\[/?[a-zA-Z0-9=#'""\s]+\]|</?[a-zA-Z0-9=#'""\s]+>|\{[^}]+\}", RegexOptions.Compiled);
    private static readonly Regex WhitespaceRegex = new Regex(@"\s+", RegexOptions.Compiled);
    private static Process activeProcess;
    private static readonly object ProcessLock = new object();

    public static bool IsEnabled()
    {
        Game game = Game.Get();
        if (game == null || game.config == null || game.config.data == null)
        {
            return false;
        }
        return game.config.data.Get("UserConfig", "tts") == "1";
    }

    public static string StripRichText(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        string cleaned = input.Replace("\\n", " ").Replace("\r", " ").Replace("\n", " ");
        cleaned = TagRegex.Replace(cleaned, "");
        cleaned = WhitespaceRegex.Replace(cleaned, " ").Trim();
        return cleaned;
    }

    public static void Speak(string rawText)
    {
        if (!IsEnabled()) return;
        string text = StripRichText(rawText);
        if (string.IsNullOrEmpty(text)) return;

        Stop();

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
