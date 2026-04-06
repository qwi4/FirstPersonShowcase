namespace SingleHistory.Application.AI
{
    using Domain.AI;
    using Infrastructure.AI.Config;

    public sealed class AiBrain
    {
        private readonly AiAgentConfig _config;
        private readonly AiPerception _perception;

        private bool _dialogueCompleted;

        public AiBrain(AiAgentConfig config, AiPerception perception)
        {
            _config = config;
            _perception = perception;
        }

        public void MarkDialogueCompleted()
        {
            _dialogueCompleted = true;
        }

        public void ResetDialogue()
        {
            _dialogueCompleted = false;
        }

        public AiStateId EvaluateEnemy(AiStateId current, bool isStateComplete)
        {
            var awareness = _perception.Awareness;

            if (awareness >= _config.ChaseThreshold)
                return AiStateId.Chase;

            if (awareness >= _config.SearchThreshold)
                return AiStateId.Search;

            if (awareness >= _config.SuspicionThreshold)
                return AiStateId.Suspicion;

            return current switch
            {
                AiStateId.Chase => AiStateId.LostTarget,
                AiStateId.LostTarget => isStateComplete ? AiStateId.Patrol : AiStateId.LostTarget,
                AiStateId.Search => isStateComplete ? AiStateId.Patrol : AiStateId.Search,
                AiStateId.Suspicion => isStateComplete ? AiStateId.Patrol : AiStateId.Suspicion,
                _ => AiStateId.Patrol
            };
        }

        public AiStateId EvaluateFriendly(AiStateId current, bool isStateComplete)
        {
            if (_config.FriendlyReaction == FriendlyReactionType.Ignore)
                return AiStateId.PatrolIgnore;

            if (_dialogueCompleted)
                return EvaluatePostDialogue();

            var awareness = _perception.Awareness;

            if (current == AiStateId.Approach)
            {
                if (isStateComplete)
                    return AiStateId.Approach;

                return awareness >= _config.SuspicionThreshold
                    ? AiStateId.Approach
                    : AiStateId.Patrol;
            }

            if (current == AiStateId.Flee)
            {
                return awareness >= _config.SuspicionThreshold
                    ? AiStateId.Flee
                    : AiStateId.Patrol;
            }

            if (awareness >= _config.SuspicionThreshold)
            {
                return _config.FriendlyReaction == FriendlyReactionType.Approach
                    ? AiStateId.Approach
                    : AiStateId.Flee;
            }

            return AiStateId.Patrol;
        }

        private AiStateId EvaluatePostDialogue()
        {
            return _config.PostDialogueBehavior switch
            {
                PostDialogueBehavior.ReturnToPatrol => AiStateId.Patrol,
                PostDialogueBehavior.Flee => AiStateId.Flee,
                PostDialogueBehavior.StayIdle => AiStateId.Idle,
                PostDialogueBehavior.PatrolIgnorePlayer => AiStateId.PatrolIgnore,
                _ => AiStateId.Patrol
            };
        }
    }
}