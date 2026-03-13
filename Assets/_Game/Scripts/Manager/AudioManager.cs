using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    [Header("Music")]
    [SerializeField] private AudioSource musicSource;

    [Header("SFX Pool")]
    [SerializeField] private int sfxPoolSize = 10;
    private List<AudioSource> sfxSources;
    private int nextSfxIndex = 0;

    [Header("Music Clips")]
    public AudioClip bg;

    [Header("SFX Clips")]
    public AudioClip sfxAttack;
    public AudioClip sfxHit;
    public AudioClip sfxMove;
    public AudioClip sfxJump;
    public AudioClip sfxButton;
    public AudioClip sfxCollectMoney;
    public AudioClip sfxBoosterX2Money;
    public AudioClip sfxBrainrotCollected;
    public AudioClip sfxEffectCollected;
    public AudioClip sfxPopupOpen;
    public AudioClip sfxBuy;
    public AudioClip sfxWave;
    public AudioClip sfxRebirth;

    //public PlayerData AudioData { get; private set; }
    public bool IsMusicOn { get; private set; }
    public bool IsSoundOn { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        InitSfxPool();
    }

    private void Start()
    {
        //AudioData = DataManager.Instance.PlayerData;

        //SetMusic(AudioData.IsMusicOn);
        //SetSound(AudioData.IsSoundOn);

        PlayMusic(bg);
    }

    private void InitSfxPool()
    {
        sfxSources = new List<AudioSource>();
        for (int i = 0; i < sfxPoolSize; i++)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            sfxSources.Add(source);
        }
    }

    #region Music
    public void PlayMusic(AudioClip clip, float volume = 1f, bool loop = true)
    {
        if (clip == null) return;
        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
    #endregion

    #region SFX
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        AudioSource source = GetNextSfxSource();
        source.clip = clip;
        source.volume = volume;
        source.loop = false;
        source.Play();
    }

    private AudioSource GetNextSfxSource()
    {
        var source = sfxSources[nextSfxIndex];
        nextSfxIndex = (nextSfxIndex + 1) % sfxSources.Count;
        return source;
    }
    #endregion

    public void SetMusic(bool isOn)
    {
        IsMusicOn = isOn;
        //AudioData.IsMusicOn = isOn;
        SetMusicMute(!isOn);
    }

    public void SetSound(bool isOn)
    {
        IsSoundOn = isOn;
        //AudioData.IsSoundOn = isOn;
        SetSfxMute(!isOn);
    }

    private void SetMusicMute(bool mute)
    {
        musicSource.mute = mute;
    }

    private void SetSfxMute(bool mute)
    {
        foreach (var src in sfxSources)
            src.mute = mute;
    }
    
}
