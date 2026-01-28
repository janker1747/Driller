using System.Collections.Generic;
using UnityEngine;

public class Resource : MonoBehaviour
{
    [SerializeField] private Collider2D _collider;
    [SerializeField] private List<Rock> _rocks;

    private void OnCollisionEnter2D(Collision2D collision)
    {
       Player player = collision.gameObject.GetComponent<Player>();
        _collider.enabled = false;
        Vector2 center = transform.position;

        player.BlinkActivate();

        foreach (var rock in _rocks)
        {
            rock.HitByDrill(center);
        }
    }
}