using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public abstract class PopupUI : UIBase
{
    private bool bound;

    public override UniTask SetupAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        if (!bound)
        {
            bound = true;
            Bind();
        }

        return UniTask.CompletedTask;
    }

    public virtual void OnOpened()
    {
    }

    public virtual void OnClosed()
    {
    }

    internal void SetInteractable(bool interactable)
    {
        CanvasGroup group = GetComponent<CanvasGroup>();
        group.interactable = interactable;
        group.blocksRaycasts = interactable;
    }

    protected abstract void Bind();
    protected abstract void Unbind();

    protected virtual void OnDestroy()
    {
        if (bound)
        {
            Unbind();
        }
    }
}
