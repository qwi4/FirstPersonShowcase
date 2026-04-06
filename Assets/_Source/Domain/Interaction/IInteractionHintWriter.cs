namespace SingleHistory.Domain.Interaction
{
    public interface IInteractionHintWriter
    {
        void SetHint(string hint);
        void Clear();
    }
}