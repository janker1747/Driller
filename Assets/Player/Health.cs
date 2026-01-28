using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 100f;

    private float _currentHealth;
    public float MaxHealth => _maxHealth;

    public Action<float> HealthChanged;
    public Action OnDeath;

    public float CurrentHealth => _currentHealth;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damage)
    {
        _currentHealth = Mathf.Max(_currentHealth - damage, 0f);
        HealthChanged?.Invoke(damage);

        if(_currentHealth <= 0)
        {
            OnDeath?.Invoke();
        }
    }

    public void ApplyHealth(float heal)
    {
        _currentHealth = Mathf.Min(_currentHealth + heal, _maxHealth);
    }
}
