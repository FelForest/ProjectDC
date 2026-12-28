using System.Threading;
using Cysharp.Threading.Tasks;

public sealed class SaloonSceneController : SceneController
{
    public override UniTask SetupAsync(CancellationToken token)
    {
        return UniTask.CompletedTask;
    }

    public override void Enter()
    {
    }
}
