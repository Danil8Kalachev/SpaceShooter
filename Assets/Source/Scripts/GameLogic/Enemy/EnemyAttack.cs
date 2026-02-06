using UnityEngine;
using Zenject;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private int _damage;
    [SerializeField] private int _attackCooldown;

    private float _lastAttackTime;

    [Inject]
    public void Init()
    {
        _lastAttackTime -= _attackCooldown;
    }

    public void TryAttack(Transform player)
    {
        if (Time.time >= _lastAttackTime + _attackCooldown)
        {
            PerformAttack(player);
            _lastAttackTime = Time.time;
        }
    }

    private void PerformAttack(Transform player)
    {
        Player playerHealth = player.GetComponent<Player>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(_damage);
        }
    }
}