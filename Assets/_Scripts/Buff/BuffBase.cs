using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public enum BuffTiming
{
    Before,
    After
}

public class BuffBase
{
    public BuffData Data { get; }
    public BuffTiming Timing => Data.Timing;
    public Sprite Icon => Data.Icon;
    public string Name => Data.BuffName;
    public bool CanRemove => Stack <= 0;
    public int Stack { get; private set; }

    public async UniTask Execute(IEffectReceiver owner, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (CanRemove)
        {
            return;
        }

        if (Data.Effects != null)
        {
            foreach (var effect in Data.Effects)
            {
                token.ThrowIfCancellationRequested();
                effect?.Execute(owner, Stack);
            }
        }

        Stack = Mathf.Max(0, Stack - Mathf.Max(0, Data.StackDecreasePerExecution));
        await UniTask.CompletedTask;
    }

    public void Add(int stack)
    {
        if (stack > 0)
        {
            Stack += stack;
        }
    }

    public BuffBase(BuffData data, int stack = 0)
    {
        if (data == null)
        {
            throw new System.ArgumentNullException(nameof(data));
        }

        Data = data;
        Stack = Mathf.Max(0, stack);
    }
}
