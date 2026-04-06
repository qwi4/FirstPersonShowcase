namespace SingleHistory.Domain.Interaction
{
    public interface IInteractable
    {
        string Hint { get; }

        void OnFocusEnter(IInteractor interactor);
        void OnFocusExit(IInteractor interactor);

        void Interact(IInteractor interactor);
    }
}