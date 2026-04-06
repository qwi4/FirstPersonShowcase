namespace SingleHistory.Domain.Dialogs
{
    public readonly struct DialogueEndedEvent
    {
        public string ConversationTitle { get; }

        public DialogueEndedEvent(string conversationTitle)
        {
            ConversationTitle = conversationTitle;
        }
    }
}