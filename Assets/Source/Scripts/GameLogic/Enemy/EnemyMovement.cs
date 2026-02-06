using UnityEngine;
using UnityEngine.AI;
using Zenject;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _attackRange;

    private NavMeshAgent _agent;
    private EnemyAttack _enemyAttack;

    [Inject]
    public void Init()
    {
        _agent = GetComponent<NavMeshAgent>();
        _enemyAttack = GetComponent<EnemyAttack>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        float distanceToPlayer = Vector3.Distance(_target.transform.position, transform.position);

        if(distanceToPlayer <= _attackRange)
        {
            _agent.isStopped = true;
            _enemyAttack.TryAttack(_target);
        }

        else
        {
            _agent.isStopped = false;
            _agent.SetDestination(_target.transform.position);
        }
    }
}