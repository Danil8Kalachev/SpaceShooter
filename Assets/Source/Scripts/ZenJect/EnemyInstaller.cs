using UnityEngine;
using Zenject;

public class EnemyInstaller : MonoInstaller
{
    [SerializeField] private EnemyMovement _enemyMovement;
    [SerializeField] private EnemyAttack _enemyAttack;

    public override void InstallBindings()
    {
        Container.Bind<EnemyMovement>().FromInstance(_enemyMovement).AsSingle();
        Container.Bind<EnemyAttack>().FromInstance(_enemyAttack).AsSingle();
    }
}