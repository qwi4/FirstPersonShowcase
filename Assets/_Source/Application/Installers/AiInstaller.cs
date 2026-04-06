using Zenject;

namespace SingleHistory.Application.Installers
{
    using AI;
    using Domain.AI;
    using Infrastructure.AI;

    public sealed class AiInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<ReactivePlayerProvider>().AsSingle();
            Container.Bind<IPlayerTransformProvider>().To<ReactivePlayerProvider>().FromResolve();
            Container.Bind<IFlashlightProvider>().To<ReactivePlayerProvider>().FromResolve();

            Container.Bind<NoiseService>().AsSingle();
            Container.Bind<INoiseEventStream>().To<NoiseService>().FromResolve();

            Container.BindInterfacesTo<PlayerAiRegistrar>().AsSingle().NonLazy();
        }
    }
}