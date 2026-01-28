using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemySpawner))]
public class BattleSegmentDirector : MonoBehaviour
{
    [SerializeField] private EntreSegment _entrance;
    [SerializeField] private ExitSegment _exit;
    [SerializeField] private EnemySpawner _spawner;

    private float _battleTime;
    private float _minValue = 15;
    private float _maxValue = 60;
    private WaitForSeconds _wait;

    private void Awake()
    {
        _battleTime = Random.Range(_minValue, _maxValue);
        _wait = new WaitForSeconds(_battleTime);
    }

    private void OnEnable()
    {
        _entrance.PlayerParking += ActiveBattle;
    }

    private void OnDisable()
    {
        _entrance.PlayerParking -= ActiveBattle;
    }

    private void ActiveBattle()
    {
        _spawner.StartSpawn();
        StartCoroutine(BattleDuration());
    }

    private IEnumerator BattleDuration()
    {
        yield return _wait;          
        _spawner.StopSpawn();        
        Debug.Log("Битва завершена!");
    }
}