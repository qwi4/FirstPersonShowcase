using System;
using R3;
using SingleHistory.Domain.Dialogs;
using SingleHistory.Domain.Player;
using Zenject;

namespace SingleHistory.Application.Dialogs
{
    public sealed class ActivatePlayerOnDialogueEndUseCase : IInitializable, IDisposable
    {
        private readonly IDialogueEndedStream _dialogueEndedStream;
        private readonly IPlayerService _playerService;

        private IDisposable _subscription;

        public ActivatePlayerOnDialogueEndUseCase(
            IDialogueEndedStream dialogueEndedStream,
            IPlayerService playerService)
        {
            _dialogueEndedStream = dialogueEndedStream;
            _playerService = playerService;
        }

        public void Initialize()
        {
            _subscription = _dialogueEndedStream.Stream.Subscribe(OnDialogueEnded);
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }

        private void OnDialogueEnded(DialogueEndedEvent evt)
        {
            var player = _playerService.Current;
            if (player == null)
                return;

            player.ActivatePlayer();
        }
    }
}