using System.Threading;
using Cysharp.Threading.Tasks;

public sealed class TitleSceneController : SceneController
{
    public override async UniTask SetupAsync(
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        await UIManager.Instance.SetMainUIAsync<TitleUI>(
            Constants.UI.Title,
            token);
    }

    public override void Enter()
    {
    }
}
