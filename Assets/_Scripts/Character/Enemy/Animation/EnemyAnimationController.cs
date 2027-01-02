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
        if (!attackActive || _isDead || hitDelivered || animator == null ||
            !animator.GetCurrentAnimatorStateInfo(0).IsName(attackState))
        {
            return;
        }

        hitDelivered = true;
        OnActionTiming?.Invoke();
    }
    private bool attackActive;
    private bool hitDelivered;
    private float deathDeadline;
    private const float EntryTimeout = 2f;
    private const float PlaybackTimeout = 5f;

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

    public async UniTask<bool> PlayAttack(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (_isDead || animator == null || !animator.isActiveAndEnabled ||
            !animator.HasState(0, Animator.StringToHash(attackState)))
        {
            Debug.LogWarning("Enemy attack state unavailable. Skipping attack.", this);
            return false;
        }

        attackActive = true;
        hitDelivered = false;
        try
        {
            animator.SetTrigger(attackTrigger);
            float deadline = Time.time + EntryTimeout;
            while (!animator.GetCurrentAnimatorStateInfo(0).IsName(attackState))
            {
                if (Time.time >= deadline)
                {
                    Debug.LogWarning("Attack state entry timed out.", this);
                    return false;
                }
                await UniTask.NextFrame(token);
            }

            deadline = Time.time + PlaybackTimeout;
            while (animator.GetCurrentAnimatorStateInfo(0).IsName(attackState) &&
                   animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            {
                if (Time.time >= deadline)
                {
                    Debug.LogWarning("Attack playback timed out.", this);
                    return false;
                }
                await UniTask.NextFrame(token);
            }

            return !_isDead;
        }
        finally
        {
            attackActive = false;
            if (animator != null)
            {
                animator.ResetTrigger(attackTrigger);
            }
        }
    }

    private void Update()
    {
        if (_isDead && !_deathCompleted && Time.time >= deathDeadline)
        {
            CompleteDeath();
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
        deathDeadline = Time.time + PlaybackTimeout;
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
