using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public interface ITurnActor
{
    public UniTask Behave(CancellationToken token);
}
