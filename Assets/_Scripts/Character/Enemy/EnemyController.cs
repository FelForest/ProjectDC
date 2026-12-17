using SerializeReferenceEditor;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyController : MonoBehaviour
{
    [SerializeReference, SR] private IEnemyBehaviorSelector selector = new MeleeSelector();

    public IEnemyAction Select(Enemy instigator, Character target)
    {
        return selector?.Select(instigator, target);
    }
}
