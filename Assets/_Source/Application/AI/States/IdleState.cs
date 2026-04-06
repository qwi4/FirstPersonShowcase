using SingleHistory.Domain.AI;

namespace SingleHistory.Application.AI.States
{
    public sealed class IdleState : IAiState
    {
        private readonly IAiMovement _movement;

        public AiStateId Id => AiStateId.Idle;
        public bool IsComplete => false;

        public IdleState(IAiMovement movement)
        {
            _movement = movement;
        }

        public void Enter()
        {
            _movement.Stop();
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}