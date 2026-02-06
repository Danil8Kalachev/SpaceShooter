using UnityEngine;
using Zenject;

public class WeaponInstaller : MonoInstaller
{
    [SerializeField] private Bullet _bullet;
    [SerializeField] private Gun _gun;
    [SerializeField] private WeaponRecoil _weaponRecoil;

    public override void InstallBindings()
    {
        Container.Bind<Bullet>().FromInstance(_bullet).AsSingle();
        Container.Bind<Gun>().FromInstance(_gun).AsSingle();
        Container.Bind<WeaponRecoil>().FromInstance(_weaponRecoil).AsSingle();
    }
}