using System;
using System.Collections.Generic;
using System.Diagnostics;
using R3;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace SingleHistory.Application.AI
{
    using Domain.AI;
    using Domain.Dialogs;
    using States;
    using Infrastructure.AI.Config;
    using Infrastructure.AI;
    using Infrastructure.AI.Sensors;

    public sealed class AiAgent : MonoBehaviour, IDisposable
    {
        [SerializeField] private AiAgentConfig _config;
        [SerializeField] private NavMeshAgent _navMeshAgent;
        [SerializeField] private WaypointRoute _waypointRoute;

        [Header("Friendly Settings")]
        [SerializeField] private string _dialogueConversationId;

        private AiPerception _perception;
        private AiStateMachine _stateMachine;
        private AiBrain _brain;
        private IAiMovement _movement;
        private IDisposable _dialogueEndSubscription;

        private IPlayerTransformProvider _playerProvider;
        private IFlashlightProvider _flashlightProvider;
        private INoiseEventStream _noiseStream;
        private IDialogueStartRequestPublisher _dialoguePublisher;
        private IDialogueEndedStream _dialogueEndedStream;

        private AiStateId _previousLoggedState;

        [Inject]
        public void Construct(
            IPlayerTransformProvider playerProvider,
            IFlashlightProvider flashlightProvider,
            INoiseEventStream noiseStream,
            IDialogueStartRequestPublisher dialoguePublisher,
            IDialogueEndedStream dialogueEndedStream)
        {
            _playerProvider = playerProvider;
            _flashlightProvider = flashlightProvider;
            _noiseStream = noiseStream;
            _dialoguePublisher = dialoguePublisher;
            _dialogueEndedStream = dialogueEndedStream;
        }

        private void Start()
        {
            _movement = new NavMeshMovement(_navMeshAgent);

            var sensors = CreateSensors();
            _perception = new AiPerception(sensors);
            _brain = new AiBrain(_config, _perception);

            _stateMachine = new AiStateMachine();
            RegisterStates();
            SubscribeDialogueEnd();

            var initialState = _config.FriendlyReaction == FriendlyReactionType.Ignore
                ? AiStateId.PatrolIgnore
                : AiStateId.Patrol;

            _stateMachine.SetState(initialState);
        }

        private void Update()
        {
            var dt = Time.deltaTime;
            _perception.Tick(dt);

            var currentId = _stateMachine.CurrentStateId;
            var isComplete = _stateMachine.IsCurrentStateComplete;

            var nextState = _config.Faction == AiFaction.Enemy
                ? _brain.EvaluateEnemy(currentId, isComplete)
                : _brain.EvaluateFriendly(currentId, isComplete);

            _stateMachine.SetState(nextState);
            _stateMachine.Tick(dt);

            LogStateTransition();
        }

        [Conditional("UNITY_EDITOR")]
        private void LogStateTransition()
        {
            if (_stateMachine.CurrentStateId == _previousLoggedState)
                return;

            UnityEngine.Debug.Log(
                $"[AI] {gameObject.name}: {_previousLoggedState} → {_stateMachine.CurrentStateId} | Awareness: {_perception.Awareness:F2}");
            _previousLoggedState = _stateMachine.CurrentStateId;
        }

        private List<ISensor> CreateSensors()
        {
            if (_config.FriendlyReaction == FriendlyReactionType.Ignore)
                return new List<ISensor>();

            return new List<ISensor>
            {
                new VisionSensor(
                    transform, _playerProvider, _config.ViewDistance,
                    _config.ViewAngle, _config.VisionGainRate,
                    _config.AwarenessDecayRate, _config.ObstacleMask),

                new HearingSensor(
                    transform, _noiseStream,
                    _config.HearingMultiplier, _config.AwarenessDecayRate),

                new FlashlightDetectionSensor(
                    transform, _flashlightProvider,
                    _config.FlashlightDetectionRange, _config.FlashlightGainRate,
                    _config.AwarenessDecayRate)
            };
        }

        private void RegisterStates()
        {
            _stateMachine.RegisterState(new IdleState(_movement));
            _stateMachine.RegisterState(new PatrolState(_movement, _waypointRoute, _config));
            _stateMachine.RegisterState(new PatrolIgnoreState(_movement, _waypointRoute, _config));

            if (_config.Faction == AiFaction.Enemy)
            {
                _stateMachine.RegisterState(new SuspicionState(_movement, _perception, transform, _config));
                _stateMachine.RegisterState(new SearchState(_movement, _perception, _config));
                _stateMachine.RegisterState(new ChaseState(_movement, _perception, _config));
                _stateMachine.RegisterState(new LostTargetState(
                    _movement, _perception, transform, _waypointRoute, _config));
            }
            else
            {
                _stateMachine.RegisterState(new SuspicionState(_movement, _perception, transform, _config));
                _stateMachine.RegisterState(new ApproachState(
                    _movement, _perception, transform, _config,
                    _dialoguePublisher, _dialogueConversationId));
                _stateMachine.RegisterState(new FleeState(
                    _movement, _perception, transform, _config));
            }
        }

        private void SubscribeDialogueEnd()
        {
            if (_config.Faction != AiFaction.Friendly)
                return;

            if (string.IsNullOrEmpty(_dialogueConversationId))
                return;

            _dialogueEndSubscription = _dialogueEndedStream.Stream
                .Where(e => e.ConversationTitle == _dialogueConversationId)
                .Subscribe(_ => _brain.MarkDialogueCompleted());
        }

        public void Dispose()
        {
            _dialogueEndSubscription?.Dispose();
            _stateMachine?.Shutdown();
            _perception?.Dispose();
        }

        private void OnDestroy()
        {
            Dispose();
        }
    }
}