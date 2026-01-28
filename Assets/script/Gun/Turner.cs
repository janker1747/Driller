using UnityEngine;

public class Turner : MonoBehaviour
{
    [SerializeField] private float _turnSpeed;
    [SerializeField] private Transform _barrelPoint;

    public void TurnToTarget(Enemy enemy)
    {
        if (enemy == null || _barrelPoint == null) return;

        Vector3 direction = enemy.transform.position - _barrelPoint.transform.position;

        // Нормализуем направление
        direction.Normalize();

        // Плавно поворачиваем зелёную ось (transform.up) в сторону врага
        transform.up = Vector3.Slerp(
            transform.up,
            direction,
            _turnSpeed * Time.deltaTime);
    }
}