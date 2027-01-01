using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private SettingManager settingManager;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private InputManager inputManager;

    [field: SerializeField]
    public GameDatabase Database { get; private set; }

    public RunSaveData RunData { get; private set; }

    private bool isInitialized;
    private bool isLoadingScene;
    private CancellationTokenSource sceneSetupCts;

    #region Game Initialization

    private void Awake()
    {
        Setup();
    }

    public override void Setup()
    {
        base.Setup();

        if (Instance != this || isInitialized)
        {
            return;
        }

        bool isBootstrapScene =
            gameObject.scene.name == Constants.Scene.Bootstrap;

        DontDestroyOnLoad(gameObject);

        InitializeGame();

        isInitialized = true;

        if (isBootstrapScene)
        {
            BootstrapAsync(destroyCancellationToken).Forget();
        }
    }

    private void InitializeGame()
    {
        saveManager.Setup();
        settingManager.Setup(saveManager.LoadSettings());
        soundManager.Setup();
        Database.Setup();
        uiManager.Setup();
        inputManager.Setup();
    }

    private async UniTask BootstrapAsync(CancellationToken token)
    {
        try
        {
            await UniTask.NextFrame(token);

            AsyncOperation titleLoad = SceneManager.LoadSceneAsync(
                Constants.Scene.Title,
                LoadSceneMode.Single);

            if (titleLoad == null)
            {
                throw new InvalidOperationException(
                    "TitleScene 로드를 시작하지 못했습니다.");
            }

            titleLoad.allowSceneActivation = false;

            try
            {
                RunSaveData data = await saveManager.LoadRunAsync(token);

                token.ThrowIfCancellationRequested();

                RunData = data;
            }
            finally
            {
                titleLoad.allowSceneActivation = true;
            }

            await titleLoad;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // 게임 종료에 따른 초기화 취소
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    #endregion

    #region Pause

    public bool IsPaused { get; private set; }

    private float previousTimeScale = 1f;

    public void Pause()
    {
        if (IsPaused)
        {
            return;
        }

        previousTimeScale = Time.timeScale;
        IsPaused = true;
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!IsPaused)
        {
            return;
        }

        IsPaused = false;
        Time.timeScale = previousTimeScale;
    }

    private void OnDestroy()
    {
        Resume();
    }

    #endregion

    #region Scene Transition

    public void StartNewGame()
    {
        LoadSceneAsync(Constants.Scene.Saloon).Forget();
    }

    public void StartRun(RunSaveData data)
    {
        if (isLoadingScene || sceneSetupCts != null)
        {
            return;
        }

        if (data == null)
        {
            Debug.LogError("시작할 모험 데이터가 없습니다.");
            return;
        }

        if (!SaveRun(data))
        {
            return;
        }

        LoadSceneAsync(Constants.Scene.Game).Forget();
    }

    public bool SaveRun(RunSaveData data)
    {
        if (!saveManager.SaveRun(data))
        {
            return false;
        }

        RunData = data;

        return true;
    }

    public void SaveAndExit()
    {
        if (isLoadingScene || sceneSetupCts != null || RunData == null)
        {
            return;
        }

        // 마지막으로 저장된 체크포인트를 유지한다.
        LoadSceneAsync(Constants.Scene.Title).Forget();
    }

    public void ContinueGame()
    {
        if (RunData == null)
        {
            return;
        }

        LoadSceneAsync(Constants.Scene.Game).Forget();
    }

    private async UniTask LoadSceneAsync(string sceneName)
    {
        if (isLoadingScene || sceneSetupCts != null)
        {
            return;
        }

        isLoadingScene = true;

        try
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(
                sceneName,
                LoadSceneMode.Single);

            if (operation == null)
            {
                throw new InvalidOperationException(
                    $"{sceneName} 로드를 시작하지 못했습니다.");
            }

            await operation;
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            isLoadingScene = false;
        }
    }

    #endregion

    #region Scene Initialization

    private void OnEnable()
    {
        if (Instance != this || !isInitialized)
        {
            return;
        }

        SceneManager.sceneLoaded += HandleSceneLoaded;
        inputManager.OnBackPressed += HandleBack;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;

        if (inputManager != null)
        {
            inputManager.OnBackPressed -= HandleBack;
        }

        sceneSetupCts?.Cancel();
    }

    private void HandleBack()
    {
        if (isLoadingScene || sceneSetupCts != null)
        {
            return;
        }

        uiManager.HandleBack();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
        {
            return;
        }

        sceneSetupCts?.Cancel();

        SceneController controller = FindSceneController(scene);

        if (controller == null)
        {
            return;
        }

        InitializeSceneAsync(controller).Forget();
    }

    private async UniTask InitializeSceneAsync(SceneController controller)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            controller.destroyCancellationToken,
            destroyCancellationToken);

        sceneSetupCts = cts;

        CancellationToken token = cts.Token;

        try
        {
            uiManager.RegisterUICameras(controller.MainCamera);

            await controller.SetupAsync(token);

            token.ThrowIfCancellationRequested();

            // 추후 로딩 화면 종료 연출

            controller.Enter();
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // 씬 전환 또는 객체 파괴에 따른 정상 취소
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            if (sceneSetupCts == cts)
            {
                sceneSetupCts = null;
            }
        }
    }

    private SceneController FindSceneController(Scene scene)
    {
        SceneController controller = null;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (SceneController found in root.GetComponents<SceneController>())
            {
                if (controller != null)
                {
                    Debug.LogError(
                        $"{scene.name}에 SceneController가 중복 배치되었습니다.");

                    return null;
                }

                controller = found;
            }
        }

        return controller;
    }

    #endregion
}
