using System;
using PixelCrushers.DialogueSystem;
using R3;
using SingleHistory.Domain.Dialogs;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Dialogs
{
    public sealed class PixelCrushersDialogueEndedStream : IDialogueEndedStream, IInitializable, IDisposable
    {
        private readonly Subject<DialogueEndedEvent> _subject;
        private bool _isSubscribed;

        public Observable<DialogueEndedEvent> Stream => _subject;

        public PixelCrushersDialogueEndedStream()
        {
            _subject = new Subject<DialogueEndedEvent>();
        }

        public void Initialize()
        {
            if (DialogueManager.instance == null)
                throw new InvalidOperationException("DialogueManager.instance is null. Ensure Dialogue Manager exists in the scene before Zenject initialization.");

            DialogueManager.instance.conversationEnded += OnConversationEnded;
            _isSubscribed = true;
        }

        public void Dispose()
        {
            if (_isSubscribed && DialogueManager.instance != null)
                DialogueManager.instance.conversationEnded -= OnConversationEnded;

            _subject.Dispose();
        }

        private void OnConversationEnded(Transform actor)
        {
            var title = DialogueManager.lastConversationStarted ?? string.Empty;
            _subject.OnNext(new DialogueEndedEvent(title));
        }
    }
}