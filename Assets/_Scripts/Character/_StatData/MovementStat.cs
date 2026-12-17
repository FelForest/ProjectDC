using System;
using UnityEngine;

public class MovementStat : StatBase
{
    public float MoveDistance {get; private set;}
    public float MoveSpeed {get; private set;}

    public MovementStat(float moveDistance, float moveSpeed)
    {
        MoveDistance = moveDistance;
        MoveSpeed = moveSpeed;
    }

    public void SetMoveSpeed(float value)
    {
        MoveSpeed = Mathf.Max(0f, value);
    }

    public void SetMoveDistance(float value)
    {
        MoveDistance = Mathf.Max(0f, value);
    }
}
