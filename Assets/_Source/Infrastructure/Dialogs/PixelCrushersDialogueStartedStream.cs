using System;
using PixelCrushers.DialogueSystem;
using R3;
using SingleHistory.Domain.Dialogs;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Dialogs
{
    public sealed class PixelCrushersDialogueStartedStream : IDialogueStartedStream, IInitializable, IDisposable
    {
        private readonly Subject<DialogueStartedEvent> _subject;
        private bool _isSubscribed;
    
        public Observable<DialogueStartedEvent> Stream => _subject;
    
        public PixelCrushersDialogueStartedStream()
        {
            _subject = new Subject<DialogueStartedEvent>();
        }
    
        public void Initialize()
        {
            if (DialogueManager.instance == null)
                throw new InvalidOperationException(
                    "DialogueManager.instance is null. Ensure Dialogue Manager exists in the scene before Zenject initialization.");
    
            DialogueManager.instance.conversationStarted += OnConversationStarted;
            _isSubscribed = true;
        }
    
        public void Dispose()
        {
            if (_isSubscribed && DialogueManager.instance != null)
                DialogueManager.instance.conversationStarted -= OnConversationStarted;
    
            _subject.Dispose();
        }
    
        private void OnConversationStarted(Transform actor)
        {
            var title = DialogueManager.lastConversationStarted ?? string.Empty;
            _subject.OnNext(new DialogueStartedEvent(title));
        }
    }
}