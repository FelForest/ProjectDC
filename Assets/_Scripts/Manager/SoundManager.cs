using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private AudioSource audioSourcePrefab;

    private ObjectPool<AudioSource> pool;

    public override void Setup()
    {
        base.Setup();

        if (Instance != this || pool != null)
        {
            return;
        }

        pool = new ObjectPool<AudioSource>(
            createFunc: CreateAudioSource,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroySource
        );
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
        source.gameObject.SetActive(true);
    }

    private void OnRelease(AudioSource source)
    {
        source.Stop();
        source.clip = null;

        source.gameObject.SetActive(false);
    }

    private void OnDestroySource(AudioSource source)
    {
        Destroy(source.gameObject);
    }
}
