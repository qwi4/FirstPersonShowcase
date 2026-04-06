namespace SingleHistory.Application.AI.States
{
    using AI;
    using Infrastructure.AI.Config;
    using Domain.AI;

    public sealed class ChaseState : IAiState
    {
        private readonly IAiMovement _movement;
        private readonly AiPerception _perception;
        private readonly AiAgentConfig _config;

        public AiStateId Id => AiStateId.Chase;
        public bool IsComplete => false;

        public ChaseState(IAiMovement movement, AiPerception perception, AiAgentConfig config)
        {
            _movement = movement;
            _perception = perception;
            _config = config;
        }

        public void Enter()
        {
            _movement.SetSpeed(_config.ChaseSpeed);
        }

        public void Tick(float deltaTime)
        {
            _movement.SetDestination(_perception.LastKnownPosition);
        }

        public void Exit()
        {
            _movement.Stop();
        }
    }
}