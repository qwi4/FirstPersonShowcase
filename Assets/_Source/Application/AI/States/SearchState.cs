namespace SingleHistory.Application.AI.States
{
    using AI;
    using Infrastructure.AI.Config;
    using Domain.AI;

    public sealed class SearchState : IAiState
    {
        private readonly IAiMovement _movement;
        private readonly AiPerception _perception;
        private readonly AiAgentConfig _config;

        private float _timer;

        public AiStateId Id => AiStateId.Search;
        public bool IsComplete => _timer <= 0f;

        public SearchState(IAiMovement movement, AiPerception perception, AiAgentConfig config)
        {
            _movement = movement;
            _perception = perception;
            _config = config;
        }

        public void Enter()
        {
            _timer = _config.SearchDuration;
            _movement.SetSpeed(_config.SearchSpeed);
            _movement.SetDestination(_perception.LastKnownPosition);
        }

        public void Tick(float deltaTime)
        {
            _movement.SetDestination(_perception.LastKnownPosition);
            _timer -= deltaTime;
        }

        public void Exit()
        {
            _movement.Stop();
        }
    }
}