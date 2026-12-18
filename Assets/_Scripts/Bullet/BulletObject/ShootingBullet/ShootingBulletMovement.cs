using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ShootingBulletMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField] private float speed = 3.0f;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_rb)
        {
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.simulated = true;
        }
    }

    public void Fire()
    {
        _rb.linearVelocityX = speed;
    }

    public void Stop()
    {
        _rb.linearVelocity = Vector2.zero;
        _rb.angularVelocity = 0f;
    }
}
