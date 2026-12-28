using System;

public sealed class Player
{
    public PlayerData Data { get; }
    public StatContainer Stat { get; }

    public BattlePile Pile { get; } = new();
    public Wallet Wallet { get; } = new();

    public bool IsDead => Stat.GetStat<HealthStat>().IsDead;

    public Player(PlayerData data, int currentHealth, int currency)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (data.CharacterData == null)
        {
            throw new InvalidOperationException(
                "PlayerData에 CharacterData가 필요합니다.");
        }

        if (currency < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(currency));
        }

        Data = data;
        Stat = new StatContainer(data.CharacterData);

        Stat.GetStat<HealthStat>().RestoreHealth(currentHealth);
        Wallet.Add(currency);
    }
}
