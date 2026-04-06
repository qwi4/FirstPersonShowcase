
namespace SingleHistory.Domain.Dialogs
{
    public interface IDialogueStartRequestPublisher
    {
        void Publish(in DialogueStartRequest request);
    }
}