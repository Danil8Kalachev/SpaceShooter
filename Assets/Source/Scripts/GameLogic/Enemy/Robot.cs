using System;

public class Robot : Enemy
{
    private Health _health = new Health(1);

    private void OnEnable()
    {
        _health.OnDie += Die;
    }

    private void OnDisable()
    {
        _health.OnDie -= Die;
    }

    public override void TakeDamage(int damage)
    {
        if(damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage));

        _health.ChangedHealth(damage);
    }

    private void Die() => Destroy(gameObject);
}