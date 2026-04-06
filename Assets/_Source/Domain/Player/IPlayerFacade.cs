namespace SingleHistory.Domain.Player
{
    public interface IPlayerFacade
    {
        void SetSprintAllowed(bool allowed);
        void SetJumpAllowed(bool allowed);
        void SetCrouchAllowed(bool allowed);

        void ForceStopSprint();
        void ForceStandUp();

        void SetMovementAllowed(bool allowed);

        void ActivatePlayer();
        void DeactivatePlayer();
    }
}