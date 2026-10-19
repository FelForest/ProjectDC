using UnityEngine;

public class SpawnArea : MonoBehaviour
{
    [SerializeField] private BoxCollider2D spawnArea;
    private Vector2 _initialSize;
    private Vector2 _initialOffset;

    void Awake()
    {
        _initialSize = spawnArea.size;
        _initialOffset = spawnArea.offset;
    }
    
    public void GrowArea(Vector2 direction)
    {
        spawnArea.size = new Vector2(_initialSize.x + Mathf.Abs(direction.x), _initialSize.y + Mathf.Abs(direction.y));
        spawnArea.offset = new Vector2(_initialOffset.x + (direction.x / 2f), _initialOffset.y + (direction.y / 2f));
        
    }
    
    public Bounds bounds => spawnArea.bounds;

    public bool OverlapPoint(Vector2 point)
    {
        return spawnArea.OverlapPoint(point);
    }
}
