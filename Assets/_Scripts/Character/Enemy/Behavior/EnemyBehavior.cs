using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class EnemyBehavior : MonoBehaviour
{
    public abstract IEnemyAction GetAction(Enemy enemy, Character target, CancellationToken cancellationToken);
    
    protected abstract bool CanAction(Enemy enemy, Character target);
}
