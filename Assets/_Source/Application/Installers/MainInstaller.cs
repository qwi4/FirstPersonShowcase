using SingleHistory.Application.Dialogs;
using SingleHistory.Domain.Dialogs;
using SingleHistory.Domain.Factories;
using SingleHistory.Infrastructure.Dialogs;
using Zenject;

namespace SingleHistory.App.Installers
{
    public sealed class MainInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IFacadeAbstractFactory>().To<ZenjectFacadeAbstractFactory>().AsSingle();

            Container.BindInterfacesTo<DialogueStartRequestBus>().AsSingle();
            Container.BindInterfacesTo<PixelCrushersDialogueEndedStream>().AsSingle().NonLazy();
            Container.BindInterfacesTo<ActivatePlayerOnDialogueEndUseCase>().AsSingle().NonLazy();

            Container.Bind<IDialogueRunner>().To<PixelCrushersDialogueRunner>().AsSingle();
            Container.BindInterfacesTo<DialogueStartRequestProcessor>().AsSingle();

            Container.BindInterfacesTo<PixelCrushersDialogueStartedStream>().AsSingle().NonLazy();
            Container.Bind<IDialogueSpeakerChangedStream>().To<DialogueSpeakerObserver>().FromComponentInHierarchy().AsSingle();
            Container.Bind<IDialogueLookAtResolver>().To<DialogueLookAtResolver>().AsSingle();
            Container.BindInterfacesAndSelfTo<DialogueCameraController>().AsSingle();
            Container.BindInterfacesTo<DialogueCameraUseCase>().AsSingle().NonLazy();
        }
    }
}