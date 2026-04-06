namespace SingleHistory.Domain.Interaction
{
    public interface IHoldableInteractable
    {
        bool IsHeld { get; }

        bool TryPickup(IInteractor interactor);
        bool TryDrop(IInteractor interactor);
    }
}