using DG.Tweening;
using UnityEngine;

public class Rock : MonoBehaviour, IResourse
{
    [SerializeField] private float _cost;
    [SerializeField] private string _name;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _force ;
    [SerializeField] private GameObject _prefabReference;

    public GameObject Prefab => _prefabReference;
    public float Cost => _cost;
    public string Name => _name;

    private void Awake()
    {
        _rb.linearDamping = 3f;
    }

    public void HitByDrill(Vector2 center)
    {
        if (_rb == null || !this) return;
        _rb.simulated = true;
        Vector2 dir = (transform.position - (Vector3)center).normalized;

        _rb.AddForce(dir * _force, ForceMode2D.Impulse);
    }

}