using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class UIMain : UIBase
{
    // 기초적인 UIBase이다.

    public abstract UniTask SetupAsync(CancellationToken token);
}
