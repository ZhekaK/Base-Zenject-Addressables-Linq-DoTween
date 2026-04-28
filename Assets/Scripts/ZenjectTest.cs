using UnityEngine;
using Zenject;

public class ZenjectTest : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<AdressablesTest>().AsSingle();
    }
}
