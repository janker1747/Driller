using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _damage;
    [SerializeField] private Rigidbody2D _rb;

    public void Initilaze(Vector2 direction)
    {
        _rb.linearVelocity = direction * _speed * Time.deltaTime;
    }
}
