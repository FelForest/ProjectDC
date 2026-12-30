using UnityEngine;

public abstract class SettingTabView : MonoBehaviour
{
    private bool bound;

    public virtual void Setup()
    {
        /*if (bound)
        {
            return;
        }

        bound = true;
        Bind();*/
    }

    public virtual void Apply()
    {
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }

    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }

    protected abstract void Bind();
    protected abstract void Unbind();

    internal void Release()
    {
        if (bound)
        {
            bound = false;
            Unbind();
        }
    }

    protected virtual void OnDestroy()
    {
        Release();
    }
}
