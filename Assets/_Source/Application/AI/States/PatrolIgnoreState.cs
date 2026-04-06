using SingleHistory.Domain.AI;
using SingleHistory.Infrastructure.AI;
using SingleHistory.Infrastructure.AI.Config;

namespace SingleHistory.Application.AI.States
{
    public sealed class PatrolIgnoreState : IAiState
    {
        private readonly IAiMovement _movement;
        private readonly WaypointRoute _route;
        private readonly AiAgentConfig _config;

        public AiStateId Id => AiStateId.PatrolIgnore;
        public bool IsComplete => false;

        public PatrolIgnoreState(IAiMovement movement, WaypointRoute route, AiAgentConfig config)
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