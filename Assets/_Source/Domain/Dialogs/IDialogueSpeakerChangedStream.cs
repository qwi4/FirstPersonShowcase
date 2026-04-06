using R3;

namespace SingleHistory.Domain.Dialogs
{
    public interface IDialogueSpeakerChangedStream
    {
        Observable<DialogueSpeakerChangedEvent> Stream { get; }
    }
}