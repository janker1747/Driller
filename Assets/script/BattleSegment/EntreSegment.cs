using UnityEngine;
using DG.Tweening;
using System;
public class EntreSegment: MonoBehaviour
{
    [SerializeField] private Transform _playerPosition;

    private Rigidbody2D _rb;
    private Player _player;

    public event Action PlayerParking;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            _player = player;
            _rb = _player.GetComponent<Rigidbody2D>();

            _rb.DOMove(_playerPosition.position, 2f).OnComplete(() =>
            {
                PlayerParking?.Invoke();
            });
        }
    }

}
