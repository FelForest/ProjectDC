using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private SettingManager settingManager;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private UIManager uiManager;

    [field: SerializeField]
    public GameDatabase Database { get; private set; }

    // 전체적이 그 뭐냐 게임의 시작점이라고 하는게 맞겠지
    // 여기에서 실행에 필요한 세팅을 순서대로 작성하도록 하기
    // 각 신 마다 필요로 하는 그 뭐냐 매니저들이 다르니 그걸로 하는 방식으로 하기

    void Awake()
    {
        Setup();
    }

    
    // 이거 고민이 되네요. 각각 현재 신을 보고, 그 뭐냐 현재 세팅이 되어 있는지 아닌자 확인해서
    // 안되어 있는거 있으면 그거 부터 다시 세팅하는 방식 해야할듯
    
    public override void Setup()
    {
        base.Setup();

        if (Instance != this)
        {
            return;
        }
        
        DontDestroyOnLoad(gameObject);
        
        InitializeGame();
    }
    
    
    
    
    void InitializeGame()
    {
        saveManager.Setup();
        settingManager.Setup(saveManager.LoadSettings());

        soundManager.Setup();

        Database.Setup();

        uiManager.Setup();

        // Pool -> 그 뭐냐 사운드 오디쪽 생각하면 넣는게 맞는데.. 그냥 매니저에서 풀 해버리면 되는거 아닐까 라는 생각함
    }

    void InitializeSaloon()
    {
        // player
        // Module
        // GameSeed
        // BulletObjectCreator
        // Workbench
    }

    // 실제 그 뭐냐 모험하는거
    void InitializeField()
    {
        // CartridgeCreator
        // Map -> 이거 살롱에서 데이터 받아와서 로딩 중에 맵 만들어야 하는거 아닌가? 라는 생각
        // reward
    }
}
