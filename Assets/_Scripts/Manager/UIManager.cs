using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public sealed class UIManager : Singleton<UIManager>
{
    public UIMain CurrentUI { get; private set; }

    private AsyncOperationHandle<GameObject> currentUIHandle;
    private Scene currentUIScene;

    public override void Setup()
    {
        base.Setup();

        if (Instance != this)
        {
            return;
        }

        SetupPopup();
        SetupSetting();
        SetupLoading();
        SetupTooltip();
    }

    private void SetupPopup()
    {
        // 팝업 관리 초기화
        // 팝업 표시 순서 및 닫기 관리
    }

    private void SetupSetting()
    {
        // 설정창 초기화
        // SettingManager 연결
    }

    private void SetupLoading()
    {
        // 로딩 화면 초기화
    }

    private void SetupTooltip()
    {
        // 툴팁 초기화
    }

    public async UniTask<T> SetMainUIAsync<T>(
        string address,
        CancellationToken token) where T : UIMain
    {
        token.ThrowIfCancellationRequested();

        AsyncOperationHandle<GameObject> handle =
            Addressables.InstantiateAsync(
                address,
                trackHandle: false);

        try
        {
            GameObject instance = await handle.ToUniTask(
                cancellationToken: token,
                autoReleaseWhenCanceled: false);

            token.ThrowIfCancellationRequested();

            if (!instance.TryGetComponent<T>(out var ui))
            {
                throw new InvalidOperationException(
                    $"{typeof(T).Name} 컴포넌트가 없습니다. Address: {address}");
            }

            await ui.SetupAsync(token);

            token.ThrowIfCancellationRequested();

            ReleaseMainUI();

            CurrentUI = ui;
            currentUIHandle = handle;
            currentUIScene = instance.scene;

            SceneManager.sceneUnloaded += HandleSceneUnloaded;

            return ui;
        }
        catch
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }

            throw;
        }
    }

    public void ReleaseMainUI()
    {
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;

        if (currentUIHandle.IsValid())
        {
            Addressables.Release(currentUIHandle);
        }

        currentUIHandle = default;
        currentUIScene = default;
        CurrentUI = null;
    }

    private void HandleSceneUnloaded(Scene scene)
    {
        if (scene == currentUIScene)
        {
            ReleaseMainUI();
        }
    }

    private void OnDestroy()
    {
        ReleaseMainUI();
    }
}
