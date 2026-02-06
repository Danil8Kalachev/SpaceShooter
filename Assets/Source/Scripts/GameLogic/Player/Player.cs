using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour, IDamageable
{
    [SerializeField] private GameOver _gameOver;

    private Health _health = new Health(health: 5);

    public event Action<int> OnHealthChange;

    private void OnEnable()
    {
        _health.OnDie += Die;
    }

    private void OnDisable()
    {
        _health.OnDie -= Die;
    }

    public void TakeDamage(int damage)
    {
        if(damage <= 0)
            throw new ArgumentOutOfRangeException(nameof(damage));

        _health.ChangedHealth(damage);

        OnHealthChange?.Invoke(_health.MaxHealth);
    }

    private void Die()
    {
        SceneManager.LoadScene(5);
    }
}