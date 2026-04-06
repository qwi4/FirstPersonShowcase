using UnityEngine;

namespace SingleHistory.Application.AI.States
{
    using AI;
    using Infrastructure.AI.Config;
    using Domain.AI;

    public sealed class SuspicionState : IAiState
    {
        private readonly IAiMovement _movement;
        private readonly AiPerception _perception;
        private readonly Transform _owner;
        private readonly AiAgentConfig _config;

        private float _timer;

        public AiStateId Id => AiStateId.Suspicion;
        public bool IsComplete => _timer <= 0f;

        public SuspicionState(
            IAiMovement movement,
            AiPerception perception,
            Transform owner,
            AiAgentConfig config)
        {
            _movement = movement;
            _perception = perception;
            _owner = owner;
            _config = config;
        }

        public void Enter()
        {
            _timer = _config.SuspicionDuration;
            _movement.SetSpeed(_config.SuspicionSpeed);
            _movement.Stop();
        }

        public void Tick(float deltaTime)
        {
            var direction = _perception.LastKnownPosition - _owner.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                var targetRotation = Quaternion.LookRotation(direction);
                _owner.rotation = Quaternion.Slerp(
                    _owner.rotation, targetRotation, _config.SuspicionTurnSpeed * deltaTime);
            }

            _timer -= deltaTime;
        }

        public void Exit() { }
    }
}