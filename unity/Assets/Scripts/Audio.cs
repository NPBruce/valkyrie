using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ValkyrieTools;

public class Audio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioSource audioSourceEffect;
    public AudioSource audioSourceAmbient;
    public GameObject effectsObject;
    public AudioClip eventClip;
    public List<AudioClip> music;
    public bool fadeOut = false;
    public bool fetchingMusic = false;
    public int musicIndex = 0;
    public float effectVolume;
    public float musicVolume;
    public float voiceVolume = 1f;
    public List<AudioClip> defaultQuestMusic;

    void Start()
    {
        Game game = Game.Get();
        audioSource = gameObject.AddComponent<AudioSource>();
        string vSet = game.config.data.Get("UserConfig", "music");
        float.TryParse(vSet, out musicVolume);
        if (vSet.Length == 0) musicVolume = 1;
        audioSource.volume = musicVolume;

        gameObject.transform.SetParent(game.cc.gameObject.transform);
        music = new List<AudioClip>();
        defaultQuestMusic = null;

        effectsObject = new GameObject("audioeffects");
        effectsObject.transform.SetParent(game.cc.gameObject.transform);
        audioSourceEffect = effectsObject.AddComponent<AudioSource>();
        vSet = game.config.data.Get("UserConfig", "effects");
        float.TryParse(vSet, out effectVolume);
        if (vSet.Length == 0) effectVolume = 1;

        voiceVolume = ResolveVoiceVolume(game.config.data.Get("UserConfig", "voice"), effectVolume);

        GameObject ambientObj = new GameObject("audioambient");
        ambientObj.transform.SetParent(game.cc.gameObject.transform);
        audioSourceAmbient = ambientObj.AddComponent<AudioSource>();
        audioSourceAmbient.loop = true;
        audioSourceAmbient.volume = musicVolume;
    }

    /// <summary>Parses UserConfig voice volume, falling back to effectVolume if unset.</summary>
    public static float ResolveVoiceVolume(string voiceSetting, float fallbackEffectVolume)
    {
        if (!string.IsNullOrEmpty(voiceSetting) && float.TryParse(voiceSetting, out float parsed))
        {
            return Mathf.Clamp01(parsed);
        }
        return Mathf.Clamp01(fallbackEffectVolume);
    }

    private void FixedUpdate()
    {
        TextToSpeech.DrainMainThreadActions();
        if (fadeOut)
        {
            audioSource.volume -= 0.01f;
            if (audioSource.volume <= 0)
            {
                audioSource.volume = 0;
                fadeOut = false;
                audioSource.Stop();
            }
        }
        if (!audioSource.isPlaying)
        {
            audioSource.volume = musicVolume;
            UpdateMusic();
        }
    }

    public void StopMusic()
    {
        StartCoroutine(PlayMusic(new List<string>(), false));
    }
    
    public void PlayDefaultQuestMusic(List<string> fileNames)
    {
        StartCoroutine(PlayMusic(fileNames, true));
    }

    public void PlayMusic(List<string> fileNames)
    {
        StartCoroutine(PlayMusic(fileNames, false));
    }

    public void PlayTrait(string trait)
    {
        List<string> files = new List<string>();
        foreach (AudioData ad in Game.Get().cd.Values<AudioData>())
        {
            if (ad.ContainsTrait(trait))
            {
                files.Add(ad.file);
            }
        }
        if (files.Count > 0) StartCoroutine(PlayEffect(files[Random.Range(0, files.Count)]));
    }

    public void Play(string file, bool isVoice = false)
    {
        if (file.Length > 0) StartCoroutine(PlayEffect(file, isVoice ? voiceVolume : -1f));
    }

    public void PlayTest()
    {
        AudioClip test = (AudioClip)Resources.Load("test");
        audioSourceEffect.PlayOneShot(test, effectVolume);
    }

    private IEnumerator PlayMusic(List<string> fileNames, bool isDefaultQuestMusic)
    {
        while (fetchingMusic)
        {
            yield return null;
        }
        fetchingMusic = true;
        List<AudioClip> newMusic = new List<AudioClip>();
        foreach (string s in fileNames)
        {
            string fileName = s;
            using (UnityEngine.Networking.UnityWebRequest uwr = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip(new System.Uri(fileName).AbsoluteUri, GetAudioType(fileName)))
            {
                yield return uwr.SendWebRequest();
#if UNITY_2020_2_OR_NEWER
                if (uwr.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
#else
                if (!uwr.isNetworkError && !uwr.isHttpError)
#endif
                {
                    newMusic.Add(UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(uwr));
                }
            }
        }
        music = newMusic;
        if (isDefaultQuestMusic)
        {
            defaultQuestMusic = music;
        }

        musicIndex = 0;
        fetchingMusic = false;
        if (audioSource.isPlaying) fadeOut = true;
    }

    private static AudioType GetAudioType(string fileName)
    {
        if (fileName.EndsWith(".ogg", System.StringComparison.OrdinalIgnoreCase)) return AudioType.OGGVORBIS;
        if (fileName.EndsWith(".wav", System.StringComparison.OrdinalIgnoreCase)) return AudioType.WAV;
        if (fileName.EndsWith(".mp3", System.StringComparison.OrdinalIgnoreCase)) return AudioType.MPEG;
        return AudioType.UNKNOWN;
    }

    public IEnumerator PlayEffect(string fileName, float volumeOverride = -1f)
    {
        using (UnityEngine.Networking.UnityWebRequest uwr = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip(new System.Uri(fileName).AbsoluteUri, GetAudioType(fileName)))
        {
            yield return uwr.SendWebRequest();
#if UNITY_2020_2_OR_NEWER
            if (uwr.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
#else
            if (uwr.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
#endif
            {
                ValkyrieDebug.Log("Warning: Unable to load audio: " + fileName + " Error: " + uwr.error);
            }
            else
            {
                AudioClip clip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(uwr);
                if (clip != null)
                {
                    float vol = volumeOverride >= 0f ? volumeOverride : effectVolume;
                    audioSourceEffect.PlayOneShot(clip, vol);
                    if (clip.length > 0f)
                    {
                        yield return new WaitForSeconds(clip.length);
                    }
                }
            }
        }
    }

    public void UpdateMusic()
    {
        if (music.Count == 0)
            return;

        // if previous music has ended, play or restart default quest music
        if (musicIndex >= music.Count)
        {
            musicIndex = 0;
            if (defaultQuestMusic != null && defaultQuestMusic.Count > 0)
            { 
                music = defaultQuestMusic;
            }
        }

        audioSource.clip = music[musicIndex];
        audioSource.Play();
        // Set next music

        musicIndex++;
    }

    public void StopAudioEffect()
    {
        if(audioSourceEffect!=null)
            audioSourceEffect.Stop();
    }

    public void PlayAmbient(string file)
    {
        if (string.IsNullOrEmpty(file) || file.Equals("none") || file.Equals("stop"))
        {
            StopAmbient();
            return;
        }
        StartCoroutine(PlayAmbientLoop(file));
    }

    public void StopAmbient()
    {
        if (audioSourceAmbient != null)
        {
            audioSourceAmbient.Stop();
            audioSourceAmbient.clip = null;
        }
    }

    private IEnumerator PlayAmbientLoop(string fileName)
    {
        using (UnityEngine.Networking.UnityWebRequest uwr = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip(new System.Uri(fileName).AbsoluteUri, AudioType.UNKNOWN))
        {
            yield return uwr.SendWebRequest();
            if (uwr.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                ValkyrieDebug.Log("Warning: Unable to load ambient audio: " + fileName + " Error: " + uwr.error);
            }
            else if (audioSourceAmbient != null)
            {
                audioSourceAmbient.clip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(uwr);
                audioSourceAmbient.loop = true;
                audioSourceAmbient.volume = musicVolume;
                audioSourceAmbient.Play();
            }
        }
    }
}
