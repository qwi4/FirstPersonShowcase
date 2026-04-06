using SingleHistory.Domain.Dialogs;
using UnityEngine;

namespace SingleHistory.Application.AI.States
{
    using AI;
    using Infrastructure.AI.Config;
    using Domain.AI;

    public sealed class ApproachState : IAiState
    {
        private readonly IAiMovement _movement;
        private readonly AiPerception _perception;
        private readonly Transform _owner;
        private readonly AiAgentConfig _config;
        private readonly IDialogueStartRequestPublisher _dialoguePublisher;
        private readonly string _conversationId;
        private readonly float _triggerDistanceSqr;
        private readonly float _repathThresholdSqr;

        private Vector3 _lastSetDestination;
        private bool _dialogueTriggered;
        private float _previousStoppingDistance;
        
        public AiStateId Id => AiStateId.Approach;
        public bool IsComplete => _dialogueTriggered;

        public ApproachState(
            IAiMovement movement,
            AiPerception perception,
            Transform owner,
            AiAgentConfig config,
            IDialogueStartRequestPublisher dialoguePublisher,
            string conversationId)
        {
            _movement = movement;
            _perception = perception;
            _owner = owner;
            _config = config;
            _dialoguePublisher = dialoguePublisher;
            _conversationId = conversationId;
            _triggerDistanceSqr = config.DialogueTriggerDistance * config.DialogueTriggerDistance;
            _repathThresholdSqr = config.ApproachRepathThreshold * config.ApproachRepathThreshold;
        }

        public void Enter()
        {
            _dialogueTriggered = false;
            _previousStoppingDistance = _movement.StoppingDistance;
            _lastSetDestination = _perception.LastKnownPosition;
            _movement.SetSpeed(_config.ApproachSpeed);
            _movement.SetStoppingDistance(_config.DialogueTriggerDistance - 0.5f);
            _movement.SetDestination(_lastSetDestination);
        }

        public void Tick(float deltaTime)
        {
            if (_dialogueTriggered)
                return;

            var target = _perception.LastKnownPosition;
            var destOffset = target - _lastSetDestination;

            if (destOffset.sqrMagnitude > _repathThresholdSqr)
            {
                _lastSetDestination = target;
                _movement.SetDestination(target);
            }

            var offset = _owner.position - target;

            if (offset.sqrMagnitude <= _triggerDistanceSqr)
            {
                _dialogueTriggered = true;
                _movement.Stop();
                _dialoguePublisher.Publish(new DialogueStartRequest(_conversationId));
            }
        }

        public void Exit()
        {
            _movement.SetStoppingDistance(_previousStoppingDistance);
            _movement.Stop();
        }
    }
}