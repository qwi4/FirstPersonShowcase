using UnityEngine;

namespace SingleHistory.Application.AI.States
{
    using AI;
    using Infrastructure.AI.Config;
    using Domain.AI;

    public sealed class FleeState : IAiState
    {
        private readonly IAiMovement _movement;
        private readonly AiPerception _perception;
        private readonly Transform _owner;
        private readonly AiAgentConfig _config;
        private readonly float _repathThresholdSqr;

        private Vector3 _lastThreatPosition;

        public AiStateId Id => AiStateId.Flee;
        public bool IsComplete => false;

        public FleeState(
            IAiMovement movement,
            AiPerception perception,
            Transform owner,
            AiAgentConfig config,
            float repathThreshold = 2f)
        {
            _movement = movement;
            _perception = perception;
            _owner = owner;
            _config = config;
            _repathThresholdSqr = repathThreshold * repathThreshold;
        }

        public void Enter()
        {
            _movement.SetSpeed(_config.FleeSpeed);
            _lastThreatPosition = _perception.LastKnownPosition;
            UpdateFleeDestination();
        }

        public void Tick(float deltaTime)
        {
            var threatPosition = _perception.LastKnownPosition;
            var threatMoved = (threatPosition - _lastThreatPosition).sqrMagnitude > _repathThresholdSqr;

            if (_movement.HasReachedDestination || threatMoved)
            {
                _lastThreatPosition = threatPosition;
                UpdateFleeDestination();
            }
        }

        public void Exit()
        {
            _movement.Stop();
        }

        private void UpdateFleeDestination()
        {
            var awayDirection = _owner.position - _perception.LastKnownPosition;

            if (awayDirection.sqrMagnitude < 0.01f)
                awayDirection = _owner.forward;
            else
                awayDirection.Normalize();

            var fleeTarget = _owner.position + awayDirection * _config.FleeDistance;

            if (UnityEngine.AI.NavMesh.SamplePosition(
                    fleeTarget, out var hit, _config.FleeDistance, UnityEngine.AI.NavMesh.AllAreas))
            {
                _movement.SetDestination(hit.position);
            }
        }
    }
}