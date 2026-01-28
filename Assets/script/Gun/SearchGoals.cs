using System.Collections.Generic;
using UnityEngine;

public class SearchGoals : MonoBehaviour
{
    [SerializeField] private float _detectionRadius;
    [SerializeField] private LayerMask _layerMask;

    private Enemy _enemy;

    public Enemy FindTarget()
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(transform.position, _detectionRadius, _layerMask);

        return SortEnemy(targets);
    }

    private Enemy SortEnemy(Collider2D[] enemys)
    {
        float minDistance = Mathf.Infinity;
        Enemy enemy = null;

        foreach (Collider2D target in enemys)
        {
            Enemy closestEnemy = target.gameObject.GetComponent<Enemy>();

            if (closestEnemy == null)
                continue;

            float distance = Vector2.Distance(this.transform.position, closestEnemy.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                enemy = closestEnemy;
            }
        }

        Debug.Log(enemy.name);
        return enemy;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawSphere(this.transform.position, _detectionRadius);
    }
}
