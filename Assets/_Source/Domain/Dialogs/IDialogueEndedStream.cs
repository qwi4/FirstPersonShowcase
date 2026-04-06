using R3;

namespace SingleHistory.Domain.Dialogs
{
    public interface IDialogueEndedStream
    {
        Observable<DialogueEndedEvent> Stream { get; }
    }
}