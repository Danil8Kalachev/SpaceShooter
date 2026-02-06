using UnityEngine;
using Zenject;

public class PlayerInstaller : MonoInstaller
{
    [SerializeField] private Player _player;
    [SerializeField] private Rigidbody _rigidBody;

    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<Player>().FromInstance(_player).AsSingle();
        Container.Bind<Rigidbody>().FromInstance(_rigidBody).AsSingle();
    }
}