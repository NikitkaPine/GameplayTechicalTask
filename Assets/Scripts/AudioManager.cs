using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource audioEffectSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource repeatAudioEffectSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip goodSound;
    [SerializeField] private AudioClip badSound;
    [SerializeField] private AudioClip newScoreSound;
    [SerializeField] private AudioClip lessTimeSound;
    [SerializeField] private AudioClip gameOverSound;

    [Header("Settings")]
    [SerializeField] private float audioEffectVolume;
    [SerializeField] private float musicVolume;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SetupAudio();
    }

    public void SetupAudio()
    {
        musicSource.Play();
        audioEffectSource.volume = audioEffectVolume;
        musicSource.volume = musicVolume;
        repeatAudioEffectSource.volume = audioEffectVolume;
        musicSource.loop = true;
    }
    public void PlayShootSound()
    {
        PlaySound(shootSound);
    }

    public void PlayGoodSound()
    {
        PlaySound(goodSound);
    }

    public void PlayBadSound()
    {
        PlaySound(badSound);
    }

    public void PlayNewScoreSound()
    {
        musicSource.Stop();
        StopLessTimeSound();
    }

    public void PlayLessTimeSound()
    {
        repeatAudioEffectSource.clip = lessTimeSound;  
        repeatAudioEffectSource.loop = true;            
        repeatAudioEffectSource.Play();
    }
    public void StopLessTimeSound()
    {
        repeatAudioEffectSource.Stop();
    }

    public void PlayGameOverSound()
    {
        PlaySound(gameOverSound);
        musicSource.Stop();
        StopLessTimeSound();
        
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioEffectSource != null)
        {
            audioEffectSource.PlayOneShot(clip);
        }
    }
}
