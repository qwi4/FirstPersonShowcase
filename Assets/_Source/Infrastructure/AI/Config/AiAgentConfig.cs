using UnityEngine;

namespace SingleHistory.Infrastructure.AI.Config
{
    using Domain.AI;

    [CreateAssetMenu(menuName = "AI/Agent Config", fileName = "NewAiAgentConfig")]
    public sealed class AiAgentConfig : ScriptableObject
    {
        [Header("Faction")]
        [SerializeField] private AiFaction _faction;
        [SerializeField] private FriendlyReactionType _friendlyReaction;
        [SerializeField] private PostDialogueBehavior _postDialogueBehavior;

        [Header("Movement")]
        [SerializeField] private float _patrolSpeed = 2f;
        [SerializeField] private float _suspicionSpeed = 1f;
        [SerializeField] private float _searchSpeed = 3f;
        [SerializeField] private float _chaseSpeed = 5f;
        [SerializeField] private float _fleeSpeed = 5f;
        [SerializeField] private float _approachSpeed = 5f;
        [SerializeField] private float _suspicionTurnSpeed = 3f;
        [SerializeField] private float _fleeDistance = 15f;
        [SerializeField] private float _dialogueTriggerDistance = 4f;
        [SerializeField] private float _approachRepathThreshold = 0.5f;

        [Header("Vision")]
        [SerializeField] private float _viewDistance = 15f;
        [SerializeField] private float _viewAngle = 90f;
        [SerializeField] private float _visionGainRate = 0.5f;
        [SerializeField] private LayerMask _obstacleMask;

        [Header("Hearing")]
        [SerializeField] private float _hearingMultiplier = 1f;

        [Header("Flashlight Detection")]
        [SerializeField] private float _flashlightDetectionRange = 20f;
        [SerializeField] private float _flashlightGainRate = 0.3f;

        [Header("Awareness")]
        [SerializeField] private float _awarenessDecayRate = 0.2f;
        [SerializeField] private float _suspicionThreshold = 0.2f;
        [SerializeField] private float _searchThreshold = 0.5f;
        [SerializeField] private float _chaseThreshold = 0.8f;

        [Header("Timers")]
        [SerializeField] private float _suspicionDuration = 3f;
        [SerializeField] private float _searchDuration = 8f;
        [SerializeField] private float _lostTargetDuration = 5f;

        public AiFaction Faction => _faction;
        public FriendlyReactionType FriendlyReaction => _friendlyReaction;
        public PostDialogueBehavior PostDialogueBehavior => _postDialogueBehavior;
        public float PatrolSpeed => _patrolSpeed;
        public float SuspicionSpeed => _suspicionSpeed;
        public float SearchSpeed => _searchSpeed;
        public float ChaseSpeed => _chaseSpeed;
        public float FleeSpeed => _fleeSpeed;
        public float ApproachSpeed => _approachSpeed;
        public float SuspicionTurnSpeed => _suspicionTurnSpeed;
        public float FleeDistance => _fleeDistance;
        public float DialogueTriggerDistance => _dialogueTriggerDistance;
        public float ApproachRepathThreshold => _approachRepathThreshold;
        public float ViewDistance => _viewDistance;
        public float ViewAngle => _viewAngle;
        public float VisionGainRate => _visionGainRate;
        public LayerMask ObstacleMask => _obstacleMask;
        public float HearingMultiplier => _hearingMultiplier;
        public float FlashlightDetectionRange => _flashlightDetectionRange;
        public float FlashlightGainRate => _flashlightGainRate;
        public float AwarenessDecayRate => _awarenessDecayRate;
        public float SuspicionThreshold => _suspicionThreshold;
        public float SearchThreshold => _searchThreshold;
        public float ChaseThreshold => _chaseThreshold;
        public float SuspicionDuration => _suspicionDuration;
        public float SearchDuration => _searchDuration;
        public float LostTargetDuration => _lostTargetDuration;
    }
}