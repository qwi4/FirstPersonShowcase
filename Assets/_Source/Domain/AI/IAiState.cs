namespace SingleHistory.Domain.AI
{
    public interface IAiState
    {
        AiStateId Id { get; }
        bool IsComplete { get; }
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}