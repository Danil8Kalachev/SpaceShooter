using UnityEngine;
using Zenject;

public class MenuInstaller : MonoInstaller
{
    [SerializeField] private Settings _settings;

    public override void InstallBindings()
    {
        Container.Bind<Settings>().FromInstance(_settings).AsSingle();
    }
}