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
    private bool isGameOver;
    private bool recovering;
    private string pendingNotice;
    public RunLoadStatus LastRunLoadStatus { get; private set; }
    public bool HasRunSave => RunData != null || saveManager.HasRunSave();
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
                RunLoadResult result = await saveManager.LoadRunAsync(Database, token);

                token.ThrowIfCancellationRequested();

                LastRunLoadStatus = result.Status;
                RunData = result.Data;
                if (result.Status != RunLoadStatus.Success && result.Status != RunLoadStatus.NotFound)
                {
                    pendingNotice = DescribeFailure(result.Status);
                }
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

    public bool TryDiscardRun()
    {
        if (recovering || isLoadingScene || sceneSetupCts != null || !saveManager.DeleteRun())
        {
            return false;
        }

        RunData = null;
        return true;
    }

    public void StartNewGame()
    {
        LoadSceneAsync(Constants.Scene.Saloon).Forget();
    }

    public void StartRun(RunSaveData data)
    {
        if (recovering || isLoadingScene || sceneSetupCts != null || isGameOver)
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
            NoticePopup.Show("Could not create a new save. Check file access and try again.");
            return;
        }

        LoadSceneAsync(Constants.Scene.Game).Forget();
    }

    public bool SaveRun(RunSaveData data)
    {
        if (isGameOver || recovering || isLoadingScene)
        {
            return false;
        }

        if (!saveManager.SaveRun(data, Database))
        {
            return false;
        }

        RunData = data;

        return true;
    }

    public void SaveAndExit()
    {
        if (recovering || isLoadingScene || sceneSetupCts != null || RunData == null)
        {
            return;
        }

        // 자발적 퇴장에서는 마지막 체크포인트를 유지한다.
        ReturnToTitle();
    }

    public void ReturnToTitle()
    {
        LoadSceneAsync(Constants.Scene.Title).Forget();
    }

    public void ContinueGame()
    {
        if (RunData == null || isGameOver)
        {
            return;
        }

        LoadSceneAsync(Constants.Scene.Game).Forget();
    }

    private async UniTask LoadSceneAsync(string sceneName)
    {
        if (recovering || isLoadingScene || sceneSetupCts != null)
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
            NoticePopup.Show("Could not open the next scene. Please try again.");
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

    public bool EnterGameOver()
    {
        isGameOver = true;
        // 삭제가 실패해도 종료된 런을 현재 세션에서 다시 열지 않는다.
        RunData = null;
        return TryEndRun();
    }

    public bool TryEndRun()
    {
        return isGameOver && saveManager.DeleteRun();
    }

    private void HandleBack()
    {
        if (recovering || isGameOver || isLoadingScene || sceneSetupCts != null)
        {
            return;
        }

        uiManager.HandleBack();
    }

    private static string DescribeFailure(RunLoadStatus status)
    {
        string cause = status switch
        {
            RunLoadStatus.EmptyFile => "The save file is empty.",
            RunLoadStatus.InvalidJson => "The save file is damaged.",
            RunLoadStatus.VersionMismatch => "This save version is not supported.",
            RunLoadStatus.MissingGameData => "Saved game content is missing.",
            RunLoadStatus.ModuleSlotMismatch => "Bullet slots have changed.",
            RunLoadStatus.UnknownRoom => "The saved room no longer exists.",
            RunLoadStatus.InvalidMapProgress => "The saved route is invalid.",
            RunLoadStatus.UnsupportedReward => "This reward cannot be restored.",
            RunLoadStatus.ReadFailed => "The save file could not be read.",
            RunLoadStatus.BattleFailed => "The battle was interrupted.",
            RunLoadStatus.SetupFailed => "The scene could not be initialized.",
            _ => "The save data is invalid."
        };
        return cause + "\nThe original save has been kept.";
    }

    public void RecoverToTitle(RunLoadStatus status)
    {
        if (recovering || isGameOver || !isActiveAndEnabled)
        {
            return;
        }

        recovering = true;
        LastRunLoadStatus = status;
        pendingNotice = DescribeFailure(status);
        if (status != RunLoadStatus.BattleFailed && status != RunLoadStatus.SetupFailed)
        {
            RunData = null;
        }

        RecoverAsync(SceneManager.GetActiveScene(), destroyCancellationToken).Forget();
    }

    private async UniTask RecoverAsync(Scene failedScene, CancellationToken token)
    {
        try
        {
            await UniTask.NextFrame(token);
            await UniTask.WaitUntil(() => !isLoadingScene && sceneSetupCts == null, cancellationToken: token);
        }
        finally
        {
            recovering = false;
        }

        if (SceneManager.GetActiveScene() != failedScene)
        {
            return;
        }

        uiManager.ClearPopup();
        Resume();
        ReturnToTitle();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
        {
            return;
        }

        isGameOver = false;
        sceneSetupCts?.Cancel();

        SceneController controller = FindSceneController(scene);

        if (controller == null)
        {
            if (scene.name == Constants.Scene.Game || scene.name == Constants.Scene.Saloon)
            {
                RecoverToTitle(RunLoadStatus.SetupFailed);
            }
            return;
        }

        InitializeSceneAsync(controller).Forget();
    }

    private async UniTask InitializeSceneAsync(SceneController controller)
    {
        Scene scene = controller.gameObject.scene;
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
            if (controller is TitleSceneController && pendingNotice != null)
            {
                NoticePopup.Show(pendingNotice);
                pendingNotice = null;
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // 새 씬이 이미 소유권을 가져갔다면 이전 초기화가 개입하지 않는다.
            if (sceneSetupCts == cts && this != null && isActiveAndEnabled &&
                scene.isLoaded && scene == SceneManager.GetActiveScene() && scene.name == Constants.Scene.Game)
            {
                RecoverToTitle(RunLoadStatus.SetupFailed);
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            if (controller is not TitleSceneController && !token.IsCancellationRequested)
            {
                RecoverToTitle(e is RunRestoreException error ? error.Status : RunLoadStatus.SetupFailed);
            }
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
