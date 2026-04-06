namespace SingleHistory.Domain.Dialogs
{
    public readonly struct DialogueStartedEvent
    {
        public string ConversationTitle { get; }

        public DialogueStartedEvent(string conversationTitle)
        {
            ConversationTitle = conversationTitle;
        }
    }
}