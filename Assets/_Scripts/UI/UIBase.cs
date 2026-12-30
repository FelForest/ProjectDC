using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class UIBase : MonoBehaviour
{
    public abstract UniTask SetupAsync(CancellationToken token);
}
