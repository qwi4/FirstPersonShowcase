using Zenject;

namespace SingleHistory.Domain.Factories
{
    public sealed class ZenjectFacadeAbstractFactory : IFacadeAbstractFactory
    {
        private readonly DiContainer _container;

        public ZenjectFacadeAbstractFactory(DiContainer container)
        {
            _container = container;
        }

        public IFacadeCreator<TFacade> Get<TFacade>()
        {
            return _container.Resolve<IFacadeCreator<TFacade>>();
        }
    }
}