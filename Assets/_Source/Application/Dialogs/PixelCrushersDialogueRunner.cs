using PixelCrushers.DialogueSystem;
using SingleHistory.Domain.Dialogs;
using SingleHistory.Domain.Player;

namespace SingleHistory.Application.Dialogs
{
    public sealed class PixelCrushersDialogueRunner : IDialogueRunner
    {
        private IPlayerService _playerService;
        
        public PixelCrushersDialogueRunner(IPlayerService playerService)
        {
            _playerService = playerService;
        }
        
        public void StartConversation(string conversationTitle)
        {
            DialogueManager.StartConversation(conversationTitle);
            _playerService.Current.DeactivatePlayer();
        }
    }
}