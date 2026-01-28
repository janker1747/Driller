using UnityEngine;

public class TerainChanger : MonoBehaviour
{
    [SerializeField] private DestructibleTerrain NextTerrain;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerDrillController player = collision.GetComponent<PlayerDrillController>();

        if(collision != null)
        {
            player.ChangeTerrain(NextTerrain);
        }
    }
}
