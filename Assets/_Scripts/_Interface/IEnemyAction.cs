using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public struct EnemyActionContext
{
    public Enemy instigator;
    public Character target;
}

public interface IEnemyAction
{
    UniTask Execute(CancellationToken token);
    
    void Setup(Enemy enemy,  Character target);
}
