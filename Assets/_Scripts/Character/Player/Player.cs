using System;

public sealed class Player
{
    public PlayerData Data { get; }
    public StatContainer Stat { get; }

    public BattlePile Pile { get; } = new();
    public Wallet Wallet { get; } = new();

    public bool IsDead => Stat.GetStat<HealthStat>().IsDead;

    public Player(PlayerData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (data.CharacterData == null || data.BulletSet == null)
        {
            throw new InvalidOperationException("PlayerData에 CharacterData와 BulletSet이 필요합니다.");
        }

        Data = data;
        Stat = new StatContainer(data.CharacterData);
        Pile.Setup(data.BulletSet.Bullets);
    }
}
