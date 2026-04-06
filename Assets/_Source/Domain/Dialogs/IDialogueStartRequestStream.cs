using R3;

namespace SingleHistory.Domain.Dialogs
{
    public interface IDialogueStartRequestStream
    {
        Observable<DialogueStartRequest> Stream { get; }
    }
}