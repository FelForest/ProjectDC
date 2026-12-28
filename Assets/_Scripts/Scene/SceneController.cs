using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class SceneController : MonoBehaviour
{
    public abstract UniTask SetupAsync(CancellationToken token);

    public abstract void Enter();
}
