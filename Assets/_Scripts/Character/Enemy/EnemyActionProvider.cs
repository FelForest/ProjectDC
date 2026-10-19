using UnityEngine;

public class EnemyActionProvider : MonoBehaviour
{
    [SerializeField] private ActionData actionData;
    private IEnemyAction _action;

    void Awake()
    {
        //_action = new AttackAction(actionData.Effects);
    }

    public IEnemyAction GetAction()
    {
        return _action;
    }
}