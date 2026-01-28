using UnityEngine;

[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(PlayerMover))]
public class Player : PlayerMover
{
    [SerializeField] private PlayerMover m_Player;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Car _car;

    private void OnEnable()
    {
        _inputReader.HorizontalChanged += SetHorizontal;
    }

    private void OnDisable()
    {
        _inputReader.HorizontalChanged -= SetHorizontal;
    }

    public void StartMove()
    {
        m_Player.StartForwardMove();
    }

    public void StopMove()
    {
        m_Player.StopMove();
    }

    public void BlinkActivate()
    {
        _car.ActivateLighting();
    }
}
