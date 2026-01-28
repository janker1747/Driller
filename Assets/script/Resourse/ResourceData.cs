using UnityEngine;

public class ResourceData
{
    public string Name { get; }
    public float Cost { get; }
    public GameObject Prefab { get; }

    public ResourceData(string name, float cost, GameObject prefab)
    {
        Name = name;
        Cost = cost;
        Prefab = prefab;
    }
}