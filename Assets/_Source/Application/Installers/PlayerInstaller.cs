using SingleHistory.Application.Interaction;
using SingleHistory.Application.Player;
using SingleHistory.Domain.Factories;
using SingleHistory.Domain.Player;
using SingleHistory.Infrastructure.Common;
using SingleHistory.Infrastructure.Factories;
using SingleHistory.Infrastructure.Interaction;
using SingleHistory.Infrastructure.Player.Config;
using SingleHistory.Infrastructure.Player.Facade;
using SingleHistory.Infrastructure.Player.Spawn;
using UnityEngine;
using Zenject;

namespace SingleHistory.App
{
    public sealed class PlayerInstaller : MonoInstaller
    {
        [SerializeField] private PlayerAddressablesConfig _addressablesConfig;
        [SerializeField] private PlayerInputConfig _inputConfig;
        
        [Space]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _playerParent;
        
        [Space]
        [SerializeField] private MainCameraTransformProvider _cameraProvider;

        public override void InstallBindings()
        {
            Container.Bind<IPlayerService>().To<PlayerService>().AsSingle();
            Container.Bind<ICursorLock>().To<CursorController>().AsSingle();

            Container.BindInterfacesTo<InteractionHintService>().AsSingle();
            Container.BindInterfacesTo<InteractionFocusUseCase>().AsSingle();

            Container.BindInstance(_addressablesConfig).AsSingle();
            Container.BindInstance(_inputConfig).AsSingle();

            Container.Bind<PlayerSpawnContext>()
                .FromInstance(new PlayerSpawnContext(_spawnPoint, _playerParent))
                .AsSingle();

            Container.Bind<ICameraTransformProvider>().FromInstance(_cameraProvider).AsSingle();

            Container.Bind<IFacadeCreator<IPlayerFacade>>()
                .To<AddressablesFacadeCreator<IPlayerFacade, PlayerFacadeView>>()
                .AsSingle()
                .WithArguments(_addressablesConfig);

            Container.BindInterfacesTo<PlayerBootstrapper>().AsSingle().NonLazy();
        }
    }
}