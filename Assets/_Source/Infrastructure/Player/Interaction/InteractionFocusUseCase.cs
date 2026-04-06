using SingleHistory.Domain.Interaction;

namespace SingleHistory.Infrastructure.Interaction
{
    public sealed class InteractionFocusUseCase : IInteractionFocusUseCase
    {
        private readonly IInteractionHintWriter _hintWriter;

        public InteractionFocusUseCase(IInteractionHintWriter hintWriter)
        {
            _hintWriter = hintWriter;
        }

        public void SetFocused(IInteractable target)
        {
            _hintWriter.SetHint(target != null ? target.Hint : string.Empty);
        }

        public void ClearFocused()
        {
            _hintWriter.Clear();
        }
    }
}