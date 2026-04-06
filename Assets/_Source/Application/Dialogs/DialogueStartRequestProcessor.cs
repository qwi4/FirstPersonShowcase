using System;
using R3;
using SingleHistory.Domain.Dialogs;
using Zenject;

namespace SingleHistory.Application.Dialogs
{
    public sealed class DialogueStartRequestProcessor : IInitializable, ILateDisposable
    {
        private readonly IDialogueStartRequestStream _stream;
        private readonly IDialogueRunner _runner;
        
        private IDisposable _subscription;

        public DialogueStartRequestProcessor(IDialogueStartRequestStream stream, IDialogueRunner runner)
        {
            _stream = stream;
            _runner = runner;
        }

        public void Initialize()
        {
            _subscription = _stream.Stream.Subscribe(OnRequest);
        }

        public void LateDispose()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnRequest(DialogueStartRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ConversationTitle))
                return;

            _runner.StartConversation(request.ConversationTitle);
        }
    }
}