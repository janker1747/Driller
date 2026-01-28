using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DestructionTest : MonoBehaviour
{
    [SerializeField]
    private DestructibleTerrain m_destructibleTerrain;

    [SerializeField]
    private GameObject m_explosionEffect;

    [SerializeField, Min(0.1f)]
    private float m_radius = 1;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleClick();
        }
    }

    private void HandleClick()
    {
        Vector2 mousePosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        m_destructibleTerrain.RemoveTerrainAt(worldPosition, m_radius);
        Instantiate(m_explosionEffect, worldPosition, Quaternion.identity);
    }


}
