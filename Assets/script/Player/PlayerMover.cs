using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _acceleration = 15f;
    [SerializeField] private float _deceleration = 20f;

    [Header("Tilt Settings")]
    [SerializeField] private float _maxTiltAngle = 15f;
    [SerializeField] private float _tiltSpeed = 5f;
    [SerializeField] private float _returnSpeed = 8f;

    private Rigidbody2D _rb;
    private float _horizontal;
    private Vector2 _smoothVelocity;

    private bool _isMovingForward;

    protected void SetHorizontal(float value) => _horizontal = value;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void FixedUpdate()
    {
        float vertical = _isMovingForward ? 1f : 0f;
        Vector2 targetVelocity = new Vector2(_horizontal, vertical) * _moveSpeed;

        float accel = targetVelocity.magnitude > 0.1f ? _acceleration : _deceleration;

        _rb.linearVelocity = Vector2.SmoothDamp(
            _rb.linearVelocity,
            targetVelocity,
            ref _smoothVelocity,
            1f / accel
        );

        HandleTilt();
    }

    private void HandleTilt()
    {
        float targetZRotation = -_horizontal * _maxTiltAngle;

        Quaternion targetRotation = Quaternion.Euler(0, 0, targetZRotation);
        float speed = Mathf.Abs(_horizontal) > 0.1f ? _tiltSpeed : _returnSpeed;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.fixedDeltaTime * speed
        );
    }

    // ==========================
    // 🚀 API управления движением
    // ==========================

    public void StartForwardMove()
    {
        _rb.linearVelocity = Vector2.up * _moveSpeed;
        _isMovingForward = true;
        _smoothVelocity = Vector2.zero; // сброс сглаживания
    }

    public void StopMove()
    {
        _rb.linearVelocity = Vector2.zero;
        _isMovingForward = false;
    }
}
