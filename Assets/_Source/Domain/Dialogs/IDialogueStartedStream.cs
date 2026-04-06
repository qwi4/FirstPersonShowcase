using R3;

namespace SingleHistory.Domain.Dialogs
{
    public interface IDialogueStartedStream
    {
        Observable<DialogueStartedEvent> Stream { get; }
    }
}