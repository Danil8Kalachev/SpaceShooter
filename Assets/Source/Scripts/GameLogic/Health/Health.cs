using System;

public class Health
{
    private int _health;

    public int MaxHealth => _health;

    public event Action OnDie;

    public Health(int health)
    {
        if(health <= 0)
            throw new ArgumentOutOfRangeException(nameof(health));

        _health = health;
    }

    public void ChangedHealth(int damage)
    {
        if(damage <= 0)
            throw new ArgumentOutOfRangeException(nameof(damage));

        _health -= damage;

        if(_health < 0)
            _health = 0;

        if(_health == 0)
            OnDie?.Invoke();
    }
}