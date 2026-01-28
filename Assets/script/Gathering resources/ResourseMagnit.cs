using UnityEngine;

public class ResourceMagnet : MonoBehaviour
{
    [SerializeField] private float force = 5f;
    [SerializeField] private float radius = 5f;

    private void FixedUpdate()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (var col in colliders)
        {
            Rigidbody2D rb = col.attachedRigidbody;

            if (rb != null)
            {
                Vector2 dir = (transform.position - rb.transform.position).normalized;
                rb.AddForce(dir * force);
            }
        }
    }

}