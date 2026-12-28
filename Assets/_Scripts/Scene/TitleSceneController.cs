using System.Threading;
using Cysharp.Threading.Tasks;

public sealed class TitleSceneController : SceneController
{
    public override UniTask SetupAsync(CancellationToken token)
    {
        return UniTask.CompletedTask;
    }

    public override void Enter()
    {
    }
}
