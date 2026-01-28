using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyPool _BlueEnemyPool;
    [SerializeField] private EnemyPool _RedEnemyPool;
    [SerializeField] private List<Transform> _spawnPoints;
    [SerializeField] private float _interval = 1f;

    private Coroutine _spawnRoutine;
    private WaitForSeconds _wait;

    private void Awake()
    {
        _wait = new WaitForSeconds(_interval);
    }

    public void StartSpawn()
    {
        if (_spawnRoutine == null)
            _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawn()
    {
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        if (_spawnPoints == null || _spawnPoints.Count == 0)
            yield break;

        while (true)
        {
            Transform spawnPoint = _spawnPoints[Random.Range(0, _spawnPoints.Count)];

            Enemy enemy = Random.value < 0.5f
                ? _BlueEnemyPool.GetObject()
                : _RedEnemyPool.GetObject();

            enemy.transform.position = spawnPoint.position;
            enemy.transform.rotation = spawnPoint.rotation;

            yield return _wait;
        }
    }

    private void OnDisable()
    {
        StopSpawn();
    }
}
