using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class BuffController : MonoBehaviour
{
    public event Action<BuffBase> OnBuffChanged;
    public event Action<BuffBase> OnBuffRemoved;

    private readonly List<BuffBase> _preBuff = new();
    private readonly List<BuffBase> _postBuff = new();

    public void Clear()
    {
        foreach (var buff in _preBuff)
        {
            OnBuffRemoved?.Invoke(buff);
        }
        foreach (var buff in _postBuff)
        {
            OnBuffRemoved?.Invoke(buff);
        }
        _preBuff.Clear();
        _postBuff.Clear();
    }

    public UniTask BeforeAct(IEffectReceiver owner, CancellationToken token)
    {
        return ExecuteBuffs(_preBuff, owner, token);
    }

    public UniTask AfterAct(IEffectReceiver owner, CancellationToken token)
    {
        return ExecuteBuffs(_postBuff, owner, token);
    }

    private async UniTask ExecuteBuffs(List<BuffBase> buffs, IEffectReceiver owner, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        // Buffs added during execution start on the next matching phase.
        var snapshot = new List<BuffBase>(buffs);
        foreach (var buff in snapshot)
        {
            token.ThrowIfCancellationRequested();
            await buff.Execute(owner, token);
            if (buff.CanRemove)
            {
                buffs.Remove(buff);
                OnBuffRemoved?.Invoke(buff);
            }
            else
            {
                OnBuffChanged?.Invoke(buff);
            }
        }

        token.ThrowIfCancellationRequested();
    }

    public void Add(BuffBase newBuff)
    {
        if (newBuff == null || newBuff.CanRemove)
        {
            return;
        }

        List<BuffBase> buffs;
        switch (newBuff.Timing)
        {
            case BuffTiming.Before:
                buffs = _preBuff;
                break;
            case BuffTiming.After:
                buffs = _postBuff;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newBuff));
        }

        var existingBuff = buffs.Find(buff => buff.Data == newBuff.Data);
        if (existingBuff != null)
        {
            existingBuff.Add(newBuff.Stack);
            OnBuffChanged?.Invoke(existingBuff);
        }
        else
        {
            buffs.Add(newBuff);
            OnBuffChanged?.Invoke(newBuff);
        }
    }
}
