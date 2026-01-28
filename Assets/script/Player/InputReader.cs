using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    [SerializeField] private Joystick _joystick;
    [SerializeField] private float _deadZone = 0.05f;

    private const string CommandHorizontal = "Horizontal";

    private float _previousHorizontal;

    public event Action<float> HorizontalChanged;

    private void Update()
    {
        float keyboard = Input.GetAxisRaw(CommandHorizontal);
        float joystick = _joystick != null ? _joystick.Horizontal : 0f;

        float finalInput = Mathf.Abs(joystick) > _deadZone
            ? joystick
            : keyboard;

        if (!Mathf.Approximately(finalInput, _previousHorizontal))
        {
            _previousHorizontal = finalInput;
            HorizontalChanged?.Invoke(finalInput);
        }
    }
}
