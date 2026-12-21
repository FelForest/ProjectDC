using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemyAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string attackTrigger = "IsAttack";
    [SerializeField] private string attackState = "Attack";
    [SerializeField] private string moveParameter = "IsWalk";
    [SerializeField] private string deathState = "Death";

    public event Action OnDeathAnimationCompleted;
    public event Action OnActionTiming;

    // 기존 Attack.anim의 타격 프레임에서 호출한다.
    public void Attack()
    {
        OnActionTiming?.Invoke();
    }
    private bool _isDead;
    private bool _deathCompleted;

    void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    public void SetMoving(bool moving)
    {
        if (animator != null && !_isDead)
        {
            animator.SetBool(moveParameter, moving);
        }
    }

    public async UniTask PlayAttack(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (_isDead)
        {
            return;
        }
        if (animator == null || !animator.HasState(0, Animator.StringToHash(attackState)))
        {
            throw new InvalidOperationException("Enemy attack Animator/state is missing.");
        }

        animator.SetTrigger(attackTrigger);
        try
        {
            await UniTask.WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName(attackState), cancellationToken: token);
            await UniTask.WaitUntil(() => !animator.GetCurrentAnimatorStateInfo(0).IsName(attackState)
                || animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f, cancellationToken: token);
        }
        finally
        {
            if (animator != null)
            {
                animator.ResetTrigger(attackTrigger);
            }
        }
    }

    public void ResetDeath()
    {
        _isDead = false;
        _deathCompleted = false;
    }

    public void PlayDeath()
    {
        if (_isDead)
        {
            return;
        }
        SetMoving(false);
        _isDead = true;
        if (animator == null || !animator.HasState(0, Animator.StringToHash(deathState)))
        {
            Debug.LogWarning("Death state is not configured. Add a non-looping Death state and a CompleteDeath animation event.", this);
            CompleteDeath();
            return;
        }
        animator.ResetTrigger(attackTrigger);
        animator.Play(deathState, 0, 0f);
    }

    // Call from an animation event on the final frame of the death clip.
    public void CompleteDeath()
    {
        if (!_isDead || _deathCompleted)
        {
            return;
        }
        _deathCompleted = true;
        OnDeathAnimationCompleted?.Invoke();
    }
}
