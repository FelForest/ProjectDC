using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class SceneController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    public Camera MainCamera => mainCamera;
    public abstract UniTask SetupAsync(CancellationToken token);

    public abstract void Enter();
}
