using UnityEngine;

public class TimedSpriteMaskSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _drill;

    [Header("Настройки")]
    [Tooltip("Интервал между спавнами (в секундах)")]
    public float spawnInterval = 2f;

    [Tooltip("Позиция, где появится SpriteMask")]
    public Transform spawnPosition;

    [Tooltip("Префаб SpriteMask для спавна")]
    public GameObject maskSpritePrefab;

    [Header("Дополнительные настройки")]
    [Tooltip("Создавать объект как дочерний?")]
    public bool spawnAsChild = false;

    private void Start()
    {
        StartCoroutine(SpawnMaskRepeatedly());
    }

    private System.Collections.IEnumerator SpawnMaskRepeatedly()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (maskSpritePrefab != null && spawnPosition != null)
            {
                // Сохраняем текущую позицию и вращение
                Vector3 currentPosition = spawnPosition.position;
                Quaternion currentRotation = _drill.transform.rotation;

                // Создаем объект в сохраненной позиции
                GameObject newObject = Instantiate(maskSpritePrefab, currentPosition, currentRotation);

                // Если нужно сделать дочерним, устанавливаем родителя
                if (spawnAsChild)
                {
                    newObject.transform.SetParent(spawnPosition);
                }
            }
            else
            {
                Debug.LogWarning("Не установлен maskSpritePrefab или spawnPosition!", this);
            }
        }
    }
}