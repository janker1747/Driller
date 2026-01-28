using UnityEngine;

public class TerainGenerator : MonoBehaviour
{
    [SerializeField] private GameObject _terainPrefab;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerDrillController player = collision.GetComponent<PlayerDrillController>();

        if (collision != null)
        {
            Instantiate(_terainPrefab);
        }
    }

}


