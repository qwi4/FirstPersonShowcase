namespace SingleHistory.Domain.Interaction
{
    public interface IInteractionFocusUseCase
    {
        void SetFocused(IInteractable target);
        void ClearFocused();
    }
}