using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private AudioSource audioSourcePrefab;

    private ObjectPool<AudioSource> pool;
    private readonly HashSet<AudioSource> activeEffects = new();
    private float sfxVolume = 1f;

    public override void Setup()
    {
        base.Setup();

        if (Instance != this || pool != null)
        {
            return;
        }

        ApplyVolume(SettingManager.Instance.Settings);

        pool = new ObjectPool<AudioSource>(
            createFunc: CreateAudioSource,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroySource
        );
    }

    public void ApplyVolume(SettingsData settings)
    {
        AudioListener.volume = settings.MasterVolume;
        sfxVolume = settings.SFXVolume;

        if (audioSourcePrefab == null)
        {
            return;
        }

        foreach (AudioSource source in activeEffects)
        {
            source.volume = audioSourcePrefab.volume * sfxVolume;
        }
    }

    public void PlayOneShotSound(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        AudioSource source = pool.Get();

        source.clip = clip;
        source.Play();

        ReturnAfterPlayAsync(source).Forget();
    }

    private async UniTask ReturnAfterPlayAsync(AudioSource source)
    {
        bool canceled = await UniTask.WaitUntil(
            () => !source.isPlaying,
            cancellationToken: destroyCancellationToken
        ).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        pool.Release(source);
    }

    private AudioSource CreateAudioSource()
    {
        return Instantiate(audioSourcePrefab, transform);
    }

    private void OnGet(AudioSource source)
    {
        source.volume = audioSourcePrefab.volume * sfxVolume;
        activeEffects.Add(source);
        source.gameObject.SetActive(true);
    }

    private void OnRelease(AudioSource source)
    {
        activeEffects.Remove(source);
        source.Stop();
        source.clip = null;

        source.gameObject.SetActive(false);
    }

    private void OnDestroySource(AudioSource source)
    {
        Destroy(source.gameObject);
    }
}
