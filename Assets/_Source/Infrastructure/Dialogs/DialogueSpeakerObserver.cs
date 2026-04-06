using PixelCrushers.DialogueSystem;
using R3;
using SingleHistory.Domain.Dialogs;
using UnityEngine;

namespace SingleHistory.Infrastructure.Dialogs
{
    public sealed class DialogueSpeakerObserver : MonoBehaviour, IDialogueSpeakerChangedStream
    {
        private readonly Subject<DialogueSpeakerChangedEvent> _subject = new();

        public Observable<DialogueSpeakerChangedEvent> Stream => _subject;

        private void OnConversationLine(Subtitle subtitle)
        {
            if (subtitle?.speakerInfo?.transform == null)
                return;

            var evt = new DialogueSpeakerChangedEvent(
                subtitle.speakerInfo.transform,
                subtitle.speakerInfo.isPlayer);

            _subject.OnNext(evt);
        }

        private void OnDestroy()
        {
            _subject.Dispose();
        }
    }
}