using UnityEngine;

public enum RoomType
{
    Battle,
    WorkBench,
    Shop,
    Elite,
    Rest
}



// 이거 처음에는 그냥 클래스로 만들려고 했는데, 이거 생각해보니
// 데이터로 따로 필요한 건 아니고, 그리고 한번 쓰고 버릴 거여서 크게 상관 없을 거 같네
public abstract class Room
{
    // 매니저에서 만들어서 하는거 같은데, 이건 값들만 세팅하는것, 이거 모노여야 할까?
    
    // 상속 받아서, 전투, 상점, 워크밴치 이렇게 만들거 같음
    
    
    // 각 방마다 필요한 데이터
    // ID, 예산, 시드
    // 이게 방의 타입을 알 수 있는 것이 필요하긴 함, 일단 타입 넣을거 같긴한데 좀 고민 됨
    // 
    
    public int Id { get; private set; }
    public int Seed { get; private set; }
    public int Budget { get; private set; }
    
    public abstract RoomType Type { get; }

    public int Floor => Id / 10;
    public int RoomNumber => Id % 10;

    protected Room(int id, int seed, int budget)
    {
        Id = id;
        Seed = seed;
        Budget = budget;
    }

    public abstract void EnterRoom();
    public abstract void ExitRoom();
    
}
