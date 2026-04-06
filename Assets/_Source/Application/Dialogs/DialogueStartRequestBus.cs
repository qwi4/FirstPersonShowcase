using System;
using R3;
using SingleHistory.Domain.Dialogs;

namespace SingleHistory.Application.Dialogs
{
    public sealed class DialogueStartRequestBus : IDialogueStartRequestPublisher, IDialogueStartRequestStream, IDisposable
    {
        private readonly Subject<DialogueStartRequest> _subject = new Subject<DialogueStartRequest>();

        public Observable<DialogueStartRequest> Stream => _subject;

        public void Publish(in DialogueStartRequest request)
        {
            _subject.OnNext(request);
        }

        public void Dispose()
        {
            _subject.Dispose();
        }
    }
}