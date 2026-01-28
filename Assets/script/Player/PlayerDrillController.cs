using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerDrillController : MonoBehaviour
{
    [SerializeField] private float _radius = 1.5f;
    [SerializeField] private Transform _drillPoint;
    [SerializeField] private DestructibleTerrain _destructibleTerrain;
    [SerializeField] private BasketAnimation _basketAnimation;

    private bool _isAnimationPlaying = false;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D contactacPoint = collision.GetContact(0);
        Vector2 worldPosition = new Vector2(_drillPoint.position.x, _drillPoint.position.y);

        _destructibleTerrain.RemoveTerrainAt(worldPosition, _radius);

        if (!_isAnimationPlaying)
        {
            _basketAnimation.PlayAnimation();
            _isAnimationPlaying = true;
        }
    }

    public void StopBasketAnimation()
    {
        if (_basketAnimation != null)
        {
            _basketAnimation.StopAnimation();
            _isAnimationPlaying = false;
        }
    }

    public void ChangeTerrain(DestructibleTerrain newTerrain)
    {
        _destructibleTerrain = newTerrain;
    }
}
