using UnityEngine;

namespace SingleHistory.Application.AI.States
{
    using AI;
    using Infrastructure.AI;
    using Infrastructure.AI.Config;
    using Domain.AI;

    public sealed class LostTargetState : IAiState
    {
        private readonly IAiMovement _movement;
        private readonly AiPerception _perception;
        private readonly Transform _owner;
        private readonly WaypointRoute _route;
        private readonly AiAgentConfig _config;

        private float _timer;

        public AiStateId Id => AiStateId.LostTarget;
        public bool IsComplete => _timer <= 0f;

        public LostTargetState(
            IAiMovement movement,
            AiPerception perception,
            Transform owner,
            WaypointRoute route,
            AiAgentConfig config)
        {
            _movement = movement;
            _perception = perception;
            _owner = owner;
            _route = route;
            _config = config;
        }

        public void Enter()
        {
            _timer = _config.LostTargetDuration;
            _movement.SetSpeed(_config.SearchSpeed);
            _movement.SetDestination(_perception.LastKnownPosition);
        }

        public void Tick(float deltaTime)
        {
            _timer -= deltaTime;
        }

        public void Exit()
        {
            var resetPosition = _movement.HasReachedDestination
                ? _perception.LastKnownPosition
                : _owner.position;

            _route.ResetToNearest(resetPosition);
            _movement.Stop();
        }
    }
}