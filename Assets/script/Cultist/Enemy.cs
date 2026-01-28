using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private float _speed;          
    [SerializeField] private float _stopDistance = 2f;   
    [SerializeField] private Rigidbody2D _rigidbody;    

    private Player _target;

    public void GoToTarget(Player target, float speed)
    {
        _speed = speed;
        _target = target;
        _animator.SetBool("isWalk", true);
    }

    private void Update()
    {
        if (_target == null) return;

        float distance = Vector2.Distance(transform.position, _target.transform.position);

        if (distance > _stopDistance)
        {
            Vector2 direction = (_target.transform.position - transform.position).normalized;

            _rigidbody.MovePosition(_rigidbody.position + direction * _speed * Time.deltaTime);

            transform.right = direction;
        }
        else
        {
            _animator.SetBool("isWalk", false);
            AttackTarget();
        }
    }

    private void AttackTarget()
    {
        _animator.SetTrigger("Attack");
    }
}