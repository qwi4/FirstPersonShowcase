namespace SingleHistory.Application.AI.States
{
    using Infrastructure.AI.Config;
    using Infrastructure.AI;
    using Domain.AI;

    public sealed class PatrolState : IAiState
    {
        private readonly IAiMovement _movement;
        private readonly WaypointRoute _route;
        private readonly AiAgentConfig _config;

        public AiStateId Id => AiStateId.Patrol;
        public bool IsComplete => false;

        public PatrolState(IAiMovement movement, WaypointRoute route, AiAgentConfig config)
        {
            _movement = movement;
            _route = route;
            _config = config;
        }

        public void Enter()
        {
            _movement.SetSpeed(_config.PatrolSpeed);
            _movement.SetDestination(_route.CurrentPoint);
        }

        public void Tick(float deltaTime)
        {
            if (_movement.HasReachedDestination)
            {
                var next = _route.AdvanceToNext();
                _movement.SetDestination(next);
            }
        }

        public void Exit()
        {
            _movement.Stop();
        }
    }
}