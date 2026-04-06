namespace SingleHistory.Domain.Dialogs
{
    public readonly struct DialogueStartRequest
    {
        public DialogueStartRequest(string conversationTitle)
        {
            ConversationTitle = conversationTitle;
        }

        public string ConversationTitle { get; }
    }
}