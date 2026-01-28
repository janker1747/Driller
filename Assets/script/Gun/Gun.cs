using UnityEngine;


[RequireComponent(typeof(Turner))]
[RequireComponent(typeof(SearchGoals))]
public class Gun : MonoBehaviour
{
    [SerializeField] private Turner _turner;
    [SerializeField] private SearchGoals _searchGoals;

    private void Update()
    {
        _turner.TurnToTarget(_searchGoals.FindTarget());
    }
}
