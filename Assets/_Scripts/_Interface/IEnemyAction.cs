using System.Threading;
using Cysharp.Threading.Tasks;

public interface IEnemyAction
{
    // false이면 같은 행동권으로 한 번 더 선택할 수 있다.
    UniTask<bool> Execute(Enemy instigator, Character target, CancellationToken token);
}

public interface IEnemyBehaviorSelector
{
    IEnemyAction Select(Enemy instigator, Character target);
}
