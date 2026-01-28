using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Image _healthBarFilling;
    [SerializeField] private Health _health;
    [SerializeField] private Gradient _gardient;
    private int _currentHealth;

    private void OnEnable()
    {
        _health.HealthChanged += OnTakeDamage;
    }

    private void OnDisable()
    {
        _health.HealthChanged -= OnTakeDamage;
    }

    private void OnTakeDamage(float damage)
    {
        _healthBarFilling.fillAmount = damage;
        _healthBarFilling.color = _gardient.Evaluate(damage);
    }
}