using System.Collections;
using UnityEngine;

public class Car : MonoBehaviour
{
    [SerializeField] private GameObject _lighting;

    public void ActivateLighting()
    {
        _lighting.SetActive(true);

        StartCoroutine(DiactivateLighting()); 
    }

    private IEnumerator DiactivateLighting()
    {
        yield return new WaitForSeconds(1f);

        _lighting.SetActive(false);
    }
}
