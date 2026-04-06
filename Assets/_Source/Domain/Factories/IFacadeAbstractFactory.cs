namespace SingleHistory.Domain.Factories
{
    public interface IFacadeAbstractFactory
    {
        IFacadeCreator<TFacade> Get<TFacade>();
    }
}