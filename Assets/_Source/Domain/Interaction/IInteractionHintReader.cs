using R3;

namespace SingleHistory.Domain.Interaction
{
    public interface IInteractionHintReader
    {
        ReadOnlyReactiveProperty<string> Hint { get; }
        ReadOnlyReactiveProperty<bool> HasTarget { get; }
    }
}