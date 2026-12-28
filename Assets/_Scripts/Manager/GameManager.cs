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

    [field: SerializeField]
    public GameDatabase Database { get; private set; }

    private bool isInitialized;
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

        DontDestroyOnLoad(gameObject);

        InitializeGame();

        isInitialized = true;
    }

    private void InitializeGame()
    {
        saveManager.Setup();
        settingManager.Setup(saveManager.LoadSettings());
        soundManager.Setup();
        Database.Setup();
        uiManager.Setup();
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
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;

        sceneSetupCts?.Cancel();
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
