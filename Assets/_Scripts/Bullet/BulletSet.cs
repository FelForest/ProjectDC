using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BulletSet", menuName = "Bullet/Set")]
public sealed class BulletSet : ScriptableObject
{
    [field: SerializeField] public List<BulletData> Bullets { get; private set; } = new();
}
