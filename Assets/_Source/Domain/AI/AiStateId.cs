namespace SingleHistory.Domain.AI
{
    public enum AiStateId
    {
        Idle,
        Patrol,
        Suspicion,
        Search,
        Chase,
        LostTarget,
        Approach,
        Flee,
        PatrolIgnore
    }

    public enum AiFaction
    {
        Enemy,
        Friendly
    }

    public enum FriendlyReactionType
    {
        Approach,
        Flee,
        Ignore
    }

    public enum PostDialogueBehavior
    {
        ReturnToPatrol,
        Flee,
        StayIdle,
        PatrolIgnorePlayer
    }

    public enum NoiseType
    {
        Footstep,
        Interaction,
        Impact
    }
}