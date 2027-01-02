using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering.Universal;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public sealed class UIManager : Singleton<UIManager>
{
    private const int PopupBaseSortingOrder = 100;

    public GameOverUI ActiveGameOverUI { get; internal set; }

    [SerializeField] private Camera tooltipCamera;
    [SerializeField] private Camera popupCamera;

    [SerializeField] private Transform tooltipTransform;
    [SerializeField] private Transform popupTransform;

    public UIMain CurrentUI { get; private set; }

    private AsyncOperationHandle<GameObject> currentUIHandle;
    private Scene currentUIScene;
    private readonly Stack<(string address, PopupUI popup, AsyncOperationHandle<GameObject> handle)>
        popupStack = new();
    private readonly HashSet<string> openedPopupAddresses = new();
    private CancellationTokenSource openingPopup;
    private Scene popupScene;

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
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;
        SceneManager.sceneUnloaded += HandleSceneUnloaded;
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

    public void RegisterUICameras(Camera mainCamera)
    {
        if (mainCamera == null)
        {
            Debug.LogError("MainCamera가 존재하지 않습니다.");
            return;
        }

        var cameraData = mainCamera.GetUniversalAdditionalCameraData();
        var stack = cameraData.cameraStack;

        if (stack == null)
        {
            Debug.LogError("Camera Stack을 사용할 수 없습니다.");
            return;
        }

        stack.Remove(popupCamera);
        stack.Remove(tooltipCamera);

        stack.Add(popupCamera);
        stack.Add(tooltipCamera);
    }

    private static async UniTask<(T ui, AsyncOperationHandle<GameObject> handle)> LoadUIAsync<T>(
        string address, Transform parent, CancellationToken token) where T : UIBase
    {
        token.ThrowIfCancellationRequested();

        AsyncOperationHandle<GameObject> handle =
            Addressables.InstantiateAsync(address, parent, trackHandle: false);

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

            return (ui, handle);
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

    public async UniTask<T> OpenMainUIAsync<T>(
        string address,
        CancellationToken token) where T : UIMain
    {
        var (ui, handle) = await LoadUIAsync<T>(address, null, token);
        ReleaseMainUI();
        CurrentUI = ui;
        currentUIHandle = handle;
        currentUIScene = ui.gameObject.scene;
        return ui;
    }

    public async UniTask<bool> OpenPopupAsync(
        string address,
        CancellationToken token,
        Action<PopupUI> configure = null)
    {
        token.ThrowIfCancellationRequested();

        if (openingPopup != null ||
            string.IsNullOrWhiteSpace(address) ||
            openedPopupAddresses.Contains(address) ||
            (address == Constants.UI.Popup.Pause && ActiveGameOverUI != null))
        {
            return false;
        }

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            token, destroyCancellationToken);
        openingPopup = cts;
        popupScene = SceneManager.GetActiveScene();
        AsyncOperationHandle<GameObject> handle = default;

        try
        {
            if (popupTransform == null)
            {
                throw new InvalidOperationException("PopupRoot가 연결되지 않았습니다.");
            }

            PopupUI popup;
            (popup, handle) = await LoadUIAsync<PopupUI>(address, popupTransform, cts.Token);
            cts.Token.ThrowIfCancellationRequested();

            configure?.Invoke(popup);

            if (popup.TryGetComponent<Canvas>(out var canvas) && canvas.isRootCanvas)
            {
                if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
                {
                    canvas.worldCamera = popupCamera;
                }

                canvas.sortingOrder = PopupBaseSortingOrder + popupStack.Count;
            }

            popup.transform.SetAsLastSibling();
            popup.SetInteractable(true);

            if (popupStack.Count > 0)
            {
                popupStack.Peek().popup.SetInteractable(false);
            }

            popupStack.Push((address, popup, handle));
            openedPopupAddresses.Add(address);
            handle = default;

            try
            {
                popup.OnOpened();
            }
            catch
            {
                // 열기 실패 시 스택과 이전 팝업의 입력 상태를 복구한다.
                if (popupStack.Count > 0 && popupStack.Peek().popup == popup)
                {
                    CloseTopPopup();
                }

                throw;
            }

            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return false;
        }
        finally
        {
            openingPopup = null;
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }
    }

    public void HandleBack()
    {
        if (ActiveGameOverUI != null || openingPopup != null)
        {
            return;
        }

        if (popupStack.Count > 0)
        {
            ClosePopup();
            return;
        }

        if (SceneManager.GetActiveScene().name == Constants.Scene.Game)
        {
            OpenPopupAsync(
                Constants.UI.Popup.Pause,
                destroyCancellationToken).Forget();
        }
    }

    public bool ClosePopup(PopupUI popup)
    {
        if (popupStack.Count == 0 || popupStack.Peek().popup != popup)
        {
            return false;
        }

        return ClosePopup();
    }

    public bool ClosePopup()
    {
        if (openingPopup != null || popupStack.Count == 0)
        {
            return false;
        }

        CloseTopPopup();
        return true;
    }

    private void CloseTopPopup()
    {
        ReleaseTopPopup();

        if (popupStack.Count > 0)
        {
            popupStack.Peek().popup.SetInteractable(true);
        }
    }

    private void ReleaseTopPopup()
    {
        var entry = popupStack.Pop();
        openedPopupAddresses.Remove(entry.address);

        if (entry.popup != null)
        {
            try
            {
                entry.popup.OnClosed();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            entry.popup.gameObject.SetActive(false);
        }

        if (entry.handle.IsValid())
        {
            Addressables.Release(entry.handle);
        }
    }

    public void ClearPopup()
    {
        openingPopup?.Cancel();

        while (popupStack.Count > 0)
        {
            ReleaseTopPopup();
        }

        popupScene = default;
    }

    public void ReleaseMainUI()
    {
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
        if (scene == popupScene)
        {
            ClearPopup();
        }

        if (scene == currentUIScene)
        {
            ReleaseMainUI();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;
        ClearPopup();
        ReleaseMainUI();
    }
}
